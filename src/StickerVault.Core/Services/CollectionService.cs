using Microsoft.EntityFrameworkCore;
using StickerVault.Core.Data;
using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public class CollectionService : ICollectionService
{
    private readonly AppDbContext _db;

    public CollectionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<UserStickerEntry>> GetCollectionAsync(string userId)
    {
        return await _db.UserStickerEntries
            .Include(e => e.Sticker)
            .Where(e => e.UserId == userId)
            .OrderBy(e => e.Sticker.Number)
            .ToListAsync();
    }

    public async Task<CollectionStats> GetCollectionStatsAsync(string userId)
    {
        var entries = await _db.UserStickerEntries
            .Where(e => e.UserId == userId && e.OwnedCount > 0)
            .ToListAsync();

        int owned = entries.Count;
        int missing = 200 - owned;
        int duplicates = entries.Sum(e => Math.Max(0, e.OwnedCount - 1));

        return new CollectionStats(owned, missing, duplicates);
    }

    public async Task UpsertStickerEntryAsync(string userId, int stickerId, int ownedCount)
    {
        if (ownedCount < 0)
            throw new ArgumentException("Owned count cannot be negative.", nameof(ownedCount));

        var entry = await _db.UserStickerEntries
            .FirstOrDefaultAsync(e => e.UserId == userId && e.StickerId == stickerId);

        if (entry is null)
        {
            entry = new UserStickerEntry
            {
                UserId = userId,
                StickerId = stickerId,
                OwnedCount = ownedCount,
                ForTradeCount = 0
            };
            _db.UserStickerEntries.Add(entry);
        }
        else
        {
            entry.OwnedCount = ownedCount;
            if (entry.ForTradeCount > ownedCount)
                entry.ForTradeCount = ownedCount;
        }

        await _db.SaveChangesAsync();
    }

    public async Task SetForTradeAsync(string userId, int stickerId, int forTradeCount)
    {
        var entry = await _db.UserStickerEntries
            .FirstOrDefaultAsync(e => e.UserId == userId && e.StickerId == stickerId);

        if (entry is null)
            throw new InvalidOperationException("Sticker entry not found.");

        if (forTradeCount > entry.OwnedCount)
            throw new ArgumentException("For-trade count cannot exceed owned count.", nameof(forTradeCount));

        if (forTradeCount < 0)
            throw new ArgumentException("For-trade count cannot be negative.", nameof(forTradeCount));

        entry.ForTradeCount = forTradeCount;
        await _db.SaveChangesAsync();
    }
}
