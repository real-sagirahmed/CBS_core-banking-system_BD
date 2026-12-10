using CBS.Application.Common.Interfaces;
using CBS.Domain.Adc;
using CBS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public sealed class EfModule7AdcRepository : IModule7AdcRepository
{
    private readonly CbsDbContext _db;

    public EfModule7AdcRepository(CbsDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<AgentOutlet?> GetAgentOutletByIdAsync(string agentId, CancellationToken ct = default)
        => await _db.AgentOutlets.FirstOrDefaultAsync(x => x.Id == agentId.Trim().ToUpperInvariant(), ct);

    public async Task<IReadOnlyList<AgentOutlet>> GetAllAgentOutletsAsync(CancellationToken ct = default)
        => await _db.AgentOutlets.OrderBy(x => x.Id).ToListAsync(ct);

    public async Task AddAgentOutletAsync(AgentOutlet outlet, CancellationToken ct = default)
        => await _db.AgentOutlets.AddAsync(outlet, ct);

    public Task UpdateAgentOutletAsync(AgentOutlet outlet, CancellationToken ct = default)
    {
        _db.AgentOutlets.Update(outlet);
        return Task.CompletedTask;
    }

    public async Task<MfsWalletLink?> GetMfsWalletLinkByIdAsync(string linkId, CancellationToken ct = default)
        => await _db.MfsWalletLinks.FirstOrDefaultAsync(x => x.Id == linkId.Trim().ToUpperInvariant(), ct);

    public async Task<IReadOnlyList<MfsWalletLink>> GetMfsWalletLinksByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.MfsWalletLinks.Where(x => x.CifNumber == cifNumber).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);

    public async Task AddMfsWalletLinkAsync(MfsWalletLink link, CancellationToken ct = default)
        => await _db.MfsWalletLinks.AddAsync(link, ct);

    public Task UpdateMfsWalletLinkAsync(MfsWalletLink link, CancellationToken ct = default)
    {
        _db.MfsWalletLinks.Update(link);
        return Task.CompletedTask;
    }

    public async Task<AdcChannelConfig?> GetChannelConfigAsync(AdcChannelType channelType, string productCode = "*", CancellationToken ct = default)
    {
        var normalized = string.IsNullOrWhiteSpace(productCode) ? "*" : productCode.Trim().ToUpperInvariant();
        return await _db.AdcChannelConfigs
            .FirstOrDefaultAsync(x => x.ChannelType == channelType && x.ProductCode == normalized, ct);
    }

    public async Task<IReadOnlyList<AdcChannelConfig>> GetAllChannelConfigsAsync(CancellationToken ct = default)
        => await _db.AdcChannelConfigs.OrderBy(x => x.ChannelType).ToListAsync(ct);

    public async Task AddChannelConfigAsync(AdcChannelConfig config, CancellationToken ct = default)
        => await _db.AdcChannelConfigs.AddAsync(config, ct);

    public Task UpdateChannelConfigAsync(AdcChannelConfig config, CancellationToken ct = default)
    {
        _db.AdcChannelConfigs.Update(config);
        return Task.CompletedTask;
    }

    public async Task<CardCmsProfile?> GetCardProfileByIdAsync(string cardId, CancellationToken ct = default)
        => await _db.CardCmsProfiles.FirstOrDefaultAsync(x => x.Id == cardId.Trim().ToUpperInvariant(), ct);

    public async Task<IReadOnlyList<CardCmsProfile>> GetCardProfilesByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CardCmsProfiles.Where(x => x.CifNumber == cifNumber).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);

    public async Task AddCardProfileAsync(CardCmsProfile card, CancellationToken ct = default)
        => await _db.CardCmsProfiles.AddAsync(card, ct);

    public Task UpdateCardProfileAsync(CardCmsProfile card, CancellationToken ct = default)
    {
        _db.CardCmsProfiles.Update(card);
        return Task.CompletedTask;
    }

    public async Task<AdcMfaChallenge?> GetMfaChallengeByIdAsync(string challengeId, CancellationToken ct = default)
        => await _db.AdcMfaChallenges.FirstOrDefaultAsync(x => x.Id == challengeId.Trim().ToUpperInvariant(), ct);

    public async Task AddMfaChallengeAsync(AdcMfaChallenge challenge, CancellationToken ct = default)
        => await _db.AdcMfaChallenges.AddAsync(challenge, ct);

    public Task UpdateMfaChallengeAsync(AdcMfaChallenge challenge, CancellationToken ct = default)
    {
        _db.AdcMfaChallenges.Update(challenge);
        return Task.CompletedTask;
    }

    public async Task<AdcSecuritySession?> GetSecuritySessionByIdAsync(string sessionId, CancellationToken ct = default)
        => await _db.AdcSecuritySessions.FirstOrDefaultAsync(x => x.Id == sessionId.Trim().ToUpperInvariant(), ct);

    public async Task AddSecuritySessionAsync(AdcSecuritySession session, CancellationToken ct = default)
        => await _db.AdcSecuritySessions.AddAsync(session, ct);

    public Task UpdateSecuritySessionAsync(AdcSecuritySession session, CancellationToken ct = default)
    {
        _db.AdcSecuritySessions.Update(session);
        return Task.CompletedTask;
    }

    public async Task<CallCenterServiceTicket?> GetCallCenterTicketByIdAsync(string ticketId, CancellationToken ct = default)
        => await _db.CallCenterServiceTickets.FirstOrDefaultAsync(x => x.Id == ticketId.Trim().ToUpperInvariant(), ct);

    public async Task<IReadOnlyList<CallCenterServiceTicket>> GetCallCenterTicketsByCifAsync(string cifNumber, CancellationToken ct = default)
        => await _db.CallCenterServiceTickets.Where(x => x.CifNumber == cifNumber).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);

    public async Task AddCallCenterTicketAsync(CallCenterServiceTicket ticket, CancellationToken ct = default)
        => await _db.CallCenterServiceTickets.AddAsync(ticket, ct);

    public Task UpdateCallCenterTicketAsync(CallCenterServiceTicket ticket, CancellationToken ct = default)
    {
        _db.CallCenterServiceTickets.Update(ticket);
        return Task.CompletedTask;
    }

    public async Task<(decimal DailyAmount, int DailyCount)> GetDailyAccountChannelVolumeAsync(
        string accountNumber,
        AdcChannelType channelType,
        DateTime utcDate,
        CancellationToken ct = default)
    {
        var dayStart = utcDate.Date;
        var dayEnd = dayStart.AddDays(1);

        var txs = await _db.AdcTransactions
            .Where(t => t.ChannelType == channelType && t.CreatedAtUtc >= dayStart && t.CreatedAtUtc < dayEnd)
            .ToListAsync(ct);

        var matching = txs.Where(t => t.AccountNumber.Value == accountNumber).ToList();
        return (matching.Sum(t => t.Amount.Amount), matching.Count);
    }
}
