// ARCHITECTURAL INTENT: Playwright API Integration tests locking Module 5.3 Foreign Remittance & CFRC Engine
// (Centralized Foreign Remittance Centre Queue, Maker-Checker Dual Control & Segregation of Duties,
// Inward SWIFT MT103 with 2.50% Wage-Earner Cash Incentive Calculation, Inward Exchange House Feeds with Cryptographic Tested Key,
// Outward SWIFT MT103 FIN Messages, Trade Payment Instruments: Foreign Currency Demand Draft - FDD & LCY Pay Order against LC,
// and End-of-Day CFRC Nostro Reconciliation)
// conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024), Module 5 (Clauses 5.3.1 through 5.3.5).

using System.Text.Json;
using CBS.Application.ForeignRemittance.DTOs;
using CBS.Domain.Enums;
using CBS.PlaywrightTests.Infrastructure;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;

namespace CBS.PlaywrightTests;

public class CfrcForeignRemittancePlaywrightTests : IClassFixture<CbsApiServerFixture>
{
    private readonly CbsApiServerFixture _fixture;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public CfrcForeignRemittancePlaywrightTests(CbsApiServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Cfrc_InwardRemittances_SwiftMt103AndExchangeHouse_SanctionScreening_MakerChecker_Settlement_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var swiftRef = $"REM-SWIFT-{unique}";
        var exhRef = $"REM-EXH-{unique}";

        // 1. Receive Inward SWIFT MT103 Remittance (Wage Earner 2.50% Cash Incentive)
        var swiftReq = new ReceiveInwardSwiftMt103Request(
            ReferenceNumber: swiftRef,
            CurrencyCode: "USD",
            Amount: 1000m,
            ExchangeRate: 110.00m,
            SenderName: "Kazi Nazrul",
            SenderCountry: "SAUDI ARABIA",
            SenderBic: "NCBKSAJE",
            BeneficiaryName: "Rokeya Sultana",
            BeneficiaryAccountNumber: "0101123456789",
            BeneficiaryRoutingNumber: "010123456",
            BeneficiaryBankName: "CBS Bank Ltd",
            PurposeType: RemittancePurposeType.WageEarnerFamilySupport,
            LinkedLcOrExpNumber: null,
            SwiftMt103Text: "{1:F01S7BDBD2XAXXX0000000000}{2:I103...}{4:\n:20:REM...-}",
            NostroAccountCode: "NOSTRO-USD-CITI",
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        var swiftResp = await api.PostAsync("/api/v1/cfrc/remittances/inward/swift-mt103", new()
        {
            DataObject = swiftReq
        });
        swiftResp.Status.Should().Be(201);
        var swiftData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await swiftResp.TextAsync(), JsonOptions)!;
        swiftData.ReferenceNumber.Should().Be(swiftRef);
        swiftData.Direction.Should().Be(RemittanceDirection.Inward);
        swiftData.Channel.Should().Be(RemittanceChannel.SwiftMt103);
        swiftData.Status.Should().Be(CfrcRemittanceStatus.ReceivedAtCfrc);
        swiftData.EquivalentBdtAmount.Should().Be(110000m);
        swiftData.GovernmentIncentiveAmount.Should().Be(2750m); // 2.5% on 110,000 BDT
        swiftData.SanctionScreeningPassed.Should().BeFalse();

        // 2. Receive Inward Exchange House Feed with Tested Key (BRPD 5.3.3)
        var exhReq = new ReceiveInwardExchangeHouseRequest(
            ReferenceNumber: exhRef,
            CurrencyCode: "USD",
            Amount: 500m,
            ExchangeRate: 110.00m,
            ExchangeHouseCode: "AL_FARDAN_UAE",
            SenderName: "Mohammad Ali",
            SenderCountry: "UAE",
            BeneficiaryName: "Fatema Begum",
            BeneficiaryAccountNumber: "0101987654321",
            BeneficiaryRoutingNumber: "010123456",
            BeneficiaryBankName: "CBS Bank Ltd",
            PurposeType: RemittancePurposeType.WageEarnerFamilySupport,
            TestKeyUsed: "TK-UAE-887766",
            NostroAccountCode: "NOSTRO-USD-UAE",
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        var exhResp = await api.PostAsync("/api/v1/cfrc/remittances/inward/exchange-house", new()
        {
            DataObject = exhReq
        });
        exhResp.Status.Should().Be(201);
        var exhData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await exhResp.TextAsync(), JsonOptions)!;
        exhData.ReferenceNumber.Should().Be(exhRef);
        exhData.Channel.Should().Be(RemittanceChannel.ExchangeHouseEft);
        exhData.IsTestKeyVerified.Should().BeTrue();
        exhData.EquivalentBdtAmount.Should().Be(55000m);
        exhData.GovernmentIncentiveAmount.Should().Be(1375m); // 2.5% on 55,000 BDT

        // 3. Verify Pending CFRC Queue
        var queueResp = await api.GetAsync("/api/v1/cfrc/remittances/pending");
        queueResp.Status.Should().Be(200);
        var queueList = JsonSerializer.Deserialize<List<CfrcRemittanceResponse>>(await queueResp.TextAsync(), JsonOptions)!;
        queueList.Should().Contain(r => r.ReferenceNumber == swiftRef);
        queueList.Should().Contain(r => r.ReferenceNumber == exhRef);

        // 4. Sanction Screening for SWIFT MT103 (BRPD 5.0)
        var sancReq = new PerformSanctionScreeningRequest(
            OfficerUserId: "SANCTION_OFFICER_01",
            Passed: true,
            ReasonOrRemarks: "Screened against UNSCR 1267/1988/2253 and BB Local BFIU Sanction List.");

        var sancResp = await api.PostAsync($"/api/v1/cfrc/remittances/{swiftRef}/sanction-screening", new()
        {
            DataObject = sancReq
        });
        sancResp.Status.Should().Be(200);
        var sancData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await sancResp.TextAsync(), JsonOptions)!;
        sancData.SanctionScreeningPassed.Should().BeTrue();
        sancData.Status.Should().Be(CfrcRemittanceStatus.PendingApproval);

        // 5. Verify Segregation of Duties (SoD): Maker cannot be Checker (BRPD 5.3.2)
        var sodReq = new AuthorizeCfrcRemittanceRequest(CheckerUserId: "CFRC_MAKER_01"); // same as maker!
        var sodResp = await api.PostAsync($"/api/v1/cfrc/remittances/{swiftRef}/authorize", new()
        {
            DataObject = sodReq
        });
        sodResp.Status.Should().Be(400); // InvalidOperationException: SoD violated -> 400 Bad Request

        // 6. Legitimate CFRC Checker Authorization and Automatic GL Settlement
        var authReq = new AuthorizeCfrcRemittanceRequest(CheckerUserId: "CFRC_CHECKER_02"); // distinct checker
        var authResp = await api.PostAsync($"/api/v1/cfrc/remittances/{swiftRef}/authorize", new()
        {
            DataObject = authReq
        });
        authResp.Status.Should().Be(200);
        var authData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await authResp.TextAsync(), JsonOptions)!;
        authData.Status.Should().Be(CfrcRemittanceStatus.Settled);
        authData.CfrcCheckerUserId.Should().Be("CFRC_CHECKER_02");
        authData.DisbursedVoucherNumber.Should().NotBeNullOrWhiteSpace();
        authData.SettledAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task Cfrc_OutwardRemittances_SwiftMt103_FddDemandDraft_LcyPayOrderAgainstLc_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var outwardRef = $"REM-OUT-{unique}";
        var fddRef = $"FDD-2026-{unique}";
        var poRef = $"PO-2026-{unique}";
        var lcNumber = $"LC-2026-IMP-{unique}";

        // 1. Create Outward SWIFT MT103 Remittance (BRPD 5.3.1-iii & 5.3.4)
        var outwardReq = new CreateOutwardSwiftMt103Request(
            ReferenceNumber: outwardRef,
            CurrencyCode: "USD",
            Amount: 15000m,
            ExchangeRate: 110.00m,
            SenderName: "Bengal Garments Ltd",
            SenderAccountNumber: "0101888777666",
            BeneficiaryName: "Cotton Fabrics Zurich AG",
            BeneficiaryCountry: "SWITZERLAND",
            BeneficiaryBic: "UBSWCHZH",
            BeneficiaryAccountNumber: "CH9300240240123456789",
            PurposeType: RemittancePurposeType.TradeImportPayment,
            NostroAccountCode: "NOSTRO-USD-CITI",
            LinkedLcNumber: lcNumber,
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        var outResp = await api.PostAsync("/api/v1/cfrc/remittances/outward/swift-mt103", new()
        {
            DataObject = outwardReq
        });
        outResp.Status.Should().Be(201);
        var outData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await outResp.TextAsync(), JsonOptions)!;
        outData.Direction.Should().Be(RemittanceDirection.Outward);
        outData.Channel.Should().Be(RemittanceChannel.SwiftMt103);
        outData.SwiftMt103Text.Should().Contain(":20:" + outwardRef);
        outData.SwiftMt103Text.Should().Contain("USD15000.00");

        // 2. Issue Foreign Currency Demand Draft (FDD) against LC (BRPD 5.3.1-iv)
        var fddReq = new IssueForeignDemandDraftRequest(
            ReferenceNumber: fddRef,
            LinkedLcNumber: lcNumber,
            CurrencyCode: "USD",
            FddAmount: 5000m,
            ExchangeRate: 110.00m,
            ApplicantName: "Bengal Garments Ltd",
            BeneficiaryName: "Chemical Solutions Germany GmbH",
            DraweeNostroBankBic: "DBKDEFFX",
            NostroAccountCode: "NOSTRO-USD-CITI",
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        var fddResp = await api.PostAsync("/api/v1/cfrc/remittances/instruments/fdd", new()
        {
            DataObject = fddReq
        });
        fddResp.Status.Should().Be(201);
        var fddData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await fddResp.TextAsync(), JsonOptions)!;
        fddData.Channel.Should().Be(RemittanceChannel.ForeignDemandDraft);
        fddData.LinkedLcNumber.Should().Be(lcNumber);
        fddData.EquivalentBdtAmount.Should().Be(550000m);

        // 3. Issue Local Currency (LCY) Pay Order against LC (BRPD 5.3.1-i)
        var poReq = new IssueLcyPayOrderRequest(
            ReferenceNumber: poRef,
            LinkedLcNumber: lcNumber,
            PayOrderAmountBdt: 120000m,
            ApplicantName: "Bengal Garments Ltd",
            BeneficiaryName: "Dhaka Customs C&F Agent Ltd",
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        var poResp = await api.PostAsync("/api/v1/cfrc/remittances/instruments/lcy-pay-order", new()
        {
            DataObject = poReq
        });
        poResp.Status.Should().Be(201);
        var poData = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await poResp.TextAsync(), JsonOptions)!;
        poData.Channel.Should().Be(RemittanceChannel.LcyPayOrderAgainstLc);
        poData.EquivalentBdtAmount.Should().Be(120000m);

        // 4. Sanction Screen and Authorize FDD
        var sancReq = new PerformSanctionScreeningRequest(
            OfficerUserId: "SANCTION_OFFICER_01",
            Passed: true,
            ReasonOrRemarks: "Cleared.");
        await api.PostAsync($"/api/v1/cfrc/remittances/{fddRef}/sanction-screening", new() { DataObject = sancReq });

        var authReq = new AuthorizeCfrcRemittanceRequest(CheckerUserId: "CFRC_CHECKER_02");
        var fddAuthResp = await api.PostAsync($"/api/v1/cfrc/remittances/{fddRef}/authorize", new() { DataObject = authReq });
        fddAuthResp.Status.Should().Be(200);
        var fddFinal = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await fddAuthResp.TextAsync(), JsonOptions)!;
        fddFinal.Status.Should().Be(CfrcRemittanceStatus.Settled);
        fddFinal.DisbursedVoucherNumber.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Cfrc_EodNostroReconciliation_AutomatedMatchingAndDiscrepancyDetection_E2E()
    {
        var api = await _fixture.CreateApiContextAsync();
        int unique = Random.Shared.Next(10000, 99999);
        var remRef1 = $"REM-REC1-{unique}";
        var remRef2 = $"REM-REC2-{unique}";
        var nostroCode = $"NOSTRO-USD-RECON-{unique}";

        // 1. Create and Settle Remittance 1 (1,000 USD)
        var req1 = new ReceiveInwardSwiftMt103Request(
            ReferenceNumber: remRef1,
            CurrencyCode: "USD",
            Amount: 1000m,
            ExchangeRate: 110.00m,
            SenderName: "Sender 1",
            SenderCountry: "USA",
            SenderBic: "CHASUS33",
            BeneficiaryName: "Beneficiary 1",
            BeneficiaryAccountNumber: "0101111222333",
            BeneficiaryRoutingNumber: "010123456",
            BeneficiaryBankName: "CBS Bank Ltd",
            PurposeType: RemittancePurposeType.WageEarnerFamilySupport,
            LinkedLcOrExpNumber: null,
            SwiftMt103Text: "MT103-1",
            NostroAccountCode: nostroCode,
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        await api.PostAsync("/api/v1/cfrc/remittances/inward/swift-mt103", new() { DataObject = req1 });
        await api.PostAsync($"/api/v1/cfrc/remittances/{remRef1}/sanction-screening", new()
        {
            DataObject = new PerformSanctionScreeningRequest("SANC_OFFICER", true)
        });
        await api.PostAsync($"/api/v1/cfrc/remittances/{remRef1}/authorize", new()
        {
            DataObject = new AuthorizeCfrcRemittanceRequest("CHECKER_01")
        });

        // 2. Create and Settle Remittance 2 (2,000 USD)
        var req2 = new ReceiveInwardSwiftMt103Request(
            ReferenceNumber: remRef2,
            CurrencyCode: "USD",
            Amount: 2000m,
            ExchangeRate: 110.00m,
            SenderName: "Sender 2",
            SenderCountry: "UK",
            SenderBic: "BARCGB22",
            BeneficiaryName: "Beneficiary 2",
            BeneficiaryAccountNumber: "0101444555666",
            BeneficiaryRoutingNumber: "010123456",
            BeneficiaryBankName: "CBS Bank Ltd",
            PurposeType: RemittancePurposeType.WageEarnerFamilySupport,
            LinkedLcOrExpNumber: null,
            SwiftMt103Text: "MT103-2",
            NostroAccountCode: nostroCode,
            MakerUserId: "CFRC_MAKER_01",
            BranchCode: "0101");

        await api.PostAsync("/api/v1/cfrc/remittances/inward/swift-mt103", new() { DataObject = req2 });
        await api.PostAsync($"/api/v1/cfrc/remittances/{remRef2}/sanction-screening", new()
        {
            DataObject = new PerformSanctionScreeningRequest("SANC_OFFICER", true)
        });
        await api.PostAsync($"/api/v1/cfrc/remittances/{remRef2}/authorize", new()
        {
            DataObject = new AuthorizeCfrcRemittanceRequest("CHECKER_01")
        });

        // 3. Execute CFRC EOD Nostro Reconciliation (BRPD 5.3.5)
        // Statement feed contains:
        // - remRef1: 1,000 USD (exact match)
        // - remRef2: 1,975 USD (25 USD Nostro handling fee deducted -> Discrepancy!)
        var reconReq = new ExecuteCfrcEodReconciliationRequest(
            BatchDate: DateOnly.FromDateTime(DateTime.UtcNow),
            NostroAccountCode: nostroCode,
            CurrencyCode: "USD",
            OfficerUserId: "CFRC_RECON_OFFICER",
            StatementEntries:
            [
                new CfrcReconciliationStatementLineItemDto(remRef1, RemittanceDirection.Inward, 1000m),
                new CfrcReconciliationStatementLineItemDto(remRef2, RemittanceDirection.Inward, 1975m, "25 USD Nostro handling charge break")
            ]);

        var reconResp = await api.PostAsync("/api/v1/cfrc/reconciliation/eod", new()
        {
            DataObject = reconReq
        });
        reconResp.Status.Should().Be(200);
        var reconData = JsonSerializer.Deserialize<CfrcReconciliationBatchResponse>(await reconResp.TextAsync(), JsonOptions)!;

        reconData.NostroAccountCode.Should().Be(nostroCode.ToUpperInvariant());
        reconData.Status.Should().Be(CfrcReconciliationStatus.Discrepant);
        reconData.TotalExecutedCount.Should().Be(2);
        reconData.TotalMatchedCount.Should().Be(1);
        reconData.TotalDiscrepancyAmount.Should().Be(25m);

        // 4. Verify that matched Remittance 1 has transitioned to ReconciledEod
        var rem1CheckResp = await api.GetAsync($"/api/v1/cfrc/remittances/{remRef1}");
        rem1CheckResp.Status.Should().Be(200);
        var rem1Data = JsonSerializer.Deserialize<CfrcRemittanceResponse>(await rem1CheckResp.TextAsync(), JsonOptions)!;
        rem1Data.Status.Should().Be(CfrcRemittanceStatus.ReconciledEod);
    }
}
