namespace StickerVault.Core.Entities;

public class TradeProposalItem
{
    public int Id { get; set; }
    public int TradeProposalId { get; set; }
    public TradeProposal Proposal { get; set; } = null!;
    public int StickerId { get; set; }
    public Sticker Sticker { get; set; } = null!;
    public int Quantity { get; set; }
    public TradeDirection Direction { get; set; }
}
