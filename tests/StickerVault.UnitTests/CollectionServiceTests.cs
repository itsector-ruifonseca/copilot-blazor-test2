using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StickerVault.Core.Data;
using StickerVault.Core.Entities;
using StickerVault.Core.Services;

namespace StickerVault.UnitTests;

public class CollectionServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly CollectionService _service;

    public CollectionServiceTests()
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
        _service = new CollectionService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task UpsertStickerEntry_CreateNew_SetsOwnedCount()
    {
        await _service.UpsertStickerEntryAsync("user1", 1, 3);

        var entry = await _db.UserStickerEntries.FirstAsync(e => e.UserId == "user1" && e.StickerId == 1);
        Assert.Equal(3, entry.OwnedCount);
        Assert.Equal(0, entry.ForTradeCount);
    }

    [Fact]
    public async Task UpsertStickerEntry_UpdateExisting_UpdatesCount()
    {
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 1, OwnedCount = 2, ForTradeCount = 0 });
        await _db.SaveChangesAsync();

        await _service.UpsertStickerEntryAsync("user1", 1, 5);

        var entry = await _db.UserStickerEntries.FirstAsync(e => e.UserId == "user1" && e.StickerId == 1);
        Assert.Equal(5, entry.OwnedCount);
    }

    [Fact]
    public async Task UpsertStickerEntry_DecreasesBelowForTrade_ClampsForTradeCount()
    {
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 1, OwnedCount = 5, ForTradeCount = 3 });
        await _db.SaveChangesAsync();

        await _service.UpsertStickerEntryAsync("user1", 1, 2);

        var entry = await _db.UserStickerEntries.FirstAsync(e => e.UserId == "user1" && e.StickerId == 1);
        Assert.Equal(2, entry.OwnedCount);
        Assert.Equal(2, entry.ForTradeCount);
    }

    [Fact]
    public async Task SetForTrade_ExceedsOwned_ThrowsArgumentException()
    {
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 1, OwnedCount = 2, ForTradeCount = 0 });
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.SetForTradeAsync("user1", 1, 5));
    }

    [Fact]
    public async Task GetCollectionStats_CorrectOwnedMissingDuplicateCounts()
    {
        // User owns stickers 1 (count 1), 2 (count 3), 3 (count 2) = 3 owned, 197 missing, 3 duplicates (0+2+1)
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 1, OwnedCount = 1, ForTradeCount = 0 });
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 2, OwnedCount = 3, ForTradeCount = 0 });
        _db.UserStickerEntries.Add(new UserStickerEntry { UserId = "user1", StickerId = 3, OwnedCount = 2, ForTradeCount = 0 });
        await _db.SaveChangesAsync();

        var stats = await _service.GetCollectionStatsAsync("user1");

        Assert.Equal(3, stats.Owned);
        Assert.Equal(197, stats.Missing);
        Assert.Equal(3, stats.Duplicates); // (1-1)+(3-1)+(2-1) = 0+2+1 = 3
    }
}
