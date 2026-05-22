namespace StickerVault.Core.Services;

public interface ITradeService
{
    Task<IReadOnlyList<TradeStickerDto>> GetTradeableStickerListAsync(string currentUserId, TradeFilter filter);
    Task<int> CreateProposalAsync(string offererId, string receiverId, IList<(int stickerId, int qty)> offered, IList<(int stickerId, int qty)> requested, string? message);
    Task<ProposalsDto> GetProposalsForUserAsync(string userId);
    Task AcceptProposalAsync(int proposalId, string userId);
    Task RejectProposalAsync(int proposalId, string userId);
    Task CancelProposalAsync(int proposalId, string userId);
}
