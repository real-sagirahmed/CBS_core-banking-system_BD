using CBS.Domain.Enums;
using CBS.Domain.ForeignRemittance;
using CBS.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace CBS.Domain.UnitTests;

// ARCHITECTURAL INTENT:
// Unit test suite for Module 5.3 (Foreign Remittance & Centralized Foreign Remittance Centre - CFRC)
// locking domain invariants for:
// 1. Mandatory UNSCR & Local Sanction Screening prior to funds crediting/debiting (BRPD 5.0).
// 2. Centralized Foreign Remittance Centre (CFRC) Head Office dual control (Maker-Checker SoD) (BRPD 5.3.2).
// 3. Cryptographic Tested Key verification for exchange house / non-SWIFT feeds (BRPD 5.3.3).
// 4. Trade payment instruments (LCY Pay Order & FCY Demand Draft) against LC settlements (BRPD 5.3.1-i, iv).
// 5. SWIFT MT103 FIN message compliance (BRPD 5.3.1-ii, iii).
// 6. 2.50% Wage-Earner Cash Incentive automated calculation (FE Circular No. 01).
// 7. EOD CFRC Nostro cross-check and reconciliation (BRPD 5.3.5).
public class CfrcRemittanceUnitTests
{
    private readonly Currency _usd = Currency.Create("USD", "USD", "$");
    private readonly Currency _bdt = Currency.Create("BDT", "BDT", "Tk");

    [Fact]
    public void InwardSwiftMt103_WageEarner_Calculates2Point5PercentIncentive()
    {
        // 1,000 USD @ 110.00 BDT/USD = 110,000 BDT
        // 2.5% Cash Incentive = 2,750 BDT
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-INW-001",
            remittanceAmount: new Money(1000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Mohammad Karim",
            senderCountry: "SAUDI ARABIA",
            senderBic: "NCBKSAJE",
            beneficiaryName: "Fatema Begum",
            beneficiaryAccountNumber: "0101123456789",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_MAKER_01");

        remittance.Direction.Should().Be(RemittanceDirection.Inward);
        remittance.Channel.Should().Be(RemittanceChannel.SwiftMt103);
        remittance.Status.Should().Be(CfrcRemittanceStatus.ReceivedAtCfrc);
        remittance.EquivalentBdtAmount.Amount.Should().Be(110000m);
        remittance.GovernmentIncentiveAmount.Amount.Should().Be(2750m);
        remittance.SanctionScreeningPassed.Should().BeFalse();
        remittance.IsTestKeyVerified.Should().BeTrue();
    }

    [Fact]
    public void InwardSwiftMt103_TradeProceeds_ZeroIncentiveAndTagsLcOrExp()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-TRD-002",
            remittanceAmount: new Money(50000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Tokyo Fashion Imports",
            senderCountry: "JAPAN",
            senderBic: "BOTKJPJT",
            beneficiaryName: "Dhaka Garments Ltd",
            beneficiaryAccountNumber: "0101999888777",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.TradeExportProceeds,
            linkedLcOrExpNumber: "EXP-2026-0099",
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-JP",
            makerUserId: "CFRC_MAKER_01");

        remittance.PurposeType.Should().Be(RemittancePurposeType.TradeExportProceeds);
        remittance.GovernmentIncentiveAmount.Amount.Should().Be(0m);
        remittance.LinkedExpNumber.Should().Be("EXP-2026-0099");
    }

    [Fact]
    public void InwardExchangeHouse_ValidTestedKey_Succeeds()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardFromExchangeHouse(
            referenceNumber: "REM-EXH-003",
            remittanceAmount: new Money(500m, _usd),
            exchangeRate: 110.00m,
            exchangeHouseCode: "AL_ANSARI_UAE",
            senderName: "Abul Hossain",
            senderCountry: "UAE",
            beneficiaryName: "Rokeya Sultana",
            beneficiaryAccountNumber: "0101555444333",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            testKeyUsed: "TK-UAE-998811",
            isTestKeyVerified: true,
            nostroAccountCode: "NOSTRO-USD-UAE",
            makerUserId: "CFRC_MAKER_01");

        remittance.Channel.Should().Be(RemittanceChannel.ExchangeHouseEft);
        remittance.TestKeyUsed.Should().Be("TK-UAE-998811");
        remittance.IsTestKeyVerified.Should().BeTrue();
        remittance.GovernmentIncentiveAmount.Amount.Should().Be(1375m); // 500 * 110 * 0.025
    }

    [Fact]
    public void InwardExchangeHouse_MissingOrUnverifiedTestedKey_Throws()
    {
        var act = () => CfrcRemittanceTransaction.ReceiveInwardFromExchangeHouse(
            referenceNumber: "REM-EXH-004",
            remittanceAmount: new Money(500m, _usd),
            exchangeRate: 110.00m,
            exchangeHouseCode: "AL_ANSARI_UAE",
            senderName: "Abul Hossain",
            senderCountry: "UAE",
            beneficiaryName: "Rokeya Sultana",
            beneficiaryAccountNumber: "0101555444333",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            testKeyUsed: "TK-000",
            isTestKeyVerified: false,
            nostroAccountCode: "NOSTRO-USD-UAE",
            makerUserId: "CFRC_MAKER_01");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Regulatory Invariant Violation [BRPD 5.3.3]*");
    }

    [Fact]
    public void OutwardSwiftMt103_GeneratesValidSwiftFinText()
    {
        var remittance = CfrcRemittanceTransaction.CreateOutwardSwiftMt103(
            referenceNumber: "REM-OUT-005",
            remittanceAmount: new Money(25000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Apex Footwear Bangladesh",
            senderAccountNumber: "0101888777666",
            beneficiaryName: "Italian Chemical Suppliers SpA",
            beneficiaryCountry: "ITALY",
            beneficiaryBic: "BCITITMM",
            beneficiaryAccountNumber: "IT60X0542811101000000123456",
            purposeType: RemittancePurposeType.TradeImportPayment,
            nostroAccountCode: "NOSTRO-USD-CITI",
            linkedLcNumber: "LC-2026-IMP-101",
            makerUserId: "CFRC_MAKER_01");

        remittance.Direction.Should().Be(RemittanceDirection.Outward);
        remittance.Channel.Should().Be(RemittanceChannel.SwiftMt103);
        remittance.SwiftMt103Text.Should().Contain(":20:REM-OUT-005");
        remittance.SwiftMt103Text.Should().Contain(":32A:");
        remittance.SwiftMt103Text.Should().Contain("USD25000.00");
        remittance.SwiftMt103Text.Should().Contain(":50K:/0101888777666");
        remittance.SwiftMt103Text.Should().Contain(":59:/IT60X0542811101000000123456");
        remittance.SwiftMt103Text.Should().Contain(":71A:SHA");
    }

    [Fact]
    public void IssueForeignDemandDraft_SetsFddPropertiesAndTestedKey()
    {
        var remittance = CfrcRemittanceTransaction.IssueForeignDemandDraftAgainstLc(
            referenceNumber: "FDD-2026-006",
            linkedLcNumber: "LC-2026-IMP-202",
            fddAmount: new Money(10000m, _usd),
            exchangeRate: 110.00m,
            applicantName: "Chittagong Trading House",
            beneficiaryName: "Singapore Electronics Pte",
            draweeNostroBankBic: "DBSSSGSG",
            nostroAccountCode: "NOSTRO-USD-DBS",
            makerUserId: "CFRC_MAKER_01");

        remittance.Direction.Should().Be(RemittanceDirection.Outward);
        remittance.Channel.Should().Be(RemittanceChannel.ForeignDemandDraft);
        remittance.LinkedLcNumber.Should().Be("LC-2026-IMP-202");
        remittance.TestKeyUsed.Should().StartWith("TK-FDD-");
        remittance.IsTestKeyVerified.Should().BeTrue();
    }

    [Fact]
    public void IssueLcyPayOrder_PositiveAmountAndLinkedLc_Succeeds()
    {
        var remittance = CfrcRemittanceTransaction.IssueLcyPayOrderAgainstLc(
            referenceNumber: "PO-2026-007",
            linkedLcNumber: "LC-2026-IMP-303",
            payOrderAmountBdt: new Money(150000m, _bdt),
            applicantName: "Padma Textiles Ltd",
            beneficiaryName: "Local Clearing Agent Ltd",
            makerUserId: "CFRC_MAKER_01");

        remittance.Direction.Should().Be(RemittanceDirection.Outward);
        remittance.Channel.Should().Be(RemittanceChannel.LcyPayOrderAgainstLc);
        remittance.EquivalentBdtAmount.Amount.Should().Be(150000m);
        remittance.ExchangeRate.Should().Be(1.0m);
    }

    [Fact]
    public void SanctionScreening_PassAndBlock_TransitionsStatus()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-SANC-008",
            remittanceAmount: new Money(1000m, _usd),
            exchangeRate: 110.00m,
            senderName: "John Doe",
            senderCountry: "USA",
            senderBic: "CHASUS33",
            beneficiaryName: "Jane Doe",
            beneficiaryAccountNumber: "0101111222333",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_MAKER_01");

        remittance.Status.Should().Be(CfrcRemittanceStatus.ReceivedAtCfrc);

        remittance.PassSanctionScreening("SANCTION_OFFICER_01", "UNSCR Match negative.");
        remittance.SanctionScreeningPassed.Should().BeTrue();
        remittance.Status.Should().Be(CfrcRemittanceStatus.PendingApproval);

        // Sanction block test
        var remittanceBlocked = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-SANC-009",
            remittanceAmount: new Money(1000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Blocked Entity",
            senderCountry: "IRAN",
            senderBic: "IRANIRTH",
            beneficiaryName: "Recipient",
            beneficiaryAccountNumber: "0101111222444",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_MAKER_01");

        remittanceBlocked.FlagSanctionHit("SANCTION_OFFICER_01", "Designated individual on OFAC/UNSCR list.");
        remittanceBlocked.SanctionScreeningPassed.Should().BeFalse();
        remittanceBlocked.Status.Should().Be(CfrcRemittanceStatus.SanctionBlocked);
    }

    [Fact]
    public void CfrcChecker_SameAsMaker_ViolatesSegregationOfDuties()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-SOD-010",
            remittanceAmount: new Money(1000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Karim",
            senderCountry: "UK",
            senderBic: "BARCGB22",
            beneficiaryName: "Rahim",
            beneficiaryAccountNumber: "0101777888999",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_OFFICER_SAME");

        remittance.PassSanctionScreening("SANCTION_OFFICER");

        var act = () => remittance.AuthorizeCfrc("CFRC_OFFICER_SAME");
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Regulatory Invariant Violation [BRPD 5.3.2]: Segregation of Duties violated*");
    }

    [Fact]
    public void CfrcChecker_WithoutPassingSanctionScreening_ViolatesSanctionInvariant()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-SAN-011",
            remittanceAmount: new Money(1000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Karim",
            senderCountry: "UK",
            senderBic: "BARCGB22",
            beneficiaryName: "Rahim",
            beneficiaryAccountNumber: "0101777888999",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_MAKER_01");

        // Do not pass sanction screening! Status is ReceivedAtCfrc.
        var act = () => remittance.AuthorizeCfrc("CFRC_CHECKER_02");
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Regulatory Invariant Violation [BRPD 5.0]: Sanction screening must pass*");
    }

    [Fact]
    public void CfrcChecker_ValidAuthorizationAndSettlement_TransitionsToSettled()
    {
        var remittance = CfrcRemittanceTransaction.ReceiveInwardSwiftMt103(
            referenceNumber: "REM-OK-012",
            remittanceAmount: new Money(2000m, _usd),
            exchangeRate: 110.00m,
            senderName: "Ali",
            senderCountry: "QATAR",
            senderBic: "QNBAQAQA",
            beneficiaryName: "Hasan",
            beneficiaryAccountNumber: "0101222333444",
            beneficiaryRoutingNumber: "010123456",
            beneficiaryBankName: "CBS Bank Ltd",
            purposeType: RemittancePurposeType.WageEarnerFamilySupport,
            linkedLcOrExpNumber: null,
            swiftMt103Text: "{1:F01...}",
            nostroAccountCode: "NOSTRO-USD-CITI",
            makerUserId: "CFRC_MAKER_01");

        remittance.PassSanctionScreening("SANCTION_OFFICER_01");
        remittance.AuthorizeCfrc("CFRC_CHECKER_02");

        remittance.Status.Should().Be(CfrcRemittanceStatus.Approved);
        remittance.CfrcCheckerUserId.Should().Be("CFRC_CHECKER_02");

        remittance.SettleAndDisburse("VCH-2026-REM-001");
        remittance.Status.Should().Be(CfrcRemittanceStatus.Settled);
        remittance.DisbursedVoucherNumber.Should().Be("VCH-2026-REM-001");

        remittance.MarkEodReconciled();
        remittance.Status.Should().Be(CfrcRemittanceStatus.ReconciledEod);
    }

    [Fact]
    public void CfrcReconciliationBatch_BalancedItems_FinalizesWithBalancedStatus()
    {
        var batch = CfrcReconciliationBatch.Create(
            batchId: Guid.NewGuid(),
            batchNumber: "CFRC-REC-20261115-CITI",
            batchDate: new DateOnly(2026, 11, 15),
            nostroAccountCode: "NOSTRO-USD-CITI",
            currencyCode: "USD",
            officerUserId: "RECON_OFFICER_01");

        batch.AddReconciliationItem(
            referenceNumber: "REM-001",
            direction: RemittanceDirection.Inward,
            ledgerAmount: new Money(1000m, _usd),
            statementAmount: new Money(1000m, _usd));

        batch.AddReconciliationItem(
            referenceNumber: "REM-002",
            direction: RemittanceDirection.Outward,
            ledgerAmount: new Money(500m, _usd),
            statementAmount: new Money(500m, _usd));

        batch.FinalizeBatch();

        batch.Status.Should().Be(CfrcReconciliationStatus.Balanced);
        batch.TotalExecutedCount.Should().Be(2);
        batch.TotalMatchedCount.Should().Be(2);
        batch.TotalDiscrepancyAmount.Amount.Should().Be(0m);
        batch.TotalInwardAmount.Amount.Should().Be(1000m);
        batch.TotalOutwardAmount.Amount.Should().Be(500m);
        batch.ClosedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public void CfrcReconciliationBatch_DiscrepantItems_FinalizesWithDiscrepantStatus()
    {
        var batch = CfrcReconciliationBatch.Create(
            batchId: Guid.NewGuid(),
            batchNumber: "CFRC-REC-20261115-DISC",
            batchDate: new DateOnly(2026, 11, 15),
            nostroAccountCode: "NOSTRO-USD-CITI",
            currencyCode: "USD",
            officerUserId: "RECON_OFFICER_01");

        batch.AddReconciliationItem(
            referenceNumber: "REM-003",
            direction: RemittanceDirection.Inward,
            ledgerAmount: new Money(1000m, _usd),
            statementAmount: new Money(950m, _usd),
            discrepancyNotes: "Nostro correspondent deducted 50 USD handling fee");

        batch.FinalizeBatch();

        batch.Status.Should().Be(CfrcReconciliationStatus.Discrepant);
        batch.TotalExecutedCount.Should().Be(1);
        batch.TotalMatchedCount.Should().Be(0);
        batch.TotalDiscrepancyAmount.Amount.Should().Be(50m);
    }
}
