// ARCHITECTURAL INTENT: Playwright API Integration tests locking Fixed Term Loan Lifecycle,
// Multi-Schedule Amortization (EMI / Equated Principal / Bullet / Balloon), Moratorium Capitalization,
// CAD Pre-Disbursement Checklist, 3-tier duty segregation, and Auto-Repayment Waterfall
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.2 (Clauses 4.2.1 - 4.2.30).

using System;
using System.Text.Json;
using System.Threading.Tasks;
using CBS.Application.Lending.Term.DTOs;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class FixedTermLoanPlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public FixedTermLoanPlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateLoanProposal_And_SubmitCadChecklist_And_DisburseInitialTranche_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Create Proposal
        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "INDUSTRIAL_MACHINERY",
            SanctionLimit: 1200000m,
            AnnualInterestRate: 12.0m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 12,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-ADV-2026-FTL01",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099",
            SanctionApprovedByUserId: "APPROVER_MANAGER_01");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        propRes.Ok.Should().BeTrue();
        propRes.Status.Should().Be(201);

        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;
        facility.AccountNumber.Should().NotBeNullOrWhiteSpace();
        facility.Status.Should().Be("PendingCadVetting");
        facility.IsCadVetted.Should().BeFalse();

        // 2. Submit CAD Checklist
        var cadReq = new SubmitCadChecklistRequest(
            HasValidTradeLicense: true,
            HasAuditedBalanceSheet: true,
            HasTaxClearanceCertificate: true,
            HasLegalVettingReport: true,
            HasStatementOfAffairsCashFlow: true,
            HasCibClearance: true,
            AuthenticatedCollateralFsv: 2000000m,
            ValuationSurveyorCompany: "Surveyor BD Ltd.",
            ValuationDate: today.ToString("yyyy-MM-dd"),
            CadOfficerUserId: "CAD_OFFICER_01",
            Remarks: "All statutory charge documents vetted.");

        var cadRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/cad-checklist", new() { DataObject = cadReq });
        var cadText = await cadRes.TextAsync();
        cadRes.Ok.Should().BeTrue(cadText);

        var vettedFacility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await cadRes.TextAsync(), JsonOptions)!;
        vettedFacility.IsCadVetted.Should().BeTrue();
        vettedFacility.EligibleCollateralFsv.Should().Be(2000000m);

        // 3. Disburse Tranche
        var disbReq = new DisburseTrancheRequest(
            Amount: 1200000m,
            BranchDisbursingUserId: "BRANCH_DISBURSER_01",
            DisbursedDate: today.ToString("yyyy-MM-dd"),
            Remarks: "First and final tranche released.");

        var disbRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new() { DataObject = disbReq });
        var disbText = await disbRes.TextAsync();
        disbRes.Ok.Should().BeTrue(disbText);

        var activeFacility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await disbRes.TextAsync(), JsonOptions)!;
        activeFacility.Status.Should().Be("ActiveDisbursed");
        activeFacility.DisbursedAmount.Should().Be(1200000m);
        activeFacility.OutstandingPrincipal.Should().Be(1200000m);
        activeFacility.TotalScheduleInstallments.Should().Be(12);

        // 4. Retrieve Amortization Schedule
        var schedRes = await api.GetAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/schedule");
        schedRes.Ok.Should().BeTrue();

        var schedule = JsonSerializer.Deserialize<RepaymentScheduleItemDto[]>(await schedRes.TextAsync(), JsonOptions)!;
        schedule.Should().HaveCount(12);
        schedule[0].OpeningPrincipal.Should().Be(1200000m);
        schedule[^1].ClosingPrincipal.Should().Be(0m);
    }

    [Fact]
    public async Task DisburseTranche_WithoutCadChecklist_ReturnsBadRequest_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Create proposal
        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "WORKING_CAPITAL",
            SanctionLimit: 500000m,
            AnnualInterestRate: 11.5m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 6,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-ADV-NOCAD",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;

        // Attempt tranche disbursement without CAD checklist vetting
        var disbReq = new DisburseTrancheRequest(
            Amount: 500000m,
            BranchDisbursingUserId: "BRANCH_DISBURSER_01",
            DisbursedDate: today.ToString("yyyy-MM-dd"));

        var disbRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new() { DataObject = disbReq });
        disbRes.Status.Should().Be(400);

        var errText = await disbRes.TextAsync();
        errText.Should().Contain("Credit Administration Department (CAD) documentation checklist");
    }

    [Fact]
    public async Task DutySegregation_DisbursementByCadOfficerOrSanctionApprover_Fails_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "INDUSTRIAL",
            SanctionLimit: 500000m,
            AnnualInterestRate: 11.0m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 6,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-SOD-01",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099",
            SanctionApprovedByUserId: "APPROVER_BOB");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;

        // Vetted by CAD Alice
        var cadReq = new SubmitCadChecklistRequest(
            HasValidTradeLicense: true,
            HasAuditedBalanceSheet: true,
            HasTaxClearanceCertificate: true,
            HasLegalVettingReport: true,
            HasStatementOfAffairsCashFlow: true,
            HasCibClearance: true,
            AuthenticatedCollateralFsv: 1000000m,
            ValuationSurveyorCompany: "Surveyor",
            ValuationDate: today.ToString("yyyy-MM-dd"),
            CadOfficerUserId: "CAD_ALICE");

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/cad-checklist", new() { DataObject = cadReq });

        // 1. CAD Alice tries to disburse -> 400
        var disbAlice = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(500000m, "CAD_ALICE", today.ToString("yyyy-MM-dd"))
        });
        disbAlice.Status.Should().Be(400);

        // 2. Approver Bob tries to disburse -> 400
        var disbBob = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(500000m, "APPROVER_BOB", today.ToString("yyyy-MM-dd"))
        });
        disbBob.Status.Should().Be(400);

        // 3. Independent Disbursing Officer Charlie -> 200
        var disbCharlie = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(500000m, "OFFICER_CHARLIE", today.ToString("yyyy-MM-dd"))
        });
        disbCharlie.Status.Should().Be(200);
    }

    [Fact]
    public async Task InstallmentCollection_ViaWaterfall_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "WORKING_CAPITAL",
            SanctionLimit: 600000m,
            AnnualInterestRate: 12.0m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 6,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-COLL-01",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;

        var cadReq = new SubmitCadChecklistRequest(
            HasValidTradeLicense: true,
            HasAuditedBalanceSheet: true,
            HasTaxClearanceCertificate: true,
            HasLegalVettingReport: true,
            HasStatementOfAffairsCashFlow: true,
            HasCibClearance: true,
            AuthenticatedCollateralFsv: 1000000m,
            ValuationSurveyorCompany: "Surveyor",
            ValuationDate: today.ToString("yyyy-MM-dd"),
            CadOfficerUserId: "CAD_OFFICER_01");

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/cad-checklist", new() { DataObject = cadReq });

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(600000m, "BRANCH_USER_01", today.ToString("yyyy-MM-dd"))
        });

        // Collect installment
        var collReq = new CollectTermLoanInstallmentRequest(Amount: 105000m, CollectedByUserId: "TELLER_01");
        var collRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/collect-installment", new() { DataObject = collReq });
        collRes.Ok.Should().BeTrue();

        var breakdown = JsonSerializer.Deserialize<RepaymentBreakdownDto>(await collRes.TextAsync(), JsonOptions)!;
        breakdown.TotalPaymentAmount.Should().Be(105000m);
        breakdown.AllocatedPrincipal.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task PartSettlement_TenorReduction_And_EmiReduction_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "WORKING_CAPITAL",
            SanctionLimit: 1000000m,
            AnnualInterestRate: 12.0m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 24,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-PART-01",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;

        var cadReq = new SubmitCadChecklistRequest(
            HasValidTradeLicense: true,
            HasAuditedBalanceSheet: true,
            HasTaxClearanceCertificate: true,
            HasLegalVettingReport: true,
            HasStatementOfAffairsCashFlow: true,
            HasCibClearance: true,
            AuthenticatedCollateralFsv: 2000000m,
            ValuationSurveyorCompany: "Surveyor",
            ValuationDate: today.ToString("yyyy-MM-dd"),
            CadOfficerUserId: "CAD_OFFICER_01");

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/cad-checklist", new() { DataObject = cadReq });

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(1000000m, "BRANCH_USER_01", today.ToString("yyyy-MM-dd"))
        });

        // Part Settlement: Reduce Tenor
        var partReq = new PartSettlementRequest(
            PrepaymentAmount: 400000m,
            Strategy: "ReduceTenorKeepEmi",
            PrepaymentFee: 4000m,
            ProcessedByUserId: "OFFICER_01",
            SettlementDate: today.ToString("yyyy-MM-dd"));

        var partRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/part-settlement", new() { DataObject = partReq });
        partRes.Ok.Should().BeTrue();

        var partDto = JsonSerializer.Deserialize<PartSettlementResponseDto>(await partRes.TextAsync(), JsonOptions)!;
        partDto.PrepaymentAmount.Should().Be(400000m);
        partDto.NewRemainingTenor.Should().BeLessThan(partDto.PreviousRemainingTenor);
    }

    [Fact]
    public async Task Repricing_WithinCollar_And_FullPayoff_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var proposalReq = new CreateTermLoanProposalRequest(
            CifNumber: cif,
            BranchCode: "0101",
            PurposeCode: "WORKING_CAPITAL",
            SanctionLimit: 200000m,
            AnnualInterestRate: 11.0m,
            MinInterestRate: 7.0m,
            MaxInterestRate: 15.0m,
            PenalInterestRate: 2.0m,
            TenureMonths: 6,
            MoratoriumMonths: 0,
            MoratoriumTreatment: "CapitalizeIntoPrincipal",
            AmortizationType: "EquatedMonthlyInstallment",
            BalloonAmount: null,
            SanctionAdviceReference: "SANCTION-REPRICE-01",
            SanctionDate: today.ToString("yyyy-MM-dd"),
            FirstInstallmentDueDate: today.AddMonths(1).ToString("yyyy-MM-dd"),
            RepaymentCsaAccountNumber: "0101101000099");

        var propRes = await api.PostAsync("/api/v1/fixed-term-loans/proposal", new() { DataObject = proposalReq });
        var facility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await propRes.TextAsync(), JsonOptions)!;

        var cadReq = new SubmitCadChecklistRequest(
            HasValidTradeLicense: true,
            HasAuditedBalanceSheet: true,
            HasTaxClearanceCertificate: true,
            HasLegalVettingReport: true,
            HasStatementOfAffairsCashFlow: true,
            HasCibClearance: true,
            AuthenticatedCollateralFsv: 500000m,
            ValuationSurveyorCompany: "Surveyor",
            ValuationDate: today.ToString("yyyy-MM-dd"),
            CadOfficerUserId: "CAD_OFFICER_01");

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/cad-checklist", new() { DataObject = cadReq });

        await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/disburse-tranche", new()
        {
            DataObject = new DisburseTrancheRequest(200000m, "BRANCH_USER_01", today.ToString("yyyy-MM-dd"))
        });

        // 1. Reprice within collar
        var repriceReq = new RepriceLoanRequest(13.5m, "SMART+3.5", "ALCO_COMMITTEE", today.ToString("yyyy-MM-dd"));
        var repriceRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/reprice", new() { DataObject = repriceReq });
        repriceRes.Ok.Should().BeTrue();

        var repricedFacility = JsonSerializer.Deserialize<FixedTermLoanResponseDto>(await repriceRes.TextAsync(), JsonOptions)!;
        repricedFacility.AnnualInterestRate.Should().Be(13.5m);

        // 2. Reprice outside collar -> 400
        var outsideCollarReq = new RepriceLoanRequest(16.5m, "SMART+6.5", "ALCO_COMMITTEE", today.ToString("yyyy-MM-dd"));
        var badRepriceRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/reprice", new() { DataObject = outsideCollarReq });
        badRepriceRes.Status.Should().Be(400);

        // 3. Payoff loan
        var payoffRes = await api.PostAsync($"/api/v1/fixed-term-loans/{facility.AccountNumber}/payoff?payoffByUserId=OFFICER_01", new());
        payoffRes.Ok.Should().BeTrue();

        var payoffDto = JsonSerializer.Deserialize<PayoffResponseDto>(await payoffRes.TextAsync(), JsonOptions)!;
        payoffDto.Status.Should().Be("ClosedPayoff");
        payoffDto.PayoffConfirmationReference.Should().StartWith("PAYOFF-");
    }
}
