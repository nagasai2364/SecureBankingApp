using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using SecureBankingApp.Services;
using SecureBankingApp.Core.Interfaces;
using SecureBankingApp.Core.Entities;
using SecureBankingApp.Core.DTOs;

namespace SecureBankingApp.Tests.Services;

public class AccountServiceTests
{
    private readonly Mock<IAccountRepository> _mockAccountRepo;
    private readonly Mock<ITransactionRepository> _mockTransactionRepo;
    private readonly Mock<ILogger<AccountService>> _mockLogger;
    private readonly AccountService _accountService;

    public AccountServiceTests()
    {
        _mockAccountRepo = new Mock<IAccountRepository>();
        _mockTransactionRepo = new Mock<ITransactionRepository>();
        _mockLogger = new Mock<ILogger<AccountService>>();
        _accountService = new AccountService(_mockAccountRepo.Object, _mockTransactionRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAccountByIdAsync_ReturnsAccount_WhenUserOwnsAccount()
    {
        // Arrange
        var accountId = 1;
        var userId = "user-123";
        var account = new Account
        {
            Id = accountId,
            UserId = userId,
            AccountNumber = "ACC123456",
            AccountType = "Checking",
            Balance = 1000.00m,
            Currency = "USD",
            IsActive = true
        };

        _mockAccountRepo.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        // Act
        var result = await _accountService.GetAccountByIdAsync(accountId, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(accountId, result.Id);
        Assert.Equal(userId, result.UserId);
        Assert.Equal(1000.00m, result.Balance);
    }

    [Fact]
    public async Task GetAccountByIdAsync_ThrowsUnauthorized_WhenUserDoesNotOwnAccount()
    {
        // Arrange
        var accountId = 1;
        var userId = "user-123";
        var differentUserId = "user-456";
        var account = new Account
        {
            Id = accountId,
            UserId = differentUserId,
            AccountNumber = "ACC123456"
        };

        _mockAccountRepo.Setup(r => r.GetByIdAsync(accountId)).ReturnsAsync(account);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _accountService.GetAccountByIdAsync(accountId, userId));
    }

    [Fact]
    public async Task TransferFundsAsync_SuccessfulTransfer_WhenBalanceSufficient()
    {
        // Arrange
        var userId = "user-123";
        var fromAccount = new Account { Id = 1, UserId = userId, Balance = 1000.00m, IsActive = true, Currency = "USD" };
        var toAccount = new Account { Id = 2, UserId = "user-456", Balance = 500.00m, IsActive = true, Currency = "USD" };
        var request = new TransferRequest { FromAccountId = 1, ToAccountId = 2, Amount = 100.00m };

        _mockAccountRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fromAccount);
        _mockAccountRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(toAccount);
        _mockAccountRepo.Setup(r => r.UpdateAsync(It.IsAny<Account>())).Returns(Task.CompletedTask);
        _mockTransactionRepo.Setup(r => r.AddAsync(It.IsAny<Transaction>())).ReturnsAsync(new Transaction());

        // Act
        await _accountService.TransferFundsAsync(request, userId);

        // Assert
        _mockAccountRepo.Verify(r => r.UpdateAsync(It.IsAny<Account>()), Times.Exactly(2));
        _mockTransactionRepo.Verify(r => r.AddAsync(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public async Task TransferFundsAsync_ThrowsException_WhenInsufficientFunds()
    {
        // Arrange
        var userId = "user-123";
        var fromAccount = new Account { Id = 1, UserId = userId, Balance = 50.00m, IsActive = true };
        var toAccount = new Account { Id = 2, UserId = "user-456", Balance = 500.00m, IsActive = true };
        var request = new TransferRequest { FromAccountId = 1, ToAccountId = 2, Amount = 100.00m };

        _mockAccountRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(fromAccount);
        _mockAccountRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(toAccount);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _accountService.TransferFundsAsync(request, userId));
    }

    [Fact]
    public async Task CreateAccountAsync_ReturnsNewAccount_WithGeneratedAccountNumber()
    {
        // Arrange
        var request = new CreateAccountRequest
        {
            UserId = "user-123",
            AccountType = "Checking",
            InitialBalance = 100.00m,
            Currency = "USD"
        };

        _mockAccountRepo.Setup(r => r.AddAsync(It.IsAny<Account>()))
            .ReturnsAsync((Account a) => a);

        // Act
        var result = await _accountService.CreateAccountAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.UserId, result.UserId);
        Assert.Equal(request.InitialBalance, result.Balance);
        Assert.StartsWith("ACC", result.AccountNumber);
    }
}
