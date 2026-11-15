using CBS.Application.TradeFinance.DTOs;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Service orchestration interface for Module 5.1 (Import Trade Finance).
public interface IImportTradeFinanceService
{
    Task SetTradeDetailsAsync(SetLcTradeDetailsRequest request, CancellationToken ct = default);
    Task<LcAmendmentResponse> DraftAmendmentAsync(DraftLcAmendmentRequest request, CancellationToken ct = default);
    Task<LcAmendmentResponse> AuthorizeAmendmentAsync(AuthorizeLcAmendmentRequest request, CancellationToken ct = default);
    Task<ImportBillResponse> LodgeBillAsync(LodgeImportBillRequest request, CancellationToken ct = default);
    Task<ImportBillResponse> RefuseDiscrepancyAsync(DiscrepancyRefusalRequest request, CancellationToken ct = default);
    Task<ImportBillResponse> AcceptBillAsync(AcceptImportBillRequest request, CancellationToken ct = default);
    Task<ImportBillResponse> RetireBillDirectDebitAsync(RetireImportBillDirectDebitRequest request, CancellationToken ct = default);
    Task<ImportBillResponse> RetireBillByLoanAsync(RetireImportBillByLoanRequest request, CancellationToken ct = default);
    Task<ImportBillOfEntryResponse> VerifyCustomsBoeAsync(VerifyCustomsBillOfEntryRequest request, CancellationToken ct = default);
    Task<AdvanceImportPaymentResponse> RegisterAdvancePaymentAsync(RegisterAdvanceImportPaymentRequest request, CancellationToken ct = default);
    Task<AdvanceImportPaymentResponse> AuthorizeAdvancePaymentAsync(AuthorizeAdvanceImportPaymentRequest request, CancellationToken ct = default);
    Task<AdvanceImportPaymentResponse> TagAdvanceBoeAsync(TagAdvanceBoeRequest request, CancellationToken ct = default);
    Task<InwardCollectionResponse> RegisterInwardCollectionAsync(RegisterInwardCollectionRequest request, CancellationToken ct = default);
    Task<InwardCollectionResponse> AcceptInwardCollectionAsync(string collectionNumber, string checkerUserId, CancellationToken ct = default);
    Task<InwardCollectionResponse> SettleInwardCollectionAsync(string collectionNumber, string paymentReference, string settledByUserId, CancellationToken ct = default);
    Task<ImportLcDossierResponse> GetLcDossierAsync(string lcNumber, CancellationToken ct = default);
    Task<ImportBillResponse> GetBillAsync(string billNumber, CancellationToken ct = default);
}
