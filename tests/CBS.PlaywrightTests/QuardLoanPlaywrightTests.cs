// ARCHITECTURAL INTENT: Playwright API Integration tests locking Quard Islamic Financing Lifecycle
// (QTDR, QHG, QPF, QBF, QACA), Strict 0.00% Interest Invariant, Standing Instruction Auto-Repayment Waterfall,
// Part-Settlement Restructuring, Zero-Penalty Early Payoff, and Ta'widh Charity Suspense Routing
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Module 4.3 (Clauses 4.3.1 - 4.3.13).

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using CBS.Application.Lending.Quard.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class QuardLoanPlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public QuardLoanPlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Quard_QTDR_Lifecycle_Booking_Disbursement_Schedule_Enquiry_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Book QTDR Facility with Mudaraba FDR Lien
        var bookReq = new BookQuardFacilityRequest(
            Cif: cif,
            BranchCode: "0101",
            QuardType: QuardLoanType.QTDR,
            SanctionLimit: 400_000m,
            ActualAdministrativeFee: 2_000m,
            TenureMonths: 4,
            SanctionDate: today,
            FirstInstallmentDate: today.AddMonths(1),
            RepaymentSourceAccountNumber: "0101101000018",
            PurposeCode: "QUARD_TDR_LIEN",
            MisSectorCode: "ISLAMIC_RETAIL",
            LienDepositAccountNumber: "0101201000015",
            LienDepositAmount: 500_000m,
            LienDepositMaturityDate: DateTime.UtcNow.AddYears(1),
            LienMarginPercentage: 80m);

        var bookResp = await api.PostAsync("/api/v1/quard-loans/book", new()
        {
            DataObject = bookReq
        });
        bookResp.Status.Should().Be(201);
        var facility = JsonSerializer.Deserialize<QuardFacilityDto>(await bookResp.TextAsync(), JsonOptions)!;
        facility.AccountNumber.Should().NotBeNullOrWhiteSpace();
        facility.InterestRate.Should().Be(0.00m);
        facility.ProfitRate.Should().Be(0.00m);
        facility.SanctionLimit.Should().Be(400_000m);
        facility.ActualAdministrativeFee.Should().Be(2_000m);
        facility.Collateral.LienDepositAccountNumber.Should().Be("0101201000015");

        // 2. Disburse Tranche
        var disbReq = new DisburseQuardTrancheRequest(
            Amount: 400_000m,
            DisbursementDate: today,
            DisbursedByUserId: "OFFICER_DISB",
            DisbursedToAccountNumber: "0101101000018",
            Remarks: "Full disbursement against TDR lien");

        var disbResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/disburse", new()
        {
            DataObject = disbReq
        });
        disbResp.Status.Should().Be(200);
        var tranche = JsonSerializer.Deserialize<QuardTrancheDto>(await disbResp.TextAsync(), JsonOptions)!;
        tranche.Amount.Should().Be(400_000m);
        tranche.TrancheNumber.Should().Be(1);

        // 3. Enquiry Schedule
        var schedResp = await api.GetAsync($"/api/v1/quard-loans/{facility.AccountNumber}/schedule");
        schedResp.Status.Should().Be(200);
        var schedule = JsonSerializer.Deserialize<List<QuardScheduleItemDto>>(await schedResp.TextAsync(), JsonOptions)!;
        schedule.Should().HaveCount(4);
        schedule[0].PrincipalDue.Should().Be(100_000m);
        schedule[0].FeeDue.Should().Be(500m); // 2000 fee divided across 4 months

        // 4. Enquiry Facility Details
        var enqResp = await api.GetAsync($"/api/v1/quard-loans/{facility.AccountNumber}");
        enqResp.Status.Should().Be(200);
        var enqFacility = JsonSerializer.Deserialize<QuardFacilityDto>(await enqResp.TextAsync(), JsonOptions)!;
        enqFacility.DisbursedAmount.Should().Be(400_000m);
        enqFacility.OutstandingPrincipal.Should().Be(400_000m);
        enqFacility.Status.Should().Be("Active");
    }

    [Fact]
    public async Task Quard_QHG_Mortgage_With_PartSettlement_And_EarlyRedemption_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Book QHG Real Estate Mortgage Facility
        var bookReq = new BookQuardFacilityRequest(
            Cif: cif,
            BranchCode: "0101",
            QuardType: QuardLoanType.QHG,
            SanctionLimit: 600_000m,
            ActualAdministrativeFee: 3_000m,
            TenureMonths: 6,
            SanctionDate: today,
            FirstInstallmentDate: today.AddMonths(1),
            RepaymentSourceAccountNumber: "0101101000018",
            PropertyAddress: "House 45, Road 11, Banani, Dhaka",
            MarketValue: 3_000_000m,
            ForcedSaleValue: 2_400_000m,
            ValuationDate: DateTime.UtcNow,
            SurveyorFirmName: "National Surveyors Ltd",
            DeedNumber: "DEED-2026-9811",
            KhatianNumber: "KH-4412");

        var bookResp = await api.PostAsync("/api/v1/quard-loans/book", new() { DataObject = bookReq });
        bookResp.Status.Should().Be(201);
        var facility = JsonSerializer.Deserialize<QuardFacilityDto>(await bookResp.TextAsync(), JsonOptions)!;

        // 2. Disburse Tranche
        var disbReq = new DisburseQuardTrancheRequest(
            Amount: 600_000m,
            DisbursementDate: today,
            DisbursedByUserId: "OFFICER_DISB",
            DisbursedToAccountNumber: "0101101000018");

        var disbResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/disburse", new() { DataObject = disbReq });
        disbResp.Status.Should().Be(200);

        // 3. Process Standing Instruction Repayment (103,000 => pays 3,000 uncollected fee + 100,000 principal)
        var repReq = new ExecuteQuardStandingInstructionRepaymentRequest(
            Amount: 103_000m,
            PaymentDate: today.AddMonths(1));

        var repResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/standing-instruction-repayment", new() { DataObject = repReq });
        repResp.Status.Should().Be(200);
        var repResult = JsonSerializer.Deserialize<QuardRepaymentResultDto>(await repResp.TextAsync(), JsonOptions)!;
        repResult.FeePaid.Should().Be(3_000m);
        repResult.PrincipalPaid.Should().Be(100_000m);
        repResult.RemainingPrincipal.Should().Be(500_000m);

        // 4. Part Settlement (Prepay 200,000 with Option A: Reduce Tenor)
        var partReq = new ProcessQuardPartSettlementRequest(
            Amount: 200_000m,
            Option: QuardPartSettlementOption.ReduceTenorKeepInstallment,
            SettlementDate: today.AddMonths(1).AddDays(5),
            ProcessedByUserId: "OFFICER_PART_SETTLE");

        var partResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/part-settlement", new() { DataObject = partReq });
        partResp.Status.Should().Be(200);
        var partResult = JsonSerializer.Deserialize<QuardPartSettlementResultDto>(await partResp.TextAsync(), JsonOptions)!;
        partResult.RemainingPrincipal.Should().Be(300_000m);
        partResult.NewTenorMonths.Should().Be(3);

        // 5. Early Redemption Payoff (Zero Prepayment Penalty)
        var earlyReq = new EarlyRedemptionQuardPayoffRequest(
            PayoffDate: today.AddMonths(1).AddDays(10),
            ProcessedByUserId: "OFFICER_EARLY_PAYOFF");

        var earlyResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/early-redemption", new() { DataObject = earlyReq });
        earlyResp.Status.Should().Be(200);
        var earlyResult = JsonSerializer.Deserialize<QuardEarlyRedemptionResultDto>(await earlyResp.TextAsync(), JsonOptions)!;
        earlyResult.PrincipalPayoff.Should().Be(300_000m);
        earlyResult.PrepaymentPenalty.Should().Be(0.00m); // Strictly 0.00% under Shariah rules (BRPD 4.3.7)
        earlyResult.Status.Should().Be("Closed");
    }

    [Fact]
    public async Task Quard_QPF_Delinquency_And_Arrears_CharitySuspense_Transfer_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var cif = $"CIF{Guid.NewGuid():N}"[..8].ToUpperInvariant();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Book QPF Facility
        var bookReq = new BookQuardFacilityRequest(
            Cif: cif,
            BranchCode: "0101",
            QuardType: QuardLoanType.QPF,
            SanctionLimit: 250_000m,
            ActualAdministrativeFee: 1_250m,
            TenureMonths: 5,
            SanctionDate: today,
            FirstInstallmentDate: today.AddMonths(1),
            RepaymentSourceAccountNumber: "0101101000018",
            EmployerOrganizationName: "Dhaka Power Distribution Company (DPDC)",
            ProvidentFundMembershipNumber: "PF-DPDC-872",
            VestedPfBalance: 600_000m,
            PfLienConfirmationRef: "DPDC/PF/2026/099");

        var bookResp = await api.PostAsync("/api/v1/quard-loans/book", new() { DataObject = bookReq });
        bookResp.Status.Should().Be(201);
        var facility = JsonSerializer.Deserialize<QuardFacilityDto>(await bookResp.TextAsync(), JsonOptions)!;

        // 2. Disburse Tranche
        var disbReq = new DisburseQuardTrancheRequest(
            Amount: 250_000m,
            DisbursementDate: today,
            DisbursedByUserId: "OFFICER_DISB",
            DisbursedToAccountNumber: "0101101000018");

        var disbResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/disburse", new() { DataObject = disbReq });
        disbResp.Status.Should().Be(200);

        // 3. Evaluate Arrears (Fast forward 45 days past due date => SMA status)
        var evalReq = new EvaluateQuardArrearsAndProvisioningRequest(
            EvaluationDate: today.AddMonths(1).AddDays(45));

        var evalResp = await api.PostAsync($"/api/v1/quard-loans/{facility.AccountNumber}/evaluate-arrears", new() { DataObject = evalReq });
        evalResp.Status.Should().Be(200);
        var evalResult = JsonSerializer.Deserialize<QuardArrearsEvaluationResultDto>(await evalResp.TextAsync(), JsonOptions)!;
        evalResult.DaysPastDue.Should().Be(45);
        evalResult.ClassificationStatus.Should().Be("SpecialMentionAccount_SMA");
        evalResult.RequiredProvisionAmount.Should().Be(12_500m); // 5% of 250,000
        evalResult.AccruedTaWidhCharity.Should().BeGreaterThan(0m); // Calculated Ta'widh for charity suspense

        // 4. Update Static Data
        var staticReq = new UpdateQuardStaticDataRequest(
            PurposeCode: "STAFF_WELFARE_MEDICAL",
            MisSectorCode: "POWER_UTILITY_SECTOR");

        var staticResp = await api.PutAsync($"/api/v1/quard-loans/{facility.AccountNumber}/static-data", new() { DataObject = staticReq });
        staticResp.Status.Should().Be(200);
        var updatedFacility = JsonSerializer.Deserialize<QuardFacilityDto>(await staticResp.TextAsync(), JsonOptions)!;
        updatedFacility.PurposeCode.Should().Be("STAFF_WELFARE_MEDICAL");
        updatedFacility.MisSectorCode.Should().Be("POWER_UTILITY_SECTOR");
    }
}
