using SecureBankingApp.Core.Entities;
using SecureBankingApp.Core.Interfaces;
using SecureBankingApp.Core.DTOs;
using Microsoft.Extensions.Logging;

namespace SecureBankingApp.Services;

public class AccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ILogger<AccountService> logger)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _logger = logger;
    }

    public async Task<AccountResponse?> GetAccountByIdAsync(int id, string? userId)
    {
        var account = await _accountRepository.GetByIdAsync(id);
        if (account == null) return null;
        if (account.UserId != userId) throw new UnauthorizedAccessException();
        return MapToResponse(account);
    }

    public async Task<List<AccountResponse>> GetAccountsByUserIdAsync(string userId)
    {
        var accounts = await _accountRepository.GetByUserIdAsync(userId);
        return accounts.Select(MapToResponse).ToList();
    }

    public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request)
    {
        var accountNumber = GenerateAccountNumber();
        var account = new Account
        {
            AccountNumber = accountNumber,
            UserId = request.UserId,
            AccountType = request.AccountType,
            Balance = request.InitialBalance,
            Currency = request.Currency,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createdAccount = await _accountRepository.AddAsync(account);
        _logger.LogInformation("Created account {AccountNumber} for user {UserId}", 
            accountNumber, request.UserId);
        return MapToResponse(createdAccount);
    }

    public async Task TransferFundsAsync(TransferRequest request, string? userId)
    {
        var fromAccount = await _accountRepository.GetByIdAsync(request.FromAccountId);
        var toAccount = await _accountRepository.GetByIdAsync(request.ToAccountId);

        if (fromAccount == null || toAccount == null)
            throw new InvalidOperationException("One or both accounts not found");

        if (fromAccount.UserId != userId)
            throw new UnauthorizedAccessException();

        if (!fromAccount.IsActive || !toAccount.IsActive)
            throw new InvalidOperationException("One or both accounts are inactive");

        if (fromAccount.Balance < request.Amount)
            throw new InvalidOperationException("Insufficient funds");

        fromAccount.Balance -= request.Amount;
        toAccount.Balance += request.Amount;

        await _accountRepository.UpdateAsync(fromAccount);
        await _accountRepository.UpdateAsync(toAccount);

        var transaction = new Transaction
        {
            FromAccountId = request.FromAccountId,
            ToAccountId = request.ToAccountId,
            Amount = request.Amount,
            Currency = fromAccount.Currency,
            TransactionType = "Transfer",
            Description = request.Description,
            Status = "Completed",
            InitiatedBy = userId ?? "System",
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction);
        _logger.LogInformation("Transfer completed: {Amount} from {FromAccount} to {ToAccount}",
            request.Amount, request.FromAccountId, request.ToAccountId);
    }

    public async Task<decimal> GetAccountBalanceAsync(int accountId, string? userId)
    {
        var account = await _accountRepository.GetByIdAsync(accountId);
        if (account == null) throw new InvalidOperationException("Account not found");
        if (account.UserId != userId) throw new UnauthorizedAccessException();
        return account.Balance;
    }

    private static AccountResponse MapToResponse(Account account)
    {
        return new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            UserId = account.UserId,
            AccountType = account.AccountType,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        };
    }

    private static string GenerateAccountNumber()
    {
        return $"ACC{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{Random.Shared.Next(1000, 9999)}";
    }
}
