using Microsoft.EntityFrameworkCore;
using SecureBankingApp.Core.Entities;
using SecureBankingApp.Core.Interfaces;

namespace SecureBankingApp.Infrastructure.Data.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly BankingContext _context;

    public TransactionRepository(BankingContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(int id)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Include(t => t.FromAccount)
            .Include(t => t.ToAccount)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Transaction>> GetByAccountIdAsync(
        int accountId, 
        DateTime? startDate, 
        DateTime? endDate, 
        int page, 
        int pageSize)
    {
        var query = _context.Transactions
            .AsNoTracking()
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId);

        if (startDate.HasValue)
            query = query.Where(t => t.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(t => t.CreatedAt <= endDate.Value);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Transaction> AddAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<List<Transaction>> GetRecentTransactionsAsync(int accountId, int count)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}
