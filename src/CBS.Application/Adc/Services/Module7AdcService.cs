using System.Security.Cryptography;
using CBS.Application.Adc.DTOs;
using CBS.Application.Common.Interfaces;
using CBS.Application.GeneralLedger.Services;
using CBS.Domain.Adc;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;

namespace CBS.Application.Adc.Services;

public sealed class Module7AdcService : IModule7AdcService
{
    private readonly IModule7AdcRepository _repo;
    private readonly IAccountRepository _accountRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly ICustomerTransactionProfileRepository _tpRepo;
    private readonly IGeneralLedgerService _glService;
    private readonly IUnitOfWork _unitOfWork;

    public Module7AdcService(
        IModule7AdcRepository repo,
        IAccountRepository accountRepo,
        ICustomerRepository customerRepo,
        ICustomerTransactionProfileRepository tpRepo,
        IGeneralLedgerService glService,
        IUnitOfWork unitOfWork)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        _accountRepo = accountRepo ?? throw new ArgumentNullException(nameof(accountRepo));
        _customerRepo = customerRepo ?? throw new ArgumentNullException(nameof(customerRepo));
        _tpRepo = tpRepo ?? throw new ArgumentNullException(nameof(tpRepo));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // =========================================================================
    // 1. Agent Banking Channel (BRPD 7.1-l)
    // =========================================================================

    public async Task<AgentOutletDto> RegisterAgentOutletAsync(RegisterAgentOutletRequest request, CancellationToken ct = default)
    {
        var floatAccNo = AccountNumber.From(request.FloatAccountNumber);
        var outlet = new AgentOutlet(
            request.AgentId,
            request.AgentName,
            request.OutletCode,
            request.MotherBranchCode,
            request.District,
            request.NidNumber,
            request.TradeLicenseNo,
            floatAccNo,
            request.InitialFloatBalance,
            request.MaxFloatCap,
            request.SingleTransactionLimit,
            request.DailyCashInLimit,
            request.DailyCashOutLimit,
            request.CommissionRateBps,
            request.RequireBiometricOrOtp);

        await _repo.AddAgentOutletAsync(outlet, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapAgentOutlet(outlet);
    }

    public async Task<IReadOnlyList<AgentOutletDto>> GetAllAgentOutletsAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAgentOutletsAsync(ct);
        return list.Select(MapAgentOutlet).ToList();
    }

    public async Task<AgentTransactionResponse> ProcessAgentCashInAsync(string agentId, AgentCashTransactionRequest request, CancellationToken ct = default)
    {
        var outlet = await _repo.GetAgentOutletByIdAsync(agentId, ct)
            ?? throw new KeyNotFoundException($"Agent outlet '{agentId}' not found.");

        if (outlet.RequireBiometricOrOtp && string.IsNullOrWhiteSpace(request.BiometricOrOtpToken))
            throw new InvalidOperationException($"Agent outlet '{outlet.OutletCode}' requires biometric or OTP verification for Cash-In.");

        var account = await _accountRepo.GetByAccountNumberAsync(AccountNumber.From(request.CustomerAccountNumber), ct)
            ?? throw new KeyNotFoundException($"Customer account '{request.CustomerAccountNumber}' not found.");

        if (account.Status != AccountOperatingStatus.Active)
            throw new InvalidOperationException($"Account '{account.Id.Value}' is '{account.Status}' and cannot accept Agent Cash-In.");

        var commission = outlet.ProcessCashIn(request.Amount, DateOnly.FromDateTime(DateTime.UtcNow));
        account.Credit(Money.Bdt(request.Amount), $"Agent Cash-In ({outlet.OutletCode}) Ref:{request.ReferenceId}", isCustomerInduced: true);

        var voucher = await _glService.PostPaymentRailTransferAsync(
            branchSol: outlet.MotherBranchCode,
            originatingAccount: account.Id.Value,
            amount: request.Amount,
            railType: $"AGENT_CASHIN_{outlet.OutletCode}",
            refId: request.ReferenceId,
            makerUserId: $"AGENT_{outlet.AgentId}",
            checkerUserId: null,
            ct: ct);

        await _repo.UpdateAgentOutletAsync(outlet, ct);
        await _accountRepo.UpdateAsync(account, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AgentTransactionResponse(
            outlet.AgentId,
            outlet.OutletCode,
            AgentTransactionType.CashIn,
            account.Id.Value,
            request.Amount,
            commission,
            outlet.CurrentFloatBalance,
            account.Balance.Amount,
            voucher.VoucherNumber);
    }

    public async Task<AgentTransactionResponse> ProcessAgentCashOutAsync(string agentId, AgentCashTransactionRequest request, CancellationToken ct = default)
    {
        var outlet = await _repo.GetAgentOutletByIdAsync(agentId, ct)
            ?? throw new KeyNotFoundException($"Agent outlet '{agentId}' not found.");

        if (outlet.RequireBiometricOrOtp && string.IsNullOrWhiteSpace(request.BiometricOrOtpToken))
            throw new InvalidOperationException($"Agent outlet '{outlet.OutletCode}' requires biometric or OTP verification for Cash-Out.");

        var account = await _accountRepo.GetByAccountNumberAsync(AccountNumber.From(request.CustomerAccountNumber), ct)
            ?? throw new KeyNotFoundException($"Customer account '{request.CustomerAccountNumber}' not found.");

        if (account.Status != AccountOperatingStatus.Active)
            throw new InvalidOperationException($"Account '{account.Id.Value}' is '{account.Status}' and cannot process Agent Cash-Out.");

        var commission = outlet.ProcessCashOut(request.Amount, DateOnly.FromDateTime(DateTime.UtcNow));
        account.Debit(Money.Bdt(request.Amount), $"Agent Cash-Out ({outlet.OutletCode}) Ref:{request.ReferenceId}", isCustomerInduced: true);

        var voucher = await _glService.PostPaymentRailTransferAsync(
            branchSol: outlet.MotherBranchCode,
            originatingAccount: account.Id.Value,
            amount: request.Amount,
            railType: $"AGENT_CASHOUT_{outlet.OutletCode}",
            refId: request.ReferenceId,
            makerUserId: $"AGENT_{outlet.AgentId}",
            checkerUserId: null,
            ct: ct);

        await _repo.UpdateAgentOutletAsync(outlet, ct);
        await _accountRepo.UpdateAsync(account, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new AgentTransactionResponse(
            outlet.AgentId,
            outlet.OutletCode,
            AgentTransactionType.CashOut,
            account.Id.Value,
            request.Amount,
            commission,
            outlet.CurrentFloatBalance,
            account.Balance.Amount,
            voucher.VoucherNumber);
    }

    public async Task<AgentOutletDto> ReplenishAgentFloatAsync(string agentId, ReplenishAgentFloatRequest request, CancellationToken ct = default)
    {
        var outlet = await _repo.GetAgentOutletByIdAsync(agentId, ct)
            ?? throw new KeyNotFoundException($"Agent outlet '{agentId}' not found.");

        outlet.ReplenishFloat(request.Amount);
        await _repo.UpdateAgentOutletAsync(outlet, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapAgentOutlet(outlet);
    }

    // =========================================================================
    // 2. MFS, E-Wallet & Binimoy IDTP Channel (BRPD 7.1-c, h, m)
    // =========================================================================

    public async Task<MfsWalletLinkDto> LinkMfsWalletAsync(LinkMfsWalletRequest request, CancellationToken ct = default)
    {
        var accNo = AccountNumber.From(request.AccountNumber);
        var account = await _accountRepo.GetByAccountNumberAsync(accNo, ct)
            ?? throw new KeyNotFoundException($"Account '{request.AccountNumber}' not found.");

        var linkId = $"MFS-{request.Provider.ToString().ToUpperInvariant()}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var link = new MfsWalletLink(
            linkId,
            request.CifNumber,
            account.Id,
            request.Provider,
            request.WalletIdentifier,
            request.DailyTransferLimit,
            request.MonthlyTransferLimit);

        await _repo.AddMfsWalletLinkAsync(link, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapMfsLink(link);
    }

    public async Task<IReadOnlyList<MfsWalletLinkDto>> GetMfsWalletLinksByCifAsync(string cifNumber, CancellationToken ct = default)
    {
        var links = await _repo.GetMfsWalletLinksByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return links.Select(MapMfsLink).ToList();
    }

    public async Task<MfsTransferResponse> ProcessMfsTransferAsync(MfsTransferRequest request, CancellationToken ct = default)
    {
        var link = await _repo.GetMfsWalletLinkByIdAsync(request.LinkId, ct)
            ?? throw new KeyNotFoundException($"MFS wallet link '{request.LinkId}' not found.");

        var account = await _accountRepo.GetByAccountNumberAsync(link.AccountNumber, ct)
            ?? throw new KeyNotFoundException($"Linked account '{link.AccountNumber.Value}' not found.");

        if (account.Status != AccountOperatingStatus.Active)
            throw new InvalidOperationException($"Account '{account.Id.Value}' is '{account.Status}'.");

        var channelType = link.Provider == MfsProviderType.BinimoyIdtp ? AdcChannelType.BinimoyIdtp : AdcChannelType.Mfs;
        var channelConfig = await _repo.GetChannelConfigAsync(channelType, "*", ct);
        if (channelConfig is not null && !channelConfig.IsEnabled)
            throw new InvalidOperationException($"Channel '{channelType}' is currently disabled by Bank configuration.");

        // Validate Transaction Profile (BRPD 7.2.1-v) if configured
        var tp = await _tpRepo.GetByCifAsync(link.CifNumber, ct);
        if (tp is not null && tp.MaxMonthlyAdcAmount.Amount > 0 &&
            tp.CurrentMonthAdcAmount.Amount + request.Amount > tp.MaxMonthlyAdcAmount.Amount)
        {
            throw new InvalidOperationException(
                $"Transaction Profile (TP) monthly ADC limit ({tp.MaxMonthlyAdcAmount.Amount:N2}) exceeded for CIF '{link.CifNumber}'.");
        }

        link.ValidateAndConsumeLimit(request.Amount, DateOnly.FromDateTime(DateTime.UtcNow));
        var fee = channelConfig?.CalculateFee(request.Amount) ?? 0m;

        if (request.Direction == MfsTransferDirection.BankToWallet)
            account.Debit(Money.Bdt(request.Amount + fee), $"{link.Provider} AddMoney Ref:{request.ReferenceId}", isCustomerInduced: true);
        else
            account.Credit(Money.Bdt(request.Amount - fee), $"{link.Provider} WalletToBank Ref:{request.ReferenceId}", isCustomerInduced: true);

        var voucher = await _glService.PostPaymentRailTransferAsync(
            branchSol: account.BranchCode,
            originatingAccount: account.Id.Value,
            amount: request.Amount,
            railType: $"{link.Provider}_{request.Direction}",
            refId: request.ReferenceId,
            makerUserId: "SYSTEM_MFS_GATEWAY",
            checkerUserId: null,
            ct: ct);

        await _repo.UpdateMfsWalletLinkAsync(link, ct);
        await _accountRepo.UpdateAsync(account, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new MfsTransferResponse(
            link.LinkId,
            link.Provider,
            request.Direction,
            account.Id.Value,
            link.MaskedWalletIdentifier,
            request.Amount,
            fee,
            account.Balance.Amount,
            voucher.VoucherNumber);
    }

    // =========================================================================
    // 3. Dynamic Channel Config & FX Rates (BRPD 7.2.1-v, vii, viii, x, xviii)
    // =========================================================================

    public async Task<AdcChannelConfigDto> UpsertChannelConfigAsync(UpsertAdcChannelConfigRequest request, CancellationToken ct = default)
    {
        var normalizedProduct = string.IsNullOrWhiteSpace(request.ProductCode) ? "*" : request.ProductCode.Trim().ToUpperInvariant();
        var configId = $"CFG-{request.ChannelType.ToString().ToUpperInvariant()}-{normalizedProduct}";

        var existing = await _repo.GetChannelConfigAsync(request.ChannelType, normalizedProduct, ct);
        if (existing is null)
        {
            existing = new AdcChannelConfig(
                configId,
                request.ChannelType,
                request.PaymentMethodCode,
                normalizedProduct,
                request.IsEnabled,
                request.SingleTransactionLimit,
                request.DailyTransactionLimit,
                request.DailyVelocityCountLimit,
                request.SettlementGlAccountCode,
                request.FeeFlat,
                request.FeeRateBps,
                request.ForeignCurrencyCode,
                request.ChannelFxRateToBdt,
                request.RequiresMfa);

            await _repo.AddChannelConfigAsync(existing, ct);
        }
        else
        {
            existing.Update(
                request.IsEnabled,
                request.SingleTransactionLimit,
                request.DailyTransactionLimit,
                request.DailyVelocityCountLimit,
                request.SettlementGlAccountCode,
                request.FeeFlat,
                request.FeeRateBps,
                request.ForeignCurrencyCode,
                request.ChannelFxRateToBdt,
                request.RequiresMfa);

            await _repo.UpdateChannelConfigAsync(existing, ct);
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return MapChannelConfig(existing);
    }

    public async Task<IReadOnlyList<AdcChannelConfigDto>> GetAllChannelConfigsAsync(CancellationToken ct = default)
    {
        var configs = await _repo.GetAllChannelConfigsAsync(ct);
        return configs.Select(MapChannelConfig).ToList();
    }

    // =========================================================================
    // 4. Card Management System (CMS) & Tokenization (BRPD 7.1-k, 7.2.1-iii, iv)
    // =========================================================================

    public async Task<CardCmsProfileDto> IssueCardProfileAsync(IssueCardProfileRequest request, CancellationToken ct = default)
    {
        var cardId = $"CARD-{request.CardNetwork.ToString().ToUpperInvariant()}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var card = new CardCmsProfile(
            cardId,
            request.RawPan,
            request.CardNetwork,
            AccountNumber.From(request.AccountNumber),
            request.CifNumber,
            request.CardholderName,
            request.ExpiryMonthYear,
            request.DailyAtmLimit,
            request.DailyPosLimit,
            request.EcommerceEnabled,
            request.InternationalEnabled);

        await _repo.AddCardProfileAsync(card, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapCard(card);
    }

    public async Task<IReadOnlyList<CardCmsProfileDto>> GetCardProfilesByCifAsync(string cifNumber, CancellationToken ct = default)
    {
        var cards = await _repo.GetCardProfilesByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return cards.Select(MapCard).ToList();
    }

    public async Task<CardCmsProfileDto> UpdateCardStatusAsync(string cardId, UpdateCardStatusRequest request, CancellationToken ct = default)
    {
        var card = await _repo.GetCardProfileByIdAsync(cardId, ct)
            ?? throw new KeyNotFoundException($"Card profile '{cardId}' not found.");

        switch (request.TargetStatus)
        {
            case CardLifecycleStatus.Active:
                card.Activate();
                break;
            case CardLifecycleStatus.TemporaryBlocked:
                card.TemporaryBlock(request.Reason);
                break;
            case CardLifecycleStatus.Hotlisted:
                card.Hotlist(request.Reason);
                break;
            default:
                throw new ArgumentException($"Unsupported target card status '{request.TargetStatus}'.");
        }

        await _repo.UpdateCardProfileAsync(card, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapCard(card);
    }

    public async Task<CardCmsProfileDto> SyncCardToCmsAsync(string cardId, CancellationToken ct = default)
    {
        var card = await _repo.GetCardProfileByIdAsync(cardId, ct)
            ?? throw new KeyNotFoundException($"Card profile '{cardId}' not found.");

        var customer = await _customerRepo.GetByCifAsync(new CifNumber(card.CifNumber), ct)
            ?? throw new KeyNotFoundException($"Customer '{card.CifNumber}' not found for CMS synchronization.");

        var syncRef = $"CMS-SYNC-{customer.Id.Value}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        card.RecordCmsSync(syncRef);

        await _repo.UpdateCardProfileAsync(card, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapCard(card);
    }

    // =========================================================================
    // 5. Security Controls: MFA, Session Timeout, Behavioral Anomaly (BRPD 7.2.1-xi..xv)
    // =========================================================================

    public async Task<MfaChallengeResponse> IssueMfaChallengeAsync(IssueMfaChallengeRequest request, CancellationToken ct = default)
    {
        var challengeId = $"MFA-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        var maskedDest = request.Destination.Length >= 4
            ? $"***{request.Destination[^4..]}"
            : "****";

        var challenge = new AdcMfaChallenge(
            challengeId,
            request.CifNumber,
            request.ChannelType,
            request.DeliveryChannel,
            maskedDest,
            otp,
            request.ExpiryMinutes,
            request.MaxAttempts);

        await _repo.AddMfaChallengeAsync(challenge, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new MfaChallengeResponse(
            challenge.ChallengeId,
            challenge.CifNumber,
            challenge.ChannelType,
            challenge.DeliveryChannel,
            challenge.MaskedDestination,
            challenge.ExpiresAtUtc,
            otp);
    }

    public async Task<VerifyMfaChallengeResponse> VerifyMfaChallengeAsync(VerifyMfaChallengeRequest request, CancellationToken ct = default)
    {
        var challenge = await _repo.GetMfaChallengeByIdAsync(request.ChallengeId, ct)
            ?? throw new KeyNotFoundException($"MFA challenge '{request.ChallengeId}' not found.");

        var verified = challenge.Verify(request.OtpCode, DateTime.UtcNow);
        await _repo.UpdateMfaChallengeAsync(challenge, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return new VerifyMfaChallengeResponse(
            challenge.ChallengeId,
            verified,
            challenge.IsLocked,
            Math.Max(0, challenge.MaxAttempts - challenge.FailedAttempts),
            verified ? "MFA challenge verified successfully." :
            challenge.IsLocked ? "Maximum failed attempts reached; challenge locked." : "Invalid OTP.");
    }

    public async Task<AdcSessionStatusDto> StartSecuritySessionAsync(StartAdcSessionRequest request, CancellationToken ct = default)
    {
        var sessionId = $"SES-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
        var session = new AdcSecuritySession(
            sessionId,
            request.CifNumber,
            request.ChannelType,
            request.InactivityTimeoutMinutes,
            request.MaxFailedLogins);

        await _repo.AddSecuritySessionAsync(session, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapSession(session);
    }

    public async Task<AdcSessionStatusDto> HeartbeatSecuritySessionAsync(string sessionId, bool recordFailedLogin = false, CancellationToken ct = default)
    {
        var session = await _repo.GetSecuritySessionByIdAsync(sessionId, ct)
            ?? throw new KeyNotFoundException($"Security session '{sessionId}' not found.");

        var now = DateTime.UtcNow;
        if (recordFailedLogin)
            session.RecordFailedLogin(now);
        else
            session.RecordActivityOrTimeout(now);

        await _repo.UpdateSecuritySessionAsync(session, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapSession(session);
    }

    public async Task<BehavioralAnomalyAssessmentDto> EvaluateBehavioralAnomalyAsync(EvaluateBehavioralAnomalyRequest request, CancellationToken ct = default)
    {
        var flags = new List<string>();
        int score = 0;

        var (dailyAmount, dailyCount) = await _repo.GetDailyAccountChannelVolumeAsync(
            request.AccountNumber, request.ChannelType, DateTime.UtcNow, ct);

        if (dailyCount >= 5)
        {
            score += 35;
            flags.Add($"High daily channel velocity ({dailyCount} transactions today).");
        }

        if (request.TransactionHourUtc is >= 0 and <= 4 && request.ProposedAmount >= 25000m)
        {
            score += 30;
            flags.Add("Odd-hour high-value ADC transaction window (00:00–04:59 UTC).");
        }

        var tp = await _tpRepo.GetByCifAsync(request.CifNumber.Trim().ToUpperInvariant(), ct);
        if (tp is not null && tp.MaxMonthlyAdcAmount.Amount > 0 &&
            dailyAmount + request.ProposedAmount > tp.MaxMonthlyAdcAmount.Amount * 0.5m)
        {
            score += 40;
            flags.Add("Single-day cumulative volume exceeds 50% of Customer Monthly ADC TP limit.");
        }

        return new BehavioralAnomalyAssessmentDto(
            request.CifNumber.Trim().ToUpperInvariant(),
            request.ChannelType,
            request.ProposedAmount,
            Math.Min(100, score),
            score >= 60,
            flags);
    }

    // =========================================================================
    // 6. Call Center Service Desk (BRPD 7.1-i, 7.2.1-xix)
    // =========================================================================

    public async Task<CallCenterTicketDto> CreateCallCenterTicketAsync(CreateCallCenterTicketRequest request, CancellationToken ct = default)
    {
        var ticketId = $"CC-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var ticket = new CallCenterServiceTicket(
            ticketId,
            request.CifNumber,
            request.AccountNumber,
            request.Category,
            request.Description,
            request.RelatedRrn,
            request.AssignedAgentId);

        await _repo.AddCallCenterTicketAsync(ticket, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapTicket(ticket);
    }

    public async Task<CallCenterTicketDto> ResolveCallCenterTicketAsync(string ticketId, ResolveCallCenterTicketRequest request, CancellationToken ct = default)
    {
        var ticket = await _repo.GetCallCenterTicketByIdAsync(ticketId, ct)
            ?? throw new KeyNotFoundException($"Call Center ticket '{ticketId}' not found.");

        ticket.Resolve(request.ResolutionNotes, request.Escalate);
        await _repo.UpdateCallCenterTicketAsync(ticket, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return MapTicket(ticket);
    }

    public async Task<IReadOnlyList<CallCenterTicketDto>> GetCallCenterTicketsByCifAsync(string cifNumber, CancellationToken ct = default)
    {
        var tickets = await _repo.GetCallCenterTicketsByCifAsync(cifNumber.Trim().ToUpperInvariant(), ct);
        return tickets.Select(MapTicket).ToList();
    }

    // =========================================================================
    // Mappers
    // =========================================================================

    private static AgentOutletDto MapAgentOutlet(AgentOutlet o) => new(
        o.AgentId, o.AgentName, o.OutletCode, o.MotherBranchCode, o.District,
        o.FloatAccountNumber.Value, o.CurrentFloatBalance, o.MaxFloatCap,
        o.SingleTransactionLimit, o.DailyCashInLimit, o.DailyCashOutLimit,
        o.DailyCashInUsed, o.DailyCashOutUsed, o.TotalAccruedCommission, o.Status);

    private static MfsWalletLinkDto MapMfsLink(MfsWalletLink l) => new(
        l.LinkId, l.CifNumber, l.AccountNumber.Value, l.Provider, l.MaskedWalletIdentifier,
        l.DailyTransferLimit, l.DailyTransferUsed, l.MonthlyTransferLimit, l.MonthlyTransferUsed,
        l.IsVerified, l.IsActive);

    private static AdcChannelConfigDto MapChannelConfig(AdcChannelConfig c) => new(
        c.ConfigId, c.ChannelType, c.PaymentMethodCode, c.ProductCode, c.IsEnabled,
        c.SingleTransactionLimit, c.DailyTransactionLimit, c.DailyVelocityCountLimit,
        c.SettlementGlAccountCode, c.FeeFlat, c.FeeRateBps, c.ForeignCurrencyCode,
        c.ChannelFxRateToBdt, c.RequiresMfa, c.UpdatedAtUtc);

    private static CardCmsProfileDto MapCard(CardCmsProfile c) => new(
        c.CardId, c.CardToken, c.MaskedPan, c.CardNetwork, c.AccountNumber.Value,
        c.CifNumber, c.CardholderName, c.Status, c.DailyAtmLimit, c.DailyPosLimit,
        c.EcommerceEnabled, c.InternationalEnabled, c.ExpiryMonthYear, c.CmsSyncStatus,
        c.LastCmsSyncReference, c.LastCmsSyncedAtUtc);

    private static AdcSessionStatusDto MapSession(AdcSecuritySession s) => new(
        s.SessionId, s.CifNumber, s.ChannelType, s.Status, s.InactivityTimeoutMinutes,
        s.FailedLoginCount, s.LastActivityAtUtc, s.TerminatedAtUtc);

    private static CallCenterTicketDto MapTicket(CallCenterServiceTicket t) => new(
        t.TicketId, t.CifNumber, t.AccountNumber, t.Category, t.Description,
        t.RelatedRrn, t.Status, t.ResolutionNotes, t.AssignedAgentId,
        t.CreatedAtUtc, t.ResolvedAtUtc);
}
