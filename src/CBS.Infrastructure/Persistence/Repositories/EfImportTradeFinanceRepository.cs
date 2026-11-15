using CBS.Application.TradeFinance;
using CBS.Domain.TradeFinance;
using Microsoft.EntityFrameworkCore;

namespace CBS.Infrastructure.Persistence.Repositories;

public class EfImportTradeFinanceRepository : IImportTradeFinanceRepository
{
    private readonly CbsDbContext _dbContext;

    public EfImportTradeFinanceRepository(CbsDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<DocumentaryCredit?> GetLcByNumberAsync(string lcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DocumentaryCredits
            .Include(c => c.Amendments)
            .FirstOrDefaultAsync(c => c.Id == lcNumber, cancellationToken);
    }

    public async Task<DocumentaryCredit?> GetLcByNumberForUpdateAsync(string lcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DocumentaryCredits
            .Include(c => c.Amendments)
            .FirstOrDefaultAsync(c => c.Id == lcNumber, cancellationToken);
    }

    public async Task AddLcAsync(DocumentaryCredit lc, CancellationToken cancellationToken = default)
    {
        await _dbContext.DocumentaryCredits.AddAsync(lc, cancellationToken);
    }

    public Task UpdateLcAsync(DocumentaryCredit lc, CancellationToken cancellationToken = default)
    {
        var lcEntry = _dbContext.Entry(lc);
        if (lcEntry.State == EntityState.Detached)
        {
            _dbContext.DocumentaryCredits.Attach(lc);
        }
        return Task.CompletedTask;
    }

    public Task AddAmendmentAsync(ImportLcAmendment amendment, CancellationToken cancellationToken = default)
    {
        _dbContext.Entry(amendment).State = EntityState.Added;
        return Task.CompletedTask;
    }

    public async Task<ImportBill?> GetBillByNumberAsync(string billNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportBills
            .FirstOrDefaultAsync(b => b.Id == billNumber, cancellationToken);
    }

    public async Task<ImportBill?> GetBillByNumberForUpdateAsync(string billNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportBills
            .FirstOrDefaultAsync(b => b.Id == billNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<ImportBill>> GetBillsByLcNumberAsync(string lcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportBills
            .Where(b => b.LcNumber == lcNumber)
            .OrderByDescending(b => b.LodgedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddBillAsync(ImportBill bill, CancellationToken cancellationToken = default)
    {
        await _dbContext.ImportBills.AddAsync(bill, cancellationToken);
    }

    public Task UpdateBillAsync(ImportBill bill, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(bill).State == EntityState.Detached)
        {
            _dbContext.ImportBills.Update(bill);
        }
        return Task.CompletedTask;
    }

    public async Task<PostImportLoanFacility?> GetPostImportLoanByNumberAsync(string loanAccountNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PostImportLoans
            .FirstOrDefaultAsync(l => l.Id == loanAccountNumber, cancellationToken);
    }

    public async Task<PostImportLoanFacility?> GetPostImportLoanByNumberForUpdateAsync(string loanAccountNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PostImportLoans
            .FirstOrDefaultAsync(l => l.Id == loanAccountNumber, cancellationToken);
    }

    public async Task AddPostImportLoanAsync(PostImportLoanFacility loan, CancellationToken cancellationToken = default)
    {
        await _dbContext.PostImportLoans.AddAsync(loan, cancellationToken);
    }

    public Task UpdatePostImportLoanAsync(PostImportLoanFacility loan, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(loan).State == EntityState.Detached)
        {
            _dbContext.PostImportLoans.Update(loan);
        }
        return Task.CompletedTask;
    }

    public async Task<ImportBillOfEntry?> GetBillOfEntryByNumberAsync(string billOfEntryNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportBillsOfEntry
            .FirstOrDefaultAsync(e => e.Id == billOfEntryNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<ImportBillOfEntry>> GetBillsOfEntryByLcNumberAsync(string lcNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ImportBillsOfEntry
            .Where(e => e.LcNumber == lcNumber)
            .OrderByDescending(e => e.VerifiedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddBillOfEntryAsync(ImportBillOfEntry boe, CancellationToken cancellationToken = default)
    {
        await _dbContext.ImportBillsOfEntry.AddAsync(boe, cancellationToken);
    }

    public async Task<AdvanceImportPayment?> GetAdvancePaymentByReferenceAsync(string advanceReference, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AdvanceImportPayments
            .FirstOrDefaultAsync(p => p.Id == advanceReference, cancellationToken);
    }

    public async Task<AdvanceImportPayment?> GetAdvancePaymentByReferenceForUpdateAsync(string advanceReference, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AdvanceImportPayments
            .FirstOrDefaultAsync(p => p.Id == advanceReference, cancellationToken);
    }

    public async Task AddAdvancePaymentAsync(AdvanceImportPayment payment, CancellationToken cancellationToken = default)
    {
        await _dbContext.AdvanceImportPayments.AddAsync(payment, cancellationToken);
    }

    public Task UpdateAdvancePaymentAsync(AdvanceImportPayment payment, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(payment).State == EntityState.Detached)
        {
            _dbContext.AdvanceImportPayments.Update(payment);
        }
        return Task.CompletedTask;
    }

    public async Task<InwardDocumentaryCollection?> GetInwardCollectionByNumberAsync(string collectionNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InwardDocumentaryCollections
            .FirstOrDefaultAsync(c => c.Id == collectionNumber, cancellationToken);
    }

    public async Task<InwardDocumentaryCollection?> GetInwardCollectionByNumberForUpdateAsync(string collectionNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InwardDocumentaryCollections
            .FirstOrDefaultAsync(c => c.Id == collectionNumber, cancellationToken);
    }

    public async Task AddInwardCollectionAsync(InwardDocumentaryCollection collection, CancellationToken cancellationToken = default)
    {
        await _dbContext.InwardDocumentaryCollections.AddAsync(collection, cancellationToken);
    }

    public Task UpdateInwardCollectionAsync(InwardDocumentaryCollection collection, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(collection).State == EntityState.Detached)
        {
            _dbContext.InwardDocumentaryCollections.Update(collection);
        }
        return Task.CompletedTask;
    }
}
