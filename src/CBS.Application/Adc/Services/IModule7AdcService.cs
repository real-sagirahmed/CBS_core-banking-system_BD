using CBS.Application.Adc.DTOs;

namespace CBS.Application.Adc.Services;

public interface IModule7AdcService
{
    // Agent Banking
    Task<AgentOutletDto> RegisterAgentOutletAsync(RegisterAgentOutletRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AgentOutletDto>> GetAllAgentOutletsAsync(CancellationToken ct = default);
    Task<AgentTransactionResponse> ProcessAgentCashInAsync(string agentId, AgentCashTransactionRequest request, CancellationToken ct = default);
    Task<AgentTransactionResponse> ProcessAgentCashOutAsync(string agentId, AgentCashTransactionRequest request, CancellationToken ct = default);
    Task<AgentOutletDto> ReplenishAgentFloatAsync(string agentId, ReplenishAgentFloatRequest request, CancellationToken ct = default);

    // MFS / Binimoy
    Task<MfsWalletLinkDto> LinkMfsWalletAsync(LinkMfsWalletRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<MfsWalletLinkDto>> GetMfsWalletLinksByCifAsync(string cifNumber, CancellationToken ct = default);
    Task<MfsTransferResponse> ProcessMfsTransferAsync(MfsTransferRequest request, CancellationToken ct = default);

    // Channel Config & FX
    Task<AdcChannelConfigDto> UpsertChannelConfigAsync(UpsertAdcChannelConfigRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AdcChannelConfigDto>> GetAllChannelConfigsAsync(CancellationToken ct = default);

    // Card Management System (CMS)
    Task<CardCmsProfileDto> IssueCardProfileAsync(IssueCardProfileRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CardCmsProfileDto>> GetCardProfilesByCifAsync(string cifNumber, CancellationToken ct = default);
    Task<CardCmsProfileDto> UpdateCardStatusAsync(string cardId, UpdateCardStatusRequest request, CancellationToken ct = default);
    Task<CardCmsProfileDto> SyncCardToCmsAsync(string cardId, CancellationToken ct = default);

    // Security Controls & Behavioral Anomaly
    Task<MfaChallengeResponse> IssueMfaChallengeAsync(IssueMfaChallengeRequest request, CancellationToken ct = default);
    Task<VerifyMfaChallengeResponse> VerifyMfaChallengeAsync(VerifyMfaChallengeRequest request, CancellationToken ct = default);
    Task<AdcSessionStatusDto> StartSecuritySessionAsync(StartAdcSessionRequest request, CancellationToken ct = default);
    Task<AdcSessionStatusDto> HeartbeatSecuritySessionAsync(string sessionId, bool recordFailedLogin = false, CancellationToken ct = default);
    Task<BehavioralAnomalyAssessmentDto> EvaluateBehavioralAnomalyAsync(EvaluateBehavioralAnomalyRequest request, CancellationToken ct = default);

    // Call Center Service Desk
    Task<CallCenterTicketDto> CreateCallCenterTicketAsync(CreateCallCenterTicketRequest request, CancellationToken ct = default);
    Task<CallCenterTicketDto> ResolveCallCenterTicketAsync(string ticketId, ResolveCallCenterTicketRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CallCenterTicketDto>> GetCallCenterTicketsByCifAsync(string cifNumber, CancellationToken ct = default);
}
