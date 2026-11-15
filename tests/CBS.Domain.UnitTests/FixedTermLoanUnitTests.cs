// ARCHITECTURAL INTENT: Fixed Term Loan Domain Unit Tests
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2 (Clauses 4.2.1 - 4.2.30).
// Verifies EMI calculation, Equated Principal, Bullet, Balloon, Moratorium Capitalization,
// CAD Pre-Disbursement Checklist gating, 3-tier duty segregation, 5-tier repayment waterfall,
// Part-settlement restructuring, and statutory Min/Max rate collars.

using System;
using System.Linq;
using CBS.Domain.Common;
using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

public class FixedTermLoanUnitTests
{
    private static FixedTermLoanFacility CreateFacility(
        decimal sanctionLimit = 1_200_000m,
        decimal rate = 12.0m,
        int tenureMonths = 12,
        int moratoriumMonths = 0,
        MoratoriumInterestTreatment moratoriumTreatment = MoratoriumInterestTreatment.CapitalizeIntoPrincipal,
        AmortizationScheduleType amortizationType = AmortizationScheduleType.EquatedMonthlyInstallment,
        decimal? balloonAmount = null,
        string sanctionApprover = "APPROVER_USR")
    {
        var acc = AccountNumber.Generate("0101", "301", 10001);
        var cif = new CifNumber("CIF-100200");
        return new FixedTermLoanFacility(
            accountNumber: acc,
            cif: cif,
            branchCode: "0101",
            purposeCode: "INDUSTRIAL_MACHINERY",
            sanctionLimit: Money.Bdt(sanctionLimit),
            annualInterestRate: rate,
            minInterestRate: 7.0m,
            maxInterestRate: 15.0m,
            penalInterestRate: 2.0m,
            tenureMonths: tenureMonths,
            moratoriumMonths: moratoriumMonths,
            moratoriumTreatment: moratoriumTreatment,
            amortizationType: amortizationType,
            balloonAmount: balloonAmount,
            sanctionAdviceReference: "SANCTION-ADV-2026-001",
            sanctionDate: new DateOnly(2026, 1, 1),
            firstInstallmentDueDate: new DateOnly(2026, 2, 1),
            repaymentCsaAccountNumber: "0101101000099",
            sanctionApprovedByUserId: sanctionApprover);
    }

    private static CadDisbursementChecklist CreateApprovedChecklist(AccountNumber acc, string cadOfficer = "CAD_OFFICER_01")
    {
        var checklist = new CadDisbursementChecklist(
            Guid.NewGuid(),
            acc,
            hasValidTradeLicense: true,
            hasAuditedBalanceSheet: true,
            hasTaxClearanceCertificate: true,
            hasLegalVettingReport: true,
            hasStatementOfAffairsCashFlow: true,
            hasCibClearance: true,
            authenticatedCollateralFsv: Money.Bdt(2_000_000m),
            valuationSurveyorCompany: "Surveyor & Co.",
            valuationDate: new DateOnly(2026, 1, 5));

        checklist.Approve(cadOfficer, "All charge documents vetted and verified against CAD criteria.");
        return checklist;
    }

    [Fact]
    public void FixedTermLoan_EmiCalculation_MatchesStandardMathematicalFormula()
    {
        // 1,200,000 BDT, 12% annual interest (1% monthly), 12 months
        var facility = CreateFacility(1_200_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_200_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.ScheduleItems.Should().HaveCount(12);

        // EMI for 1,200,000 at 1% for 12 months:
        // P * (0.01 * 1.01^12) / (1.01^12 - 1) = 1,200,000 * 0.0888487887 = ~106,618.55
        var firstItem = facility.ScheduleItems.First();
        firstItem.TotalInstallmentDue.Amount.Should().BeInRange(106_600m, 106_700m);

        // Sum of all principal portions must equal exactly the disbursed principal
        decimal totalPrincipalInSchedule = facility.ScheduleItems.Sum(s => s.PrincipalDue.Amount);
        totalPrincipalInSchedule.Should().Be(1_200_000m);

        // Final closing principal in schedule must be 0
        facility.ScheduleItems.Last().ClosingPrincipal.Amount.Should().Be(0m);
    }

    [Fact]
    public void FixedTermLoan_EquatedPrincipalSchedule_EqualMonthlyPrincipalWithReducingInterest()
    {
        // 1,200,000 BDT, 12 months => exactly 100,000 principal per month
        var facility = CreateFacility(1_200_000m, 12.0m, 12, amortizationType: AmortizationScheduleType.EquatedPrincipal);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_200_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.ScheduleItems.Should().HaveCount(12);

        var first = facility.ScheduleItems.First();
        var last = facility.ScheduleItems.Last();

        first.PrincipalDue.Amount.Should().Be(100_000m);
        first.InterestDue.Amount.Should().Be(12_000m); // 1,200,000 * 1%

        last.PrincipalDue.Amount.Should().Be(100_000m);
        last.InterestDue.Amount.Should().Be(1_000m); // 100,000 * 1%

        first.TotalInstallmentDue.Amount.Should().BeGreaterThan(last.TotalInstallmentDue.Amount);
    }

    [Fact]
    public void FixedTermLoan_BulletAmortization_ZeroPrincipalUntilFinalMaturity()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 6, amortizationType: AmortizationScheduleType.Bullet);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.ScheduleItems.Should().HaveCount(6);

        var list = facility.ScheduleItems.ToList();
        for (int i = 0; i < 5; i++)
        {
            list[i].PrincipalDue.Amount.Should().Be(0m);
            list[i].InterestDue.Amount.Should().Be(10_000m); // 1,000,000 * 1%
        }

        list[5].PrincipalDue.Amount.Should().Be(1_000_000m);
        list[5].InterestDue.Amount.Should().Be(10_000m);
        list[5].TotalInstallmentDue.Amount.Should().Be(1_010_000m);
    }

    [Fact]
    public void FixedTermLoan_BalloonAmortization_LumpSumDueAtFinalInstallment()
    {
        decimal balloon = 300_000m;
        var facility = CreateFacility(1_000_000m, 12.0m, 6, amortizationType: AmortizationScheduleType.Balloon, balloonAmount: balloon);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.ScheduleItems.Should().HaveCount(6);

        // Amortizing principal = 1,000,000 - 300,000 = 700,000 over 6 months => ~116,666.67 per month
        var first = facility.ScheduleItems.First();
        first.PrincipalDue.Amount.Should().BeInRange(116_666m, 116_667m);

        // Last item carries remaining amortizing principal + 300,000 balloon
        var last = facility.ScheduleItems.Last();
        last.PrincipalDue.Amount.Should().BeGreaterThan(300_000m);
        last.ClosingPrincipal.Amount.Should().Be(0m);
    }

    [Fact]
    public void FixedTermLoan_MoratoriumCapitalization_IncreasesPrincipalPostMoratorium()
    {
        // 12 months total, 3 months moratorium with capitalization
        var facility = CreateFacility(
            1_000_000m,
            12.0m,
            12,
            moratoriumMonths: 3,
            moratoriumTreatment: MoratoriumInterestTreatment.CapitalizeIntoPrincipal);

        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.Status.Should().Be(FixedTermLoanStatus.InMoratorium);
        facility.ScheduleItems.Should().HaveCount(12);

        var list = facility.ScheduleItems.ToList();
        // First 3 months have 0 principal due
        list[0].PrincipalDue.Amount.Should().Be(0m);
        list[1].PrincipalDue.Amount.Should().Be(0m);
        list[2].PrincipalDue.Amount.Should().Be(0m);

        // Month 4 starts with capitalized principal (> 1,000,000)
        list[3].OpeningPrincipal.Amount.Should().BeGreaterThan(1_000_000m);
    }

    [Fact]
    public void FixedTermLoan_DisbursementWithoutCadVetting_ThrowsCadChecklistNotVettedInvariant()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        // CAD checklist not attached

        var act = () => facility.DisburseTranche(Money.Bdt(500_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Credit Administration Department (CAD) documentation checklist*");
    }

    [Fact]
    public void FixedTermLoan_DisbursementByCadVettingOfficer_ThrowsMakerCheckerSeparationInvariant()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id, cadOfficer: "OFFICER_ALICE");
        facility.AttachAndApproveCadChecklist(checklist);

        // Alice cannot disburse funds her department vetted
        var act = () => facility.DisburseTranche(Money.Bdt(500_000m), "OFFICER_ALICE", new DateOnly(2026, 1, 1));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*CAD vetting officer 'OFFICER_ALICE' cannot act as branch disbursing officer*");
    }

    [Fact]
    public void FixedTermLoan_DisbursementBySanctionApprover_ThrowsMakerCheckerSeparationInvariant()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12, sanctionApprover: "APPROVER_BOB");
        var checklist = CreateApprovedChecklist(facility.Id, cadOfficer: "CAD_ALICE");
        facility.AttachAndApproveCadChecklist(checklist);

        // Approver Bob cannot disburse funds he sanctioned
        var act = () => facility.DisburseTranche(Money.Bdt(500_000m), "APPROVER_BOB", new DateOnly(2026, 1, 1));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Sanction approver 'APPROVER_BOB' cannot act as branch disbursing officer*");
    }

    [Fact]
    public void FixedTermLoan_DisbursementExceedingSanctionLimit_ThrowsSanctionLimitExceededInvariant()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        var act = () => facility.DisburseTranche(Money.Bdt(1_500_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*would breach approved credit sanction limit*");
    }

    [Fact]
    public void FixedTermLoan_PhasedTrancheDisbursement_RegeneratesFutureSchedule()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        // Initial tranche: 500,000
        facility.DisburseTranche(Money.Bdt(500_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));
        var initialFirstEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;

        // Second tranche: 500,000 (total = 1,000,000)
        facility.DisburseTranche(Money.Bdt(500_000m), "BRANCH_DISBURSER_02", new DateOnly(2026, 1, 15));

        facility.DisbursedAmount.Amount.Should().Be(1_000_000m);
        facility.OutstandingPrincipal.Amount.Should().Be(1_000_000m);
        facility.Tranches.Should().HaveCount(2);

        // Future pending schedule items now reflect the full 1,000,000 principal
        var updatedEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;
        updatedEmi.Should().BeGreaterThan(initialFirstEmi);
    }

    [Fact]
    public void FixedTermLoan_RepaymentWaterfall_Strict5TierAllocation()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        // Accrue some daily interest
        facility.AccrueDailyInterest(30);
        facility.RegularAccruedInterest.Amount.Should().BeGreaterThan(0m);

        decimal accruedInt = facility.RegularAccruedInterest.Amount;

        // Pay exact accrued interest + 50,000 principal
        decimal payment = accruedInt + 50_000m;
        var breakdown = facility.ProcessRepaymentWaterfall(Money.Bdt(payment), DateTime.UtcNow);

        breakdown.AllocatedRegularInterest.Amount.Should().Be(accruedInt);
        breakdown.AllocatedPrincipal.Amount.Should().Be(50_000m);
        facility.RegularAccruedInterest.Amount.Should().Be(0m);
        facility.OutstandingPrincipal.Amount.Should().Be(950_000m);
    }

    [Fact]
    public void FixedTermLoan_PartSettlement_ReduceTenorKeepEmi_ShortensMaturity()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 24);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        var origMaturity = facility.MaturityDate;
        var origEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;

        // Make massive lump-sum part settlement of 500,000
        facility.ProcessPartSettlement(
            Money.Bdt(500_000m),
            PartSettlementStrategy.ReduceTenorKeepEmi,
            Money.Bdt(5_000m),
            "OFFICER_SETTLE",
            new DateOnly(2026, 1, 15));

        facility.OutstandingPrincipal.Amount.Should().Be(500_000m);
        facility.MaturityDate.Should().BeBefore(origMaturity);

        var newEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;
        // EMI remains approximately the same (adjusted for integer month ceiling)
        newEmi.Should().BeInRange(origEmi * 0.9m, origEmi + 100m);
    }

    [Fact]
    public void FixedTermLoan_PartSettlement_ReduceEmiKeepTenor_LowersEmi()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 24);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        var origMaturity = facility.MaturityDate;
        var origEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;

        // Make lump-sum part settlement of 500,000
        facility.ProcessPartSettlement(
            Money.Bdt(500_000m),
            PartSettlementStrategy.ReduceEmiKeepTenor,
            Money.Bdt(5_000m),
            "OFFICER_SETTLE",
            new DateOnly(2026, 1, 15));

        facility.OutstandingPrincipal.Amount.Should().Be(500_000m);
        facility.MaturityDate.Should().Be(origMaturity);

        var newEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;
        // EMI is roughly halved
        newEmi.Should().BeLessThan(origEmi * 0.6m);
    }

    [Fact]
    public void FixedTermLoan_RepriceInterestRate_WithinCollar_UpdatesFutureInterest()
    {
        var facility = CreateFacility(1_000_000m, 10.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));
        var origEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;

        // Reprice up to 13.0% (within collar [7% - 15%])
        facility.RepriceInterestRate(13.0m, "SMART+3.50", "COMMITTEE_01", new DateOnly(2026, 1, 15));

        facility.AnnualInterestRate.Should().Be(13.0m);
        facility.RepricingRecords.Should().HaveCount(1);

        var updatedEmi = facility.ScheduleItems.First().TotalInstallmentDue.Amount;
        updatedEmi.Should().BeGreaterThan(origEmi);
    }

    [Fact]
    public void FixedTermLoan_RepriceInterestRate_OutsideCollar_ThrowsInterestRateOutsideCollarInvariant()
    {
        var facility = CreateFacility(1_000_000m, 10.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        // Max collar is 15.0%. Attempting 16.5% must throw
        var act = () => facility.RepriceInterestRate(16.5m, "SMART+6.0", "OFFICER_01", new DateOnly(2026, 1, 15));
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*breaches allowable statutory collar*");
    }

    [Fact]
    public void FixedTermLoan_InitialRateOutsideCollar_ThrowsInvariant()
    {
        var acc = AccountNumber.Generate("0101", "301", 10001);
        var cif = new CifNumber("CIF-100200");

        // Rate 6.0% is below Min 7.0%
        var act = () => new FixedTermLoanFacility(
            accountNumber: acc,
            cif: cif,
            branchCode: "0101",
            purposeCode: "INDUSTRIAL",
            sanctionLimit: Money.Bdt(1_000_000m),
            annualInterestRate: 6.0m,
            minInterestRate: 7.0m,
            maxInterestRate: 15.0m,
            penalInterestRate: 2.0m,
            tenureMonths: 12,
            moratoriumMonths: 0,
            moratoriumTreatment: MoratoriumInterestTreatment.CapitalizeIntoPrincipal,
            amortizationType: AmortizationScheduleType.EquatedMonthlyInstallment,
            balloonAmount: null,
            sanctionAdviceReference: "REF-01",
            sanctionDate: new DateOnly(2026, 1, 1),
            firstInstallmentDueDate: new DateOnly(2026, 2, 1),
            repaymentCsaAccountNumber: "0101101000099");

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*breaches allowable statutory collar*");
    }

    [Fact]
    public void FixedTermLoan_Payoff_ClosesFacility()
    {
        var facility = CreateFacility(100_000m, 12.0m, 6);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(100_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));

        facility.ProcessRepaymentWaterfall(Money.Bdt(100_000m), DateTime.UtcNow);

        facility.OutstandingPrincipal.Amount.Should().Be(0m);
        facility.Status.Should().Be(FixedTermLoanStatus.ClosedPayoff);
    }

    [Fact]
    public void FixedTermLoan_NpaClassification_SuspendsAccruedInterest()
    {
        var facility = CreateFacility(1_000_000m, 12.0m, 12);
        var checklist = CreateApprovedChecklist(facility.Id);
        facility.AttachAndApproveCadChecklist(checklist);

        facility.DisburseTranche(Money.Bdt(1_000_000m), "BRANCH_DISBURSER_01", new DateOnly(2026, 1, 1));
        facility.AccrueDailyInterest(30);

        decimal regularAccrued = facility.RegularAccruedInterest.Amount;
        regularAccrued.Should().BeGreaterThan(0m);

        // Mark 200 Days Past Due -> SubStandard_SS
        facility.EvaluateClassification(200);

        facility.Classification.Should().Be(LoanClassificationGrade.SubStandard_SS);
        facility.Status.Should().Be(FixedTermLoanStatus.ClassifiedNpa);

        // Previous regular accrued transferred to Interest Suspense
        facility.RegularAccruedInterest.Amount.Should().Be(0m);
        facility.InterestSuspense.Amount.Should().Be(regularAccrued);
    }

    [Fact]
    public void CadChecklist_MissingMandatoryDocuments_ThrowsInvariant()
    {
        var acc = AccountNumber.Generate("0101", "301", 10001);
        var checklist = new CadDisbursementChecklist(
            Guid.NewGuid(),
            acc,
            hasValidTradeLicense: false, // Missing
            hasAuditedBalanceSheet: true,
            hasTaxClearanceCertificate: true,
            hasLegalVettingReport: true,
            hasStatementOfAffairsCashFlow: true,
            hasCibClearance: true,
            authenticatedCollateralFsv: Money.Bdt(1_000_000m));

        var act = () => checklist.Approve("CAD_OFFICER_01");
        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Valid Trade/Business License is required for CAD approval*");
    }
}
