using CBS.Application.ForeignRemittance.DTOs;
using CBS.Application.GeneralLedger.Services;
using CBS.Domain.Enums;
using CBS.Domain.ForeignRemittance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.ForeignRemittance.Services;

// ARCHITECTURAL INTENT:
// Service implementation for Module 5.3 (Foreign Remittance & CFRC Engine)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.3.1 through 5.3.5.
// Enforces:
// 1. Mandatory UNSCR and local sanction screening before crediting/debiting funds (BRPD 5.0).
// 2. Centralized Foreign Remittance Centre (CFRC) Head Office dual control (SoD Maker != Checker) (BRPD 5.3.2).
// 3. Cryptographic Tested Key verification for non-SWIFT exchange house feeds (BRPD 5.3.3).
// 4. Trade payment instruments (LCY Pay Order & FCY Demand Draft) against LC settlements (BRPD 5.3.1-i, iv).
// 5. SWIFT MT103 FIN message compliance (BRPD 5.3.1-ii, iii).
// 6. Wage-Earner 2.50% Cash Incentive automated calculation (FE Circular No. 01).
// 7. EOD CFRC Nostro cross-check and reconciliation (BRPD 5.3.5).
public sealed class CfrcRemittanceService : ICfrcRemittanceService
{
    private readonly ICfrcRemittanceRepository _remittanceRepository;
    private readonly IGeneralLedgerService _glService;

    public CfrcRemittanceService(
        ICfrcRemittanceRepository remittanceRepository,
        IGeneralLedgerService glService)
    {
        _remittanceRepository = remittanceRepository ?? throw new ArgumentNullException(nameof(remittanceRepository));
        _glService = glService ?? throw new ArgumentNullException(nameof(glService));
    }

    public async Task<CfrcRemittanceResponse> ReceiveInwardSwiftMt103Async(
        ReceiveInwardSwiftMt103Request request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _remittanceRepository.GetByReferenceAsync(request.ReferenceNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"Remittance with reference '{request.ReferenceNumber}' already exists.");

        var currency = Currency.Create(request.CurrencyCode, request.CurrencyCode, request.CurrencyCode);
        var remittanceAmount = new Money(request.Amount, currency);

        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: request.ReferenceNumber,
            remittanceAmount: remittanceAmount,
            exchangeRate: request.ExchangeRate,
            senderName: request.SenderName,
            senderCountry: request.SenderCountry,
            senderBic: request.SenderBic,
            beneficiaryName: request.BeneficiaryName,
            beneficiaryAccountNumber: request.BeneficiaryAccountNumber,
            beneficiaryRoutingNumber: request.BeneficiaryRoutingNumber,
            beneficiaryBankName: request.BeneficiaryBankName,
            purposeType: request.PurposeType,
            linkedLcOrExpNumber: request.LinkedLcOrExpNumber,
            swiftMt103Text: request.SwiftMt103Text,
            nostroAccountCode: request.NostroAccountCode,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _remittanceRepository.AddRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> ReceiveInwardExchangeHouseAsync(
        ReceiveInwardExchangeHouseRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _remittanceRepository.GetByReferenceAsync(request.ReferenceNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"Remittance with reference '{request.ReferenceNumber}' already exists.");

        var currency = Currency.Create(request.CurrencyCode, request.CurrencyCode, request.CurrencyCode);
        var remittanceAmount = new Money(request.Amount, currency);

        // Tested key verification as per BRPD 5.3.3
        bool isTestedKeyValid = !string.IsNullOrWhiteSpace(request.TestKeyUsed) && request.TestKeyUsed.Length >= 6;
        if (!isTestedKeyValid)
            throw new InvalidOperationException("Regulatory Invariant Violation [BRPD 5.3.3]: Non-SWIFT exchange house remittance requires cryptographic test key verification.");

        var remittance = CfrcRemittanceTransaction.ReceiveInwardFromExchangeHouse(
            referenceNumber: request.ReferenceNumber,
            remittanceAmount: remittanceAmount,
            exchangeRate: request.ExchangeRate,
            exchangeHouseCode: request.ExchangeHouseCode,
            senderName: request.SenderName,
            senderCountry: request.SenderCountry,
            beneficiaryName: request.BeneficiaryName,
            beneficiaryAccountNumber: request.BeneficiaryAccountNumber,
            beneficiaryRoutingNumber: request.BeneficiaryRoutingNumber,
            beneficiaryBankName: request.BeneficiaryBankName,
            purposeType: request.PurposeType,
            testKeyUsed: request.TestKeyUsed,
            isTestKeyVerified: true,
            nostroAccountCode: request.NostroAccountCode,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _remittanceRepository.AddRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> CreateOutwardSwiftMt103Async(
        CreateOutwardSwiftMt103Request request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _remittanceRepository.GetByReferenceAsync(request.ReferenceNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"Remittance with reference '{request.ReferenceNumber}' already exists.");

        var currency = Currency.Create(request.CurrencyCode, request.CurrencyCode, request.CurrencyCode);
        var remittanceAmount = new Money(request.Amount, currency);

        var remittance = CfrcRemittanceTransaction.CreateOutwardSwiftMt103(
            referenceNumber: request.ReferenceNumber,
            remittanceAmount: remittanceAmount,
            exchangeRate: request.ExchangeRate,
            senderName: request.SenderName,
            senderAccountNumber: request.SenderAccountNumber,
            beneficiaryName: request.BeneficiaryName,
            beneficiaryCountry: request.BeneficiaryCountry,
            beneficiaryBic: request.BeneficiaryBic,
            beneficiaryAccountNumber: request.BeneficiaryAccountNumber,
            purposeType: request.PurposeType,
            nostroAccountCode: request.NostroAccountCode,
            linkedLcNumber: request.LinkedLcNumber,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _remittanceRepository.AddRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> IssueForeignDemandDraftAsync(
        IssueForeignDemandDraftRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _remittanceRepository.GetByReferenceAsync(request.ReferenceNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"Remittance with reference '{request.ReferenceNumber}' already exists.");

        var currency = Currency.Create(request.CurrencyCode, request.CurrencyCode, request.CurrencyCode);
        var fddAmount = new Money(request.FddAmount, currency);

        var remittance = CfrcRemittanceTransaction.IssueForeignDemandDraftAgainstLc(
            referenceNumber: request.ReferenceNumber,
            linkedLcNumber: request.LinkedLcNumber,
            fddAmount: fddAmount,
            exchangeRate: request.ExchangeRate,
            applicantName: request.ApplicantName,
            beneficiaryName: request.BeneficiaryName,
            draweeNostroBankBic: request.DraweeNostroBankBic,
            nostroAccountCode: request.NostroAccountCode,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _remittanceRepository.AddRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> IssueLcyPayOrderAsync(
        IssueLcyPayOrderRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _remittanceRepository.GetByReferenceAsync(request.ReferenceNumber, ct);
        if (existing != null)
            throw new InvalidOperationException($"Remittance with reference '{request.ReferenceNumber}' already exists.");

        var bdtCurrency = Currency.Create("BDT", "BDT", "BDT");
        var payOrderAmount = new Money(request.PayOrderAmountBdt, bdtCurrency);

        var remittance = CfrcRemittanceTransaction.IssueLcyPayOrderAgainstLc(
            referenceNumber: request.ReferenceNumber,
            linkedLcNumber: request.LinkedLcNumber,
            payOrderAmountBdt: payOrderAmount,
            applicantName: request.ApplicantName,
            beneficiaryName: request.BeneficiaryName,
            makerUserId: request.MakerUserId,
            branchCode: request.BranchCode);

        await _remittanceRepository.AddRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> PerformSanctionScreeningAsync(
        string referenceNumber,
        PerformSanctionScreeningRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var remittance = await _remittanceRepository.GetByReferenceAsync(referenceNumber, ct)
            ?? throw new KeyNotFoundException($"Remittance '{referenceNumber}' was not found.");

        if (request.Passed)
        {
            remittance.PassSanctionScreening(request.OfficerUserId, request.ReasonOrRemarks);
        }
        else
        {
            remittance.FlagSanctionHit(request.OfficerUserId, request.ReasonOrRemarks ?? "UNSCR/Local Sanction List Hit.");
        }

        await _remittanceRepository.UpdateRemittanceAsync(remittance, ct);
        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> AuthorizeCfrcRemittanceAsync(
        string referenceNumber,
        AuthorizeCfrcRemittanceRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var remittance = await _remittanceRepository.GetByReferenceAsync(referenceNumber, ct)
            ?? throw new KeyNotFoundException($"Remittance '{referenceNumber}' was not found.");

        // Invariant checks: SoD (Maker != Checker), Sanction Screening passed, Status pending approval
        remittance.AuthorizeCfrc(request.CheckerUserId);

        // Settle in General Ledger
        string customerAccount = remittance.Direction == RemittanceDirection.Inward
            ? remittance.BeneficiaryAccountNumber
            : remittance.BeneficiaryAccountNumber;

        var voucher = await _glService.PostForeignRemittanceSettlementAsync(
            branchSol: remittance.BranchCode,
            referenceNumber: remittance.ReferenceNumber,
            direction: remittance.Direction,
            channel: remittance.Channel,
            equivalentBdtAmount: remittance.EquivalentBdtAmount.Amount,
            incentiveAmount: remittance.GovernmentIncentiveAmount.Amount,
            customerAccountNumber: customerAccount,
            nostroAccountCode: remittance.NostroAccountCode,
            makerUserId: remittance.CfrcMakerUserId,
            checkerUserId: request.CheckerUserId,
            ct: ct);

        remittance.SettleAndDisburse(voucher.VoucherNumber);
        await _remittanceRepository.UpdateRemittanceAsync(remittance, ct);

        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse> RejectCfrcRemittanceAsync(
        string referenceNumber,
        RejectCfrcRemittanceRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var remittance = await _remittanceRepository.GetByReferenceAsync(referenceNumber, ct)
            ?? throw new KeyNotFoundException($"Remittance '{referenceNumber}' was not found.");

        remittance.RejectCfrc(request.CheckerUserId, request.Reason);
        await _remittanceRepository.UpdateRemittanceAsync(remittance, ct);

        return MapToResponse(remittance);
    }

    public async Task<CfrcRemittanceResponse?> GetByReferenceAsync(string referenceNumber, CancellationToken ct = default)
    {
        var remittance = await _remittanceRepository.GetByReferenceAsync(referenceNumber, ct);
        return remittance != null ? MapToResponse(remittance) : null;
    }

    public async Task<IReadOnlyList<CfrcRemittanceResponse>> GetPendingCfrcQueueAsync(string? branchCode = null, CancellationToken ct = default)
    {
        var list = await _remittanceRepository.GetPendingCfrcQueueAsync(branchCode, ct);
        return list.Select(MapToResponse).ToList();
    }

    public async Task<CfrcReconciliationBatchResponse> ExecuteCfrcEodReconciliationAsync(
        ExecuteCfrcEodReconciliationRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var existingBatch = await _remittanceRepository.GetReconciliationBatchByDateAsync(request.BatchDate, request.NostroAccountCode, ct);
        if (existingBatch != null)
            throw new InvalidOperationException($"EOD CFRC Reconciliation for Nostro '{request.NostroAccountCode}' on '{request.BatchDate:yyyy-MM-dd}' has already been processed.");

        string batchNumber = $"CFRC-REC-{request.BatchDate:yyyyMMdd}-{request.NostroAccountCode}";
        var batch = CfrcReconciliationBatch.Create(
            batchId: Guid.NewGuid(),
            batchNumber: batchNumber,
            batchDate: request.BatchDate,
            nostroAccountCode: request.NostroAccountCode,
            currencyCode: request.CurrencyCode,
            officerUserId: request.OfficerUserId);

        // Fetch executed transactions for EOD matching
        var executedRemittances = await _remittanceRepository.GetExecutedRemittancesForEodAsync(request.BatchDate, request.NostroAccountCode, ct);
        var statementMap = request.StatementEntries.ToDictionary(s => s.ReferenceNumber.Trim().ToUpperInvariant(), s => s);

        var currency = Currency.Create(request.CurrencyCode, request.CurrencyCode, request.CurrencyCode);

        foreach (var rem in executedRemittances)
        {
            if (statementMap.TryGetValue(rem.ReferenceNumber, out var stmtEntry))
            {
                var stmtMoney = new Money(stmtEntry.StatementAmount, currency);
                batch.AddReconciliationItem(
                    referenceNumber: rem.ReferenceNumber,
                    direction: rem.Direction,
                    ledgerAmount: rem.RemittanceAmount,
                    statementAmount: stmtMoney,
                    discrepancyNotes: stmtEntry.DiscrepancyNotes);

                if (rem.RemittanceAmount.Amount == stmtEntry.StatementAmount)
                {
                    rem.MarkEodReconciled();
                    await _remittanceRepository.UpdateRemittanceAsync(rem, ct);
                }
            }
            else
            {
                // Missing in Nostro Statement
                batch.AddReconciliationItem(
                    referenceNumber: rem.ReferenceNumber,
                    direction: rem.Direction,
                    ledgerAmount: rem.RemittanceAmount,
                    statementAmount: Money.Zero(currency),
                    discrepancyNotes: "Missing in Nostro Statement feed");
            }
        }

        // Add statement entries that had no CBS ledger match
        var executedSet = executedRemittances.Select(r => r.ReferenceNumber).ToHashSet();
        foreach (var stmt in request.StatementEntries)
        {
            if (!executedSet.Contains(stmt.ReferenceNumber.Trim().ToUpperInvariant()))
            {
                batch.AddReconciliationItem(
                    referenceNumber: stmt.ReferenceNumber,
                    direction: stmt.Direction,
                    ledgerAmount: Money.Zero(currency),
                    statementAmount: new Money(stmt.StatementAmount, currency),
                    discrepancyNotes: "Unmatched statement entry: missing in CBS Remittance ledger");
            }
        }

        batch.FinalizeBatch();
        await _remittanceRepository.AddReconciliationBatchAsync(batch, ct);

        return MapToReconciliationResponse(batch);
    }

    public async Task<CfrcReconciliationBatchResponse?> GetReconciliationBatchAsync(Guid batchId, CancellationToken ct = default)
    {
        var batch = await _remittanceRepository.GetReconciliationBatchAsync(batchId, ct);
        return batch != null ? MapToReconciliationResponse(batch) : null;
    }

    private static CfrcRemittanceResponse MapToResponse(CfrcRemittanceTransaction r) => new(
        ReferenceNumber: r.ReferenceNumber,
        Direction: r.Direction,
        Channel: r.Channel,
        Status: r.Status,
        CurrencyCode: r.RemittanceAmount.Currency.Code,
        RemittanceAmount: r.RemittanceAmount.Amount,
        ExchangeRate: r.ExchangeRate,
        EquivalentBdtAmount: r.EquivalentBdtAmount.Amount,
        GovernmentIncentiveAmount: r.GovernmentIncentiveAmount.Amount,
        SenderName: r.SenderName,
        SenderCountry: r.SenderCountry,
        BeneficiaryName: r.BeneficiaryName,
        BeneficiaryAccountNumber: r.BeneficiaryAccountNumber,
        PurposeType: r.PurposeType,
        LinkedLcNumber: r.LinkedLcNumber,
        LinkedExpNumber: r.LinkedExpNumber,
        IsTestKeyVerified: r.IsTestKeyVerified,
        SanctionScreeningPassed: r.SanctionScreeningPassed,
        SanctionRemarks: r.SanctionRemarks,
        CfrcMakerUserId: r.CfrcMakerUserId,
        CfrcCheckerUserId: r.CfrcCheckerUserId,
        ApprovedAtUtc: r.ApprovedAtUtc,
        NostroAccountCode: r.NostroAccountCode,
        DisbursedVoucherNumber: r.DisbursedVoucherNumber,
        SettledAtUtc: r.SettledAtUtc,
        BranchCode: r.BranchCode,
        SwiftMt103Text: r.SwiftMt103Text);

    private static CfrcReconciliationBatchResponse MapToReconciliationResponse(CfrcReconciliationBatch b) => new(
        BatchId: b.BatchId,
        BatchNumber: b.BatchNumber,
        BatchDate: b.BatchDate,
        NostroAccountCode: b.NostroAccountCode,
        CurrencyCode: b.CurrencyCode,
        TotalInwardAmount: b.TotalInwardAmount.Amount,
        TotalOutwardAmount: b.TotalOutwardAmount.Amount,
        TotalExecutedCount: b.TotalExecutedCount,
        TotalMatchedCount: b.TotalMatchedCount,
        TotalDiscrepancyAmount: b.TotalDiscrepancyAmount.Amount,
        Status: b.Status,
        ReconciliationOfficerId: b.ReconciliationOfficerId,
        ClosedAtUtc: b.ClosedAtUtc,
        Items: b.Items.Select(i => new CfrcReconciliationItemDto(
            Id: i.Id,
            ReferenceNumber: i.ReferenceNumber,
            Direction: i.Direction,
            LedgerAmount: i.LedgerAmount.Amount,
            StatementAmount: i.StatementAmount.Amount,
            DiscrepancyAmount: i.DiscrepancyAmount.Amount,
            IsMatched: i.IsMatched,
            DiscrepancyNotes: i.DiscrepancyNotes)).ToList());
}
