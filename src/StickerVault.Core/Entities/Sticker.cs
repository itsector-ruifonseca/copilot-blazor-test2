namespace StickerVault.Core.Entities;

public class Sticker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Number { get; set; }
    public string PictureUrl { get; set; } = string.Empty;
    public Rarity Rarity { get; set; }
    public string SeriesName { get; set; } = string.Empty;
}
