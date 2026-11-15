using CBS.Application.TradeFinance.DTOs;

namespace CBS.Application.TradeFinance.Services;

// ARCHITECTURAL INTENT:
// Service contract for Module 5.2 (Export Operations Engine) orchestrating Export LC advice,
// 3-Phase EXP Subsystem, Export Bills, Packing Credit, 7-Tier Proceeds Realization, and PRCs.
public interface IExportTradeFinanceService
{
    // Master Export LC
    Task<ExportLcAdviceResponse> AdviseMasterExportLcAsync(AdviseExportLcRequest request, CancellationToken ct = default);
    Task<ExportLcAdviceResponse> AuthorizeMasterExportLcAsync(string masterLcNumber, string checkerUserId, CancellationToken ct = default);
    Task<ExportLcAdviceResponse> MarkLienForBtbAsync(MarkExportLcLienRequest request, CancellationToken ct = default);
    Task<ExportLcAdviceResponse> GetMasterLcByNumberAsync(string masterLcNumber, CancellationToken ct = default);

    // 3-Phase EXP Regulatory Subsystem (BRPD 5.2.2, 5.2.7)
    Task<ExpFormResponse> IssueExpFormPhase1Async(IssueExpFormPhase1Request request, CancellationToken ct = default);
    Task<ExpFormResponse> EndorseExpCustomsPhase2Async(EndorseExpCustomsPhase2Request request, CancellationToken ct = default);
    Task<ExpFormResponse> GetExpFormByNumberAsync(string expNumber, CancellationToken ct = default);

    // Export Bills (FDBP / FDBC / IDBP) (BRPD 5.2.2, 5.2.6)
    Task<ExportBillResponse> LodgeExportBillAsync(LodgeExportBillRequest request, CancellationToken ct = default);
    Task<ExportBillResponse> NegotiateFdbpBillAsync(NegotiateFdbpBillRequest request, CancellationToken ct = default);
    Task<ExportBillResponse> RecordDraweeAcceptanceAsync(DraweeAcceptExportBillRequest request, CancellationToken ct = default);
    Task<ExportBillResponse> DiscountExportBillAsync(DiscountExportBillRequest request, CancellationToken ct = default);
    Task<ExportBillResponse> GetExportBillByNumberAsync(string billNumber, CancellationToken ct = default);

    // Pre-Shipment Packing Credit (PC) (BRPD 5.2.3)
    Task<PackingCreditResponse> BookPackingCreditAsync(BookPackingCreditRequest request, CancellationToken ct = default);
    Task<PackingCreditResponse> AuthorizePackingCreditAsync(string accountNumber, string checkerUserId, CancellationToken ct = default);
    Task<PackingCreditResponse> DisbursePackingCreditAsync(DisbursePackingCreditRequest request, CancellationToken ct = default);
    Task<PackingCreditResponse> GetPackingCreditByNumberAsync(string accountNumber, CancellationToken ct = default);

    // Proceeds Realization Waterfall & PRC (BRPD 5.2.4, 5.2.8, 5.2.9, 5.2.10)
    Task<ProceedsDistributionResponse> ExecuteProceedsWaterfallAsync(ExecuteProceedsRealizationWaterfallRequest request, CancellationToken ct = default);
    Task<ProceedsRealizationCertificateResponse> GetPrcByNumberAsync(string prcNumber, CancellationToken ct = default);
    Task<ProceedsRealizationCertificateResponse> ClaimCashSubsidyAsync(ClaimCashSubsidyRequest request, CancellationToken ct = default);
    Task<EvaluateOverdueExportBillsResponse> EvaluateOverdueExportBillsAsync(DateTime asOfDate, CancellationToken ct = default);
}
