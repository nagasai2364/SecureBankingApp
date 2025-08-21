using SecureBankingApp.Core.Entities;

namespace SecureBankingApp.Core.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(int id);
    Task<Account?> GetByAccountNumberAsync(string accountNumber);
    Task<List<Account>> GetByUserIdAsync(string userId);
    Task<Account> AddAsync(Account account);
    Task UpdateAsync(Account account);
    Task<bool> ExistsAsync(int id);
}

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(int id);
    Task<List<Transaction>> GetByAccountIdAsync(int accountId, DateTime? startDate, DateTime? endDate, int page, int pageSize);
    Task<Transaction> AddAsync(Transaction transaction);
    Task<List<Transaction>> GetRecentTransactionsAsync(int accountId, int count);
}

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log);
    Task<List<AuditLog>> GetLogsAsync(DateTime startDate, DateTime endDate, string? userId, int page, int pageSize);
    Task<int> GetTotalUsersAsync();
    Task<int> GetTransactionCountAsync(DateTime date);
    Task<int> GetActiveSessionsCountAsync();
}
