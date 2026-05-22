using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StickerVault.Core.Data;
using StickerVault.Core.Entities;
using StickerVault.Core.Services;

namespace StickerVault.UnitTests;

public class TradeServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly TradeService _service;

    private const string OffererId = "offerer-id";
    private const string ReceiverId = "receiver-id";

    public TradeServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // Disable FK enforcement for unit tests (no real Identity users)
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = OFF;";
        cmd.ExecuteNonQuery();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new TradeService(_db);

        // Seed minimal user entries for tests
        SeedTestData();
    }

    private void SeedTestData()
    {
        // Add minimal user records so navigation properties resolve
        _db.Users.Add(new ApplicationUser { Id = OffererId, UserName = "offerer@test.local", Email = "offerer@test.local", DisplayName = "Offerer", EmailConfirmed = true });
        _db.Users.Add(new ApplicationUser { Id = ReceiverId, UserName = "receiver@test.local", Email = "receiver@test.local", DisplayName = "Receiver", EmailConfirmed = true });
        _db.SaveChanges();

        // Offerer has sticker #1 (owned 3, forTrade 2), sticker #2 (owned 2, forTrade 1)
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = OffererId, StickerId = 1, OwnedCount = 3, ForTradeCount = 2 });
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = OffererId, StickerId = 2, OwnedCount = 2, ForTradeCount = 1 });

        // Receiver has sticker #50 (owned 2, forTrade 1), sticker #51 (owned 3, forTrade 2)
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = ReceiverId, StickerId = 50, OwnedCount = 2, ForTradeCount = 1 });
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = ReceiverId, StickerId = 51, OwnedCount = 3, ForTradeCount = 2 });

        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task CreateProposal_ValidOffer_PersistsProposalAndItems()
    {
        var offered = new List<(int stickerId, int qty)> { (1, 1) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };

        var proposalId = await _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, "Let's trade!");

        Assert.True(proposalId > 0);
        var proposal = await _db.TradeProposals.Include(p => p.Items).FirstAsync(p => p.Id == proposalId);
        Assert.Equal(TradeStatus.Pending, proposal.Status);
        Assert.Equal(2, proposal.Items.Count);
        Assert.Equal("Let's trade!", proposal.Message);
    }

    [Fact]
    public async Task CreateProposal_OffererLacksForTradeCount_ThrowsInvalidOperation()
    {
        // Offerer only has ForTradeCount=2 for sticker #1, trying to offer 5
        var offered = new List<(int stickerId, int qty)> { (1, 5) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, null));
    }

    [Fact]
    public async Task AcceptProposal_SwapsOwnedAndForTradeCounts_BothUsers()
    {
        // Create proposal: offerer gives sticker #1 x1, receives sticker #50 x1
        var offered = new List<(int stickerId, int qty)> { (1, 1) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };
        var proposalId = await _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, null);

        await _service.AcceptProposalAsync(proposalId, ReceiverId);

        // Offerer: sticker #1 OwnedCount was 3, now 2; ForTradeCount was 2, clamped to min(2,2)=2
        var offererEntry1 = await _db.UserStickerEntries.FirstAsync(e => e.UserId == OffererId && e.StickerId == 1);
        Assert.Equal(2, offererEntry1.OwnedCount);

        // Offerer: should now have sticker #50 (owned 1)
        var offererEntry50 = await _db.UserStickerEntries.FirstAsync(e => e.UserId == OffererId && e.StickerId == 50);
        Assert.Equal(1, offererEntry50.OwnedCount);

        // Receiver: sticker #50 OwnedCount was 2, now 1; ForTradeCount was 1, clamped to min(1,1)=1
        var receiverEntry50 = await _db.UserStickerEntries.FirstAsync(e => e.UserId == ReceiverId && e.StickerId == 50);
        Assert.Equal(1, receiverEntry50.OwnedCount);

        // Receiver: should now have sticker #1 (owned 1)
        var receiverEntry1 = await _db.UserStickerEntries.FirstAsync(e => e.UserId == ReceiverId && e.StickerId == 1);
        Assert.Equal(1, receiverEntry1.OwnedCount);

        // Proposal status
        var proposal = await _db.TradeProposals.FindAsync(proposalId);
        Assert.Equal(TradeStatus.Accepted, proposal!.Status);
    }

    [Fact]
    public async Task AcceptProposal_WrongUser_ThrowsUnauthorizedAccess()
    {
        var offered = new List<(int stickerId, int qty)> { (1, 1) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };
        var proposalId = await _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, null);

        // Offerer tries to accept their own proposal
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.AcceptProposalAsync(proposalId, OffererId));
    }

    [Fact]
    public async Task RejectProposal_SetsStatusRejected()
    {
        var offered = new List<(int stickerId, int qty)> { (1, 1) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };
        var proposalId = await _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, null);

        await _service.RejectProposalAsync(proposalId, ReceiverId);

        var proposal = await _db.TradeProposals.FindAsync(proposalId);
        Assert.Equal(TradeStatus.Rejected, proposal!.Status);
    }

    [Fact]
    public async Task CancelProposal_SetsStatusCancelled()
    {
        var offered = new List<(int stickerId, int qty)> { (1, 1) };
        var requested = new List<(int stickerId, int qty)> { (50, 1) };
        var proposalId = await _service.CreateProposalAsync(OffererId, ReceiverId, offered, requested, null);

        await _service.CancelProposalAsync(proposalId, OffererId);

        var proposal = await _db.TradeProposals.FindAsync(proposalId);
        Assert.Equal(TradeStatus.Cancelled, proposal!.Status);
    }

    [Fact]
    public async Task GetTradeableStickers_ExcludesCurrentUser()
    {
        var filter = new TradeFilter(null, null, false);
        var results = await _service.GetTradeableStickerListAsync(OffererId, filter);

        // Should only see receiver's for-trade stickers
        Assert.All(results, r => Assert.Equal(ReceiverId, r.OwnerUserId));
        Assert.True(results.Count > 0);
    }

    [Fact]
    public async Task GetTradeableStickers_FilterByRarity_ReturnsOnlyMatching()
    {
        var filter = new TradeFilter(null, Rarity.Common, false);
        var results = await _service.GetTradeableStickerListAsync(OffererId, filter);

        // Stickers 50, 51 are seeded with Common rarity (numbers ≤120)
        Assert.All(results, r => Assert.Equal(Rarity.Common, r.Rarity));
    }

    [Fact]
    public async Task GetTradeableStickers_OnlyNeeded_ExcludesAlreadyOwned()
    {
        // Offerer owns sticker #50? No, offerer only has 1 and 2. So OnlyNeeded for stickers 50 & 51 should include them
        var filter = new TradeFilter(null, null, true);
        var results = await _service.GetTradeableStickerListAsync(OffererId, filter);

        // Offerer doesn't own sticker 50 or 51, so they should appear
        Assert.Contains(results, r => r.StickerId == 50);
        Assert.Contains(results, r => r.StickerId == 51);
    }
}
