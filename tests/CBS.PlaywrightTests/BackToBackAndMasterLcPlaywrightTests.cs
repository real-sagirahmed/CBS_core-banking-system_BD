// ARCHITECTURAL INTENT: Playwright API Integration tests locking Module 5.5 (Back-to-Back LC) & Module 5.6 (Master LC/Contract)
// (Persisted Enterprise BTB Issuance with Standard Clauses, Sight/Usance Control & GL Posting,
//  Document Receive Register with Maturity Date & Discrepancy, SG Tagging Notification, BTB Retirement & Limit Release,
//  MLC-to-RLC Replacement Lien Transfer, Total Financing Limit Decrease Guard, 360-Degree Master LC History Report,
//  and Outstanding / Exception Reports)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Clauses 5.0, 5.5.1-i..xxxviii & 5.6.1-i..xi.

using System.Text.Json;
using CBS.Application.TradeFinance.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class BackToBackAndMasterLcPlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public BackToBackAndMasterLcPlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task BackToBackLc_FullEnterpriseLifecycle_Clauses_DocumentReceipt_SgTag_Retire_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var masterLcNumber = $"MLC-ENT-{unique}";
        var b2bNumber = $"B2B-ENT-{unique}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Register & Authorize Master Export LC ($1,000,000 @ 25% value addition -> $750,000 B2B ceiling)
        var regRes = await api.PostAsync("/api/v1/trade/master-lcs/register", new()
        {
            DataObject = new RegisterMasterExportLcRequest(
                MasterLcNumber: masterLcNumber,
                ContractType: MasterContractType.ExportLetterOfCredit,
                ExporterCif: "CIF1002003",
                IssuingBankBic: "HSBCBDDH",
                IssuingBankName: "HSBC London",
                BuyerName: "Zara Inditex SA",
                BuyerCountry: "ES",
                TotalAmount: 1_000_000m,
                Currency: "USD",
                ValueAdditionPercentage: 25.00m,
                IssueDate: today,
                ExpiryDate: today.AddMonths(6),
                LatestShipmentDate: today.AddMonths(5),
                BranchCode: "0101",
                MakerUserId: "MAKER01")
        });
        regRes.Status.Should().Be(201);

        var authRes = await api.PostAsync($"/api/v1/trade/master-lcs/{masterLcNumber}/authorize", new()
        {
            DataObject = new AuthorizeMasterExportLcRequest("CHECKER01")
        });
        authRes.Status.Should().Be(200);

        // 2. Open Enterprise BTB LC with Standard Clauses (DOC-ORIGIN, B2B-LIEN), Usance 90d & Preferential Tier
        var openReq = new OpenEnterpriseB2bLcRequest(
            B2bLcNumber: b2bNumber,
            MasterLcNumber: masterLcNumber,
            IsLocalBackToBack: false,
            Amount: 300_000m,
            Currency: "USD",
            CashMarginAmount: 30_000m,
            CustomerFacilityLimit: 500_000m,
            ChargeTier: B2bChargeTier.Preferential,
            TenorType: B2bTenorType.Usance,
            UsanceDays: 90,
            DraftBillTenorDays: 90,
            TolerancePercentage: 5m,
            ShipmentDate: today.AddMonths(3),
            ExpiryDate: today.AddMonths(4),
            SupplierBeneficiaryName: "Jiangsu Fabrics Co",
            SupplierBeneficiaryCountry: "CN",
            AdvisingBankBic: "BKCHCNBJ",
            AdvisingBankName: "Bank of China",
            AdviseThroughBankBic: "ICBKCNBJ",
            ProformaInvoiceNumber: $"PI-{unique}",
            ProformaInvoiceDate: today,
            MerchantInvoiceNumber: $"MI-{unique}",
            BuyerSellerInfo: "Jiangsu / Zara Exporter",
            LcafNumber: $"LCAF-{unique}",
            ImpFormNumber: $"IMP-{unique}",
            InsuranceCoverNoteNumber: $"INS-{unique}",
            InsuranceCompanyName: "Green Delta Insurance",
            RequiresPsi: false,
            PsiCompanyName: null,
            PortOfLoading: "SHANGHAI",
            PortOfDischarge: "CHATTOGRAM",
            PartialShipmentAllowed: true,
            TransshipmentAllowed: false,
            Incoterm: Incoterm.CFR,
            ConfirmationInstruction: "WITHOUT",
            PaymentInstruction: "AT 90 DAYS DA",
            ServiceBuyingCommissionAmount: 0m,
            DiscountClause: null,
            BbApprovalReference: null,
            GoodsDescription: "Woven Denim Fabric",
            HsCode: "5209.42",
            StandardClauseCodes: ["DOC-ORIGIN", "B2B-LIEN"],
            SpecialInstructions: "Advise immediately upon document presentation.",
            OperativeAccountNumber: "0101112233445",
            MakerUserId: "MAKER01",
            BranchCode: "0101");

        var openRes = await api.PostAsync("/api/v1/trade/b2b-lcs/open", new() { DataObject = openReq });
        openRes.Status.Should().Be(201);
        var b2b = JsonSerializer.Deserialize<EnterpriseB2bLcResponseDto>(await openRes.TextAsync(), JsonOptions)!;

        b2b.B2bLcNumber.Should().Be(b2bNumber);
        b2b.MasterLcNumber.Should().Be(masterLcNumber);
        b2b.Status.Should().Be(BackToBackLcStatus.Issued);
        b2b.RemainingMasterCapacity.Should().Be(450_000m); // 750k - 300k
        b2b.StandardClausesText.Should().Contain("[DOC-ORIGIN]");
        b2b.StandardClausesText.Should().Contain("[B2B-LIEN]");
        b2b.SwiftMt700Text.Should().Contain(":42C:90 DAYS");
        b2b.IssuanceVoucherNumber.Should().NotBeNullOrWhiteSpace();

        // 3. Register Discrepant Document Receipt -> Calculates 90-day Maturity Date (BRPD 5.5.1-xxx, xxxi)
        var docRes = await api.PostAsync($"/api/v1/trade/b2b-lcs/{b2bNumber}/documents/receive", new()
        {
            DataObject = new RegisterB2bDocumentReceiptRequest(
                DocumentRefNumber: $"DOC-{unique}",
                DocumentReceivedDate: today,
                AcceptanceDate: today.AddDays(2),
                BillAmount: 150_000m,
                IsDiscrepant: true,
                DiscrepancyDetails: "Invoice packing list weight mismatch",
                Remarks: "Waiver requested",
                OfficerUserId: "TRADE_OFF_01")
        });
        docRes.Status.Should().Be(200);
        var withDoc = JsonSerializer.Deserialize<EnterpriseB2bLcResponseDto>(await docRes.TextAsync(), JsonOptions)!;
        withDoc.Status.Should().Be(BackToBackLcStatus.DocumentsReceived);
        withDoc.DocumentReceipts.Should().HaveCount(1);
        withDoc.DocumentReceipts[0].MaturityDate.Should().Be(today.AddDays(92));

        // 4. Tag Shipping Guarantee & Add History Remark (BRPD 5.5.1-xxiii, xxxvii)
        var sgRes = await api.PostAsync($"/api/v1/trade/b2b-lcs/{b2bNumber}/tag-sg", new()
        {
            DataObject = new TagSgOnB2bRequest($"SG-{unique}", "Cargo arrived before original BL", "TRADE_OFF_01")
        });
        sgRes.Status.Should().Be(200);
        var withSg = JsonSerializer.Deserialize<EnterpriseB2bLcResponseDto>(await sgRes.TextAsync(), JsonOptions)!;
        withSg.HistoryEntries.Should().Contain(h => h.EventType == "SG_TAGGED_NOTIFICATION" && h.LinkedSgNumber == $"SG-{unique}");

        // 5. Retire BTB LC -> Releases Master LC Capacity & Reverses Contra GL
        var retRes = await api.PostAsync($"/api/v1/trade/b2b-lcs/{b2bNumber}/retire", new()
        {
            DataObject = new RetireOrCloseB2bRequest(false, "Settled from export proceeds", "TRADE_OFF_01")
        });
        retRes.Status.Should().Be(200);
        var retired = JsonSerializer.Deserialize<EnterpriseB2bLcResponseDto>(await retRes.TextAsync(), JsonOptions)!;
        retired.Status.Should().Be(BackToBackLcStatus.Retired);
        retired.ClosureVoucherNumber.Should().NotBeNullOrWhiteSpace();
        retired.RemainingMasterCapacity.Should().Be(750_000m);
    }

    [Fact]
    public async Task MasterExportLc_MlcToRlcReplacement_And_360HistoryReport_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var oldMlc = $"MLC-OLD-{unique}";
        var newRlc = $"RLC-NEW-{unique}";
        var b2bNumber = $"B2B-RLC-{unique}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 1. Register & Authorize Original Master LC ($800,000)
        await api.PostAsync("/api/v1/trade/master-lcs/register", new()
        {
            DataObject = new RegisterMasterExportLcRequest(
                oldMlc, MasterContractType.SalesContract, "CIF2003004", "DBKDEFFX", "Deutsche Bank",
                "Adidas AG", "DE", 800_000m, "USD", 25m, today, today.AddMonths(6), today.AddMonths(5), "0101", "MAKER01")
        });
        await api.PostAsync($"/api/v1/trade/master-lcs/{oldMlc}/authorize", new()
        {
            DataObject = new AuthorizeMasterExportLcRequest("CHECKER01")
        });

        // 2. Open BTB LC under Original MLC ($250,000)
        var openRes = await api.PostAsync("/api/v1/trade/b2b-lcs/open", new()
        {
            DataObject = new OpenEnterpriseB2bLcRequest(
                b2bNumber, oldMlc, true, 250_000m, "USD", 0m, null, B2bChargeTier.Standard,
                B2bTenorType.Sight, 0, 0, 5m, today.AddMonths(2), today.AddMonths(3),
                "Local Yarn Mills Ltd", "BD", "S7BDBD2X", "Local Advising", null,
                $"PI-LOC-{unique}", today, $"MI-LOC-{unique}", "Local B2B", $"LCAF-{unique}", $"IMP-{unique}",
                null, null, false, null, "GAZIPUR", "DHAKA", true, false, Incoterm.EXW,
                "WITHOUT", "AT SIGHT", 0m, null, null, "Local Cotton Yarn", "5205.12",
                ["LOCAL-MI"], null, "0101999888777", "MAKER01", "0101")
        });
        openRes.Status.Should().Be(201);

        // 3. Replace MLC with RLC ($1,000,000) -> Transfers B2B Lien to RLC (BRPD 5.6.1-i)
        var rlcRes = await api.PostAsync($"/api/v1/trade/master-lcs/{oldMlc}/replace-with-rlc", new()
        {
            DataObject = new ReplaceMasterLcWithRlcRequest(
                ReplacedLcNumber: newRlc,
                ReplacedContractType: MasterContractType.ExportLetterOfCredit,
                IssuingBankBic: "DBKDEFFX",
                IssuingBankName: "Deutsche Bank",
                NewTotalAmount: 1_000_000m,
                ValueAdditionPercentage: 25m,
                NewExpiryDate: today.AddMonths(8),
                NewLatestShipmentDate: today.AddMonths(7),
                MakerUserId: "MAKER01",
                CheckerUserId: "CHECKER01")
        });
        rlcRes.Status.Should().Be(200);
        var rlcDto = JsonSerializer.Deserialize<MasterExportLcResponseDto>(await rlcRes.TextAsync(), JsonOptions)!;
        rlcDto.MasterLcNumber.Should().Be(newRlc);
        rlcDto.CumulativeB2bAllocatedAmount.Should().Be(250_000m);
        rlcDto.RemainingB2bCapacity.Should().Be(500_000m); // 750k - 250k

        // Verify old MLC is marked Replaced
        var oldGet = await api.GetAsync($"/api/v1/trade/master-lcs/{oldMlc}");
        var oldDto = JsonSerializer.Deserialize<MasterExportLcResponseDto>(await oldGet.TextAsync(), JsonOptions)!;
        oldDto.Status.Should().Be(nameof(MasterLcStatus.Replaced));
        oldDto.ReplacedContractRef.Should().Be(newRlc);

        // 4. Verify 360-Degree Master LC History Report on RLC shows the reassigned persisted BTB LC (BRPD 5.6.1-xi)
        var hist360Res = await api.GetAsync($"/api/v1/trade/master-lcs/{newRlc}/history-360");
        hist360Res.Status.Should().Be(200);
        var hist360 = JsonSerializer.Deserialize<MasterLc360HistoryReportDto>(await hist360Res.TextAsync(), JsonOptions)!;
        hist360.BackToBackLcs.Should().Contain(b => b.B2bLcNumber == b2bNumber && b.MasterLcNumber == newRlc);
    }

    [Fact]
    public async Task BackToBackLc_StandardClauses_And_OutstandingExceptionReports_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        var clauseCode = $"CL-{Random.Shared.Next(100, 999)}";

        var createClauseRes = await api.PostAsync("/api/v1/trade/b2b-lcs/clauses", new()
        {
            DataObject = new CreateTradeCommonClauseRequest(clauseCode, "Custom Packing Clause", "GOODS MUST BE PACKED IN WATERPROOF EXPORT CARTONS.")
        });
        createClauseRes.Status.Should().Be(201);

        var getClausesRes = await api.GetAsync("/api/v1/trade/b2b-lcs/clauses");
        getClausesRes.Status.Should().Be(200);
        var clauses = JsonSerializer.Deserialize<List<TradeCommonClauseDto>>(await getClausesRes.TextAsync(), JsonOptions)!;
        clauses.Should().Contain(c => c.ClauseCode == clauseCode);
        clauses.Should().Contain(c => c.ClauseCode == "DOC-ORIGIN");

        var outRes = await api.GetAsync("/api/v1/trade/b2b-lcs/reports/outstanding");
        outRes.Status.Should().Be(200);

        var excRes = await api.GetAsync("/api/v1/trade/b2b-lcs/reports/exceptions");
        excRes.Status.Should().Be(200);
    }
}
