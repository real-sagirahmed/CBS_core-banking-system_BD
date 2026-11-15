using CBS.Application.TradeFinance;
using CBS.Domain.Enums;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public class EfExportTradeFinanceRepository : IExportTradeFinanceRepository
{
    private readonly CbsDbContext _dbContext;

    public EfExportTradeFinanceRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    // Master Export LC
    public async Task<MasterExportLc?> GetMasterLcByNumberAsync(string masterLcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MasterExportLcs
            .FirstOrDefaultAsync(m => m.Id == masterLcNumber, cancellationToken);
    }

    public async Task<MasterExportLc?> GetMasterLcForUpdateAsync(string masterLcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.MasterExportLcs
            .FirstOrDefaultAsync(m => m.Id == masterLcNumber, cancellationToken);
    }

    public async Task AddMasterLcAsync(MasterExportLc masterExportLc, CancellationToken cancellationToken = default)
    {
        await _dbContext.MasterExportLcs.AddAsync(masterExportLc, cancellationToken);
    }

    public Task UpdateMasterLcAsync(MasterExportLc masterExportLc, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(masterExportLc).State == EntityState.Detached)
        {
            _dbContext.MasterExportLcs.Attach(masterExportLc);
        }
        return Task.CompletedTask;
    }

    // 3-Phase EXP Regulatory Tracking
    public async Task<ExpRegulatoryTracking?> GetExpByNumberAsync(string expNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExpRegulatoryTrackings
            .FirstOrDefaultAsync(e => e.Id == expNumber, cancellationToken);
    }

    public async Task<ExpRegulatoryTracking?> GetExpForUpdateAsync(string expNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExpRegulatoryTrackings
            .FirstOrDefaultAsync(e => e.Id == expNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<ExpRegulatoryTracking>> GetExpsByExporterAsync(Guid exporterCustomerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExpRegulatoryTrackings
            .Where(e => e.ExporterCustomerId == exporterCustomerId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExpRegulatoryTracking>> GetOverdueExpsByExporterAsync(Guid exporterCustomerId, DateTime asOfDate, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExpRegulatoryTrackings
            .Where(e => e.ExporterCustomerId == exporterCustomerId &&
                        e.Status != ExpTrackingStatus.Realized &&
                        e.RealizationDeadlineDate < asOfDate.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task AddExpAsync(ExpRegulatoryTracking exp, CancellationToken cancellationToken = default)
    {
        await _dbContext.ExpRegulatoryTrackings.AddAsync(exp, cancellationToken);
    }

    public Task UpdateExpAsync(ExpRegulatoryTracking exp, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(exp).State == EntityState.Detached)
        {
            _dbContext.ExpRegulatoryTrackings.Attach(exp);
        }
        return Task.CompletedTask;
    }

    // Export Bills
    public async Task<ExportBill?> GetBillByNumberAsync(string billNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExportBills
            .FirstOrDefaultAsync(b => b.Id == billNumber, cancellationToken);
    }

    public async Task<ExportBill?> GetBillForUpdateAsync(string billNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExportBills
            .FirstOrDefaultAsync(b => b.Id == billNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<ExportBill>> GetBillsByMasterLcAsync(string masterLcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExportBills
            .Where(b => b.MasterLcNumber == masterLcNumber)
            .OrderByDescending(b => b.LodgedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExportBill>> GetAllActiveBillsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ExportBills
            .Where(b => b.Status != ExportBillStatus.Realized && b.Status != ExportBillStatus.ConvertedToForcedLoan)
            .ToListAsync(cancellationToken);
    }

    public async Task AddBillAsync(ExportBill bill, CancellationToken cancellationToken = default)
    {
        await _dbContext.ExportBills.AddAsync(bill, cancellationToken);
    }

    public Task UpdateBillAsync(ExportBill bill, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(bill).State == EntityState.Detached)
        {
            _dbContext.ExportBills.Attach(bill);
        }
        return Task.CompletedTask;
    }

    // Packing Credit
    public async Task<PackingCreditFacility?> GetPackingCreditByNumberAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PackingCreditFacilities
            .FirstOrDefaultAsync(p => p.Id == accountNumber, cancellationToken);
    }

    public async Task<PackingCreditFacility?> GetPackingCreditForUpdateAsync(AccountNumber accountNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PackingCreditFacilities
            .FirstOrDefaultAsync(p => p.Id == accountNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<PackingCreditFacility>> GetPackingCreditsByMasterLcAsync(string masterLcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PackingCreditFacilities
            .Where(p => p.MasterLcNumber == masterLcNumber)
            .OrderByDescending(p => p.BookingDate)
            .ToListAsync(cancellationToken);
    }

    public async Task AddPackingCreditAsync(PackingCreditFacility facility, CancellationToken cancellationToken = default)
    {
        await _dbContext.PackingCreditFacilities.AddAsync(facility, cancellationToken);
    }

    public Task UpdatePackingCreditAsync(PackingCreditFacility facility, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(facility).State == EntityState.Detached)
        {
            _dbContext.PackingCreditFacilities.Attach(facility);
        }
        return Task.CompletedTask;
    }

    // PRC
    public async Task<ProceedsRealizationCertificate?> GetPrcByNumberAsync(string prcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProceedsRealizationCertificates
            .FirstOrDefaultAsync(c => c.Id == prcNumber, cancellationToken);
    }

    public async Task<ProceedsRealizationCertificate?> GetPrcByExpNumberAsync(string expNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProceedsRealizationCertificates
            .FirstOrDefaultAsync(c => c.ExpNumber == expNumber, cancellationToken);
    }

    public async Task AddPrcAsync(ProceedsRealizationCertificate prc, CancellationToken cancellationToken = default)
    {
        await _dbContext.ProceedsRealizationCertificates.AddAsync(prc, cancellationToken);
    }

    public Task UpdatePrcAsync(ProceedsRealizationCertificate prc, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(prc).State == EntityState.Detached)
        {
            _dbContext.ProceedsRealizationCertificates.Attach(prc);
        }
        return Task.CompletedTask;
    }

    // Distribution Audit
    public async Task AddDistributionRecordAsync(ExportProceedsDistributionRecord record, CancellationToken cancellationToken = default)
    {
        await _dbContext.ExportProceedsDistributions.AddAsync(record, cancellationToken);
    }
}
