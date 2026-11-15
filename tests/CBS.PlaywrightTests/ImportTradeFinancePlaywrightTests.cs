// ARCHITECTURAL INTENT: Playwright API Integration tests locking Module 5.1 Import Trade Finance
// (LC Trade Credentials, Amendments MT707, Bill Lodgment, UCP 600 5-Banking-Day Discrepancy Refusal MT734,
// Acceptance with Applicant Waiver, Bill Retirement via Direct Debit & Post-Import Loans PAD/LTR,
// Customs Bill of Entry Matching with 5% deviation alert, Advance Payments, and Inward Collections)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Module 5 (Clauses 5.0 - 5.1.11).

using System.Text.Json;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class ImportTradeFinancePlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public ImportTradeFinancePlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    private async Task<string> CreateIssuedLcAsync(IAPIRequestContext api, string lcNumber, decimal amount = 200000m)
    {
        var draftReq = new DraftDocumentaryCreditRequest(
            LcNumber: lcNumber,
            Type: LcType.ImportSight,
            ApplicantId: Guid.NewGuid(),
            BeneficiaryName: "Osaka Metals Corp",
            BeneficiaryAddress: "Kita-ku, Osaka, Japan",
            BeneficiaryCountry: "JAPAN",
            AdvisingBankBic: "BOTKJPJT",
            AdvisingBankName: "Bank of Tokyo-Mitsubishi UFJ",
            Amount: amount,
            Currency: "USD",
            CashMarginAmount: amount * 0.15m,
            TolerancePercentage: 5m,
            IssueDate: DateTime.UtcNow,
            ExpiryDate: DateTime.UtcNow.AddDays(90),
            ExpiryPlace: "BANGLADESH",
            LatestShipmentDate: DateTime.UtcNow.AddDays(60),
            PortOfLoading: "KOBE",
            PortOfDischarge: "CHATTOGRAM",
            GoodsDescription: "Hot Rolled Steel Coils",
            HsCode: "7208.10.00",
            Incoterm: Incoterm.CFR,
            IrcNumber: "IRC-CTG-776655",
            IsIrcValid: true,
            IsCibDefaulter: false,
            MakerUserId: "MAKER_IMPORT_01",
            DeclaredUnitPrice: 800m,
            BenchmarkMinPrice: 750m,
            BenchmarkMaxPrice: 850m);

        var draftRes = await api.PostAsync("/api/v1/trade/lc/draft", new APIRequestContextOptions
        {
            DataObject = draftReq
        });
        draftRes.Status.Should().Be(201);

        var authRes = await api.PostAsync("/api/v1/trade/lc/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeDocumentaryCreditRequest(lcNumber, "CHECKER_IMPORT_02", "S7BDBD2X")
        });
        authRes.Status.Should().Be(200);

        return lcNumber;
    }

    [Fact]
    public async Task ImportTrade_CompleteLifecycle_TradeDetails_Amendment_Lodgment_Acceptance_RetireByLoan_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var lcNumber = $"LC-IMP-2026-{Random.Shared.Next(10000, 99999)}";
        await CreateIssuedLcAsync(api, lcNumber, 200000m);

        // 1. Set Regulatory LCA, IMP, Insurance & PSI details (BRPD 5.1.1-ii, viii, ix, x)
        var detailsReq = new SetLcTradeDetailsRequest(
            LcNumber: lcNumber,
            LcaNumber: "LCA-2026-90812",
            ImpFormNumber: "IMP-2026-3311",
            ProformaInvoiceNumber: "PI-OSA-8891",
            ProformaInvoiceDate: DateTime.UtcNow.AddDays(-15),
            InsuranceCoverNoteNumber: "ICN-SADHARAN-BIMA-554",
            InsuranceCompanyName: "Sadharan Bima Corporation",
            InsuranceDate: DateTime.UtcNow.AddDays(-10),
            InsurancePremiumAmount: 2500m,
            Currency: "USD",
            RequiresPsi: true,
            PsiCompanyName: "SGS Bangladesh Ltd");

        var detailsRes = await api.PutAsync($"/api/v1/import-trade/lcs/{lcNumber}/trade-details", new APIRequestContextOptions
        {
            DataObject = detailsReq
        });
        detailsRes.Status.Should().Be(200);

        // 2. Draft & Authorize LC Amendment (MT707) (BRPD 5.1.1-xlv)
        var amendReq = new DraftLcAmendmentRequest(
            LcNumber: lcNumber,
            AmendmentNumber: 1,
            AmountDelta: 50000m, // Increase from 200k to 250k
            Currency: "USD",
            NewExpiryDate: DateTime.UtcNow.AddDays(120),
            NewShipmentDate: DateTime.UtcNow.AddDays(90),
            Narrative: "INCREASE LC VALUE BY USD 50000 AND EXTEND TENOR AS PER CONTRACT AMENDMENT",
            MakerUserId: "MAKER_IMPORT_01");

        var amendRes = await api.PostAsync($"/api/v1/import-trade/lcs/{lcNumber}/amendments", new APIRequestContextOptions
        {
            DataObject = amendReq
        });
        var amendError = await amendRes.TextAsync();
        amendRes.Status.Should().Be(201, because: amendError);

        var authAmendRes = await api.PostAsync($"/api/v1/import-trade/lcs/{lcNumber}/amendments/1/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeLcAmendmentApiRequest("CHECKER_IMPORT_02", "S7BDBD2X")
        });
        authAmendRes.Status.Should().Be(200);
        var authAmendDto = (await authAmendRes.JsonAsync())?.Deserialize<LcAmendmentResponse>(JsonOptions);
        authAmendDto.Should().NotBeNull();
        authAmendDto!.IsAuthorized.Should().BeTrue();
        authAmendDto.RawMt707Text.Should().Contain(":26E:1");
        authAmendDto.RawMt707Text.Should().Contain(":32B:USD50000.00");

        // 3. Lodge Import Bill (BRPD 5.1.3-i..v)
        var billNumber = $"IB-{lcNumber}-01";
        var lodgeReq = new LodgeImportBillRequest(
            BillNumber: billNumber,
            LcNumber: lcNumber,
            DocumentReceivedSerial: "DRS-2026-009",
            AirwayBillOrBlNumber: "ONE-BL-77112233",
            CarrierName: "Ocean Network Express",
            VesselName: "ONE CONTINUITY",
            ShippedOnBoardDate: DateTime.UtcNow.AddDays(-12),
            InvoiceNumber: "INV-OSA-1029",
            BillAmount: 180000m,
            Currency: "USD",
            BillDate: DateTime.UtcNow.AddDays(-12),
            MaturityDate: DateTime.UtcNow.AddDays(78),
            PaymentTerm: ImportPaymentTerm.Usance,
            PresentingBankBic: "BOTKJPJT",
            MakerUserId: "MAKER_IMPORT_01",
            BranchCode: "001");

        var lodgeRes = await api.PostAsync("/api/v1/import-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = lodgeReq
        });
        lodgeRes.Status.Should().Be(201);
        var billDto = (await lodgeRes.JsonAsync())?.Deserialize<ImportBillResponse>(JsonOptions);
        billDto.Should().NotBeNull();
        billDto!.Status.Should().Be("Lodged");

        // 4. Accept Clean Bill (BRPD 5.1.3-viii)
        var acceptRes = await api.PostAsync($"/api/v1/import-trade/bills/{billNumber}/accept", new APIRequestContextOptions
        {
            DataObject = new AcceptImportBillApiRequest("CHECKER_IMPORT_03", MarginReleasedAmount: 15000m)
        });
        acceptRes.Status.Should().Be(200);
        var acceptedBillDto = (await acceptRes.JsonAsync())?.Deserialize<ImportBillResponse>(JsonOptions);
        acceptedBillDto!.Status.Should().Be("Accepted");

        // 5. Retire Bill by creating Post-Import Financing Loan (LTR) (BRPD 5.1.4-i, 5.1.5)
        var ltrAccNo = $"LTR-2026-{Random.Shared.Next(1000, 9999)}";
        var retireReq = new RetireImportBillByLoanRequest(
            BillNumber: billNumber,
            LoanAccountNumber: ltrAccNo,
            CustomerCif: "CIF-TRADE-991",
            LoanType: PostImportLoanType.Ltr,
            LoanAmount: 180000m,
            Currency: "USD",
            InterestRate: 8.5m,
            TenorDays: 90, // Valid LTR tenor
            DisbursedByUserId: "OFFICER_LTR_01",
            CheckerUserId: "CHECKER_IMPORT_02");

        var retireRes = await api.PostAsync($"/api/v1/import-trade/bills/{billNumber}/retire-by-loan", new APIRequestContextOptions
        {
            DataObject = retireReq
        });
        retireRes.Status.Should().Be(200);
        var retiredBillDto = (await retireRes.JsonAsync())?.Deserialize<ImportBillResponse>(JsonOptions);
        retiredBillDto!.Status.Should().Be("RetiredByLoan");
        retiredBillDto.TaggedPostImportLoanAccountNumber.Should().Be(ltrAccNo);

        // 6. Verify Dossier Enquiry
        var dossierRes = await api.GetAsync($"/api/v1/import-trade/lcs/{lcNumber}");
        dossierRes.Status.Should().Be(200);
        var dossierDto = (await dossierRes.JsonAsync())?.Deserialize<ImportLcDossierResponse>(JsonOptions);
        dossierDto.Should().NotBeNull();
        dossierDto!.TotalAmount.Should().Be(250000m); // 200k + 50k amendment
        dossierDto.TotalUtilizedAmount.Should().Be(180000m);
        dossierDto.AvailableBalance.Should().Be(70000m);
        dossierDto.Amendments.Should().HaveCount(1);
        dossierDto.Bills.Should().HaveCount(1);
    }

    [Fact]
    public async Task ImportTrade_Ucp600_DiscrepancyRefusal_And_ApplicantWaiver_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var lcNumber = $"LC-DISC-2026-{Random.Shared.Next(10000, 99999)}";
        await CreateIssuedLcAsync(api, lcNumber, 150000m);

        // 1. Lodge Bill with noted discrepancies
        var billNumber = $"IB-{lcNumber}-01";
        var lodgeReq = new LodgeImportBillRequest(
            BillNumber: billNumber,
            LcNumber: lcNumber,
            DocumentReceivedSerial: "DRS-2026-015",
            AirwayBillOrBlNumber: "MSK-BL-332211",
            CarrierName: "Maersk Line",
            VesselName: "MAERSK MC-KINNEY MOLLER",
            ShippedOnBoardDate: DateTime.UtcNow.AddDays(-8),
            InvoiceNumber: "INV-DISC-889",
            BillAmount: 80000m,
            Currency: "USD",
            BillDate: DateTime.UtcNow.AddDays(-8),
            MaturityDate: DateTime.UtcNow.AddDays(52),
            PaymentTerm: ImportPaymentTerm.Sight,
            PresentingBankBic: "BOTKJPJT",
            MakerUserId: "MAKER_IMPORT_01",
            Discrepancies: "LATE SHIPMENT PAST LATEST SHIPMENT DATE; MISSING PACKING LIST COPY");

        var lodgeRes = await api.PostAsync("/api/v1/import-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = lodgeReq
        });
        lodgeRes.Status.Should().Be(201);

        // 2. Issue UCP 600 Refusal within 5 Banking Days (MT734) (BRPD 5.1.3-vi)
        var refusalReq = new DiscrepancyRefusalApiRequest(
            Discrepancies: "1. LATE SHIPMENT; 2. MISSING PACKING LIST AS PER FIELD 46A",
            RefusalNoticeDateUtc: DateTime.UtcNow.AddDays(2),
            CheckerUserId: "CHECKER_IMPORT_04",
            IssuingBankBic: "S7BDBD2X");

        var refusalRes = await api.PostAsync($"/api/v1/import-trade/bills/{billNumber}/discrepancy-refusal", new APIRequestContextOptions
        {
            DataObject = refusalReq
        });
        refusalRes.Status.Should().Be(200);
        var refusedBillDto = (await refusalRes.JsonAsync())?.Deserialize<ImportBillResponse>(JsonOptions);
        refusedBillDto!.Status.Should().Be("DiscrepantNotified");
        refusedBillDto.RefusalMt734RawText.Should().Contain(":77J:\n1. LATE SHIPMENT");
        refusedBillDto.RefusalMt734RawText.Should().Contain(":77B:\nHOLDING DOCUMENTS AT YOUR RISK");

        // 3. Applicant formally waives discrepancies -> Accept with Waiver (BRPD 5.1.3-viii)
        var waiverReq = new AcceptImportBillApiRequest(
            CheckerUserId: "CHECKER_IMPORT_04",
            ApplicantWaiverReference: "FORMAL-WAIVER-DOC-2026-901");

        var waiverRes = await api.PostAsync($"/api/v1/import-trade/bills/{billNumber}/accept", new APIRequestContextOptions
        {
            DataObject = waiverReq
        });
        waiverRes.Status.Should().Be(200);
        var waivedBillDto = (await waiverRes.JsonAsync())?.Deserialize<ImportBillResponse>(JsonOptions);
        waivedBillDto!.Status.Should().Be("Accepted");
        waivedBillDto.ApplicantWaiverReference.Should().Be("FORMAL-WAIVER-DOC-2026-901");
    }

    [Fact]
    public async Task ImportTrade_CustomsBillOfEntry_AdvancePayment_And_InwardCollection_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var lcNumber = $"LC-BOE-2026-{Random.Shared.Next(10000, 99999)}";
        await CreateIssuedLcAsync(api, lcNumber, 120000m);

        var billNumber = $"IB-{lcNumber}-01";
        await api.PostAsync("/api/v1/import-trade/bills/lodge", new APIRequestContextOptions
        {
            DataObject = new LodgeImportBillRequest(
                billNumber, lcNumber, "DRS-BOE-01", "BL-BOE-11", "Carrier", "Vessel",
                DateTime.UtcNow.AddDays(-5), "INV-BOE", 75000m, "USD",
                DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(25),
                ImportPaymentTerm.Sight, "BOTKJPJT", "MAKER_01")
        });

        // 1. Customs Bill of Entry Matching with > 5% deviation -> Central Bank Reporting Flag (BRPD 5.1.9-vi)
        var boeReq = new VerifyCustomsBillOfEntryRequest(
            BillOfEntryNumber: $"BOE-CTG-2026-{Random.Shared.Next(1000, 9999)}",
            CustomsOfficeCode: "CTG-01",
            CustomsOfficeName: "Chittagong Port Customs House",
            BillOfEntryDate: DateTime.UtcNow.AddDays(-2),
            LcNumber: lcNumber,
            BillNumber: billNumber,
            HsCode: "7208.10.00",
            ItemDescription: "Hot Rolled Steel Coils",
            DeclaredQuantity: 100m,
            DeclaredValue: 85000m, // 85k vs 75k invoice = 13.33% deviation > 5%
            CrfValue: 75000m,
            CommercialInvoiceValue: 75000m,
            Currency: "USD",
            VerifiedByUserId: "CUSTOMS_INSPECTOR_01");

        var boeRes = await api.PostAsync($"/api/v1/import-trade/bills/{billNumber}/customs-matching", new APIRequestContextOptions
        {
            DataObject = boeReq
        });
        boeRes.Status.Should().Be(200);
        var boeDto = (await boeRes.JsonAsync())?.Deserialize<ImportBillOfEntryResponse>(JsonOptions);
        boeDto.Should().NotBeNull();
        boeDto!.Status.Should().Be("DiscrepancyReportedToBangladeshBank");
        boeDto.IsReportedToCentralBank.Should().BeTrue();
        boeDto.DeviationPercentage.Should().BeGreaterThan(5.00m);

        // 2. Advance Import Payment Registration & Tagging (BRPD 5.1.10)
        var advRef = $"ADV-2026-{Random.Shared.Next(10000, 99999)}";
        var advReq = new RegisterAdvanceImportPaymentRequest(
            AdvanceReference: advRef,
            ApplicantId: Guid.NewGuid(),
            BeneficiaryName: "Siemens AG",
            BeneficiaryAddress: "Munich, Germany",
            BeneficiaryCountry: "GERMANY",
            BeneficiaryBankBic: "DBEUMM2X",
            ProformaInvoiceNumber: "PI-SIE-2026-01",
            RemittanceAmount: 45000m,
            Currency: "USD",
            RemittanceDate: DateTime.UtcNow,
            MakerUserId: "MAKER_ADV_01",
            BranchCode: "001",
            BbApprovalReference: "BB-FEPD-ADV-2026-7711"); // Permitted by central bank

        var advRes = await api.PostAsync("/api/v1/import-trade/advance-payments", new APIRequestContextOptions
        {
            DataObject = advReq
        });
        advRes.Status.Should().Be(201);

        var authAdvRes = await api.PostAsync($"/api/v1/import-trade/advance-payments/{advRef}/authorize", new APIRequestContextOptions
        {
            DataObject = new AuthorizeAdvancePaymentApiRequest("CHECKER_ADV_02")
        });
        authAdvRes.Status.Should().Be(200);

        var tagAdvRes = await api.PostAsync($"/api/v1/import-trade/advance-payments/{advRef}/tag-boe", new APIRequestContextOptions
        {
            DataObject = new TagAdvanceBoeApiRequest(boeDto.BillOfEntryNumber)
        });
        tagAdvRes.Status.Should().Be(200);
        var taggedAdvDto = (await tagAdvRes.JsonAsync())?.Deserialize<AdvanceImportPaymentResponse>(JsonOptions);
        taggedAdvDto!.Status.Should().Be("SettledByBoe");

        // 3. Inward Documentary Collection (DP / DA) (BRPD 5.1.11)
        var colNo = $"IC-DA-2026-{Random.Shared.Next(10000, 99999)}";
        var colReq = new RegisterInwardCollectionRequest(
            CollectionNumber: colNo,
            RemittingBankBic: "CHASUS33",
            RemittingBankReference: "REM-JPM-2026-901",
            DraweeCif: "CIF-TRADE-554",
            DraweeName: "Apex Footwear Limited",
            DrawerName: "Tannery Supplies Italy Srl",
            DrawerCountry: "ITALY",
            CollectionType: InwardCollectionType.DocumentsAgainstAcceptance_DA,
            BillAmount: 35000m,
            Currency: "USD",
            LodgedDate: DateTime.UtcNow,
            TenorDays: 60,
            MakerUserId: "MAKER_COL_01");

        var colRes = await api.PostAsync("/api/v1/import-trade/inward-collections", new APIRequestContextOptions
        {
            DataObject = colReq
        });
        colRes.Status.Should().Be(201);

        var acceptColRes = await api.PostAsync($"/api/v1/import-trade/inward-collections/{colNo}/accept", new APIRequestContextOptions
        {
            DataObject = new AcceptInwardCollectionApiRequest("CHECKER_COL_02")
        });
        acceptColRes.Status.Should().Be(200);

        var settleColRes = await api.PostAsync($"/api/v1/import-trade/inward-collections/{colNo}/settle", new APIRequestContextOptions
        {
            DataObject = new SettleInwardCollectionApiRequest("PAY-NIO-2026-4411", "SETTLER_OFFICER_03")
        });
        settleColRes.Status.Should().Be(200);
        var settledColDto = (await settleColRes.JsonAsync())?.Deserialize<InwardCollectionResponse>(JsonOptions);
        settledColDto!.Status.Should().Be("PaidAndSettled");
    }
}
