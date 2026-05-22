namespace StickerVault.Core.Services;

public record CollectionStats(int Owned, int Missing, int Duplicates, int Total = 200);
