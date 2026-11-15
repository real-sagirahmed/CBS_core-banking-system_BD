using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;

namespace CBS.Application.TradeFinance;

// ARCHITECTURAL INTENT:
// Persistence contract for Module 5.2 (Export Operations Engine) covering Master Export LCs,
// 3-Phase EXP Tracking, Export Bills (FDBP/FDBC/IDBP), Packing Credit facilities, and PRCs.
public interface IExportTradeFinanceRepository
{
    // Master Export LC
    Task<MasterExportLc?> GetMasterLcByNumberAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task<MasterExportLc?> GetMasterLcForUpdateAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task AddMasterLcAsync(MasterExportLc masterExportLc, CancellationToken cancellationToken = default);
    Task UpdateMasterLcAsync(MasterExportLc masterExportLc, CancellationToken cancellationToken = default);

    // 3-Phase EXP Regulatory Tracking
    Task<ExpRegulatoryTracking?> GetExpByNumberAsync(string expNumber, CancellationToken cancellationToken = default);
    Task<ExpRegulatoryTracking?> GetExpForUpdateAsync(string expNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpRegulatoryTracking>> GetExpsByExporterAsync(Guid exporterCustomerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpRegulatoryTracking>> GetOverdueExpsByExporterAsync(Guid exporterCustomerId, DateTime asOfDate, CancellationToken cancellationToken = default);
    Task AddExpAsync(ExpRegulatoryTracking exp, CancellationToken cancellationToken = default);
    Task UpdateExpAsync(ExpRegulatoryTracking exp, CancellationToken cancellationToken = default);

    // Export Bills (FDBP / FDBC / IDBP)
    Task<ExportBill?> GetBillByNumberAsync(string billNumber, CancellationToken cancellationToken = default);
    Task<ExportBill?> GetBillForUpdateAsync(string billNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExportBill>> GetBillsByMasterLcAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExportBill>> GetAllActiveBillsAsync(CancellationToken cancellationToken = default);
    Task AddBillAsync(ExportBill bill, CancellationToken cancellationToken = default);
    Task UpdateBillAsync(ExportBill bill, CancellationToken cancellationToken = default);

    // Pre-Shipment Packing Credit (PC)
    Task<PackingCreditFacility?> GetPackingCreditByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
    Task<PackingCreditFacility?> GetPackingCreditForUpdateAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PackingCreditFacility>> GetPackingCreditsByMasterLcAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task AddPackingCreditAsync(PackingCreditFacility facility, CancellationToken cancellationToken = default);
    Task UpdatePackingCreditAsync(PackingCreditFacility facility, CancellationToken cancellationToken = default);

    // Proceeds Realization Certificate (PRC)
    Task<ProceedsRealizationCertificate?> GetPrcByNumberAsync(string prcNumber, CancellationToken cancellationToken = default);
    Task<ProceedsRealizationCertificate?> GetPrcByExpNumberAsync(string expNumber, CancellationToken cancellationToken = default);
    Task AddPrcAsync(ProceedsRealizationCertificate prc, CancellationToken cancellationToken = default);
    Task UpdatePrcAsync(ProceedsRealizationCertificate prc, CancellationToken cancellationToken = default);

    // Distribution Audit
    Task AddDistributionRecordAsync(ExportProceedsDistributionRecord record, CancellationToken cancellationToken = default);
}
