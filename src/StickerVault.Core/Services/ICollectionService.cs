using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public interface ICollectionService
{
    Task<IReadOnlyList<UserStickerEntry>> GetCollectionAsync(string userId);
    Task<CollectionStats> GetCollectionStatsAsync(string userId);
    Task UpsertStickerEntryAsync(string userId, int stickerId, int ownedCount);
    Task SetForTradeAsync(string userId, int stickerId, int forTradeCount);
}
