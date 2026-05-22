using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public record TradeFilter(string? NameSearch, Rarity? Rarity, bool OnlyNeeded);
