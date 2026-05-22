using Microsoft.EntityFrameworkCore;
using StickerVault.Core.Data;
using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public class TradeService : ITradeService
{
    private readonly AppDbContext _db;

    public TradeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TradeStickerDto>> GetTradeableStickerListAsync(string currentUserId, TradeFilter filter)
    {
        var query = _db.UserStickerEntries
            .Include(e => e.Sticker)
            .Include(e => e.User)
            .Where(e => e.UserId != currentUserId && e.ForTradeCount > 0);

        if (!string.IsNullOrWhiteSpace(filter.NameSearch))
        {
            var search = filter.NameSearch.Trim().ToLower();
            query = query.Where(e => e.Sticker.Name.ToLower().Contains(search)
                || e.Sticker.Number.ToString().Contains(search));
        }

        if (filter.Rarity.HasValue)
        {
            query = query.Where(e => e.Sticker.Rarity == filter.Rarity.Value);
        }

        if (filter.OnlyNeeded)
        {
            var ownedStickerIds = await _db.UserStickerEntries
                .Where(e => e.UserId == currentUserId && e.OwnedCount > 0)
                .Select(e => e.StickerId)
                .ToListAsync();

            query = query.Where(e => !ownedStickerIds.Contains(e.StickerId));
        }

        var results = await query.OrderBy(e => e.Sticker.Number).ToListAsync();

        return results.Select(e => new TradeStickerDto(
            e.StickerId,
            e.Sticker.Name,
            e.Sticker.Number,
            e.Sticker.Rarity,
            e.UserId,
            e.User.Email ?? e.User.UserName ?? "Unknown",
            e.ForTradeCount
        )).ToList();
    }

    public async Task<int> CreateProposalAsync(string offererId, string receiverId, IList<(int stickerId, int qty)> offered, IList<(int stickerId, int qty)> requested, string? message)
    {
        // Validate offerer has enough ForTradeCount for each offered sticker
        foreach (var (stickerId, qty) in offered)
        {
            var entry = await _db.UserStickerEntries
                .FirstOrDefaultAsync(e => e.UserId == offererId && e.StickerId == stickerId);

            if (entry is null || entry.ForTradeCount < qty)
                throw new InvalidOperationException($"Insufficient for-trade count for sticker #{stickerId}.");
        }

        var proposal = new TradeProposal
        {
            OffererId = offererId,
            ReceiverId = receiverId,
            Status = TradeStatus.Pending,
            Message = message,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        foreach (var (stickerId, qty) in offered)
        {
            proposal.Items.Add(new TradeProposalItem
            {
                StickerId = stickerId,
                Quantity = qty,
                Direction = TradeDirection.Offering
            });
        }

        foreach (var (stickerId, qty) in requested)
        {
            proposal.Items.Add(new TradeProposalItem
            {
                StickerId = stickerId,
                Quantity = qty,
                Direction = TradeDirection.Requesting
            });
        }

        _db.TradeProposals.Add(proposal);
        await _db.SaveChangesAsync();

        return proposal.Id;
    }

    public async Task<ProposalsDto> GetProposalsForUserAsync(string userId)
    {
        var incoming = await _db.TradeProposals
            .Include(p => p.Offerer)
            .Include(p => p.Receiver)
            .Include(p => p.Items).ThenInclude(i => i.Sticker)
            .Where(p => p.ReceiverId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var outgoing = await _db.TradeProposals
            .Include(p => p.Offerer)
            .Include(p => p.Receiver)
            .Include(p => p.Items).ThenInclude(i => i.Sticker)
            .Where(p => p.OffererId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return new ProposalsDto(incoming, outgoing);
    }

    public async Task AcceptProposalAsync(int proposalId, string userId)
    {
        var proposal = await _db.TradeProposals
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == proposalId);

        if (proposal is null)
            throw new InvalidOperationException("Proposal not found.");

        if (proposal.ReceiverId != userId)
            throw new UnauthorizedAccessException("Only the receiver can accept a proposal.");

        if (proposal.Status != TradeStatus.Pending)
            throw new InvalidOperationException("Only pending proposals can be accepted.");

        // Execute trade in transaction
        using var transaction = await _db.Database.BeginTransactionAsync();

        var offeredItems = proposal.Items.Where(i => i.Direction == TradeDirection.Offering);
        var requestedItems = proposal.Items.Where(i => i.Direction == TradeDirection.Requesting);

        // Transfer offered stickers: offerer gives → receiver gets
        foreach (var item in offeredItems)
        {
            var offererEntry = await _db.UserStickerEntries
                .FirstAsync(e => e.UserId == proposal.OffererId && e.StickerId == item.StickerId);
            offererEntry.OwnedCount -= item.Quantity;
            offererEntry.ForTradeCount = Math.Min(offererEntry.ForTradeCount, offererEntry.OwnedCount);

            var receiverEntry = await _db.UserStickerEntries
                .FirstOrDefaultAsync(e => e.UserId == proposal.ReceiverId && e.StickerId == item.StickerId);
            if (receiverEntry is null)
            {
                receiverEntry = new UserStickerEntry
                {
                    UserId = proposal.ReceiverId,
                    StickerId = item.StickerId,
                    OwnedCount = item.Quantity,
                    ForTradeCount = 0
                };
                _db.UserStickerEntries.Add(receiverEntry);
            }
            else
            {
                receiverEntry.OwnedCount += item.Quantity;
            }
        }

        // Transfer requested stickers: receiver gives → offerer gets
        foreach (var item in requestedItems)
        {
            var receiverEntry = await _db.UserStickerEntries
                .FirstAsync(e => e.UserId == proposal.ReceiverId && e.StickerId == item.StickerId);
            receiverEntry.OwnedCount -= item.Quantity;
            receiverEntry.ForTradeCount = Math.Min(receiverEntry.ForTradeCount, receiverEntry.OwnedCount);

            var offererEntry = await _db.UserStickerEntries
                .FirstOrDefaultAsync(e => e.UserId == proposal.OffererId && e.StickerId == item.StickerId);
            if (offererEntry is null)
            {
                offererEntry = new UserStickerEntry
                {
                    UserId = proposal.OffererId,
                    StickerId = item.StickerId,
                    OwnedCount = item.Quantity,
                    ForTradeCount = 0
                };
                _db.UserStickerEntries.Add(offererEntry);
            }
            else
            {
                offererEntry.OwnedCount += item.Quantity;
            }
        }

        proposal.Status = TradeStatus.Accepted;
        proposal.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task RejectProposalAsync(int proposalId, string userId)
    {
        var proposal = await _db.TradeProposals.FindAsync(proposalId);

        if (proposal is null)
            throw new InvalidOperationException("Proposal not found.");

        if (proposal.ReceiverId != userId)
            throw new UnauthorizedAccessException("Only the receiver can reject a proposal.");

        if (proposal.Status != TradeStatus.Pending)
            throw new InvalidOperationException("Only pending proposals can be rejected.");

        proposal.Status = TradeStatus.Rejected;
        proposal.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task CancelProposalAsync(int proposalId, string userId)
    {
        var proposal = await _db.TradeProposals.FindAsync(proposalId);

        if (proposal is null)
            throw new InvalidOperationException("Proposal not found.");

        if (proposal.OffererId != userId)
            throw new UnauthorizedAccessException("Only the offerer can cancel a proposal.");

        if (proposal.Status != TradeStatus.Pending)
            throw new InvalidOperationException("Only pending proposals can be cancelled.");

        proposal.Status = TradeStatus.Cancelled;
        proposal.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
