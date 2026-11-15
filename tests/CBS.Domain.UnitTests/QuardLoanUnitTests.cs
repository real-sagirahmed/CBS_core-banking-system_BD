// ARCHITECTURAL INTENT: Quard Financing Domain Unit Tests
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13)
// and Central Bank Guidelines for Islamic Banking.
// Enforces:
// 1. Strict 0.00% interest and profit invariants (4.3.4-i).
// 2. Actual documented administrative cost charging (4.3.10).
// 3. Sub-type collateral validation: QTDR, QHG (MV/FSV), QPF, QBF, QACA (4.3.1, 4.3.13).
// 4. Tranche progressive disbursements bounded by Sanction Limit (4.3.2).
// 5. Standing instruction monthly repayment with 3-tier waterfall: Fee -> Ta'widh Charity -> Principal (4.3.3).
// 6. Part-settlement restructuring: Tenor reduction vs Installment reduction (4.3.8).
// 7. 0.00% early redemption / payoff penalty (4.3.7).
// 8. Delinquency DPD classification and Ta'widh routing strictly to Charity Suspense (4.3.6, 4.3.9).

using System;
using System.Linq;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.Lending.Quard;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

public class QuardLoanUnitTests
{
    private static QuardLoanFacility CreateFacility(
        QuardLoanType type = QuardLoanType.QTDR,
        decimal sanctionLimit = 500_000m,
        decimal adminFee = 2_500m,
        int tenorMonths = 10,
        QuardCollateralSecurity? customCollateral = null)
    {
        var acc = AccountNumber.Generate("0101", "431", 10001);
        var cif = new CifNumber("CIF-882200");

        var collateral = customCollateral ?? type switch
        {
            QuardLoanType.QTDR => QuardCollateralSecurity.CreateTdrLien("0101201000015", 600_000m, DateTime.UtcNow.AddYears(1), 90m),
            QuardLoanType.QHG => QuardCollateralSecurity.CreateRealEstateMortgage("Plot 12, Gulshan-2, Dhaka", 2_000_000m, 1_600_000m, DateTime.UtcNow, "Surveyor Alpha", "DEED-991", "KH-882"),
            QuardLoanType.QPF => QuardCollateralSecurity.CreateProvidentFundLien("Biman Bangladesh Airlines", "PF-EMP-9821", 800_000m, "PF-CONF-2026"),
            QuardLoanType.QBF => QuardCollateralSecurity.CreateBenevolentFundLien("Govt Officers Benevolent Fund", "BF-MEM-5511", 700_000m),
            QuardLoanType.QACA => QuardCollateralSecurity.CreateAlWadiahOverdraft("0101101000018", 500_000m),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        return new QuardLoanFacility(
            accountNumber: acc,
            cif: cif,
            branchCode: "0101",
            quardType: type,
            sanctionLimit: Money.Bdt(sanctionLimit),
            actualAdministrativeFee: Money.Bdt(adminFee),
            tenureMonths: tenorMonths,
            sanctionDate: new DateOnly(2026, 1, 1),
            firstInstallmentDate: new DateOnly(2026, 2, 1),
            repaymentSourceAccountNumber: "0101101000018",
            collateralSecurity: collateral,
            purposeCode: "QUARD_EMERGENCY",
            misSectorCode: "ISLAMIC_RETAIL");
    }

    [Fact]
    public void QTDR_Creation_WithValidDepositLien_ShouldSucceed()
    {
        var facility = CreateFacility(QuardLoanType.QTDR);

        facility.Status.Should().Be(QuardFacilityStatus.Approved);
        facility.InterestRate.Should().Be(0.00m);
        facility.ProfitRate.Should().Be(0.00m);
        facility.SanctionLimit.Amount.Should().Be(500_000m);
        facility.ActualAdministrativeFee.Amount.Should().Be(2_500m);
        facility.CollateralSecurity.LienDepositAccountNumber.Should().Be("0101201000015");
        facility.CollateralSecurity.LienDepositAmount.Should().Be(600_000m);
    }

    [Fact]
    public void QTDR_Creation_MissingLienAccount_ShouldThrowInvariantViolationException()
    {
        var act = () => QuardCollateralSecurity.CreateTdrLien("", 500_000m, DateTime.UtcNow.AddYears(1));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*requires Lien Deposit Account Number*");
    }

    [Fact]
    public void QHG_Creation_WithValidMortgageDetails_ShouldSucceed()
    {
        var facility = CreateFacility(QuardLoanType.QHG);

        facility.QuardType.Should().Be(QuardLoanType.QHG);
        facility.CollateralSecurity.PropertyAddress.Should().Be("Plot 12, Gulshan-2, Dhaka");
        facility.CollateralSecurity.MarketValue.Should().Be(2_000_000m);
        facility.CollateralSecurity.ForcedSaleValue.Should().Be(1_600_000m);
    }

    [Fact]
    public void QHG_Creation_WhenFsvExceedsMv_ShouldThrowInvariantViolationException()
    {
        var act = () => QuardCollateralSecurity.CreateRealEstateMortgage(
            "Plot 1, Banani", 1_000_000m, 1_200_000m, DateTime.UtcNow, "Firm X", "D-1", "K-1");

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Forced Sale Value cannot exceed Market Value*");
    }

    [Fact]
    public void QPF_Creation_WithValidPfDetails_ShouldSucceed()
    {
        var facility = CreateFacility(QuardLoanType.QPF);

        facility.QuardType.Should().Be(QuardLoanType.QPF);
        facility.CollateralSecurity.EmployerOrganizationName.Should().Be("Biman Bangladesh Airlines");
        facility.CollateralSecurity.ProvidentFundMembershipNumber.Should().Be("PF-EMP-9821");
        facility.CollateralSecurity.VestedPfBalance.Should().Be(800_000m);
    }

    [Fact]
    public void QBF_Creation_WithValidBenevolentFundDetails_ShouldSucceed()
    {
        var facility = CreateFacility(QuardLoanType.QBF);

        facility.QuardType.Should().Be(QuardLoanType.QBF);
        facility.CollateralSecurity.BenevolentFundName.Should().Be("Govt Officers Benevolent Fund");
        facility.CollateralSecurity.EntitledBenefitAmount.Should().Be(700_000m);
    }

    [Fact]
    public void QACA_Creation_WithValidCurrentAccount_ShouldSucceed()
    {
        var facility = CreateFacility(QuardLoanType.QACA);

        facility.QuardType.Should().Be(QuardLoanType.QACA);
        facility.CollateralSecurity.LinkedAlWadiahAccountNumber.Should().Be("0101101000018");
    }

    [Fact]
    public void Quard_StrictZeroPercentInterest_Invariant_AtBooking_ShouldBeZero()
    {
        var facility = CreateFacility();

        facility.InterestRate.Should().Be(0.00m);
        facility.ProfitRate.Should().Be(0.00m);
    }

    [Fact]
    public void AmendFinancialData_WhenAttemptingNonZeroInterest_ShouldThrowQuardNonZeroInterestForbiddenInvariant()
    {
        var facility = CreateFacility();

        var act = () => facility.AmendFinancialData(5.0m, 0.0m);
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Quard contracts strictly forbid charging interest or profit*");
    }

    [Fact]
    public void AmendFinancialData_WhenAttemptingNonZeroProfit_ShouldThrowQuardNonZeroInterestForbiddenInvariant()
    {
        var facility = CreateFacility();

        var act = () => facility.AmendFinancialData(0.0m, 2.5m);
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Quard contracts strictly forbid charging interest or profit*");
    }

    [Fact]
    public void AmendFinancialData_WithZeroRate_ShouldSucceed()
    {
        var facility = CreateFacility();

        facility.AmendFinancialData(0.00m, 0.00m);
        facility.InterestRate.Should().Be(0.00m);
        facility.ProfitRate.Should().Be(0.00m);
    }

    [Fact]
    public void Booking_WithNegativeAdminFee_ShouldThrowNegativeAdminFeeForbiddenInvariant()
    {
        var act = () => CreateFacility(adminFee: -500m);
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Actual administrative fee cannot be negative*");
    }

    [Fact]
    public void DisburseTranche_SingleFullDisbursement_ShouldActivateFacilityAndGenerateSchedule()
    {
        var facility = CreateFacility(sanctionLimit: 500_000m, tenorMonths: 5);

        var tranche = facility.DisburseTranche(
            amount: Money.Bdt(500_000m),
            disbursementDate: new DateOnly(2026, 1, 15),
            disbursedByUserId: "OFFICER_DISB",
            disbursedToAccountNumber: "0101101000018",
            remarks: "Full disbursement");

        facility.Status.Should().Be(QuardFacilityStatus.Active);
        facility.DisbursedAmount.Amount.Should().Be(500_000m);
        facility.OutstandingPrincipal.Amount.Should().Be(500_000m);
        facility.Tranches.Should().HaveCount(1);
        tranche.TrancheNumber.Should().Be(1);

        facility.ScheduleItems.Should().HaveCount(5);
        facility.MonthlyInstallmentAmount.Amount.Should().Be(100_000m);
    }

    [Fact]
    public void DisburseTranche_MultiplePartialTranches_ShouldAccumulateDisbursedAmount()
    {
        var facility = CreateFacility(sanctionLimit: 600_000m, tenorMonths: 6);

        facility.DisburseTranche(
            Money.Bdt(200_000m),
            new DateOnly(2026, 1, 15),
            "OFFICER_1",
            "0101101000018");

        facility.DisbursedAmount.Amount.Should().Be(200_000m);
        facility.OutstandingPrincipal.Amount.Should().Be(200_000m);

        facility.DisburseTranche(
            Money.Bdt(300_000m),
            new DateOnly(2026, 2, 10),
            "OFFICER_1",
            "0101101000018");

        facility.DisbursedAmount.Amount.Should().Be(500_000m);
        facility.OutstandingPrincipal.Amount.Should().Be(500_000m);
        facility.Tranches.Should().HaveCount(2);
    }

    [Fact]
    public void DisburseTranche_WhenExceedingSanctionLimit_ShouldThrowQuardSanctionLimitExceededInvariant()
    {
        var facility = CreateFacility(sanctionLimit: 400_000m);

        facility.DisburseTranche(
            Money.Bdt(300_000m),
            new DateOnly(2026, 1, 15),
            "OFFICER_1",
            "0101101000018");

        var act = () => facility.DisburseTranche(
            Money.Bdt(150_000m),
            new DateOnly(2026, 1, 20),
            "OFFICER_1",
            "0101101000018");

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*cannot exceed Sanction Limit*");
    }

    [Fact]
    public void RepaymentSchedule_ShouldHaveEqualMonthlyPrincipalAmortization()
    {
        var facility = CreateFacility(sanctionLimit: 300_000m, adminFee: 3_000m, tenorMonths: 3);

        facility.DisburseTranche(
            Money.Bdt(300_000m),
            new DateOnly(2026, 1, 15),
            "OFFICER_1",
            "0101101000018");

        var schedule = facility.ScheduleItems.OrderBy(s => s.InstallmentNumber).ToList();
        schedule.Should().HaveCount(3);

        schedule[0].OpeningPrincipal.Amount.Should().Be(300_000m);
        schedule[0].PrincipalDue.Amount.Should().Be(100_000m);
        schedule[0].FeeDue.Amount.Should().Be(1_000m);
        schedule[0].ClosingPrincipal.Amount.Should().Be(200_000m);

        schedule[1].OpeningPrincipal.Amount.Should().Be(200_000m);
        schedule[1].PrincipalDue.Amount.Should().Be(100_000m);
        schedule[1].ClosingPrincipal.Amount.Should().Be(100_000m);

        schedule[2].OpeningPrincipal.Amount.Should().Be(100_000m);
        schedule[2].PrincipalDue.Amount.Should().Be(100_000m);
        schedule[2].ClosingPrincipal.Amount.Should().Be(0m);
    }

    [Fact]
    public void StandingInstructionRepayment_Waterfall_ShouldPayAdminFeeFirstThenPrincipal()
    {
        var facility = CreateFacility(sanctionLimit: 200_000m, adminFee: 2_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(200_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // Schedule: Installment 1 has PrincipalDue: 100,000, FeeDue: 1,000
        // Customer pays 50,000 via SI
        var (feePaid, taWidhPaid, principalPaid) = facility.ProcessStandingInstructionRepayment(
            Money.Bdt(50_000m),
            new DateOnly(2026, 2, 1));

        feePaid.Amount.Should().Be(2_000m); // Recovers uncollected admin fee
        taWidhPaid.Amount.Should().Be(0m);
        principalPaid.Amount.Should().Be(48_000m);
        facility.OutstandingPrincipal.Amount.Should().Be(152_000m);
        facility.PaidAdministrativeFee.Amount.Should().Be(2_000m);
    }

    [Fact]
    public void StandingInstructionRepayment_OverdueWithTaWidh_ShouldPayAdminFeeThenCharityThenPrincipal()
    {
        var facility = CreateFacility(sanctionLimit: 100_000m, adminFee: 1_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(100_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // Trigger arrears on installment 1
        facility.EvaluateArrearsAndProvisioning(new DateOnly(2026, 2, 21)); // 20 days past due
        facility.AccruedTaWidhCharity.Amount.Should().BeGreaterThan(0m);
        var accruedTaWidh = facility.AccruedTaWidhCharity.Amount;

        // Repay full 60,000
        var (feePaid, taWidhPaid, principalPaid) = facility.ProcessStandingInstructionRepayment(
            Money.Bdt(60_000m),
            new DateOnly(2026, 2, 22));

        feePaid.Amount.Should().Be(1_000m);
        taWidhPaid.Amount.Should().Be(accruedTaWidh);
        principalPaid.Amount.Should().Be(60_000m - 1_000m - accruedTaWidh);
    }

    [Fact]
    public void StandingInstructionRepayment_WhenPrincipalReachesZero_ShouldMarkFacilityPaidOff()
    {
        var facility = CreateFacility(sanctionLimit: 100_000m, adminFee: 1_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(100_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        var result = facility.ProcessStandingInstructionRepayment(
            Money.Bdt(101_000m),
            new DateOnly(2026, 2, 1));

        facility.OutstandingPrincipal.Amount.Should().Be(0m);
        facility.Status.Should().Be(QuardFacilityStatus.PaidOff);
    }

    [Fact]
    public void PartSettlement_OptionA_ReduceTenorKeepInstallment_ShouldShortenTenorAndMaintainMonthlyInstallment()
    {
        var facility = CreateFacility(sanctionLimit: 600_000m, adminFee: 0m, tenorMonths: 6);
        facility.DisburseTranche(Money.Bdt(600_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        facility.MonthlyInstallmentAmount.Amount.Should().Be(100_000m);
        facility.RemainingTenorMonths.Should().Be(6);

        // Prepay 300,000 with Option A: Reduce Tenor
        var record = facility.ProcessPartSettlement(
            Money.Bdt(300_000m),
            QuardPartSettlementOption.ReduceTenorKeepInstallment,
            new DateOnly(2026, 1, 20),
            "OFFICER_SETTLE");

        facility.OutstandingPrincipal.Amount.Should().Be(300_000m);
        facility.RemainingTenorMonths.Should().Be(3);
        facility.MonthlyInstallmentAmount.Amount.Should().Be(100_000m); // Keeps installment constant

        record.PreSettlementPrincipal.Amount.Should().Be(600_000m);
        record.PostSettlementPrincipal.Amount.Should().Be(300_000m);
        record.PreSettlementTenorMonths.Should().Be(6);
        record.PostSettlementTenorMonths.Should().Be(3);
    }

    [Fact]
    public void PartSettlement_OptionB_ReduceInstallmentKeepTenor_ShouldReduceInstallmentAndKeepTenor()
    {
        var facility = CreateFacility(sanctionLimit: 600_000m, adminFee: 0m, tenorMonths: 6);
        facility.DisburseTranche(Money.Bdt(600_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // Prepay 300,000 with Option B: Reduce Installment
        var record = facility.ProcessPartSettlement(
            Money.Bdt(300_000m),
            QuardPartSettlementOption.ReduceInstallmentKeepTenor,
            new DateOnly(2026, 1, 20),
            "OFFICER_SETTLE");

        facility.OutstandingPrincipal.Amount.Should().Be(300_000m);
        facility.RemainingTenorMonths.Should().Be(6); // Keeps tenor constant
        facility.MonthlyInstallmentAmount.Amount.Should().Be(50_000m); // Installment halved

        record.PostSettlementInstallment.Amount.Should().Be(50_000m);
    }

    [Fact]
    public void PartSettlement_WhenAmountExceedsOutstandingPrincipal_ShouldThrowInvariantViolationException()
    {
        var facility = CreateFacility(sanctionLimit: 200_000m);
        facility.DisburseTranche(Money.Bdt(200_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        var act = () => facility.ProcessPartSettlement(
            Money.Bdt(250_000m),
            QuardPartSettlementOption.ReduceTenorKeepInstallment,
            new DateOnly(2026, 1, 20),
            "OFFICER_SETTLE");

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*cannot exceed outstanding principal*");
    }

    [Fact]
    public void EarlyRedemptionPayoff_ShouldHaveZeroPrepaymentPenalty_AndCloseFacility()
    {
        var facility = CreateFacility(sanctionLimit: 300_000m, adminFee: 1_500m, tenorMonths: 3);
        facility.DisburseTranche(Money.Bdt(300_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        var (principalPayoff, feePayoff, taWidhPayoff, penalty) = facility.EarlyRedemptionPayoff(
            new DateOnly(2026, 1, 25),
            "OFFICER_PAYOFF");

        principalPayoff.Amount.Should().Be(300_000m);
        feePayoff.Amount.Should().Be(1_500m);
        taWidhPayoff.Amount.Should().Be(0m);
        penalty.Amount.Should().Be(0.00m); // Strictly 0.00% under Shariah rules (BRPD 4.3.7)

        facility.OutstandingPrincipal.Amount.Should().Be(0m);
        facility.Status.Should().Be(QuardFacilityStatus.Closed);
        facility.ClosedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void EvaluateArrears_DPDLessThan30_ShouldBeStandard()
    {
        var facility = CreateFacility(sanctionLimit: 200_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(200_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // First installment is due on 2026-02-01. As of 2026-02-15 => DPD 14
        facility.EvaluateArrearsAndProvisioning(new DateOnly(2026, 2, 15));

        facility.DaysPastDue.Should().Be(14);
        facility.ClassificationStatus.Should().Be(LoanClassificationGrade.Standard);
        facility.RequiredProvisionAmount.Amount.Should().Be(2_000m); // 1% of 200,000
        facility.Status.Should().Be(QuardFacilityStatus.Active);
    }

    [Fact]
    public void EvaluateArrears_DPDBetween30And59_ShouldBeSMA_With5PercentProvision()
    {
        var facility = CreateFacility(sanctionLimit: 200_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(200_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // Due 2026-02-01. As of 2026-03-10 => DPD 37
        facility.EvaluateArrearsAndProvisioning(new DateOnly(2026, 3, 10));

        facility.DaysPastDue.Should().Be(37);
        facility.ClassificationStatus.Should().Be(LoanClassificationGrade.SpecialMentionAccount_SMA);
        facility.RequiredProvisionAmount.Amount.Should().Be(10_000m); // 5% of 200,000
        facility.Status.Should().Be(QuardFacilityStatus.InArrears);
    }

    [Fact]
    public void EvaluateArrears_DPD60To179_ShouldBeSubStandard_With20PercentProvision()
    {
        var facility = CreateFacility(sanctionLimit: 200_000m, tenorMonths: 2);
        facility.DisburseTranche(Money.Bdt(200_000m), new DateOnly(2026, 1, 15), "OFFICER_1", "0101101000018");

        // Due 2026-02-01. As of 2026-04-15 => DPD 73
        facility.EvaluateArrearsAndProvisioning(new DateOnly(2026, 4, 15));

        facility.DaysPastDue.Should().Be(73);
        facility.ClassificationStatus.Should().Be(LoanClassificationGrade.SubStandard_SS);
        facility.RequiredProvisionAmount.Amount.Should().Be(40_000m); // 20% of 200,000
        facility.Status.Should().Be(QuardFacilityStatus.Impaired);
    }

    [Fact]
    public void StaticDataAmendment_ShouldUpdatePurposeCodeAndMisSectorCode()
    {
        var facility = CreateFacility();

        facility.AmendStaticData("SME_EXPANSION", "ISLAMIC_SME");

        facility.PurposeCode.Should().Be("SME_EXPANSION");
        facility.MisSectorCode.Should().Be("ISLAMIC_SME");
    }
}
