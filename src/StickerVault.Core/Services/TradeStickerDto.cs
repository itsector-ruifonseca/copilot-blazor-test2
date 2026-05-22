using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public record TradeStickerDto(
    int StickerId,
    string StickerName,
    int Number,
    Rarity Rarity,
    string OwnerUserId,
    string OwnerEmail,
    int ForTradeCount);
