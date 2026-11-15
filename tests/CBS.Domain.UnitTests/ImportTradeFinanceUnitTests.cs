using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Xunit;

namespace CBS.Domain.UnitTests;

// ARCHITECTURAL INTENT:
// Automated unit test suite verifying Module 5.1 (Import Trade Finance) invariants,
// UCP 600 5-banking-day discrepancy refusal window, post-import loan tenor bounds,
// and customs Bill of Entry matching under Bangladesh Bank BRPD Circular No. 12 (13 May 2024).
public class ImportTradeFinanceUnitTests
{
    private readonly Currency _usd = Currency.Create("USD", "USD", "$");
    private readonly Currency _bdt = Currency.Create("BDT", "BDT", "Tk");

    private DocumentaryCredit CreateTestIssuedLc(
        string lcNumber = "00124ILC000001",
        decimal amount = 100000m,
        decimal margin = 20000m,
        string maker = "MAKER_01",
        string checker = "CHECKER_02")
    {
        var lc = DocumentaryCredit.CreateDraft(
            lcNumber: lcNumber,
            type: LcType.ImportSight,
            applicantId: Guid.NewGuid(),
            beneficiaryName: "Tokyo Steel Exports Corp",
            beneficiaryAddress: "Chiyoda-ku, Tokyo, Japan",
            beneficiaryCountry: "Japan",
            advisingBankBic: "BOTKJPJT",
            advisingBankName: "Bank of Tokyo-Mitsubishi UFJ",
            amount: new Money(amount, _usd),
            cashMarginAmount: new Money(margin, _usd),
            tolerancePercentage: 5.0m,
            issueDate: DateTime.UtcNow,
            expiryDate: DateTime.UtcNow.AddDays(90),
            expiryPlace: "Tokyo, Japan",
            latestShipmentDate: DateTime.UtcNow.AddDays(60),
            portOfLoading: "Yokohama, Japan",
            portOfDischarge: "Chittagong, Bangladesh",
            goodsDescription: "Prime Cold Rolled Steel Coils",
            hsCode: HsCode.Create("7209.15"),
            incoterm: Incoterm.CFR,
            ircNumber: "IRC-99887766",
            isIrcValid: true,
            isCibDefaulter: false,
            tbmlResult: TbmlScreeningResult.Evaluate(false, 800m, 700m, 900m, "Yokohama", "Chittagong", false),
            makerUserId: maker);

        lc.AuthorizeAndIssue(checker);
        return lc;
    }

    [Fact]
    public void SetTradeDetails_CapturesRegulatoryLcaImpAndInsuranceCredentials()
    {
        // Arrange
        var lc = CreateTestIssuedLc();

        // Act
        lc.SetTradeDetails(
            lcaNumber: "LCA-2024-5541",
            impFormNumber: "IMP-99812",
            proformaInvoiceNumber: "PI-TYO-771",
            proformaInvoiceDate: DateTime.UtcNow.AddDays(-10),
            insuranceCoverNoteNumber: "ICN-GREEN-DELTA-881",
            insuranceCompanyName: "Green Delta Insurance PLC",
            insuranceDate: DateTime.UtcNow.AddDays(-5),
            insurancePremiumAmount: new Money(1200m, _usd),
            requiresPsi: true,
            psiCompanyName: "Bureau Veritas Bangladesh");

        // Assert
        Assert.Equal("LCA-2024-5541", lc.LcaNumber);
        Assert.Equal("IMP-99812", lc.ImpFormNumber);
        Assert.Equal("PI-TYO-771", lc.ProformaInvoiceNumber);
        Assert.Equal("ICN-GREEN-DELTA-881", lc.InsuranceCoverNoteNumber);
        Assert.True(lc.RequiresPsi);
        Assert.Equal("Bureau Veritas Bangladesh", lc.PsiCompanyName);
    }

    [Fact]
    public void DraftAmendment_IncreasesSequenceMonotonically()
    {
        // Arrange
        var lc = CreateTestIssuedLc();

        // Act
        var a1 = lc.DraftAmendment(1, new Money(10000m, _usd), lc.ExpiryDate.AddDays(15), lc.LatestShipmentDate.AddDays(15), "Increase LC amount and extend shipment", "MAKER_01");

        // Assert
        Assert.Equal(1, a1.AmendmentNumber);
        Assert.Single(lc.Amendments);
        Assert.False(a1.IsAuthorized);
    }

    [Fact]
    public void DraftAmendment_InvalidSequence_ThrowsException()
    {
        // Arrange
        var lc = CreateTestIssuedLc();

        // Act & Assert (Attempting to jump sequence to #3 when #1 is expected)
        Assert.Throws<InvalidOperationException>(() =>
            lc.DraftAmendment(3, new Money(5000m, _usd), null, null, "Invalid jump", "MAKER_01"));
    }

    [Fact]
    public void AuthorizeAmendment_SeparationOfDuties_MakerCannotAuthorizeOwnAmendment()
    {
        // Arrange
        var lc = CreateTestIssuedLc();
        lc.DraftAmendment(1, new Money(5000m, _usd), null, null, "Increase amount", "MAKER_01");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            lc.AuthorizeAmendment(1, "MAKER_01"));

        Assert.Contains("Dual-control separation of duty enforced", ex.Message);
    }

    [Fact]
    public void AuthorizeAmendment_UpdatesLcAmountAndGeneratesMt707()
    {
        // Arrange
        var lc = CreateTestIssuedLc(amount: 100000m);
        lc.DraftAmendment(1, new Money(25000m, _usd), lc.ExpiryDate.AddDays(30), null, "Value increase", "MAKER_01");

        // Act
        var authorized = lc.AuthorizeAmendment(1, "CHECKER_05");

        // Assert
        Assert.True(authorized.IsAuthorized);
        Assert.NotNull(authorized.Mt707Message);
        Assert.Contains(":26E:1", authorized.Mt707Message.RawMessageText);
        Assert.Contains(":32B:USD25000.00", authorized.Mt707Message.RawMessageText);
        Assert.Equal(125000m, lc.Amount.Amount); // 100k + 25k
    }

    [Fact]
    public void Amendment_CannotDecreaseAmountBelowAlreadyUtilizedBills()
    {
        // Arrange
        var lc = CreateTestIssuedLc(amount: 100000m);
        lc.RecordBillUtilization(new Money(70000m, _usd)); // 70k utilized

        // Act & Assert (Attempting to decrease by 40k -> new amount 60k < 70k utilized)
        var ex = Assert.Throws<InvalidOperationException>(() =>
            lc.DraftAmendment(1, new Money(-40000m, _usd), null, null, "Excessive reduction", "MAKER_01"));

        Assert.Contains("Cannot decrease LC amount below already utilized bill amount", ex.Message);
    }

    [Fact]
    public void LodgeBill_RecordsUtilizationAndTransitionsStatus()
    {
        // Arrange
        var lc = CreateTestIssuedLc(amount: 100000m);

        // Act
        var bill = ImportBill.Lodge(
            billNumber: "IB-00124ILC000001-01",
            lcNumber: lc.LcNumber,
            documentReceivedSerial: "DRS-2024-001",
            airwayBillOrBlNumber: "MOL-BL-887711",
            carrierName: "Mitsui O.S.K. Lines",
            vesselName: "MOL TRIUMPH",
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-10),
            invoiceNumber: "INV-TYO-991",
            billAmount: new Money(40000m, _usd),
            billDate: DateTime.UtcNow.AddDays(-10),
            maturityDate: DateTime.UtcNow.AddDays(80),
            paymentTerm: ImportPaymentTerm.Usance,
            presentingBankBic: "BOTKJPJT",
            makerUserId: "MAKER_01");

        lc.RecordBillUtilization(bill.BillAmount);

        // Assert
        Assert.Equal(ImportBillStatus.Lodged, bill.Status);
        Assert.Equal(40000m, lc.TotalUtilizedAmount.Amount);
        Assert.Equal(LcStatus.BillLodged, lc.Status);
    }

    [Fact]
    public void LodgeBill_ExceedingLcAmountPlusTolerance_ThrowsException()
    {
        // Arrange (100k LC with 5% tolerance -> max 105k)
        var lc = CreateTestIssuedLc(amount: 100000m);

        // Act & Assert (Attempting to utilize 110k)
        var ex = Assert.Throws<InvalidOperationException>(() =>
            lc.RecordBillUtilization(new Money(110000m, _usd)));

        Assert.Contains("exceeds available unutilized LC limit", ex.Message);
    }

    [Fact]
    public void Ucp600Refusal_Within5BankingDays_SucceedsAndGeneratesMt734()
    {
        // Arrange
        var bill = ImportBill.Lodge(
            billNumber: "IB-00124ILC000001-02",
            lcNumber: "00124ILC000001",
            documentReceivedSerial: "DRS-2024-002",
            airwayBillOrBlNumber: "BL-9922",
            carrierName: "NYK Line",
            vesselName: "NYK VEGA",
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-5),
            invoiceNumber: "INV-882",
            billAmount: new Money(50000m, _usd),
            billDate: DateTime.UtcNow.AddDays(-5),
            maturityDate: DateTime.UtcNow.AddDays(55),
            paymentTerm: ImportPaymentTerm.Sight,
            presentingBankBic: "BOTKJPJT",
            makerUserId: "MAKER_01");

        // Act (Refusal issued 3 days after lodgment -> within 5 days)
        var noticeDate = bill.LodgedAtUtc.AddDays(3);
        bill.NotifyDiscrepancyAndRefuse(
            discrepancies: "LATE SHIPMENT: SHIPPED AFTER LATEST SHIPMENT DATE; INVOICE VALUE MISMATCH",
            refusalNoticeDateUtc: noticeDate,
            checkerUserId: "CHECKER_03");

        // Assert
        Assert.Equal(ImportBillStatus.DiscrepantNotified, bill.Status);
        Assert.NotNull(bill.RefusalMt734Message);
        Assert.Contains(":77J:\nLATE SHIPMENT", bill.RefusalMt734Message.RawMessageText);
        Assert.Contains(":77B:\nHOLDING DOCUMENTS AT YOUR RISK", bill.RefusalMt734Message.RawMessageText);
    }

    [Fact]
    public void Ucp600Refusal_Past5BankingDays_ThrowsRegulatoryInvariantViolation()
    {
        // Arrange
        var bill = ImportBill.Lodge(
            billNumber: "IB-00124ILC000001-03",
            lcNumber: "00124ILC000001",
            documentReceivedSerial: "DRS-2024-003",
            airwayBillOrBlNumber: "BL-3311",
            carrierName: "ONE Ocean",
            vesselName: "ONE APUS",
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-15),
            invoiceNumber: "INV-331",
            billAmount: new Money(30000m, _usd),
            billDate: DateTime.UtcNow.AddDays(-15),
            maturityDate: DateTime.UtcNow.AddDays(45),
            paymentTerm: ImportPaymentTerm.Sight,
            presentingBankBic: "BOTKJPJT",
            makerUserId: "MAKER_01");

        // Act & Assert (Attempting refusal 6 days after lodgment -> UCP 600 precluded!)
        var noticeDate = bill.LodgedAtUtc.AddDays(6);
        var ex = Assert.Throws<InvalidOperationException>(() =>
            bill.NotifyDiscrepancyAndRefuse("DISCREPANCY", noticeDate, "CHECKER_03"));

        Assert.Contains("Regulatory Invariant Violation [BRPD 5.1.3-vi, UCP 600 Art 14(b)]", ex.Message);
        Assert.Contains("precluded from claiming the documents are discrepant", ex.Message);
    }

    [Fact]
    public void DiscrepancyWaiver_ApplicantWaiverEnablesAcceptance()
    {
        // Arrange
        var bill = ImportBill.Lodge(
            billNumber: "IB-00124ILC000001-04",
            lcNumber: "00124ILC000001",
            documentReceivedSerial: "DRS-2024-004",
            airwayBillOrBlNumber: "BL-5522",
            carrierName: "Hapag-Lloyd",
            vesselName: "AL DAHNA EXPRESS",
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-6),
            invoiceNumber: "INV-552",
            billAmount: new Money(45000m, _usd),
            billDate: DateTime.UtcNow.AddDays(-6),
            maturityDate: DateTime.UtcNow.AddDays(54),
            paymentTerm: ImportPaymentTerm.Usance,
            presentingBankBic: "BOTKJPJT",
            makerUserId: "MAKER_01",
            discrepancies: "PORT OF DISCHARGE SPELLING ANOMALY");

        // Act
        bill.AcceptDiscrepancyWithApplicantWaiver(
            applicantWaiverReference: "WAIVER-APP-2024-089",
            authorizedByUserId: "CHECKER_07",
            marginReleased: new Money(5000m, _usd));

        // Assert
        Assert.Equal(ImportBillStatus.Accepted, bill.Status);
        Assert.Equal("WAIVER-APP-2024-089", bill.ApplicantWaiverReference);
        Assert.Equal("CHECKER_07", bill.AcceptedByUserId);
        Assert.Equal(5000m, bill.ProportionateMarginReleased!.Amount);
    }

    [Fact]
    public void RetireBillDirectDebit_SetsRetiredDirectDebitStatus()
    {
        // Arrange
        var bill = ImportBill.Lodge(
            billNumber: "IB-00124ILC000001-05",
            lcNumber: "00124ILC000001",
            documentReceivedSerial: "DRS-2024-005",
            airwayBillOrBlNumber: "BL-7711",
            carrierName: "CMA CGM",
            vesselName: "CMA CGM ANTOINE",
            shippedOnBoardDate: DateTime.UtcNow.AddDays(-10),
            invoiceNumber: "INV-771",
            billAmount: new Money(25000m, _usd),
            billDate: DateTime.UtcNow.AddDays(-10),
            maturityDate: DateTime.UtcNow.AddDays(20),
            paymentTerm: ImportPaymentTerm.Sight,
            presentingBankBic: "BOTKJPJT",
            makerUserId: "MAKER_01");

        bill.AcceptCleanBill("CHECKER_04");

        // Act
        bill.RetireDirectDebit("201010001234", "MAKER_01");

        // Assert
        Assert.Equal(ImportBillStatus.RetiredDirectDebit, bill.Status);
        Assert.Contains("DIRECT_DEBIT_A/C:201010001234", bill.RetiredByPaymentMethod);
        Assert.NotNull(bill.RetiredAtUtc);
    }

    [Fact]
    public void PostImportLoan_TenorBoundsEnforced()
    {
        // Arrange & Act & Assert: PAD max 30 days
        var exPad = Assert.Throws<InvalidOperationException>(() =>
            PostImportLoanFacility.Create(
                loanAccountNumber: "PAD-2024-001",
                customerCif: "CIF-1001",
                lcNumber: "00124ILC000001",
                billNumber: "IB-001",
                loanType: PostImportLoanType.Pad,
                sanctionedAmount: new Money(50000m, _bdt),
                interestRate: 9.0m,
                disbursementDate: DateTime.UtcNow,
                tenorDays: 45, // Exceeds 30!
                disbursedByUserId: "OFFICER_01"));

        Assert.Contains("exceeds maximum statutory ceiling for Pad (30 days)", exPad.Message);

        // LTR max 90 days
        var exLtr = Assert.Throws<InvalidOperationException>(() =>
            PostImportLoanFacility.Create(
                loanAccountNumber: "LTR-2024-001",
                customerCif: "CIF-1001",
                lcNumber: "00124ILC000001",
                billNumber: "IB-001",
                loanType: PostImportLoanType.Ltr,
                sanctionedAmount: new Money(50000m, _bdt),
                interestRate: 9.0m,
                disbursementDate: DateTime.UtcNow,
                tenorDays: 120, // Exceeds 90!
                disbursedByUserId: "OFFICER_01"));

        Assert.Contains("exceeds maximum statutory ceiling for Ltr (90 days)", exLtr.Message);

        // Valid PAD within 30 days succeeds
        var pad = PostImportLoanFacility.Create(
            loanAccountNumber: "PAD-2024-002",
            customerCif: "CIF-1001",
            lcNumber: "00124ILC000001",
            billNumber: "IB-001",
            loanType: PostImportLoanType.Pad,
            sanctionedAmount: new Money(50000m, _bdt),
            interestRate: 9.0m,
            disbursementDate: DateTime.UtcNow,
            tenorDays: 30,
            disbursedByUserId: "OFFICER_01");

        Assert.Equal(PostImportLoanStatus.Active, pad.Status);
        Assert.Equal(30, pad.TenorDays);
    }

    [Fact]
    public void CustomsBillOfEntry_DeviationThreshold_FlagsCentralBankReporting()
    {
        // Case 1: Clean match (deviation <= 5%)
        var cleanBoe = ImportBillOfEntry.VerifyAndMatch(
            billOfEntryNumber: "BOE-CTG-2024-001",
            customsOfficeCode: "CTG-01",
            customsOfficeName: "Chittagong Custom House",
            billOfEntryDate: DateTime.UtcNow.AddDays(-2),
            lcNumber: "00124ILC000001",
            billNumber: "IB-001",
            hsCode: HsCode.Create("7209.15"),
            itemDescription: "Steel Coils",
            declaredQuantity: 100m,
            declaredValue: new Money(51000m, _usd),
            crfValue: new Money(50000m, _usd),
            commercialInvoiceValue: new Money(50000m, _usd), // 2% deviation
            verifiedByUserId: "CUSTOMS_OFFICER_01");

        Assert.Equal(BillOfEntryStatus.SubmittedAndMatched, cleanBoe.Status);
        Assert.False(cleanBoe.IsReportedToCentralBank);
        Assert.Equal(2.00m, cleanBoe.DeviationPercentage);

        // Case 2: Discrepancy > 5% (BRPD 5.1.9-vi)
        var discrepantBoe = ImportBillOfEntry.VerifyAndMatch(
            billOfEntryNumber: "BOE-CTG-2024-002",
            customsOfficeCode: "CTG-01",
            customsOfficeName: "Chittagong Custom House",
            billOfEntryDate: DateTime.UtcNow.AddDays(-2),
            lcNumber: "00124ILC000001",
            billNumber: "IB-002",
            hsCode: HsCode.Create("7209.15"),
            itemDescription: "Steel Coils",
            declaredQuantity: 100m,
            declaredValue: new Money(56000m, _usd),
            crfValue: new Money(50000m, _usd),
            commercialInvoiceValue: new Money(50000m, _usd), // 12% deviation > 5%
            verifiedByUserId: "CUSTOMS_OFFICER_01");

        Assert.Equal(BillOfEntryStatus.DiscrepancyReportedToBangladeshBank, discrepantBoe.Status);
        Assert.True(discrepantBoe.IsReportedToCentralBank);
        Assert.Equal(12.00m, discrepantBoe.DeviationPercentage);
    }

    [Fact]
    public void AdvanceImportPayment_Exceeding10kWithoutBbApproval_ThrowsRegulatoryViolation()
    {
        // Act & Assert (USD 25,000 without BB approval reference)
        var ex = Assert.Throws<InvalidOperationException>(() =>
            AdvanceImportPayment.Register(
                advanceReference: "ADV-2024-001",
                applicantId: Guid.NewGuid(),
                beneficiaryName: "Siemens AG",
                beneficiaryAddress: "Munich, Germany",
                beneficiaryCountry: "Germany",
                beneficiaryBankBic: "DBEUMM2X",
                proformaInvoiceNumber: "PI-SIE-998",
                remittanceAmount: new Money(25000m, _usd),
                remittanceDate: DateTime.UtcNow,
                makerUserId: "MAKER_01",
                bbApprovalReference: null)); // Missing BB approval!

        Assert.Contains("Regulatory Invariant Violation [BRPD 5.1.10-v]", ex.Message);
        Assert.Contains("exceeds statutory threshold of USD 10,000 without Bangladesh Bank permission reference", ex.Message);
    }

    [Fact]
    public void InwardCollection_DpRequiresZeroTenor_DaRequiresAcceptanceBeforeSettlement()
    {
        // DP with non-zero tenor must throw
        Assert.Throws<InvalidOperationException>(() =>
            InwardDocumentaryCollection.Register(
                collectionNumber: "IC-DP-001",
                remittingBankBic: "CHASUS33",
                remittingBankReference: "REM-001",
                draweeCif: "CIF-2001",
                draweeName: "Dhaka Garments Ltd",
                drawerName: "Cotton Exports USA",
                drawerCountry: "USA",
                collectionType: InwardCollectionType.DocumentsAgainstPayment_DP,
                billAmount: new Money(20000m, _usd),
                lodgedDate: DateTime.UtcNow,
                tenorDays: 30, // Invalid for DP!
                makerUserId: "MAKER_01"));

        // Valid DA collection
        var da = InwardDocumentaryCollection.Register(
            collectionNumber: "IC-DA-001",
            remittingBankBic: "CHASUS33",
            remittingBankReference: "REM-002",
            draweeCif: "CIF-2001",
            draweeName: "Dhaka Garments Ltd",
            drawerName: "Cotton Exports USA",
            drawerCountry: "USA",
            collectionType: InwardCollectionType.DocumentsAgainstAcceptance_DA,
            billAmount: new Money(20000m, _usd),
            lodgedDate: DateTime.UtcNow,
            tenorDays: 60,
            makerUserId: "MAKER_01");

        // Attempting to settle DA before acceptance must throw
        Assert.Throws<InvalidOperationException>(() =>
            da.SettlePayment("REF-001", "SETTLER_01"));

        // Accept then settle
        da.AcceptByDrawee("CHECKER_01");
        da.SettlePayment("REF-001", "SETTLER_01");

        Assert.Equal(InwardCollectionStatus.PaidAndSettled, da.Status);
    }
}
