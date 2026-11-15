using CBS.Domain.TradeFinance;

namespace CBS.Application.TradeFinance;

// ARCHITECTURAL INTENT:
// Persistence contract for Module 5.1 (Import Trade Finance) covering LC lifecycle,
// amendments, import bills, post-import loans, customs bills of entry, advance payments, and collections.
public interface IImportTradeFinanceRepository
{
    // Documentary Credit
    Task<DocumentaryCredit?> GetLcByNumberAsync(string lcNumber, CancellationToken cancellationToken = default);
    Task<DocumentaryCredit?> GetLcByNumberForUpdateAsync(string lcNumber, CancellationToken cancellationToken = default);
    Task AddLcAsync(DocumentaryCredit lc, CancellationToken cancellationToken = default);
    Task UpdateLcAsync(DocumentaryCredit lc, CancellationToken cancellationToken = default);
    Task AddAmendmentAsync(ImportLcAmendment amendment, CancellationToken cancellationToken = default);

    // Import Bill
    Task<ImportBill?> GetBillByNumberAsync(string billNumber, CancellationToken cancellationToken = default);
    Task<ImportBill?> GetBillByNumberForUpdateAsync(string billNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ImportBill>> GetBillsByLcNumberAsync(string lcNumber, CancellationToken cancellationToken = default);
    Task AddBillAsync(ImportBill bill, CancellationToken cancellationToken = default);
    Task UpdateBillAsync(ImportBill bill, CancellationToken cancellationToken = default);

    // Post-Import Loan (PAD / LTR / EDF / UPAS)
    Task<PostImportLoanFacility?> GetPostImportLoanByNumberAsync(string loanAccountNumber, CancellationToken cancellationToken = default);
    Task<PostImportLoanFacility?> GetPostImportLoanByNumberForUpdateAsync(string loanAccountNumber, CancellationToken cancellationToken = default);
    Task AddPostImportLoanAsync(PostImportLoanFacility loan, CancellationToken cancellationToken = default);
    Task UpdatePostImportLoanAsync(PostImportLoanFacility loan, CancellationToken cancellationToken = default);

    // Customs Bill of Entry
    Task<ImportBillOfEntry?> GetBillOfEntryByNumberAsync(string billOfEntryNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ImportBillOfEntry>> GetBillsOfEntryByLcNumberAsync(string lcNumber, CancellationToken cancellationToken = default);
    Task AddBillOfEntryAsync(ImportBillOfEntry boe, CancellationToken cancellationToken = default);

    // Advance Import Payment
    Task<AdvanceImportPayment?> GetAdvancePaymentByReferenceAsync(string advanceReference, CancellationToken cancellationToken = default);
    Task<AdvanceImportPayment?> GetAdvancePaymentByReferenceForUpdateAsync(string advanceReference, CancellationToken cancellationToken = default);
    Task AddAdvancePaymentAsync(AdvanceImportPayment payment, CancellationToken cancellationToken = default);
    Task UpdateAdvancePaymentAsync(AdvanceImportPayment payment, CancellationToken cancellationToken = default);

    // Inward Documentary Collection
    Task<InwardDocumentaryCollection?> GetInwardCollectionByNumberAsync(string collectionNumber, CancellationToken cancellationToken = default);
    Task<InwardDocumentaryCollection?> GetInwardCollectionByNumberForUpdateAsync(string collectionNumber, CancellationToken cancellationToken = default);
    Task AddInwardCollectionAsync(InwardDocumentaryCollection collection, CancellationToken cancellationToken = default);
    Task UpdateInwardCollectionAsync(InwardDocumentaryCollection collection, CancellationToken cancellationToken = default);
}
