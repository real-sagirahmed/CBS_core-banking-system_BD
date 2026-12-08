// ARCHITECTURAL INTENT: Playwright API Integration tests locking Module 5.4 Enterprise Bank Guarantee Engine
// (UNSCR Sanction Screening, Dual-Control Maker-Checker Issuance + Contra GL, FDR/DPS Auto-Lien & Auto-Release,
//  Dynamic Cash Margin Adjustments, Monthly Commission Accrual Passing, Counter-Guarantee & Overseas SWIFT MT760,
//  Documentary Amendment & Cancellation Modes, and Claim Encashment Waterfall with Forced Loan)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.

using System.Text.Json;
using CBS.Application.Accounts.DTOs;
using CBS.Application.Customers.DTOs;
using CBS.Application.TermDeposits.DTOs;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class EnterpriseBankGuaranteePlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public EnterpriseBankGuaranteePlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    private async Task<(string Cif, string CasaAccount, string FdrContractId, string FdrAccount)> OpenCustomerCasaAndFdrAsync(
        IAPIRequestContext api,
        decimal casaBalance = 2_000_000m,
        decimal fdrPrincipal = 500_000m)
    {
        string uniqueNid = $"7{Random.Shared.Next(100000000, 999999999)}";
        var draftReq = new CreateCustomerDraftRequest(
            CustomerType.Individual,
            "BG Corporate Sponsor",
            new DateOnly(1988, 5, 14),
            "Male",
            "Father Name",
            "Mother Name",
            "Motijheel Commercial Area",
            "Motijheel",
            "Dhaka",
            "1000",
            "+8801711002233",
            "9902",
            uniqueNid,
            null);

        var draftRes = await api.PostAsync("/api/v1/customers/draft", new()
        {
            Headers = new Dictionary<string, string> { ["X-User-Id"] = "MAKER01" },
            DataObject = draftReq
        });
        draftRes.Status.Should().Be(201);
        var customer = JsonSerializer.Deserialize<CustomerResponseDto>(await draftRes.TextAsync(), JsonOptions)!;

        var verifyRes = await api.PostAsync($"/api/v1/customers/{customer.CifNumber}/verify", new()
        {
            Headers = new Dictionary<string, string> { ["X-User-Id"] = "CHECKER01" },
            DataObject = new { isApproved = true }
        });
        verifyRes.Status.Should().Be(200);

        var casaRes = await api.PostAsync("/api/v1/accounts", new()
        {
            Headers = new Dictionary<string, string> { ["X-User-Id"] = "MAKER01" },
            DataObject = new OpenDepositAccountRequest(customer.CifNumber, DepositProductType.CurrentAccount, "0101", casaBalance, false)
        });
        casaRes.Status.Should().Be(201);
        var casa = JsonSerializer.Deserialize<AccountResponseDto>(await casaRes.TextAsync(), JsonOptions)!;

        var fdrAccRes = await api.PostAsync("/api/v1/accounts", new()
        {
            Headers = new Dictionary<string, string> { ["X-User-Id"] = "MAKER01" },
            DataObject = new OpenDepositAccountRequest(customer.CifNumber, DepositProductType.FixedDepositReceipt, "0101", 0m, false)
        });
        fdrAccRes.Status.Should().Be(201);
        var fdrAcc = JsonSerializer.Deserialize<AccountResponseDto>(await fdrAccRes.TextAsync(), JsonOptions)!;

        var fdrContractId = $"FDR-BG-{Random.Shared.Next(10000, 99999)}";
        var openFdrRes = await api.PostAsync("/api/v1/term-deposits/open", new()
        {
            DataObject = new OpenTermDepositRequest(
                ContractId: fdrContractId,
                FdrAccountNumber: fdrAcc.AccountNumber,
                OperativeAccountNumber: casa.AccountNumber,
                PrincipalAmount: fdrPrincipal,
                TenorMonths: 12,
                AnnualInterestRate: 9.00m,
                StartDate: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-5),
                MaturityInstruction: TermDepositMaturityInstruction.AutoRenewPrincipalOnly)
        });
        openFdrRes.Status.Should().Be(200);

        return (customer.CifNumber, casa.AccountNumber, fdrContractId, fdrAcc.AccountNumber);
    }

    [Fact]
    public async Task BankGuarantee_FdrAutoLien_MarginAdjustments_MonthlyAccrual_And_CancelAutoRelease_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var (cif, casaAcc, fdrContractId, fdrAcc) = await OpenCustomerCasaAndFdrAsync(api, 2_000_000m, 500_000m);

        var unique = Random.Shared.Next(10000, 99999);
        var bgNumber = $"BG-FDR-{unique}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Draft Performance BG linked to FDR with Monthly Commission Accrual
        var draftReq = new CreateBankGuaranteeDraftRequest(
            BgNumber: bgNumber,
            Type: GuaranteeType.PerformanceBond,
            ApplicantCif: cif,
            ApplicantName: "Padma Builders Ltd",
            ApplicantDomicile: GuaranteePartyDomicile.Local,
            ApplicantCountry: "BANGLADESH",
            CounterGuaranteeReference: null,
            CounterGuaranteeIssuingBankBic: null,
            CounterGuaranteeExpiryDate: null,
            BeneficiaryName: "Bangladesh Water Development Board",
            BeneficiaryAddress: "WAPDA Building, Motijheel, Dhaka",
            BeneficiaryDomicile: GuaranteePartyDomicile.Local,
            BeneficiaryCountry: "BANGLADESH",
            AdvisingBankBic: null,
            IssuingBranchCode: "0101",
            CurrencyCode: "BDT",
            GuaranteeAmount: 1_000_000m,
            ExchangeRate: 1.0m,
            MarginPercentage: 25.0m, // 250,000 BDT margin covered by 500,000 FDR
            OperativeAccountNumber: casaAcc,
            CollateralDepositAccountNumber: fdrAcc,
            CollateralDepositType: "FDR",
            CommissionSettlementSource: CommissionSettlementSource.OperativeAccount,
            CommissionNostroAccountCode: null,
            CommissionRealizationMode: CommissionRealizationMode.MonthlyAccrual,
            CommissionRatePerQuarter: 0.50m,
            IssueDate: today,
            EffectiveDate: today,
            ExpiryDate: today.AddMonths(6),
            ClaimPeriodDays: 30,
            ExpiryType: GuaranteeExpiryType.FixedDate,
            MakerUserId: "BG_MAKER_01",
            MisSectorCode: "SEC-INFRA",
            MisPurposeCode: "EMBANKMENT",
            UserDefinedFields: new Dictionary<string, string> { ["PackageNo"] = "BWDB-PKG-04" });

        var draftResp = await api.PostAsync("/api/v1/bank-guarantees/draft", new() { DataObject = draftReq });
        draftResp.Status.Should().Be(201);
        var draftBg = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await draftResp.TextAsync(), JsonOptions)!;
        draftBg.Status.Should().Be(BankGuaranteeStatus.Draft);
        draftBg.CommissionAccrualSchedule.Should().NotBeEmpty();

        // 2. UNSCR & Local Sanction Screening (BRPD 5.0)
        var sancResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/sanction-screening", new()
        {
            DataObject = new ScreenBankGuaranteeSanctionRequest("SANCTION_OFF_01", true, "UNSCR Cleared")
        });
        sancResp.Status.Should().Be(200);
        var screened = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await sancResp.TextAsync(), JsonOptions)!;
        screened.SanctionScreeningPassed.Should().BeTrue();
        screened.Status.Should().Be(BankGuaranteeStatus.PendingApproval);

        // 3. Authorize Issuance -> Places FDR Auto-Lien & Posts Contra + Deferred Commission GL
        var authResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/authorize", new()
        {
            DataObject = new AuthorizeBankGuaranteeRequest("BG_CHECKER_02")
        });
        authResp.Status.Should().Be(200);
        var issued = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await authResp.TextAsync(), JsonOptions)!;
        issued.Status.Should().Be(BankGuaranteeStatus.Issued);
        issued.ActiveDepositLienId.Should().Be($"BG-LIEN-{bgNumber}");
        issued.CollateralLienAmount.Should().Be(250_000m);
        issued.IssuanceVoucherNumber.Should().NotBeNullOrWhiteSpace();
        issued.DeferredCommissionAmount.Should().Be(issued.CommissionAmount);
        issued.RecognizedCommissionAmount.Should().Be(0m);

        // Verify FDR itself shows active lien
        var fdrGetResp = await api.GetAsync($"/api/v1/term-deposits/{fdrContractId}");
        fdrGetResp.Status.Should().Be(200);
        var fdrDto = JsonSerializer.Deserialize<TermDepositContractResponseDto>(await fdrGetResp.TextAsync(), JsonOptions)!;
        fdrDto.IsLienMarked.Should().BeTrue();
        fdrDto.LienReference.Should().Be(bgNumber);

        // 4. Adjust Cash Margin: Increase +100,000 then Decrease -50,000 (BRPD 5.4.1-xii)
        var incResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/margin/adjust", new()
        {
            DataObject = new AdjustBankGuaranteeMarginRequest(GuaranteeMarginActionType.Increase, 100_000m, "BG_OFFICER_01", "Risk committee margin enhancement")
        });
        incResp.Status.Should().Be(200);
        var increased = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await incResp.TextAsync(), JsonOptions)!;
        increased.CashMarginAmount.Should().Be(350_000m);

        var decResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/margin/adjust", new()
        {
            DataObject = new AdjustBankGuaranteeMarginRequest(GuaranteeMarginActionType.Decrease, 50_000m, "BG_OFFICER_01", "Partial margin reduction approved")
        });
        decResp.Status.Should().Be(200);
        var decreased = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await decResp.TextAsync(), JsonOptions)!;
        decreased.CashMarginAmount.Should().Be(300_000m);
        decreased.MarginLedgerEntries.Should().HaveCount(3);

        // 5. Realize Period 1 Monthly Commission Accrual (BRPD 5.4.1-xi)
        var accResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/commission/realize-accrual", new()
        {
            DataObject = new RealizeBgCommissionAccrualRequest(today, "EOD_BATCH_USER")
        });
        accResp.Status.Should().Be(200);
        var accrued = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await accResp.TextAsync(), JsonOptions)!;
        accrued.RecognizedCommissionAmount.Should().BeGreaterThan(0m);
        accrued.DeferredCommissionAmount.Should().Be(accrued.CommissionAmount - accrued.RecognizedCommissionAmount);

        // 6. Cancel BG WithOriginalReturn -> Refunds Remaining Margin & Auto-Releases FDR Lien (BRPD 5.4.1-iii, xiii)
        var cancelResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/cancel", new()
        {
            DataObject = new EnterpriseCancelBankGuaranteeRequest(GuaranteeDocumentMode.WithOriginalReturn, "BWDB-ORIG-REL-001", today.AddDays(5), "BG_SUPERVISOR_01")
        });
        cancelResp.Status.Should().Be(200);
        var cancelled = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await cancelResp.TextAsync(), JsonOptions)!;
        cancelled.Status.Should().Be(BankGuaranteeStatus.CancelledReleased);
        cancelled.ActiveDepositLienId.Should().BeNull();
        cancelled.CashMarginAmount.Should().Be(0m);
        cancelled.OutstandingGuaranteeAmount.Should().Be(0m);

        // Verify FDR Lien automatically released back to Active!
        var fdrAfterResp = await api.GetAsync($"/api/v1/term-deposits/{fdrContractId}");
        var fdrAfter = JsonSerializer.Deserialize<TermDepositContractResponseDto>(await fdrAfterResp.TextAsync(), JsonOptions)!;
        fdrAfter.IsLienMarked.Should().BeFalse();
        fdrAfter.Status.Should().Be("Active");
    }

    [Fact]
    public async Task BankGuarantee_ForeignCounterGuarantee_NostroCommission_Mt760_And_DocumentaryAmendmentModes_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var unique = Random.Shared.Next(10000, 99999);
        var bgNumber = $"BG-CG-{unique}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var expiry = today.AddMonths(4);

        var draftReq = new CreateBankGuaranteeDraftRequest(
            BgNumber: bgNumber,
            Type: GuaranteeType.CounterGuaranteeBacked,
            ApplicantCif: "CIF00991122",
            ApplicantName: "Mitsubishi Heavy Industries Ltd",
            ApplicantDomicile: GuaranteePartyDomicile.Foreign,
            ApplicantCountry: "JAPAN",
            CounterGuaranteeReference: $"MUFG-CG-{unique}",
            CounterGuaranteeIssuingBankBic: "BOTKJPJT",
            CounterGuaranteeExpiryDate: expiry.AddDays(30 + 20), // Claim 30d + 20d cushion (>= 15d)
            BeneficiaryName: "Chittagong Port Authority",
            BeneficiaryAddress: "Bandar Bhaban, Chattogram",
            BeneficiaryDomicile: GuaranteePartyDomicile.Foreign, // Overseas SWIFT MT760 test
            BeneficiaryCountry: "SINGAPORE",
            AdvisingBankBic: "DBSSSGSG",
            IssuingBranchCode: "0101",
            CurrencyCode: "USD",
            GuaranteeAmount: 50_000m,
            ExchangeRate: 120.0m, // 6,000,000 BDT
            MarginPercentage: 0m,
            OperativeAccountNumber: null,
            CollateralDepositAccountNumber: null,
            CollateralDepositType: null,
            CommissionSettlementSource: CommissionSettlementSource.NostroAccount,
            CommissionNostroAccountCode: "NOSTRO-USD-MUFG",
            CommissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            CommissionRatePerQuarter: 0.50m,
            IssueDate: today,
            EffectiveDate: today,
            ExpiryDate: expiry,
            ClaimPeriodDays: 30,
            ExpiryType: GuaranteeExpiryType.CounterGuaranteeExpiry,
            MakerUserId: "BG_MAKER_01");

        var draftResp = await api.PostAsync("/api/v1/bank-guarantees/draft", new() { DataObject = draftReq });
        draftResp.Status.Should().Be(201);

        await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/sanction-screening", new()
        {
            DataObject = new ScreenBankGuaranteeSanctionRequest("SANCTION_OFF_01", true)
        });

        var authResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/authorize", new()
        {
            DataObject = new AuthorizeBankGuaranteeRequest("BG_CHECKER_02")
        });
        authResp.Status.Should().Be(200);
        var issued = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await authResp.TextAsync(), JsonOptions)!;
        issued.SwiftMt760Text.Should().Contain($":20:{bgNumber}");
        issued.SwiftMt760Text.Should().Contain(":32B:USD50000.00");
        issued.CommissionSettlementSource.Should().Be(CommissionSettlementSource.NostroAccount);

        // Attempt Value Reduction Amendment WithoutOriginalReturn -> Must fail 400 BadRequest (BRPD 5.4.1-ii)
        var badAmendResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/amend", new()
        {
            DataObject = new EnterpriseAmendBankGuaranteeRequest(
                GuaranteeDocumentMode.WithoutOriginalReturn,
                -1_000_000m,
                null,
                "AMD-BAD-01",
                null,
                "BG_MAKER_01",
                "BG_CHECKER_02")
        });
        badAmendResp.Status.Should().Be(400);

        // Execute Value Reduction Amendment ByMemo -> Must succeed 200 OK
        var goodAmendResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/amend", new()
        {
            DataObject = new EnterpriseAmendBankGuaranteeRequest(
                GuaranteeDocumentMode.ByMemo,
                -1_000_000m,
                null,
                "AMD-MEMO-OK-01",
                "MT799-DISCHARGE-2026-01",
                "BG_MAKER_01",
                "BG_CHECKER_02")
        });
        goodAmendResp.Status.Should().Be(200);
        var amended = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await goodAmendResp.TextAsync(), JsonOptions)!;
        amended.Status.Should().Be(BankGuaranteeStatus.Amended);
        amended.EquivalentBdtAmount.Should().Be(5_000_000m);
        amended.Amendments.Should().HaveCount(1);
    }

    [Fact]
    public async Task BankGuarantee_ClaimEncashmentWaterfall_MarginAppropriationAndForcedLoan_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var unique = Random.Shared.Next(10000, 99999);
        var bgNumber = $"BG-CLM-{unique}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var draftReq = new CreateBankGuaranteeDraftRequest(
            BgNumber: bgNumber,
            Type: GuaranteeType.FinancialGuarantee,
            ApplicantCif: "CIF00778899",
            ApplicantName: "Jamuna Trading Corporation",
            ApplicantDomicile: GuaranteePartyDomicile.Local,
            ApplicantCountry: "BANGLADESH",
            CounterGuaranteeReference: null,
            CounterGuaranteeIssuingBankBic: null,
            CounterGuaranteeExpiryDate: null,
            BeneficiaryName: "Titas Gas Transmission & Distribution",
            BeneficiaryAddress: "Kawran Bazar, Dhaka",
            BeneficiaryDomicile: GuaranteePartyDomicile.Local,
            BeneficiaryCountry: "BANGLADESH",
            AdvisingBankBic: null,
            IssuingBranchCode: "0101",
            CurrencyCode: "BDT",
            GuaranteeAmount: 1_000_000m,
            ExchangeRate: 1.0m,
            MarginPercentage: 25.0m, // 250,000 Cash Margin
            OperativeAccountNumber: "0101556677889",
            CollateralDepositAccountNumber: null,
            CollateralDepositType: null,
            CommissionSettlementSource: CommissionSettlementSource.OperativeAccount,
            CommissionNostroAccountCode: null,
            CommissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            CommissionRatePerQuarter: 0.50m,
            IssueDate: today,
            EffectiveDate: today,
            ExpiryDate: today.AddMonths(3),
            ClaimPeriodDays: 30,
            ExpiryType: GuaranteeExpiryType.FixedDate,
            MakerUserId: "BG_MAKER_01");

        await api.PostAsync("/api/v1/bank-guarantees/draft", new() { DataObject = draftReq });
        await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/sanction-screening", new()
        {
            DataObject = new ScreenBankGuaranteeSanctionRequest("SANCTION_OFF_01", true)
        });
        await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/authorize", new()
        {
            DataObject = new AuthorizeBankGuaranteeRequest("BG_CHECKER_02")
        });

        // 1. Invoke Claim within claim period
        var invokeResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/invoke-claim", new()
        {
            DataObject = new InvokeGuaranteeClaimRequest(bgNumber, $"TITAS-CLM-{unique}", today.AddDays(5), "BG_SUP_01")
        });
        invokeResp.Status.Should().Be(200);

        // 2. Encash Full 1,000,000 Claim with Shortfall Converted to Forced Loan (250k Margin + 750k Forced Loan)
        var encashResp = await api.PostAsync($"/api/v1/bank-guarantees/{bgNumber}/encash-claim", new()
        {
            DataObject = new EncashBankGuaranteeClaimRequest(
                ClaimAmountBdt: 1_000_000m,
                ConvertShortfallToForcedLoan: true,
                ForcedLoanReference: $"PAD-BG-{unique}",
                SupervisorUserId: "BG_MGR_01")
        });
        encashResp.Status.Should().Be(200);
        var encashed = JsonSerializer.Deserialize<EnterpriseBankGuaranteeResponse>(await encashResp.TextAsync(), JsonOptions)!;

        encashed.Status.Should().Be(BankGuaranteeStatus.LiquidatedClaimPaid);
        encashed.CashMarginAmount.Should().Be(0m);
        encashed.EncashedAmount.Should().Be(1_000_000m);
        encashed.OutstandingGuaranteeAmount.Should().Be(0m);
        encashed.ForcedLoanReference.Should().Be($"PAD-BG-{unique}");
        encashed.LastLifecycleVoucherNumber.Should().NotBeNullOrWhiteSpace();
        encashed.MarginLedgerEntries.Should().Contain(e => e.ActionType == GuaranteeMarginActionType.AppropriatedOnClaim && e.AmountDeltaBdt == -250_000m);
    }
}
