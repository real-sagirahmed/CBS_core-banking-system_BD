using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

// ARCHITECTURAL INTENT:
// Unit test suite for Module 5.5 (Back-to-Back LC) & Module 5.6 (Master LC/Contract)
// locking regulatory domain invariants under Bangladesh Bank BRPD Circular No. 12 (13 May 2024),
// Clauses 5.0, 5.5.1-i through 5.5.1-xxxviii, and 5.6.1-i through 5.6.1-xi.
public class BackToBackAndMasterLcUnitTests
{
    private readonly Currency _usd = Currency.Create("USD", "USD", "$");

    private MasterExportLc CreateActiveMasterLc(string lcNumber = "MLC-2026-001", decimal amount = 1_000_000m, decimal valueAdditionPct = 25m)
    {
        var mlc = new MasterExportLc(
            masterLcNumber: lcNumber,
            contractType: MasterContractType.ExportLetterOfCredit,
            exporterCif: new CifNumber("CIF888111"),
            issuingBankBic: "HSBCBDDH",
            issuingBankName: "HSBC London",
            buyerName: "Global Garments Buyer",
            buyerCountry: "GB",
            totalAmount: new Money(amount, _usd),
            valueAdditionPercentage: valueAdditionPct,
            issueDate: new DateOnly(2026, 1, 1),
            expiryDate: new DateOnly(2026, 9, 30),
            latestShipmentDate: new DateOnly(2026, 8, 31),
            branchCode: "0101",
            makerUserId: "MAKER01");
        mlc.Authorize("CHECKER01");
        return mlc;
    }

    private BackToBackLc CreateSampleB2b(
        string b2bNumber = "B2B-2026-001",
        string masterNumber = "MLC-2026-001",
        B2bTenorType tenorType = B2bTenorType.Usance,
        int usanceDays = 90,
        int draftBillTenorDays = 90,
        decimal amount = 200_000m,
        decimal? facilityLimit = 500_000m,
        string country = "CN",
        B2bChargeTier chargeTier = B2bChargeTier.Standard,
        bool requiresPsi = false,
        string? psiCompany = null)
    {
        return BackToBackLc.CreateAndIssue(
            b2bLcNumber: b2bNumber,
            masterLcNumber: masterNumber,
            isLocalBackToBack: false,
            proformaInvoiceNumber: "PI-CN-2026-01",
            proformaInvoiceDate: new DateOnly(2026, 1, 10),
            merchantInvoiceNumber: "MI-2026-01",
            buyerSellerInfo: "Supplier Corp / Exporter Ltd",
            supplierBeneficiaryName: "Shanghai Textiles Co",
            supplierBeneficiaryCountry: country,
            advisingBankBic: "BKCHCNBJ",
            advisingBankName: "Bank of China",
            adviseThroughBankBic: "ICBKCNBJ",
            lcafNumber: "LCAF-0101-2026-001",
            impFormNumber: "IMP-2026-001",
            insuranceCoverNoteNumber: "INS-COV-001",
            insuranceCompanyName: "Sadharan Bima",
            requiresPsi: requiresPsi,
            psiCompanyName: psiCompany,
            portOfLoading: "SHANGHAI",
            portOfDischarge: "CHATTOGRAM",
            partialShipmentAllowed: true,
            transshipmentAllowed: false,
            incoterm: Incoterm.CFR,
            confirmationInstruction: "WITHOUT",
            paymentInstruction: tenorType == B2bTenorType.Sight ? "AT SIGHT" : $"AT {usanceDays} DAYS DA",
            tenorType: tenorType,
            usanceDays: usanceDays,
            draftBillTenorDays: draftBillTenorDays,
            tolerancePercentage: 5m,
            amount: new Money(amount, _usd),
            cashMarginAmount: new Money(20_000m, _usd),
            customerFacilityLimit: facilityLimit,
            chargeTier: chargeTier,
            serviceBuyingCommissionAmount: 0m,
            discountClause: null,
            bbApprovalReference: null,
            issueDate: new DateOnly(2026, 1, 15),
            shipmentDate: new DateOnly(2026, 5, 1),
            expiryDate: new DateOnly(2026, 5, 25),
            goodsDescription: "100% Combed Cotton Yarn",
            hsCode: "5205.12",
            standardClausesText: "[DOC-ORIGIN] Certificate of Origin",
            specialInstructions: "Notify exporter upon arrival.",
            operativeAccountNumber: "0101123456789",
            branchCode: "0101",
            makerUserId: "MAKER01");
    }

    [Fact]
    public void CreateAndIssue_SightTenorWithNonZeroUsanceDays_ThrowsInvariantViolation()
    {
        var act = () => CreateSampleB2b(tenorType: B2bTenorType.Sight, usanceDays: 60, draftBillTenorDays: 60);

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("SightLcTenorSuppressionInvariant");
    }

    [Fact]
    public void CreateAndIssue_UsanceTenorWithZeroUsanceDays_ThrowsInvariantViolation()
    {
        var act = () => CreateSampleB2b(tenorType: B2bTenorType.Usance, usanceDays: 0, draftBillTenorDays: 0);

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("UsanceLcTenorRequiredInvariant");
    }

    [Fact]
    public void CreateAndIssue_HighRiskCountry_ThrowsAmlInvariantViolation()
    {
        var act = () => CreateSampleB2b(country: "KP");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("HighRiskCountryAmlBlockInvariant");
    }

    [Fact]
    public void CreateAndIssue_ExceedingCustomerFacilityLimit_ThrowsInvariantViolation()
    {
        var act = () => CreateSampleB2b(amount: 600_000m, facilityLimit: 500_000m);

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("CustomerB2bFacilityLimitExceededInvariant");
    }

    [Fact]
    public void CreateAndIssue_RequiresPsiWithoutCompany_ThrowsInvariantViolation()
    {
        var act = () => CreateSampleB2b(requiresPsi: true, psiCompany: null);

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("MissingPsiCompanyInvariant");
    }

    [Fact]
    public void CreateAndIssue_PreferentialVsStandardChargeTier_ComputesDifferentCommissions()
    {
        var std = CreateSampleB2b(b2bNumber: "B2B-STD", amount: 1_000_000m, facilityLimit: 2_000_000m, chargeTier: B2bChargeTier.Standard);
        var pref = CreateSampleB2b(b2bNumber: "B2B-PREF", amount: 1_000_000m, facilityLimit: 2_000_000m, chargeTier: B2bChargeTier.Preferential);

        std.CommissionAmount.Should().Be(2500m); // 0.25%
        pref.CommissionAmount.Should().Be(1500m); // 0.15%
        std.VatAmount.Should().Be(375m); // 15% VAT
        pref.VatAmount.Should().Be(225m);
    }

    [Fact]
    public void CreateAndIssue_GeneratesSwiftMt700WithClausesAndMasterReference()
    {
        var b2b = CreateSampleB2b();

        b2b.SwiftMt700Text.Should().NotBeNullOrWhiteSpace();
        b2b.SwiftMt700Text.Should().Contain(":20:B2B-2026-001");
        b2b.SwiftMt700Text.Should().Contain(":42C:90 DAYS");
        b2b.SwiftMt700Text.Should().Contain("MASTER LC MLC-2026-001");
        b2b.SwiftMt700Text.Should().Contain("[DOC-ORIGIN]");
    }

    [Fact]
    public void RegisterDocumentReceipt_Usance90Days_CalculatesExactMaturityDateAndDiscrepancy()
    {
        var b2b = CreateSampleB2b(tenorType: B2bTenorType.Usance, usanceDays: 90);
        var receivedDate = new DateOnly(2026, 3, 1);
        var acceptanceDate = new DateOnly(2026, 3, 5);

        var receipt = b2b.RegisterDocumentReceipt(
            documentRefNumber: "DOC-IMP-7788",
            documentReceivedDate: receivedDate,
            acceptanceDate: acceptanceDate,
            billAmount: 100_000m,
            isDiscrepant: true,
            discrepancyDetails: "Late shipment by 2 days",
            remarks: "Awaiting importer waiver",
            officerUserId: "TRADE_OFF_01");

        receipt.MaturityDate.Should().Be(acceptanceDate.AddDays(90));
        receipt.Status.Should().Be(B2bDocumentStatus.Discrepant);
        b2b.Status.Should().Be(BackToBackLcStatus.DocumentsReceived);
        b2b.HistoryEntries.Should().Contain(h => h.EventType == "DOC_RECEIVED_DISCREPANT");
    }

    [Fact]
    public void TagShippingGuarantee_And_AddHistoryRemark_AppendsAuditEntries()
    {
        var b2b = CreateSampleB2b();
        b2b.TagShippingGuarantee("SG-2026-5501", "Original BL delayed at port", "TRADE_OFF_01");
        b2b.AddHistoryRemark("Importer waived discrepancy", "Release documents against LTR", "TRADE_MGR_02");

        b2b.HistoryEntries.Should().Contain(h => h.EventType == "SG_TAGGED_NOTIFICATION" && h.LinkedSgNumber == "SG-2026-5501");
        b2b.SpecialInstructions.Should().Be("Release documents against LTR");
    }

    [Fact]
    public void MasterExportLc_AmendAmountBelowTotalFinancingLimit_ThrowsInvariantViolation()
    {
        // Master = 1,000,000 USD, 25% Value Addition -> Max BTB = 750,000
        // Allocate 400,000 BTB + 450,000 Packing Credit = 850,000 total financing
        var mlc = CreateActiveMasterLc(amount: 1_000_000m, valueAdditionPct: 25m);
        mlc.AllocateB2bLimit(new Money(400_000m, _usd), new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 1), new DateOnly(2026, 2, 1));
        mlc.AllocatePackingCreditLimit(new Money(450_000m, _usd));

        // Decrease Master to 800,000 -> New BTB ceiling = 600,000 (400k OK), BUT total financing = 850k > 800k!
        var act = () => mlc.AmendAmount(new Money(800_000m, _usd), "MAKER01", "CHECKER01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("MasterLcTotalFinancingLimitInvariant");
    }

    [Fact]
    public void MasterExportLc_CloseWithActivePackingCredit_ThrowsInvariantViolation()
    {
        var mlc = CreateActiveMasterLc();
        mlc.AllocatePackingCreditLimit(new Money(100_000m, _usd));

        var act = () => mlc.Close("MAKER01", "CHECKER01");

        act.Should().Throw<InvariantViolationException>()
            .Which.InvariantName.Should().Be("MasterLcCannotCloseWithActivePackingCreditInvariant");
    }

    [Fact]
    public void MasterExportLc_ReplaceWithRlc_TransfersB2bAndPackingCreditObligations()
    {
        var oldMlc = CreateActiveMasterLc("MLC-OLD-001", 1_000_000m, 25m);
        oldMlc.AllocateB2bLimit(new Money(300_000m, _usd), new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 1), new DateOnly(2026, 2, 1));
        oldMlc.AllocatePackingCreditLimit(new Money(200_000m, _usd));

        var newRlc = CreateActiveMasterLc("RLC-NEW-002", 1_200_000m, 25m);

        var (b2b, pc) = oldMlc.MarkReplacedByRlc(newRlc.Id, "MAKER01", "CHECKER01");
        newRlc.ReceiveReplacedObligations(b2b, pc);

        oldMlc.Status.Should().Be(MasterLcStatus.Replaced);
        oldMlc.ReplacedContractRef.Should().Be("RLC-NEW-002");
        oldMlc.CumulativeB2bAllocatedAmount.Amount.Should().Be(0m);
        oldMlc.CumulativePackingCreditAllocatedAmount.Amount.Should().Be(0m);

        newRlc.CumulativeB2bAllocatedAmount.Amount.Should().Be(300_000m);
        newRlc.CumulativePackingCreditAllocatedAmount.Amount.Should().Be(200_000m);
    }

    [Fact]
    public void RetireOrCancelB2b_SetsClosedStatusAndRecordsHistory()
    {
        var b2b = CreateSampleB2b();
        b2b.RetireOrCancel(isCancellation: false, reason: "Retired from export proceeds", officerUserId: "OFFICER01", closureVoucherNumber: "VCH-CLS-01");

        b2b.Status.Should().Be(BackToBackLcStatus.Retired);
        b2b.ClosureVoucherNumber.Should().Be("VCH-CLS-01");
        b2b.HistoryEntries.Should().Contain(h => h.EventType == "BTB_RETIRED");
    }

    [Fact]
    public void ReassignMasterLc_UpdatesMasterReferenceAndLogsTransfer()
    {
        var b2b = CreateSampleB2b(masterNumber: "MLC-OLD-001");
        b2b.ReassignMasterLc("RLC-NEW-002", "CHECKER01");

        b2b.MasterLcNumber.Should().Be("RLC-NEW-002");
        b2b.HistoryEntries.Should().Contain(h => h.EventType == "MLC_TO_RLC_REASSIGNED");
    }
}
