using StickerVault.Core.Entities;

namespace StickerVault.Core.Services;

public record ProposalsDto(IReadOnlyList<TradeProposal> Incoming, IReadOnlyList<TradeProposal> Outgoing);
