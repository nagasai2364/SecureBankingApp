using Microsoft.EntityFrameworkCore;
using SecureBankingApp.Core.Entities;
using SecureBankingApp.Core.Interfaces;

namespace SecureBankingApp.Infrastructure.Data.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly BankingContext _context;

    public AuditLogRepository(BankingContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog log)
    {
        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetLogsAsync(
        DateTime startDate, 
        DateTime endDate, 
        string? userId, 
        int page, 
        int pageSize)
    {
        var query = _context.AuditLogs
            .AsNoTracking()
            .Where(l => l.Timestamp >= startDate && l.Timestamp <= endDate);

        if (!string.IsNullOrEmpty(userId))
            query = query.Where(l => l.UserId == userId);

        return await query
            .OrderByDescending(l => l.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalUsersAsync()
    {
        return await _context.AuditLogs
            .Select(l => l.UserId)
            .Distinct()
            .CountAsync();
    }

    public async Task<int> GetTransactionCountAsync(DateTime date)
    {
        return await _context.Transactions
            .Where(t => t.CreatedAt.Date == date.Date)
            .CountAsync();
    }

    public async Task<int> GetActiveSessionsCountAsync()
    {
        var last15Minutes = DateTime.UtcNow.AddMinutes(-15);
        return await _context.AuditLogs
            .Where(l => l.Timestamp >= last15Minutes)
            .Select(l => l.UserId)
            .Distinct()
            .CountAsync();
    }
}
