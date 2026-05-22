namespace StickerVault.Core.Entities;

public class TradeProposal
{
    public int Id { get; set; }
    public string OffererId { get; set; } = string.Empty;
    public ApplicationUser Offerer { get; set; } = null!;
    public string ReceiverId { get; set; } = string.Empty;
    public ApplicationUser Receiver { get; set; } = null!;
    public TradeStatus Status { get; set; }
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<TradeProposalItem> Items { get; set; } = new List<TradeProposalItem>();
}
