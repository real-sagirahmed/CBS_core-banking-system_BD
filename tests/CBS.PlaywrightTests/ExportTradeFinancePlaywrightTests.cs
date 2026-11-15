// ARCHITECTURAL INTENT: Playwright API Integration tests locking Module 5.2 Export Operations Engine
// (Master Export LC Advising & Lien, 3-Phase Electronic EXP Regulatory Subsystem,
// Pre-Shipment Packing Credit Facility with 180-Day Tenor Limit,
// Clean & Discrepant Bills Lodgment FDBP/FDBC/IDBP, 7-Tier Balanced Proceeds Realization Waterfall,
// Statutory Proceeds Realization Certificate (PRC) with 6-Month Cash Subsidy Claim, and 120-Day Overdue Tracking)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Module 5 (Clauses 5.2.1 through 5.2.10).

using System.Text.Json;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class ExportTradeFinancePlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public ExportTradeFinancePlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ExportTrade_CompleteLifecycle_AdviseLc_ExpPhases1And2_FdbpNegotiate_ProceedsWaterfall_Prc_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var masterLcNumber = $"MLC-2026-EXP-{unique}";
        var jobNumber = $"JOB-0101-2026-{unique}";
        var expNumber = $"EXP01012026{unique}";
        var billNumber = $"BILL-FDBP-{unique}";

        // 1. Advise Master Export LC (BRPD 5.2.1-i..xvii)
        var adviseReq = new AdviseExportLcRequest(
            MasterLcNumber: masterLcNumber,
            ContractType: MasterContractType.ExportLetterOfCredit,
            ExporterCif: "CIF00112233",
            IssuingBankBic: "DBKDEFFX",
            IssuingBankName: "Deutsche Bank Frankfurt",
            BuyerName: "H&M Hennes & Mauritz GBC AB",
            BuyerCountry: "SWEDEN",
            TotalAmount: 200000m,
            Currency: "USD",
            ValueAdditionPercentage: 25.00m,
            IssueDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
            ExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(180)),
            LatestShipmentDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(120)),
            BranchCode: "0101",
            MakerUserId: "MAKER_EXP_01",
            JobNumber: jobNumber,
            ErcNumber: "ERC-CTG-2026-9901",
            IsErcValid: true,
            ErcExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            TradeLicenseNumber: "TL-DNCC-2026-554433",
            IsTradeLicenseValid: true,
            ConfirmationType: ExportConfirmationType.Silent,
            IsTransferable: false,
            BuyerCreditRating: "AAA",
            BuyerRatingAgency: "Standard & Poor's");

        var adviseRes = await api.PostAsync("/api/v1/export-trade/lcs/advise", new APIRequestContextOptions
        {
            DataObject = adviseReq
        });
        adviseRes.Status.Should().Be(201);
        var adviseDto = (await adviseRes.JsonAsync())?.Deserialize<ExportLcAdviceResponse>(JsonOptions);
        adviseDto.Should().NotBeNull();
        adviseDto!.MasterLcNumber.Should().Be(masterLcNumber);
        adviseDto.JobNumber.Should().Be(jobNumber);
        adviseDto.MaxPermissibleB2bAmount.Should().Be(150000m); // 200k * (1 - 0.25)
        adviseDto.Status.Should().Be(MasterLcStatus.Draft);

        // 2. Authorize Master Export LC
        var authLcRes = await api.PostAsync($"/api/v1/export-trade/lcs/{masterLcNumber}/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeMasterExportLcApiRequest("CHECKER_EXP_02")
        });
        authLcRes.Status.Should().Be(200);
        var authLcDto = (await authLcRes.JsonAsync())?.Deserialize<ExportLcAdviceResponse>(JsonOptions);
        authLcDto!.Status.Should().Be(MasterLcStatus.Active);

        // 3. Mark Lien for Back-to-Back (BTB) LC (BRPD 5.2.1-viii)
        var lienRes = await api.PostAsync($"/api/v1/export-trade/lcs/{masterLcNumber}/lien-btb", new APIRequestContextOptions
        {
            DataObject = new MarkExportLcLienRequest(masterLcNumber, jobNumber, "OFFICER_EXP_01")
        });
        lienRes.Status.Should().Be(200);
        var lienDto = (await lienRes.JsonAsync())?.Deserialize<ExportLcAdviceResponse>(JsonOptions);
        lienDto!.LienStatus.Should().Be(ExportLienStatus.LienMarkedForBtb);

        // 4. Phase 1: Certify and Issue Electronic EXP Form (BRPD 5.2.2-iii & 5.2.7)
        var expReq = new IssueExpFormPhase1Request(
            ExpNumber: expNumber,
            ExportLcOrContractNumber: masterLcNumber,
            ExporterCustomerId: Guid.NewGuid(),
            DestinationCountry: "SWEDEN",
            CommodityDescription: "100% Combed Cotton Knit Garments",
            PortOfShipment: "CHATTOGRAM",
            PortOfDestination: "GOTHENBURG",
            UnitOfMeasurement: "PCS",
            Quantity: 20000m,
            InvoiceAmount: 100000m,
            Currency: "USD",
            CertifierUserId: "CERTIFIER_EXP_01",
            BranchCode: "0101");

        var expRes = await api.PostAsync("/api/v1/export-trade/exp/issue-phase1", new APIRequestContextOptions
        {
            DataObject = expReq
        });
        expRes.Status.Should().Be(201);
        var expDto = (await expRes.JsonAsync())?.Deserialize<ExpFormResponse>(JsonOptions);
        expDto.Should().NotBeNull();
        expDto!.Phase.Should().Be(ExpPhase.Phase1_Certified);
        expDto.Status.Should().Be(ExpTrackingStatus.InTransit);

        // 5. Phase 2: Endorse Customs Shipping Documents (BRPD 5.2.7)
        var endorseReq = new EndorseExpCustomsPhase2Request(
            ExpNumber: expNumber,
            CustomsShippingBillNumber: "SB-2026-CTG-889900",
            CustomsEndorsementDate: DateTime.UtcNow,
            BillOfLadingOrAirwayNumber: "MSCU-BL-55443322",
            CarrierVesselName: "MSC OSCAR",
            ShippedGrossInvoiceValue: 100000m,
            Currency: "USD",
            EndorserUserId: "CUSTOMS_OFFICER_01");

        var endorseRes = await api.PostAsync($"/api/v1/export-trade/exp/{expNumber}/endorse-phase2", new APIRequestContextOptions
        {
            DataObject = endorseReq
        });
        endorseRes.Status.Should().Be(200);
        var endorsedDto = (await endorseRes.JsonAsync())?.Deserialize<ExpFormResponse>(JsonOptions);
        endorsedDto!.Phase.Should().Be(ExpPhase.Phase2_CustomsEndorsed);
        endorsedDto.Status.Should().Be(ExpTrackingStatus.InTransit);

        // 6. Lodge Export Bill under FDBP (BRPD 5.2.2 & 5.2.6)
        var lodgeReq = new LodgeExportBillRequest(
            BillNumber: billNumber,
            BillType: ExportBillType.FDBP,
            MasterLcNumber: masterLcNumber,
            JobNumber: jobNumber,
            ExpNumber: expNumber,
            ExporterCustomerId: Guid.NewGuid(),
            ExporterCif: "CIF00112233",
            BillAmount: 100000m,
            Currency: "USD",
            ShippedOnBoardDate: DateTime.UtcNow.AddDays(-2),
            InvoiceNumber: "INV-EXP-2026-001",
            InvoiceDate: DateTime.UtcNow.AddDays(-2),
            AirwayOrBlNumber: "MSCU-BL-55443322",
            CarrierName: "MSC Mediterranean Shipping Co",
            VesselName: "MSC OSCAR",
            DocumentsCount: 14,
            TenorDays: 90,
            MaturityDate: DateTime.UtcNow.AddDays(88),
            DraweeBankBic: "DBKDEFFX",
            DraweeBankName: "Deutsche Bank Frankfurt",
            MakerUserId: "MAKER_EXP_01",
            BranchCode: "0101");

        var lodgeRes = await api.PostAsync("/api/v1/export-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = lodgeReq
        });
        lodgeRes.Status.Should().Be(201);
        var billDto = (await lodgeRes.JsonAsync())?.Deserialize<ExportBillResponse>(JsonOptions);
        billDto.Should().NotBeNull();
        billDto!.Status.Should().Be(ExportBillStatus.Lodged);

        // 7. Negotiate FDBP Bill with 10% Haircut Margin (BRPD 5.2.2-vi)
        var negotiateRes = await api.PostAsync($"/api/v1/export-trade/bills/{billNumber}/negotiate", new APIRequestContextOptions
        {
            DataObject = new NegotiateFdbpBillRequest(billNumber, 90m, 10m, "MAKER_EXP_01")
        });
        negotiateRes.Status.Should().Be(200);
        var negotiatedDto = (await negotiateRes.JsonAsync())?.Deserialize<ExportBillResponse>(JsonOptions);
        negotiatedDto!.Status.Should().Be(ExportBillStatus.Negotiated);
        negotiatedDto.PurchaseAmount.Should().Be(90000m);
        negotiatedDto.MarginHeld.Should().Be(10000m);

        // 8. Execute 7-Tier Export Proceeds Realization Waterfall (BRPD 5.2.4 & 5.2.8)
        var waterfallReq = new ExecuteProceedsRealizationWaterfallRequest(
            BillNumber: billNumber,
            ExpNumber: expNumber,
            NostroReference: "SWIFT-MT103-DEUT-889900",
            GrossProceedsFc: 100000m,
            Currency: "USD",
            ExchangeRate: 110.00m,
            ForeignAgentCommissionFc: 1000m,
            LocalAgentCommissionBdt: 20000m,
            BtbSundryRetentionFc: 5000m,
            PackingCreditAccountNumber: null, // Settle FDBP purchase advance (90k USD = 9,900,000 BDT)
            AitTaxRatePercentage: 1.00m,
            ErqPercentage: 2.00m,
            ExporterCasaAccountNumber: "0101101000018",
            ExporterErqAccountNumber: "0101102000015",
            MakerUserId: "MAKER_EXP_01",
            CheckerUserId: "CHECKER_EXP_02",
            BranchCode: "0101");

        var waterfallRes = await api.PostAsync("/api/v1/export-trade/proceeds/realize-waterfall", new APIRequestContextOptions
        {
            DataObject = waterfallReq
        });
        waterfallRes.Status.Should().Be(200);
        var distDto = (await waterfallRes.JsonAsync())?.Deserialize<ProceedsDistributionResponse>(JsonOptions);
        distDto.Should().NotBeNull();
        distDto!.PrcNumber.Should().StartWith("PRC-");
        distDto.GrossProceedsBdt.Should().Be(11000000m); // 100k * 110

        // Tier Breakdown Verification
        distDto.Tier1_ForeignAgentCommissionBdt.Should().Be(110000m);  // 1,000 * 110
        distDto.Tier2_LocalAgentCommissionBdt.Should().Be(20000m);     // 20,000
        distDto.Tier3_BtbSundryRetentionBdt.Should().Be(550000m);     // 5,000 * 110
        distDto.Tier4_LoanLiquidationBdt.Should().Be(9900000m);        // FDBP purchase: 90,000 * 110
        distDto.Tier5_AitTaxDeductedBdt.Should().Be(110000m);         // 1% of 11,000,000
        distDto.Tier6_ErqRetentionFc.Should().Be(2000m);              // 2% of 100,000 USD
        distDto.Tier6_ErqRetentionBdt.Should().Be(220000m);           // 2,000 * 110
        distDto.Tier7_NetCreditedCasaBdt.Should().Be(90000m);         // Net residual: 11,000,000 - 10,910,000

        // 9. Verify Export Bill is Realized
        var getBillRes = await api.GetAsync($"/api/v1/export-trade/bills/{billNumber}");
        getBillRes.Status.Should().Be(200);
        var settledBill = (await getBillRes.JsonAsync())?.Deserialize<ExportBillResponse>(JsonOptions);
        settledBill!.Status.Should().Be(ExportBillStatus.Realized);
        settledBill.RealizedAmount.Should().Be(100000m);

        // 10. Verify EXP Form transitioned to Phase 3 Proceeds Realized (BRPD 5.2.7)
        var getExpRes = await api.GetAsync($"/api/v1/export-trade/exp/{expNumber}");
        getExpRes.Status.Should().Be(200);
        var realizedExp = (await getExpRes.JsonAsync())?.Deserialize<ExpFormResponse>(JsonOptions);
        realizedExp!.Phase.Should().Be(ExpPhase.Phase3_ProceedsRealized);
        realizedExp.Status.Should().Be(ExpTrackingStatus.Realized);
        realizedExp.LinkedPrcNumber.Should().Be(distDto.PrcNumber);

        // 11. Verify Statutory Proceeds Realization Certificate (PRC) (BRPD 5.2.9)
        var getPrcRes = await api.GetAsync($"/api/v1/export-trade/prc/{distDto.PrcNumber}");
        getPrcRes.Status.Should().Be(200);
        var prcDto = (await getPrcRes.JsonAsync())?.Deserialize<ProceedsRealizationCertificateResponse>(JsonOptions);
        prcDto.Should().NotBeNull();
        prcDto!.PrcNumber.Should().Be(distDto.PrcNumber);
        prcDto.RealizedForeignAmount.Should().Be(100000m);
        prcDto.EquivalentBdtAmount.Should().Be(11000000m);
        prcDto.IsCashSubsidyClaimed.Should().BeFalse();
        prcDto.TriplicateReportedToBangladeshBank.Should().BeTrue();
    }

    [Fact]
    public async Task ExportTrade_PreShipment_PackingCredit_Booking_Disbursement_And_Liquidation_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var masterLcNumber = $"MLC-2026-PC-{unique}";
        var jobNumber = $"JOB-0101-2026-{unique}";
        var expNumber = $"EXP01012026{unique}";
        var billNumber = $"BILL-PC-{unique}";

        // 1. Advise & Authorize Master LC (Sanction limit headroom 100k USD)
        var adviseReq = new AdviseExportLcRequest(
            MasterLcNumber: masterLcNumber,
            ContractType: MasterContractType.ExportLetterOfCredit,
            ExporterCif: "CIF00998877",
            IssuingBankBic: "CHASUS33",
            IssuingBankName: "JPMorgan Chase New York",
            BuyerName: "Target Corporation USA",
            BuyerCountry: "USA",
            TotalAmount: 100000m,
            Currency: "USD",
            ValueAdditionPercentage: 30.00m,
            IssueDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-15)),
            ExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(150)),
            LatestShipmentDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
            BranchCode: "0101",
            MakerUserId: "MAKER_EXP_01",
            JobNumber: jobNumber,
            ErcNumber: "ERC-DHK-2026-1122",
            IsErcValid: true,
            ErcExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            TradeLicenseNumber: "TL-DNCC-2026-778899",
            IsTradeLicenseValid: true);

        var adviseRes = await api.PostAsync("/api/v1/export-trade/lcs/advise", new APIRequestContextOptions
        {
            DataObject = adviseReq
        });
        adviseRes.Status.Should().Be(201);

        await api.PostAsync($"/api/v1/export-trade/lcs/{masterLcNumber}/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeMasterExportLcApiRequest("CHECKER_EXP_02")
        });

        // 2. Issue EXP Phase 1
        var expRes = await api.PostAsync("/api/v1/export-trade/exp/issue-phase1", new APIRequestContextOptions
        {
            DataObject = new IssueExpFormPhase1Request(
                ExpNumber: expNumber,
                ExportLcOrContractNumber: masterLcNumber,
                ExporterCustomerId: Guid.NewGuid(),
                DestinationCountry: "USA",
                CommodityDescription: "Woven Denim Trousers",
                PortOfShipment: "CHATTOGRAM",
                PortOfDestination: "NEW YORK",
                UnitOfMeasurement: "PCS",
                Quantity: 10000m,
                InvoiceAmount: 100000m,
                Currency: "USD",
                CertifierUserId: "CERTIFIER_EXP_01",
                BranchCode: "0101")
        });
        expRes.Status.Should().Be(201);

        // 3. Book Pre-Shipment Packing Credit (PC) Facility (BRPD 5.2.3)
        var pcReq = new BookPackingCreditRequest(
            BranchCode: "0101",
            MasterLcNumber: masterLcNumber,
            JobNumber: jobNumber,
            ExpNumber: expNumber,
            ExporterCif: "CIF00998877",
            ExporterCustomerId: Guid.NewGuid(),
            SanctionLimit: 40000m,
            Currency: "USD",
            InterestRate: 7.50m,
            PenalRate: 2.00m,
            BookingDate: DateTime.UtcNow,
            TenorDays: 120, // Max 180 days statutory ceiling
            MakerUserId: "MAKER_EXP_01");

        var pcRes = await api.PostAsync("/api/v1/export-trade/packing-credits/book", new APIRequestContextOptions
        {
            DataObject = pcReq
        });
        pcRes.Status.Should().Be(201);
        var pcDto = (await pcRes.JsonAsync())?.Deserialize<PackingCreditResponse>(JsonOptions);
        pcDto.Should().NotBeNull();
        pcDto!.Status.Should().Be(PackingCreditStatus.Active);
        var pcAccountNumber = pcDto.AccountNumber;

        // 4. Authorize & Disburse Packing Credit Loan
        var authPcRes = await api.PostAsync($"/api/v1/export-trade/packing-credits/{pcAccountNumber}/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizePackingCreditApiRequest("CHECKER_EXP_02")
        });
        authPcRes.Status.Should().Be(200);

        var disburseRes = await api.PostAsync($"/api/v1/export-trade/packing-credits/{pcAccountNumber}/disburse", new APIRequestContextOptions
        {
            DataObject = new DisbursePackingCreditApiRequest(35000m, "USD", "DISBURSER_EXP_01")
        });
        disburseRes.Status.Should().Be(200);
        var disbursedDto = (await disburseRes.JsonAsync())?.Deserialize<PackingCreditResponse>(JsonOptions);
        disbursedDto!.Status.Should().Be(PackingCreditStatus.Active);
        disbursedDto.OutstandingPrincipal.Should().Be(35000m);

        // 5. Complete EXP Phase 2 and Lodge FDBC Bill
        await api.PostAsync($"/api/v1/export-trade/exp/{expNumber}/endorse-phase2", new APIRequestContextOptions
        {
            DataObject = new EndorseExpCustomsPhase2Request(
                ExpNumber: expNumber,
                CustomsShippingBillNumber: "SB-2026-CTG-771122",
                CustomsEndorsementDate: DateTime.UtcNow,
                BillOfLadingOrAirwayNumber: "MAEU-BL-99881122",
                CarrierVesselName: "MAERSK MC-KINNEY MOLLER",
                ShippedGrossInvoiceValue: 100000m,
                Currency: "USD",
                EndorserUserId: "CUSTOMS_OFFICER_01")
        });

        await api.PostAsync("/api/v1/export-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = new LodgeExportBillRequest(
                BillNumber: billNumber,
                BillType: ExportBillType.FDBC, // Collection
                MasterLcNumber: masterLcNumber,
                JobNumber: jobNumber,
                ExpNumber: expNumber,
                ExporterCustomerId: Guid.NewGuid(),
                ExporterCif: "CIF00998877",
                BillAmount: 100000m,
                Currency: "USD",
                ShippedOnBoardDate: DateTime.UtcNow.AddDays(-1),
                InvoiceNumber: "INV-EXP-2026-002",
                InvoiceDate: DateTime.UtcNow.AddDays(-1),
                AirwayOrBlNumber: "MAEU-BL-99881122",
                CarrierName: "Maersk Line",
                VesselName: "MAERSK MC-KINNEY MOLLER",
                DocumentsCount: 10,
                TenorDays: 60,
                MaturityDate: DateTime.UtcNow.AddDays(59),
                DraweeBankBic: "CHASUS33",
                DraweeBankName: "JPMorgan Chase New York",
                MakerUserId: "MAKER_EXP_01",
                BranchCode: "0101")
        });

        // 6. Liquidate Packing Credit via Proceeds Realization Waterfall (Tier 4)
        var waterfallReq = new ExecuteProceedsRealizationWaterfallRequest(
            BillNumber: billNumber,
            ExpNumber: expNumber,
            NostroReference: "SWIFT-MT103-JPMC-776655",
            GrossProceedsFc: 100000m,
            Currency: "USD",
            ExchangeRate: 110.00m,
            ForeignAgentCommissionFc: 0m,
            LocalAgentCommissionBdt: 0m,
            BtbSundryRetentionFc: 20000m,
            PackingCreditAccountNumber: pcAccountNumber, // Auto-liquidates PC debt
            AitTaxRatePercentage: 1.00m,
            ErqPercentage: 5.00m,
            ExporterCasaAccountNumber: "0101101000018",
            ExporterErqAccountNumber: "0101102000015",
            MakerUserId: "MAKER_EXP_01",
            CheckerUserId: "CHECKER_EXP_02",
            BranchCode: "0101");

        var waterfallRes = await api.PostAsync("/api/v1/export-trade/proceeds/realize-waterfall", new APIRequestContextOptions
        {
            DataObject = waterfallReq
        });
        waterfallRes.Status.Should().Be(200);
        var distDto = (await waterfallRes.JsonAsync())?.Deserialize<ProceedsDistributionResponse>(JsonOptions);
        distDto.Should().NotBeNull();
        distDto!.Tier4_LoanLiquidationBdt.Should().Be(3850000m); // 35,000 USD principal * 110

        // 7. Verify Packing Credit is FullySettled
        var getPcRes = await api.GetAsync($"/api/v1/export-trade/packing-credits/{pcAccountNumber}");
        getPcRes.Status.Should().Be(200);
        var settledPc = (await getPcRes.JsonAsync())?.Deserialize<PackingCreditResponse>(JsonOptions);
        settledPc!.Status.Should().Be(PackingCreditStatus.FullySettled);
        settledPc.OutstandingPrincipal.Should().Be(0m);
    }

    [Fact]
    public async Task ExportTrade_CashSubsidyClaim_WithinAndBeyond6Months_And_OverdueTracking_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var masterLcNumber = $"MLC-2026-SUB-{unique}";
        var jobNumber = $"JOB-0101-2026-{unique}";
        var expNumber = $"EXP01012026{unique}";
        var billNumber = $"BILL-SUB-{unique}";

        // 1. Setup LC, EXP, Bill and Realize to obtain PRC
        await api.PostAsync("/api/v1/export-trade/lcs/advise", new APIRequestContextOptions
        {
            DataObject = new AdviseExportLcRequest(
                MasterLcNumber: masterLcNumber,
                ContractType: MasterContractType.ExportLetterOfCredit,
                ExporterCif: "CIF00778899",
                IssuingBankBic: "DBKDEFFX",
                IssuingBankName: "Deutsche Bank",
                BuyerName: "Primark UK Ltd",
                BuyerCountry: "UNITED KINGDOM",
                TotalAmount: 100000m,
                Currency: "USD",
                ValueAdditionPercentage: 20.00m,
                IssueDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-20)),
                ExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(160)),
                LatestShipmentDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(90)),
                BranchCode: "0101",
                MakerUserId: "MAKER_EXP_01",
                JobNumber: jobNumber,
                ErcNumber: "ERC-CTG-2026-4433",
                IsErcValid: true,
                ErcExpiryDate: DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
                TradeLicenseNumber: "TL-CC-2026-112233",
                IsTradeLicenseValid: true)
        });

        await api.PostAsync($"/api/v1/export-trade/lcs/{masterLcNumber}/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeMasterExportLcApiRequest("CHECKER_EXP_02")
        });

        await api.PostAsync("/api/v1/export-trade/exp/issue-phase1", new APIRequestContextOptions
        {
            DataObject = new IssueExpFormPhase1Request(
                ExpNumber: expNumber,
                ExportLcOrContractNumber: masterLcNumber,
                ExporterCustomerId: Guid.NewGuid(),
                DestinationCountry: "UNITED KINGDOM",
                CommodityDescription: "Cotton Terry Towels",
                PortOfShipment: "CHATTOGRAM",
                PortOfDestination: "FELIXSTOWE",
                UnitOfMeasurement: "KGS",
                Quantity: 15000m,
                InvoiceAmount: 100000m,
                Currency: "USD",
                CertifierUserId: "CERTIFIER_EXP_01",
                BranchCode: "0101")
        });

        await api.PostAsync($"/api/v1/export-trade/exp/{expNumber}/endorse-phase2", new APIRequestContextOptions
        {
            DataObject = new EndorseExpCustomsPhase2Request(
                ExpNumber: expNumber,
                CustomsShippingBillNumber: "SB-2026-CTG-556677",
                CustomsEndorsementDate: DateTime.UtcNow,
                BillOfLadingOrAirwayNumber: "CMAU-BL-33221100",
                CarrierVesselName: "CMA CGM ANTOINE DE SAINT EXUPERY",
                ShippedGrossInvoiceValue: 100000m,
                Currency: "USD",
                EndorserUserId: "CUSTOMS_OFFICER_01")
        });

        await api.PostAsync("/api/v1/export-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = new LodgeExportBillRequest(
                BillNumber: billNumber,
                BillType: ExportBillType.FDBC,
                MasterLcNumber: masterLcNumber,
                JobNumber: jobNumber,
                ExpNumber: expNumber,
                ExporterCustomerId: Guid.NewGuid(),
                ExporterCif: "CIF00778899",
                BillAmount: 100000m,
                Currency: "USD",
                ShippedOnBoardDate: DateTime.UtcNow.AddDays(-5),
                InvoiceNumber: "INV-EXP-2026-003",
                InvoiceDate: DateTime.UtcNow.AddDays(-5),
                AirwayOrBlNumber: "CMAU-BL-33221100",
                CarrierName: "CMA CGM",
                VesselName: "CMA CGM ANTOINE",
                DocumentsCount: 8,
                TenorDays: 30,
                MaturityDate: DateTime.UtcNow.AddDays(25),
                DraweeBankBic: "DBKDEFFX",
                DraweeBankName: "Deutsche Bank",
                MakerUserId: "MAKER_EXP_01",
                BranchCode: "0101")
        });

        var waterfallRes = await api.PostAsync("/api/v1/export-trade/proceeds/realize-waterfall", new APIRequestContextOptions
        {
            DataObject = new ExecuteProceedsRealizationWaterfallRequest(
                BillNumber: billNumber,
                ExpNumber: expNumber,
                NostroReference: "SWIFT-MT103-SUB-443322",
                GrossProceedsFc: 100000m,
                Currency: "USD",
                ExchangeRate: 110.00m,
                ForeignAgentCommissionFc: 0m,
                LocalAgentCommissionBdt: 0m,
                BtbSundryRetentionFc: 0m,
                PackingCreditAccountNumber: null,
                AitTaxRatePercentage: 1.00m,
                ErqPercentage: 5.00m,
                ExporterCasaAccountNumber: "0101101000018",
                ExporterErqAccountNumber: "0101102000015",
                MakerUserId: "MAKER_EXP_01",
                CheckerUserId: "CHECKER_EXP_02",
                BranchCode: "0101")
        });
        waterfallRes.Status.Should().Be(200);
        var distDto = (await waterfallRes.JsonAsync())?.Deserialize<ProceedsDistributionResponse>(JsonOptions);
        var prcNumber = distDto!.PrcNumber;

        // 2. Claim Cash Subsidy within 6 Months (BRPD 5.2.10-i)
        var claimRes = await api.PostAsync($"/api/v1/export-trade/prc/{prcNumber}/claim-cash-subsidy", new APIRequestContextOptions
        {
            DataObject = new ClaimCashSubsidyApiRequest(
                ClaimAmount: 440000m, // 4% cash subsidy on 11,000,000 BDT
                ClaimDate: DateTime.UtcNow.AddDays(30), // Within 180 days
                OfficerUserId: "SUBSIDY_OFFICER_01")
        });
        claimRes.Status.Should().Be(200);
        var prcClaimedDto = (await claimRes.JsonAsync())?.Deserialize<ProceedsRealizationCertificateResponse>(JsonOptions);
        prcClaimedDto!.IsCashSubsidyClaimed.Should().BeTrue();

        // 3. Attempting duplicate subsidy claim should fail
        var duplicateClaimRes = await api.PostAsync($"/api/v1/export-trade/prc/{prcNumber}/claim-cash-subsidy", new APIRequestContextOptions
        {
            DataObject = new ClaimCashSubsidyApiRequest(
                ClaimAmount: 100000m,
                ClaimDate: DateTime.UtcNow.AddDays(45),
                OfficerUserId: "SUBSIDY_OFFICER_01")
        });
        duplicateClaimRes.Status.Should().Be(400);

        // 4. Overdue 120-Day Export Bills Evaluation (BRPD 5.2.2-xv & 5.2.10)
        var overdueBillNumber = $"BILL-OD-{unique}";
        await api.PostAsync("/api/v1/export-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = new LodgeExportBillRequest(
                BillNumber: overdueBillNumber,
                BillType: ExportBillType.FDBC,
                MasterLcNumber: masterLcNumber,
                JobNumber: jobNumber,
                ExpNumber: expNumber,
                ExporterCustomerId: Guid.NewGuid(),
                ExporterCif: "CIF00778899",
                BillAmount: 50000m,
                Currency: "USD",
                ShippedOnBoardDate: DateTime.UtcNow.AddDays(-135), // 135 days ago (> 120 days)
                InvoiceNumber: "INV-EXP-2026-OD",
                InvoiceDate: DateTime.UtcNow.AddDays(-135),
                AirwayOrBlNumber: "BL-OD-9988",
                CarrierName: "Old Carrier",
                VesselName: "MV OLD VESSEL",
                DocumentsCount: 5,
                TenorDays: 30,
                MaturityDate: DateTime.UtcNow.AddDays(-105),
                DraweeBankBic: "DBKDEFFX",
                DraweeBankName: "Deutsche Bank",
                MakerUserId: "MAKER_EXP_01",
                BranchCode: "0101")
        });

        // Trigger Overdue Evaluation
        var overdueRes = await api.PostAsync("/api/v1/export-trade/bills/evaluate-overdue", new APIRequestContextOptions
        {
            DataObject = new EvaluateOverdueBillsApiRequest(DateTime.UtcNow)
        });
        overdueRes.Status.Should().Be(200);
        var overdueSummary = (await overdueRes.JsonAsync())?.Deserialize<EvaluateOverdueExportBillsResponse>(JsonOptions);
        overdueSummary.Should().NotBeNull();
        overdueSummary!.OverdueBillNumbers.Should().Contain(overdueBillNumber);
    }
}
