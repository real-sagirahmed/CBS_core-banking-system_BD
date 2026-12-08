using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

// ARCHITECTURAL INTENT:
// Unit test suite for Module 5.4 (Enterprise Bank Guarantee & Contingent Liability Engine)
// locking regulatory domain invariants under Bangladesh Bank BRPD Circular No. 12 (13 May 2024),
// Clauses 5.0 and 5.4.1-i through 5.4.1-xiv.
public class EnterpriseBankGuaranteeUnitTests
{
    private readonly Currency _bdt = Currency.Create("BDT", "BDT", "Tk");
    private readonly Currency _usd = Currency.Create("USD", "USD", "$");

    private BankGuarantee CreateSampleLocalDraft(
        string bgNumber = "BG-ENT-2026-001",
        CommissionRealizationMode realizationMode = CommissionRealizationMode.OneTimeUpfront,
        GuaranteeExpiryType expiryType = GuaranteeExpiryType.FixedDate)
    {
        return BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: bgNumber,
            type: GuaranteeType.PerformanceBond,
            applicantCif: new CifNumber("CIF9001001"),
            applicantName: "Meghna Infrastructure Ltd.",
            applicantDomicile: GuaranteePartyDomicile.Local,
            applicantCountry: "BANGLADESH",
            counterGuaranteeReference: null,
            counterGuaranteeIssuingBankBic: null,
            counterGuaranteeExpiryDate: null,
            beneficiaryName: "Roads and Highways Department",
            beneficiaryAddress: "Sarak Bhaban, Tejgaon, Dhaka",
            beneficiaryDomicile: GuaranteePartyDomicile.Local,
            beneficiaryCountry: "BANGLADESH",
            advisingBankBic: null,
            issuingBranchCode: "0101",
            guaranteeAmount: new Money(1_000_000m, _bdt),
            exchangeRate: 1.0m,
            marginPercentage: 25.0m,
            operativeAccountNumber: "0101112233445",
            collateralDepositAccountNumber: null,
            collateralDepositType: null,
            commissionSettlementSource: CommissionSettlementSource.OperativeAccount,
            commissionNostroAccountCode: null,
            commissionRealizationMode: realizationMode,
            commissionRatePerQuarter: 0.50m,
            issueDate: new DateOnly(2026, 1, 1),
            effectiveDate: new DateOnly(2026, 1, 5),
            expiryDate: new DateOnly(2026, 7, 5),
            claimPeriodDays: 30,
            expiryType: expiryType,
            makerUserId: "BG_MAKER_01",
            misSectorCode: "SEC-INFRA-01",
            misPurposeCode: "HIGHWAY-PERF",
            userDefinedFields: new Dictionary<string, string>
            {
                ["TenderId"] = "RHD-TND-2026-88",
                ["WorkOrderRef"] = "WO-991"
            });
    }

    [Fact]
    public void CreateDraft_EffectiveDateBeforeIssueDate_ThrowsInvariantViolation()
    {
        var act = () => BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: "BG-ERR-001",
            type: GuaranteeType.BidBond_Tender,
            applicantCif: new CifNumber("CIF111222"),
            applicantName: "Test Corp",
            applicantDomicile: GuaranteePartyDomicile.Local,
            applicantCountry: "BANGLADESH",
            counterGuaranteeReference: null,
            counterGuaranteeIssuingBankBic: null,
            counterGuaranteeExpiryDate: null,
            beneficiaryName: "LGED",
            beneficiaryAddress: "Agargaon, Dhaka",
            beneficiaryDomicile: GuaranteePartyDomicile.Local,
            beneficiaryCountry: "BANGLADESH",
            advisingBankBic: null,
            issuingBranchCode: "0101",
            guaranteeAmount: new Money(500_000m, _bdt),
            exchangeRate: 1.0m,
            marginPercentage: 10m,
            operativeAccountNumber: "0101000111222",
            collateralDepositAccountNumber: null,
            collateralDepositType: null,
            commissionSettlementSource: CommissionSettlementSource.OperativeAccount,
            commissionNostroAccountCode: null,
            commissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            commissionRatePerQuarter: 0.50m,
            issueDate: new DateOnly(2026, 2, 10),
            effectiveDate: new DateOnly(2026, 2, 5), // Before issue date!
            expiryDate: new DateOnly(2026, 8, 10),
            claimPeriodDays: 30,
            expiryType: GuaranteeExpiryType.FixedDate,
            makerUserId: "MAKER_01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("InvalidEffectiveDateInvariant");
    }

    [Fact]
    public void AuthorizeIssuance_WithoutSanctionScreening_ThrowsInvariantViolation()
    {
        var bg = CreateSampleLocalDraft();

        var act = () => bg.AuthorizeIssuance("BG_CHECKER_02", "VCH-001");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("SanctionScreeningRequiredInvariant");
    }

    [Fact]
    public void AuthorizeIssuance_SanctionBlocked_CannotBeAuthorized()
    {
        var bg = CreateSampleLocalDraft();
        bg.FlagSanctionHit("SANCTION_OFF_01", "OFAC Match on Counterparty");

        bg.Status.Should().Be(BankGuaranteeStatus.SanctionBlocked);
        var act = () => bg.AuthorizeIssuance("BG_CHECKER_02", "VCH-001");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("SanctionScreeningRequiredInvariant");
    }

    [Fact]
    public void AuthorizeIssuance_SameMakerAndChecker_ViolatesSegregationOfDuties()
    {
        var bg = CreateSampleLocalDraft();
        bg.PassSanctionScreening("SANCTION_OFF_01");

        var act = () => bg.AuthorizeIssuance("BG_MAKER_01", "VCH-001");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("MakerCheckerSeparationInvariant");
    }

    [Fact]
    public void CreateDraft_ForeignApplicantWithoutCounterGuaranteeDetails_ThrowsInvariantViolation()
    {
        var act = () => BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: "BG-FOR-001",
            type: GuaranteeType.CounterGuaranteeBacked,
            applicantCif: new CifNumber("CIF888999"),
            applicantName: "Siemens Energy GmbH",
            applicantDomicile: GuaranteePartyDomicile.Foreign,
            applicantCountry: "GERMANY",
            counterGuaranteeReference: null, // Missing!
            counterGuaranteeIssuingBankBic: null,
            counterGuaranteeExpiryDate: new DateOnly(2026, 12, 31),
            beneficiaryName: "BPDB",
            beneficiaryAddress: "Motijheel, Dhaka",
            beneficiaryDomicile: GuaranteePartyDomicile.Local,
            beneficiaryCountry: "BANGLADESH",
            advisingBankBic: null,
            issuingBranchCode: "0101",
            guaranteeAmount: new Money(100_000m, _usd),
            exchangeRate: 120.0m,
            marginPercentage: 0m,
            operativeAccountNumber: null,
            collateralDepositAccountNumber: null,
            collateralDepositType: null,
            commissionSettlementSource: CommissionSettlementSource.NostroAccount,
            commissionNostroAccountCode: "NOSTRO-USD-CITI",
            commissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            commissionRatePerQuarter: 0.50m,
            issueDate: new DateOnly(2026, 1, 1),
            effectiveDate: new DateOnly(2026, 1, 1),
            expiryDate: new DateOnly(2026, 7, 1),
            claimPeriodDays: 30,
            expiryType: GuaranteeExpiryType.CounterGuaranteeExpiry,
            makerUserId: "MAKER_01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("MissingCounterGuaranteeDetailsInvariant");
    }

    [Fact]
    public void CreateDraft_CounterGuaranteeWithout15DayCushion_ThrowsInvariantViolation()
    {
        // Expiry = 2026-07-01, Claim = 30d -> MaxClaim = 2026-07-31; Min Counter Expiry = 2026-08-15
        var act = () => BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: "BG-CG-002",
            type: GuaranteeType.CounterGuaranteeBacked,
            applicantCif: new CifNumber("CIF888999"),
            applicantName: "Siemens Energy GmbH",
            applicantDomicile: GuaranteePartyDomicile.Foreign,
            applicantCountry: "GERMANY",
            counterGuaranteeReference: "DE-CG-2026-771",
            counterGuaranteeIssuingBankBic: "DEUTDEFF",
            counterGuaranteeExpiryDate: new DateOnly(2026, 8, 5), // Only 5 days cushion (< 15 days)!
            beneficiaryName: "BPDB",
            beneficiaryAddress: "Motijheel, Dhaka",
            beneficiaryDomicile: GuaranteePartyDomicile.Local,
            beneficiaryCountry: "BANGLADESH",
            advisingBankBic: null,
            issuingBranchCode: "0101",
            guaranteeAmount: new Money(100_000m, _usd),
            exchangeRate: 120.0m,
            marginPercentage: 0m,
            operativeAccountNumber: null,
            collateralDepositAccountNumber: null,
            collateralDepositType: null,
            commissionSettlementSource: CommissionSettlementSource.NostroAccount,
            commissionNostroAccountCode: "NOSTRO-USD-CITI",
            commissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            commissionRatePerQuarter: 0.50m,
            issueDate: new DateOnly(2026, 1, 1),
            effectiveDate: new DateOnly(2026, 1, 1),
            expiryDate: new DateOnly(2026, 7, 1),
            claimPeriodDays: 30,
            expiryType: GuaranteeExpiryType.CounterGuaranteeExpiry,
            makerUserId: "MAKER_01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("CounterGuaranteeExpiryCushionInvariant");
    }

    [Fact]
    public void AuthorizeIssuance_OverseasBeneficiary_GeneratesSwiftMt760Payload()
    {
        var bg = BankGuarantee.CreateDraft(
            id: Guid.NewGuid(),
            bgNumber: "BG-OVS-2026-009",
            type: GuaranteeType.AdvancePaymentGuarantee,
            applicantCif: new CifNumber("CIF555666"),
            applicantName: "Bengal Apparels Ltd",
            applicantDomicile: GuaranteePartyDomicile.Local,
            applicantCountry: "BANGLADESH",
            counterGuaranteeReference: null,
            counterGuaranteeIssuingBankBic: null,
            counterGuaranteeExpiryDate: null,
            beneficiaryName: "Global Buyers AG",
            beneficiaryAddress: "Bahnhofstrasse 10, Zurich",
            beneficiaryDomicile: GuaranteePartyDomicile.Foreign,
            beneficiaryCountry: "SWITZERLAND",
            advisingBankBic: "UBSWCHZH",
            issuingBranchCode: "0101",
            guaranteeAmount: new Money(50_000m, _usd),
            exchangeRate: 120.0m,
            marginPercentage: 20m,
            operativeAccountNumber: "0101334455667",
            collateralDepositAccountNumber: null,
            collateralDepositType: null,
            commissionSettlementSource: CommissionSettlementSource.OperativeAccount,
            commissionNostroAccountCode: null,
            commissionRealizationMode: CommissionRealizationMode.OneTimeUpfront,
            commissionRatePerQuarter: 0.50m,
            issueDate: new DateOnly(2026, 1, 1),
            effectiveDate: new DateOnly(2026, 1, 1),
            expiryDate: new DateOnly(2026, 7, 1),
            claimPeriodDays: 30,
            expiryType: GuaranteeExpiryType.FixedDate,
            makerUserId: "MAKER_01");

        bg.PassSanctionScreening("SANCTION_OFF");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-BG-760");

        bg.EquivalentBdtAmount.Amount.Should().Be(6_000_000m);
        bg.CashMarginAmount.Amount.Should().Be(1_200_000m);
        bg.SwiftMt760Text.Should().NotBeNullOrWhiteSpace();
        bg.SwiftMt760Text.Should().Contain(":20:BG-OVS-2026-009");
        bg.SwiftMt760Text.Should().Contain("I760UBSWCHZH");
        bg.SwiftMt760Text.Should().Contain(":32B:USD50000.00");
    }

    [Fact]
    public void CommissionAccrual_MonthlySchedule_SplitsAndRealizesAccurately()
    {
        var bg = CreateSampleLocalDraft("BG-ACC-001", CommissionRealizationMode.MonthlyAccrual);
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-ACC-ISS");

        bg.RecognizedCommissionAmount.Amount.Should().Be(0m);
        bg.DeferredCommissionAmount.Amount.Should().Be(bg.CommissionAmount.Amount);
        bg.CommissionAccrualSchedule.Should().NotBeEmpty();
        bg.CommissionAccrualSchedule.Sum(s => s.AccrualAmountBdt).Should().Be(bg.CommissionAmount.Amount);

        decimal realized = bg.RealizeNextCommissionAccrual(new DateOnly(2026, 1, 10), "EOD_OFFICER", "VCH-ACC-P1");
        realized.Should().BeGreaterThan(0m);
        bg.RecognizedCommissionAmount.Amount.Should().Be(realized);
        bg.DeferredCommissionAmount.Amount.Should().Be(bg.CommissionAmount.Amount - realized);
    }

    [Fact]
    public void AmendEnterprise_ValueDecreaseWithoutOriginalReturn_ThrowsInvariantViolation()
    {
        var bg = CreateSampleLocalDraft("BG-AMD-001");
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-AMD-ISS");

        var act = () => bg.AmendEnterprise(
            mode: GuaranteeDocumentMode.WithoutOriginalReturn,
            amountDeltaBdt: -200_000m,
            newExpiryDate: null,
            approvalReference: "AMD-DEC-01",
            dischargeMemoRef: null,
            makerUserId: "MAKER_01",
            checkerUserId: "CHECKER_02",
            voucherNumber: "VCH-AMD-01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("InvalidAmendmentDocumentModeInvariant");
    }

    [Fact]
    public void AmendEnterprise_ValueDecreaseByMemo_UpdatesLiabilityAndRecordsAudit()
    {
        var bg = CreateSampleLocalDraft("BG-AMD-002");
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-AMD-ISS");

        bg.AmendEnterprise(
            mode: GuaranteeDocumentMode.ByMemo,
            amountDeltaBdt: -300_000m,
            newExpiryDate: new DateOnly(2026, 8, 5),
            approvalReference: "AMD-MEMO-01",
            dischargeMemoRef: "RHD-PARTIAL-REL-88",
            makerUserId: "MAKER_01",
            checkerUserId: "CHECKER_02",
            voucherNumber: "VCH-AMD-02");

        bg.Status.Should().Be(BankGuaranteeStatus.Amended);
        bg.EquivalentBdtAmount.Amount.Should().Be(700_000m);
        bg.OutstandingGuaranteeAmount.Amount.Should().Be(700_000m);
        bg.LastAmendmentMode.Should().Be(GuaranteeDocumentMode.ByMemo);
        bg.Amendments.Should().HaveCount(1);
    }

    [Fact]
    public void AdjustCashMargin_IncreaseAndDecrease_UpdatesBalanceAndMarginLedger()
    {
        var bg = CreateSampleLocalDraft("BG-MRG-001"); // 1,000,000 BG, 25% margin = 250,000
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-MRG-ISS");

        bg.AdjustCashMargin(GuaranteeMarginActionType.Increase, 150_000m, "OFFICER_01", "Top-up margin", "VCH-MRG-INC");
        bg.CashMarginAmount.Amount.Should().Be(400_000m);
        bg.MarginPercentage.Should().Be(40.0m);

        bg.AdjustCashMargin(GuaranteeMarginActionType.Decrease, 100_000m, "OFFICER_01", "Partial margin refund", "VCH-MRG-DEC");
        bg.CashMarginAmount.Amount.Should().Be(300_000m);
        bg.MarginPercentage.Should().Be(30.0m);
        bg.MarginLedgerEntries.Should().HaveCount(3); // InitialHold + Increase + Decrease
    }

    [Fact]
    public void EncashClaim_PartialAndFullWaterfall_AppropriatesMarginAndRecordsForcedLoan()
    {
        var bg = CreateSampleLocalDraft("BG-CLM-001"); // 1,000,000 BG, 250,000 Cash Margin
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-CLM-ISS");
        bg.InvokeClaim("RHD-CLAIM-01", new DateOnly(2026, 7, 10), "SUP_01");

        // Encash 400,000 -> consumes all 250,000 margin + 150,000 Forced Loan shortfall
        var (marginUsed1, shortfall1) = bg.EncashClaim(400_000m, true, "FL-BG-001", "SUP_01", "VCH-CLM-1");
        marginUsed1.Should().Be(250_000m);
        shortfall1.Should().Be(150_000m);
        bg.Status.Should().Be(BankGuaranteeStatus.PartiallyEncashed);
        bg.CashMarginAmount.Amount.Should().Be(0m);
        bg.OutstandingGuaranteeAmount.Amount.Should().Be(600_000m);
        bg.ForcedLoanReference.Should().Be("FL-BG-001");

        // Encash remaining 600,000 -> Full liquidation
        bg.InvokeClaim("RHD-CLAIM-02", new DateOnly(2026, 7, 15), "SUP_01");
        var (marginUsed2, shortfall2) = bg.EncashClaim(600_000m, true, "FL-BG-002", "SUP_01", "VCH-CLM-2");
        marginUsed2.Should().Be(0m);
        shortfall2.Should().Be(600_000m);
        bg.Status.Should().Be(BankGuaranteeStatus.LiquidatedClaimPaid);
        bg.OutstandingGuaranteeAmount.Amount.Should().Be(0m);
        bg.EncashedAmount.Amount.Should().Be(1_000_000m);
    }

    [Fact]
    public void CancelEnterprise_PrematureWithoutOriginalReturn_ThrowsInvariantViolation()
    {
        var bg = CreateSampleLocalDraft("BG-CAN-001"); // Expiry 2026-07-05, Claim 30d -> MaxClaim 2026-08-04
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-CAN-ISS");

        var act = () => bg.CancelEnterprise(
            mode: GuaranteeDocumentMode.WithoutOriginalReturn,
            releaseReference: "REL-001",
            cancelDate: new DateOnly(2026, 6, 15), // Before 2026-08-04!
            supervisorUserId: "SUP_01",
            voucherNumber: "VCH-CAN-01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("PrematureCancellationWithoutOriginalInvariant");
    }

    [Fact]
    public void CancelEnterprise_WithOriginalReturn_RefundsMarginAndExtinguishesLiability()
    {
        var bg = CreateSampleLocalDraft("BG-CAN-002"); // 1,000,000 BG, 250,000 Cash Margin
        bg.PassSanctionScreening("SANC_01");
        bg.AuthorizeIssuance("CHECKER_02", "VCH-CAN-ISS");

        var (reversedLiability, refundedMargin) = bg.CancelEnterprise(
            mode: GuaranteeDocumentMode.WithOriginalReturn,
            releaseReference: "RHD-ORIG-SURR-01",
            cancelDate: new DateOnly(2026, 6, 15),
            supervisorUserId: "SUP_01",
            voucherNumber: "VCH-CAN-02");

        reversedLiability.Should().Be(1_000_000m);
        refundedMargin.Should().Be(250_000m);
        bg.Status.Should().Be(BankGuaranteeStatus.CancelledReleased);
        bg.OriginalReturned.Should().BeTrue();
        bg.CashMarginAmount.Amount.Should().Be(0m);
        bg.OutstandingGuaranteeAmount.Amount.Should().Be(0m);
        bg.MisSectorCode.Should().Be("SEC-INFRA-01");
        bg.MisPurposeCode.Should().Be("HIGHWAY-PERF");
        bg.GetUserDefinedFields()["TenderId"].Should().Be("RHD-TND-2026-88");
    }
}
