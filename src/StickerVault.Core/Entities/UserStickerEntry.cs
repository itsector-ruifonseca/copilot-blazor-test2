namespace StickerVault.Core.Entities;

public class UserStickerEntry
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int StickerId { get; set; }
    public Sticker Sticker { get; set; } = null!;
    public int OwnedCount { get; set; }
    public int ForTradeCount { get; set; }
}
