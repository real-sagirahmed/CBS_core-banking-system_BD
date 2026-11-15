using CBS.Domain.Enums;

namespace CBS.Application.TradeFinance.DTOs;

// ARCHITECTURAL INTENT:
// Data Transfer Objects for Module 5.1 (Import Trade Finance) covering the complete lifecycle:
// LC Trade Credentials, Amendments (MT707), Bill Lodgment, UCP 600 Refusal (MT734),
// Acceptance, Retirement (Direct Debit & Post-Import Loans PAD/LTR/EDF), Nostro Reimbursement (MT202),
// Customs Bill of Entry Matching, Advance Import Payments, and Inward Documentary Collections.

public sealed record SetLcTradeDetailsRequest(
    string LcNumber,
    string? LcaNumber,
    string? ImpFormNumber,
    string? ProformaInvoiceNumber,
    DateTime? ProformaInvoiceDate,
    string? InsuranceCoverNoteNumber,
    string? InsuranceCompanyName,
    DateTime? InsuranceDate,
    decimal? InsurancePremiumAmount,
    string? Currency,
    bool RequiresPsi,
    string? PsiCompanyName);

public sealed record DraftLcAmendmentRequest(
    string LcNumber,
    int AmendmentNumber,
    decimal AmountDelta,
    string Currency,
    DateTime? NewExpiryDate,
    DateTime? NewShipmentDate,
    string Narrative,
    string MakerUserId);

public sealed record AuthorizeLcAmendmentRequest(
    string LcNumber,
    int AmendmentNumber,
    string CheckerUserId,
    string IssuingBankBic = "S7BDBD2X");

public sealed record LcAmendmentResponse(
    string LcNumber,
    int AmendmentNumber,
    DateTime AmendmentDate,
    decimal AmountDelta,
    string Currency,
    DateTime? NewExpiryDate,
    DateTime? NewShipmentDate,
    string Narrative,
    string MakerUserId,
    string? CheckerUserId,
    bool IsAuthorized,
    DateTime? AuthorizedAtUtc,
    string? RawMt707Text);

public sealed record LodgeImportBillRequest(
    string BillNumber,
    string LcNumber,
    string DocumentReceivedSerial,
    string AirwayBillOrBlNumber,
    string CarrierName,
    string VesselName,
    DateTime ShippedOnBoardDate,
    string InvoiceNumber,
    decimal BillAmount,
    string Currency,
    DateTime BillDate,
    DateTime MaturityDate,
    ImportPaymentTerm PaymentTerm,
    string PresentingBankBic,
    string MakerUserId,
    string BranchCode = "001",
    string? Discrepancies = null);

public sealed record DiscrepancyRefusalRequest(
    string BillNumber,
    string Discrepancies,
    DateTime RefusalNoticeDateUtc,
    string CheckerUserId,
    string IssuingBankBic = "S7BDBD2X");

public sealed record AcceptImportBillRequest(
    string BillNumber,
    string CheckerUserId,
    string? ApplicantWaiverReference = null,
    decimal? MarginReleasedAmount = null);

public sealed record RetireImportBillDirectDebitRequest(
    string BillNumber,
    string CustomerDepositAccountNumber,
    decimal DebitAmount,
    string Currency,
    string MakerUserId,
    string CheckerUserId,
    string? NostroAccountBic = "CHASUS33");

public sealed record RetireImportBillByLoanRequest(
    string BillNumber,
    string LoanAccountNumber,
    string CustomerCif,
    PostImportLoanType LoanType,
    decimal LoanAmount,
    string Currency,
    decimal InterestRate,
    int TenorDays,
    string DisbursedByUserId,
    string CheckerUserId,
    string BranchCode = "001",
    string? NostroAccountBic = "CHASUS33");

public sealed record ImportBillResponse(
    string BillNumber,
    string LcNumber,
    string DocumentReceivedSerial,
    string AirwayBillOrBlNumber,
    string CarrierName,
    string VesselName,
    DateTime ShippedOnBoardDate,
    string InvoiceNumber,
    decimal BillAmount,
    string Currency,
    DateTime BillDate,
    DateTime MaturityDate,
    string PaymentTerm,
    string PresentingBankBic,
    string Status,
    DateTime LodgedAtUtc,
    string? Discrepancies,
    DateTime? RefusalNoticeSentAtUtc,
    string? RefusalMt734RawText,
    string? ApplicantWaiverReference,
    DateTime? AcceptedAtUtc,
    string? AcceptedByUserId,
    decimal? ProportionateMarginReleased,
    DateTime? RetiredAtUtc,
    string? RetiredByPaymentMethod,
    string? TaggedPostImportLoanAccountNumber,
    string MakerUserId,
    string? CheckerUserId,
    string BranchCode);

public sealed record PostImportLoanResponse(
    string LoanAccountNumber,
    string CustomerCif,
    string LcNumber,
    string BillNumber,
    string LoanType,
    decimal SanctionedAmount,
    decimal OutstandingPrincipal,
    decimal AccruedInterest,
    string Currency,
    decimal InterestRate,
    DateTime DisbursementDate,
    DateTime MaturityDate,
    int TenorDays,
    string Status,
    string DisbursedByUserId,
    string BranchCode);

public sealed record VerifyCustomsBillOfEntryRequest(
    string BillOfEntryNumber,
    string CustomsOfficeCode,
    string CustomsOfficeName,
    DateTime BillOfEntryDate,
    string LcNumber,
    string BillNumber,
    string HsCode,
    string ItemDescription,
    decimal DeclaredQuantity,
    decimal DeclaredValue,
    decimal CrfValue,
    decimal CommercialInvoiceValue,
    string Currency,
    string VerifiedByUserId,
    string BranchCode = "001");

public sealed record ImportBillOfEntryResponse(
    string BillOfEntryNumber,
    string CustomsOfficeCode,
    string CustomsOfficeName,
    DateTime BillOfEntryDate,
    string LcNumber,
    string BillNumber,
    string HsCode,
    string ItemDescription,
    decimal DeclaredQuantity,
    decimal DeclaredValue,
    decimal CrfValue,
    decimal CommercialInvoiceValue,
    string Currency,
    decimal DeviationPercentage,
    bool IsReportedToCentralBank,
    string Status,
    string VerifiedByUserId,
    DateTime VerifiedAtUtc,
    string BranchCode);

public sealed record RegisterAdvanceImportPaymentRequest(
    string AdvanceReference,
    Guid ApplicantId,
    string BeneficiaryName,
    string BeneficiaryAddress,
    string BeneficiaryCountry,
    string BeneficiaryBankBic,
    string ProformaInvoiceNumber,
    decimal RemittanceAmount,
    string Currency,
    DateTime RemittanceDate,
    string MakerUserId,
    string BranchCode = "001",
    string? BbApprovalReference = null);

public sealed record AuthorizeAdvanceImportPaymentRequest(
    string AdvanceReference,
    string CheckerUserId);

public sealed record TagAdvanceBoeRequest(
    string AdvanceReference,
    string BillOfEntryNumber);

public sealed record AdvanceImportPaymentResponse(
    string AdvanceReference,
    Guid ApplicantId,
    string BeneficiaryName,
    string BeneficiaryCountry,
    string BeneficiaryBankBic,
    string ProformaInvoiceNumber,
    decimal RemittanceAmount,
    string Currency,
    DateTime RemittanceDate,
    string? BbApprovalReference,
    string Status,
    string? TaggedBillOfEntryNumber,
    string MakerUserId,
    string? CheckerUserId,
    string BranchCode);

public sealed record RegisterInwardCollectionRequest(
    string CollectionNumber,
    string RemittingBankBic,
    string RemittingBankReference,
    string DraweeCif,
    string DraweeName,
    string DrawerName,
    string DrawerCountry,
    InwardCollectionType CollectionType,
    decimal BillAmount,
    string Currency,
    DateTime LodgedDate,
    int TenorDays,
    string MakerUserId,
    string BranchCode = "001");

public sealed record InwardCollectionResponse(
    string CollectionNumber,
    string RemittingBankBic,
    string RemittingBankReference,
    string DraweeCif,
    string DraweeName,
    string DrawerName,
    string DrawerCountry,
    string CollectionType,
    decimal BillAmount,
    string Currency,
    DateTime LodgedDate,
    int TenorDays,
    DateTime MaturityDate,
    string Status,
    DateTime? AcceptedAtUtc,
    DateTime? PaidAtUtc,
    string? PaymentReference,
    string? ProtestReason,
    string MakerUserId,
    string? CheckerUserId,
    string BranchCode);

public sealed record ImportLcDossierResponse(
    string LcNumber,
    string BranchCode,
    string Status,
    decimal TotalAmount,
    decimal TotalUtilizedAmount,
    decimal AvailableBalance,
    string Currency,
    decimal CashMarginAmount,
    DateTime IssueDate,
    DateTime ExpiryDate,
    DateTime LatestShipmentDate,
    string? LcaNumber,
    string? ImpFormNumber,
    string? InsuranceCoverNoteNumber,
    bool RequiresPsi,
    IReadOnlyList<LcAmendmentResponse> Amendments,
    IReadOnlyList<ImportBillResponse> Bills);
