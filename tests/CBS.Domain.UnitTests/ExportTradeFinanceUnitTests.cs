using CBS.Domain.Enums;
using CBS.Domain.Exceptions;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

// ARCHITECTURAL INTENT:
// Unit test suite for Module 5.2 (Export Operations Engine) locking domain invariants for:
// Export LC advice, ERC/Trade License validation, Back-to-Back lien, 3-Phase EXP Subsystem,
// Pre-Shipment Packing Credit, Export Bills FDBP/FDBC/IDBP, 7-Tier Proceeds Realization,
// and statutory 6-month Cash Subsidy claim window under Bangladesh Bank BRPD Circular 12.
public class ExportTradeFinanceUnitTests
{
    private readonly Currency _usd = Currency.Create("USD", "USD", "$");
    private readonly Currency _bdt = Currency.Create("BDT", "BDT", "Tk");

    private MasterExportLc CreateSampleMasterLc(
        string lcNumber = "MLC-2026-EXP-001",
        decimal totalAmount = 500000m,
        decimal valueAddition = 25m)
    {
        var lc = new MasterExportLc(
            masterLcNumber: lcNumber,
            contractType: MasterContractType.ExportLetterOfCredit,
            exporterCif: new CifNumber("CIF0009988"),
            issuingBankBic: "BOTKJPJT",
            issuingBankName: "Bank of Tokyo-Mitsubishi UFJ",
            buyerName: "Tokyo Fashion Imports Co.",
            buyerCountry: "JAPAN",
            totalAmount: new Money(totalAmount, _usd),
            valueAdditionPercentage: valueAddition,
            issueDate: new DateOnly(2026, 1, 1),
            expiryDate: new DateOnly(2026, 9, 30),
            latestShipmentDate: new DateOnly(2026, 8, 31),
            branchCode: "0101",
            makerUserId: "MAKER_EXP_01");

        lc.Authorize("CHECKER_EXP_02");
        return lc;
    }

    [Fact]
    public void ExportLc_AdvisingWithValidErcAndTradeLicense_SetsDetailsAndJobNumber()
    {
        var lc = CreateSampleMasterLc();

        lc.SetExportComplianceDetails(
            jobNumber: "JOB-0101-2026-0001",
            ercNumber: "ERC-EXP-889977",
            isErcValid: true,
            ercExpiryDate: new DateOnly(2026, 12, 31),
            tradeLicenseNumber: "TL-CTG-445566",
            isTradeLicenseValid: true,
            confirmationType: ExportConfirmationType.OpenConfirmed,
            confirmingBankBic: "S7BDBD2X",
            isTransferable: true,
            buyerCreditRating: "AAA",
            buyerRatingAgency: "Moody's");

        lc.JobNumber.Should().Be("JOB-0101-2026-0001");
        lc.ErcNumber.Should().Be("ERC-EXP-889977");
        lc.IsErcValid.Should().BeTrue();
        lc.ConfirmationType.Should().Be(ExportConfirmationType.OpenConfirmed);
        lc.IsTransferable.Should().BeTrue();
    }

    [Fact]
    public void ExportLc_AdvisingWithInvalidErc_ThrowsInvariantViolationException()
    {
        var lc = CreateSampleMasterLc();

        var act = () => lc.SetExportComplianceDetails(
            jobNumber: "JOB-0101-2026-0001",
            ercNumber: "ERC-EXPIRED-001",
            isErcValid: false, // Invalid ERC
            ercExpiryDate: new DateOnly(2025, 12, 31),
            tradeLicenseNumber: "TL-CTG-445566",
            isTradeLicenseValid: true,
            confirmationType: ExportConfirmationType.None,
            confirmingBankBic: null,
            isTransferable: false,
            buyerCreditRating: null,
            buyerRatingAgency: null);

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Exporter ERC is invalid or expired*");
    }

    [Fact]
    public void ExportLc_AdvisingWithInvalidTradeLicense_ThrowsInvariantViolationException()
    {
        var lc = CreateSampleMasterLc();

        var act = () => lc.SetExportComplianceDetails(
            jobNumber: "JOB-0101-2026-0001",
            ercNumber: "ERC-EXP-889977",
            isErcValid: true,
            ercExpiryDate: new DateOnly(2026, 12, 31),
            tradeLicenseNumber: "TL-EXPIRED-001",
            isTradeLicenseValid: false, // Invalid Trade License
            confirmationType: ExportConfirmationType.None,
            confirmingBankBic: null,
            isTransferable: false,
            buyerCreditRating: null,
            buyerRatingAgency: null);

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Exporter Trade License is invalid or expired*");
    }

    [Fact]
    public void ExportLc_MarkLienForBtb_SetsLienStatusAndJobNumber()
    {
        var lc = CreateSampleMasterLc();

        lc.MarkLienForBtb("JOB-0101-2026-0001");

        lc.LienStatus.Should().Be(ExportLienStatus.LienMarkedForBtb);
        lc.JobNumber.Should().Be("JOB-0101-2026-0001");
    }

    [Fact]
    public void ExportLc_AllocatePackingCreditLimit_WithinCeiling_Succeeds()
    {
        var lc = CreateSampleMasterLc("MLC-001", 500000m, 25m);
        // Allocate B2B limit of 200,000 USD
        lc.AllocateB2bLimit(new Money(200000m, _usd), new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 1), new DateOnly(2026, 2, 1));

        // Allocate PC of 150,000 USD (Total committed = 350k <= 500k)
        lc.AllocatePackingCreditLimit(new Money(150000m, _usd));

        lc.CumulativePackingCreditAllocatedAmount.Amount.Should().Be(150000m);

        // Release PC of 50,000 USD
        lc.ReleasePackingCreditLimit(new Money(50000m, _usd));
        lc.CumulativePackingCreditAllocatedAmount.Amount.Should().Be(100000m);
    }

    [Fact]
    public void ExportLc_AllocatePackingCreditLimit_ExceedingCeiling_ThrowsInvariantViolationException()
    {
        var lc = CreateSampleMasterLc("MLC-001", 500000m, 25m);
        // Allocate B2B limit of 350,000 USD
        lc.AllocateB2bLimit(new Money(350000m, _usd), new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 1), new DateOnly(2026, 2, 1));

        // Try allocating PC of 200,000 USD (350k + 200k = 550k > 500k ceiling)
        var act = () => lc.AllocatePackingCreditLimit(new Money(200000m, _usd));

        act.Should().Throw<InvariantViolationException>()
            .WithMessage("*Total committed obligations*exceeds Master LC limit*");
    }

    [Fact]
    public void ExpRegulatoryTracking_IssuePhase1_SetsCertifiedPhaseAnd120DayDeadline()
    {
        var invoiceAmount = new Money(120000m, _usd);
        var exp = ExpRegulatoryTracking.IssuePhase1Certify(
            expNumber: "EXP-0101-2026-0001",
            exportLcOrContractNumber: "MLC-2026-EXP-001",
            exporterCustomerId: Guid.NewGuid(),
            destinationCountry: "JAPAN",
            commodityDescription: "100% Cotton Woven Shirts",
            portOfShipment: "Chattogram",
            portOfDestination: "Kobe",
            unitOfMeasurement: "PCS",
            quantity: 24000m,
            invoiceAmount: invoiceAmount,
            certifierUserId: "OFFICER_EXP_01");

        exp.Phase.Should().Be(ExpPhase.Phase1_Certified);
        exp.CommodityDescription.Should().Be("100% Cotton Woven Shirts");
        exp.RealizedAmount.Amount.Should().Be(0m);
        exp.RealizationDeadlineDate.Should().Be(DateTime.UtcNow.Date.AddDays(120));
    }

    [Fact]
    public void ExpRegulatoryTracking_EndorseCustomsShippingPhase2_TransitionsFromPhase1_Succeeds()
    {
        var exp = ExpRegulatoryTracking.IssuePhase1Certify(
            expNumber: "EXP-0101-2026-0001",
            exportLcOrContractNumber: "MLC-2026-EXP-001",
            exporterCustomerId: Guid.NewGuid(),
            destinationCountry: "JAPAN",
            commodityDescription: "100% Cotton Woven Shirts",
            portOfShipment: "Chattogram",
            portOfDestination: "Kobe",
            unitOfMeasurement: "PCS",
            quantity: 24000m,
            invoiceAmount: new Money(120000m, _usd),
            certifierUserId: "OFFICER_EXP_01");

        var shippingDate = new DateTime(2026, 3, 1);
        exp.EndorseCustomsShippingPhase2(
            customsShippingBillNumber: "SB-CTG-2026-9901",
            customsEndorsementDate: shippingDate,
            billOfLadingOrAirwayNumber: "BL-MAERSK-88123",
            carrierVesselName: "M/V MAERSK DHAKA",
            shippedGrossInvoiceValue: new Money(120000m, _usd),
            endorserUserId: "CUSTOMS_OFFICER_02");

        exp.Phase.Should().Be(ExpPhase.Phase2_CustomsEndorsed);
        exp.CustomsShippingBillNumber.Should().Be("SB-CTG-2026-9901");
        exp.BillOfLadingOrAirwayNumber.Should().Be("BL-MAERSK-88123");
        exp.RealizationDeadlineDate.Should().Be(shippingDate.Date.AddDays(120));
    }

    [Fact]
    public void ExpRegulatoryTracking_EndorseCustomsShippingPhase2_WhenNotInPhase1_ThrowsInvalidOperationException()
    {
        var exp = ExpRegulatoryTracking.Register(
            expNumber: "EXP-01",
            exportLcOrContractNumber: "MLC-01",
            exporterCustomerId: Guid.NewGuid(),
            destinationCountry: "USA",
            invoiceAmount: new Money(50000m, _usd),
            shipmentDate: DateTime.UtcNow,
            makerUserId: "USER_01");
        // exp is already Phase 2

        var act = () => exp.EndorseCustomsShippingPhase2("SB-01", DateTime.UtcNow, "BL-01", "VESSEL", new Money(50000m, _usd), "USER_02");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot endorse customs shipping for EXP in phase*");
    }

    [Fact]
    public void ExpRegulatoryTracking_RecordProceedsRealizationPhase3_WhenNotInPhase2_ThrowsInvalidOperationException()
    {
        var exp = ExpRegulatoryTracking.IssuePhase1Certify(
            expNumber: "EXP-01",
            exportLcOrContractNumber: "MLC-01",
            exporterCustomerId: Guid.NewGuid(),
            destinationCountry: "USA",
            commodityDescription: "Garments",
            portOfShipment: "Chattogram",
            portOfDestination: "New York",
            unitOfMeasurement: "PCS",
            quantity: 5000m,
            invoiceAmount: new Money(50000m, _usd),
            certifierUserId: "USER_01");
        // exp is currently in Phase 1

        var act = () => exp.RecordProceedsRealizationPhase3(new Money(50000m, _usd), "PRC-2026-001");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot record proceeds realization for EXP in phase*Expected Phase2_CustomsEndorsed*");
    }

    [Fact]
    public void ExpRegulatoryTracking_EvaluateOverdue_After120Days_FlagsOverdueAndReportsToBb()
    {
        var shipmentDate = new DateTime(2026, 1, 1);
        var exp = ExpRegulatoryTracking.Register(
            expNumber: "EXP-001",
            exportLcOrContractNumber: "MLC-001",
            exporterCustomerId: Guid.NewGuid(),
            destinationCountry: "UK",
            invoiceAmount: new Money(80000m, _usd),
            shipmentDate: shipmentDate,
            makerUserId: "MAKER_01");

        // Act 1: 90 days - not overdue
        exp.EvaluateOverdueStatus(new DateTime(2026, 4, 1)).Should().BeFalse();
        exp.Status.Should().Be(ExpTrackingStatus.InTransit);

        // Act 2: 125 days - overdue!
        exp.EvaluateOverdueStatus(new DateTime(2026, 5, 6)).Should().BeTrue();
        exp.Status.Should().Be(ExpTrackingStatus.OverdueReportedToBangladeshBank);
        exp.ReportedToBangladeshBank.Should().BeTrue();
    }

    [Fact]
    public void ExportBill_LodgeAndNegotiateFdbp_CalculatesPurchaseAndMargin_TransitionsToNegotiated()
    {
        var billAmount = new Money(100000m, _usd);
        var bill = ExportBill.Lodge(
            billNumber: "FDBP-0101-2026-0001",
            billType: ExportBillType.FDBP,
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            exporterCustomerId: Guid.NewGuid(),
            exporterCif: "CIF0009988",
            billAmount: billAmount,
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-10),
            invoiceNumber: "INV-2026-009",
            invoiceDate: DateTime.UtcNow.AddDays(-12),
            airwayOrBlNumber: "BL-NYK-9988",
            carrierName: "NYK Line",
            vesselName: "M/V TOKYO EXPRESS",
            documentsCount: 6,
            tenorDays: 0, // Sight
            maturityDate: DateTime.UtcNow.AddDays(30),
            draweeBankBic: "BOTKJPJT",
            draweeBankName: "Bank of Tokyo-Mitsubishi UFJ",
            makerUserId: "MAKER_EXP_01");

        bill.Status.Should().Be(ExportBillStatus.Lodged);

        // Negotiate at 90% purchase, 10% haircut margin
        bill.NegotiateFdbp(90m, 10m, "MAKER_EXP_01");

        bill.Status.Should().Be(ExportBillStatus.Negotiated);
        bill.PurchaseAmount.Amount.Should().Be(90000m);
        bill.MarginHeld.Amount.Should().Be(10000m);
    }

    [Fact]
    public void ExportBill_DraweeAcceptanceAndDiscounting_TransitionsToDiscounted()
    {
        var billAmount = new Money(200000m, _usd);
        var bill = ExportBill.Lodge(
            billNumber: "FDBP-0101-2026-0002",
            billType: ExportBillType.FDBP,
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            exporterCustomerId: Guid.NewGuid(),
            exporterCif: "CIF0009988",
            billAmount: billAmount,
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-15),
            invoiceNumber: "INV-2026-010",
            invoiceDate: DateTime.UtcNow.AddDays(-16),
            airwayOrBlNumber: "BL-ONE-7766",
            carrierName: "Ocean Network Express",
            vesselName: "M/V ONE HARMONY",
            documentsCount: 6,
            tenorDays: 90, // 90 days Usance
            maturityDate: DateTime.UtcNow.AddDays(75),
            draweeBankBic: "BOTKJPJT",
            draweeBankName: "Bank of Tokyo-Mitsubishi UFJ",
            makerUserId: "MAKER_EXP_01");

        // Act 1: Record Drawee Acceptance
        bill.RecordDraweeAcceptance(DateTime.UtcNow);
        bill.Status.Should().Be(ExportBillStatus.AcceptedByDrawee);

        // Act 2: Discount post-acceptance at 6.5% annual rate
        bill.DiscountAfterAcceptance(6.5m, DateTime.UtcNow);
        bill.Status.Should().Be(ExportBillStatus.Discounted);
        bill.DiscountRateAnnual.Should().Be(6.5m);
    }

    [Fact]
    public void ExportBill_EvaluateOverdue_After120DaysFromShipment_FlagsOverdue()
    {
        var billAmount = new Money(50000m, _usd);
        var shipmentDate = new DateTime(2026, 1, 1);
        var bill = ExportBill.Lodge(
            billNumber: "FDBC-0101-2026-0003",
            billType: ExportBillType.FDBC,
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            exporterCustomerId: Guid.NewGuid(),
            exporterCif: "CIF0009988",
            billAmount: billAmount,
            shippedOnBoardDate: shipmentDate,
            invoiceNumber: "INV-2026-011",
            invoiceDate: shipmentDate.AddDays(-2),
            airwayOrBlNumber: "BL-KLINE-1122",
            carrierName: "K Line",
            vesselName: "M/V K EXPRESS",
            documentsCount: 5,
            tenorDays: 60,
            maturityDate: shipmentDate.AddDays(60),
            draweeBankBic: "BOTKJPJT",
            draweeBankName: "Bank of Tokyo-Mitsubishi UFJ",
            makerUserId: "MAKER_EXP_01");

        // At 100 days: Not overdue
        bill.EvaluateOverdue(new DateTime(2026, 4, 11)).Should().BeFalse();
        bill.Status.Should().Be(ExportBillStatus.Lodged);

        // At 125 days: Overdue!
        bill.EvaluateOverdue(new DateTime(2026, 5, 6)).Should().BeTrue();
        bill.Status.Should().Be(ExportBillStatus.Overdue);
    }

    [Fact]
    public void PackingCredit_BookAndDisburse_AccruesDailyInterest_AndLiquidatesFromProceeds()
    {
        var acc = AccountNumber.From("0101523000013");
        var sanctionLimit = new Money(100000m, _usd);
        var pc = PackingCreditFacility.Book(
            accountNumber: acc,
            branchCode: "0101",
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            exporterCif: "CIF0009988",
            exporterCustomerId: Guid.NewGuid(),
            sanctionLimit: sanctionLimit,
            interestRate: 7.00m,
            penalRate: 2.00m,
            bookingDate: new DateTime(2026, 1, 1),
            tenorDays: 90,
            makerUserId: "MAKER_EXP_01");

        pc.Authorize("CHECKER_EXP_02");
        pc.Status.Should().Be(PackingCreditStatus.Active);

        // Disburse 80,000 USD
        pc.Disburse(new Money(80000m, _usd));
        pc.OutstandingPrincipal.Amount.Should().Be(80000m);

        // Accrue interest for 30 days: 80,000 * 7% * (30/365) = ~460.27
        pc.AccrueDailyInterest(new DateTime(2026, 1, 31));
        pc.AccruedInterest.Amount.Should().BeGreaterThan(0m);

        // Liquidate debt from export proceeds: 80,000 principal + accrued interest
        var totalDebt = pc.OutstandingPrincipal + pc.AccruedInterest;
        var (pSettled, iSettled) = pc.LiquidateFromProceeds(totalDebt);

        pSettled.Amount.Should().Be(80000m);
        iSettled.Amount.Should().BeGreaterThan(0m);
        pc.OutstandingPrincipal.Amount.Should().Be(0m);
        pc.Status.Should().Be(PackingCreditStatus.FullySettled);
    }

    [Fact]
    public void PackingCredit_TenorExceeding180Days_ThrowsArgumentOutOfRangeException()
    {
        var acc = AccountNumber.From("0101523000013");
        var act = () => PackingCreditFacility.Book(
            accountNumber: acc,
            branchCode: "0101",
            masterLcNumber: "MLC-01",
            jobNumber: "JOB-01",
            expNumber: "EXP-01",
            exporterCif: "CIF01",
            exporterCustomerId: Guid.NewGuid(),
            sanctionLimit: new Money(100000m, _usd),
            interestRate: 7.00m,
            penalRate: 2.00m,
            bookingDate: DateTime.UtcNow,
            tenorDays: 200, // Exceeds statutory 180-day limit!
            makerUserId: "USER_01");

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*Packing Credit tenor cannot exceed 180 days*");
    }

    [Fact]
    public void ProceedsRealizationCertificate_Create_LocksCashSubsidyDeadlineAt180Days()
    {
        var issueDate = new DateTime(2026, 4, 1);
        var prc = ProceedsRealizationCertificate.Create(
            prcNumber: "PRC-2026-00001",
            issueDate: issueDate,
            exporterCif: "CIF0009988",
            exporterName: "Apex Garments Ltd.",
            ercNumber: "ERC-EXP-889977",
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            billNumber: "FDBP-0101-2026-0001",
            realizedForeignAmount: new Money(100000m, _usd),
            appliedExchangeRate: 110.50m,
            equivalentBdtAmount: new Money(11050000m, _bdt),
            foreignAgentCommissionBdt: 110500m,
            localAgentCommissionBdt: 55250m,
            btbSundryRetentionBdt: 2210000m,
            loanLiquidationBdt: 1105000m,
            aitTaxDeductedBdt: 110500m,
            netCreditedToErqFcAmount: new Money(15000m, _usd),
            netCreditedToCasaBdtAmount: new Money(5801250m, _bdt),
            issuerUserId: "OFFICER_EXP_01");

        prc.CashSubsidyEligibilityDeadline.Should().Be(issueDate.Date.AddDays(180));
        prc.IsCashSubsidyClaimed.Should().BeFalse();
        prc.TriplicateReportedToBangladeshBank.Should().BeTrue();
    }

    [Fact]
    public void ProceedsRealizationCertificate_ClaimCashSubsidy_After180Days_ThrowsInvalidOperationException()
    {
        var issueDate = new DateTime(2026, 1, 1);
        var prc = ProceedsRealizationCertificate.Create(
            prcNumber: "PRC-2026-00001",
            issueDate: issueDate,
            exporterCif: "CIF0009988",
            exporterName: "Apex Garments Ltd.",
            ercNumber: "ERC-EXP-889977",
            masterLcNumber: "MLC-2026-EXP-001",
            jobNumber: "JOB-0101-2026-0001",
            expNumber: "EXP-0101-2026-0001",
            billNumber: "FDBP-0101-2026-0001",
            realizedForeignAmount: new Money(100000m, _usd),
            appliedExchangeRate: 110.50m,
            equivalentBdtAmount: new Money(11050000m, _bdt),
            foreignAgentCommissionBdt: 0m,
            localAgentCommissionBdt: 0m,
            btbSundryRetentionBdt: 0m,
            loanLiquidationBdt: 0m,
            aitTaxDeductedBdt: 110500m,
            netCreditedToErqFcAmount: new Money(15000m, _usd),
            netCreditedToCasaBdtAmount: new Money(9282000m, _bdt),
            issuerUserId: "OFFICER_EXP_01");

        // Claim at 200 days (exceeds 180-day / 6-month statutory deadline)
        var claimDate = issueDate.AddDays(200);
        var act = () => prc.ClaimCashSubsidy(500000m, claimDate);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cash subsidy claim submitted on*exceeds the statutory 6-month deadline*");
    }
}
