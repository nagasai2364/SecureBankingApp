using SecureBankingApp.Core.Interfaces;
using SecureBankingApp.Core.DTOs;
using Microsoft.Extensions.Logging;

namespace SecureBankingApp.Services;

public class TransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ILogger<TransactionService> logger)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _logger = logger;
    }

    public async Task<List<TransactionResponse>> GetAccountTransactionsAsync(
        int accountId,
        string? userId,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var account = await _accountRepository.GetByIdAsync(accountId);
        if (account == null) throw new InvalidOperationException("Account not found");
        if (account.UserId != userId) throw new UnauthorizedAccessException();

        var transactions = await _transactionRepository.GetByAccountIdAsync(
            accountId, startDate, endDate, page, pageSize);

        return transactions.Select(t => new TransactionResponse
        {
            Id = t.Id,
            FromAccountId = t.FromAccountId,
            ToAccountId = t.ToAccountId,
            Amount = t.Amount,
            Currency = t.Currency,
            TransactionType = t.TransactionType,
            Description = t.Description,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            InitiatedBy = t.InitiatedBy
        }).ToList();
    }

    public async Task<TransactionResponse?> GetTransactionByIdAsync(int id, string? userId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);
        if (transaction == null) return null;

        if (transaction.FromAccount.UserId != userId && transaction.ToAccount.UserId != userId)
            throw new UnauthorizedAccessException();

        return new TransactionResponse
        {
            Id = transaction.Id,
            FromAccountId = transaction.FromAccountId,
            ToAccountId = transaction.ToAccountId,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            TransactionType = transaction.TransactionType,
            Description = transaction.Description,
            Status = transaction.Status,
            CreatedAt = transaction.CreatedAt,
            InitiatedBy = transaction.InitiatedBy
        };
    }
}
