using CBS.Domain.Adc;
using CBS.Domain.Enums;

namespace CBS.Application.Common.Interfaces;

public interface IModule7AdcRepository
{
    // Agent Banking
    Task<AgentOutlet?> GetAgentOutletByIdAsync(string agentId, CancellationToken ct = default);
    Task<IReadOnlyList<AgentOutlet>> GetAllAgentOutletsAsync(CancellationToken ct = default);
    Task AddAgentOutletAsync(AgentOutlet outlet, CancellationToken ct = default);
    Task UpdateAgentOutletAsync(AgentOutlet outlet, CancellationToken ct = default);

    // MFS & Binimoy
    Task<MfsWalletLink?> GetMfsWalletLinkByIdAsync(string linkId, CancellationToken ct = default);
    Task<IReadOnlyList<MfsWalletLink>> GetMfsWalletLinksByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddMfsWalletLinkAsync(MfsWalletLink link, CancellationToken ct = default);
    Task UpdateMfsWalletLinkAsync(MfsWalletLink link, CancellationToken ct = default);

    // Channel Config & FX
    Task<AdcChannelConfig?> GetChannelConfigAsync(AdcChannelType channelType, string productCode = "*", CancellationToken ct = default);
    Task<IReadOnlyList<AdcChannelConfig>> GetAllChannelConfigsAsync(CancellationToken ct = default);
    Task AddChannelConfigAsync(AdcChannelConfig config, CancellationToken ct = default);
    Task UpdateChannelConfigAsync(AdcChannelConfig config, CancellationToken ct = default);

    // Card Management System (CMS)
    Task<CardCmsProfile?> GetCardProfileByIdAsync(string cardId, CancellationToken ct = default);
    Task<IReadOnlyList<CardCmsProfile>> GetCardProfilesByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddCardProfileAsync(CardCmsProfile card, CancellationToken ct = default);
    Task UpdateCardProfileAsync(CardCmsProfile card, CancellationToken ct = default);

    // Security Controls (MFA & Session)
    Task<AdcMfaChallenge?> GetMfaChallengeByIdAsync(string challengeId, CancellationToken ct = default);
    Task AddMfaChallengeAsync(AdcMfaChallenge challenge, CancellationToken ct = default);
    Task UpdateMfaChallengeAsync(AdcMfaChallenge challenge, CancellationToken ct = default);

    Task<AdcSecuritySession?> GetSecuritySessionByIdAsync(string sessionId, CancellationToken ct = default);
    Task AddSecuritySessionAsync(AdcSecuritySession session, CancellationToken ct = default);
    Task UpdateSecuritySessionAsync(AdcSecuritySession session, CancellationToken ct = default);

    // Call Center Tickets
    Task<CallCenterServiceTicket?> GetCallCenterTicketByIdAsync(string ticketId, CancellationToken ct = default);
    Task<IReadOnlyList<CallCenterServiceTicket>> GetCallCenterTicketsByCifAsync(string cifNumber, CancellationToken ct = default);
    Task AddCallCenterTicketAsync(CallCenterServiceTicket ticket, CancellationToken ct = default);
    Task UpdateCallCenterTicketAsync(CallCenterServiceTicket ticket, CancellationToken ct = default);

    // Velocity & Daily Volume Analytics
    Task<(decimal DailyAmount, int DailyCount)> GetDailyAccountChannelVolumeAsync(
        string accountNumber,
        AdcChannelType channelType,
        DateTime utcDate,
        CancellationToken ct = default);
}
