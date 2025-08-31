using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SecureBankingApp.API.Controllers;
using SecureBankingApp.Services;
using SecureBankingApp.Core.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace SecureBankingApp.Tests.Controllers;

public class AccountsControllerTests
{
    private readonly Mock<AccountService> _mockAccountService;
    private readonly Mock<ILogger<AccountsController>> _mockLogger;
    private readonly AccountsController _controller;

    public AccountsControllerTests()
    {
        _mockAccountService = new Mock<AccountService>(
            Mock.Of<Core.Interfaces.IAccountRepository>(),
            Mock.Of<Core.Interfaces.ITransactionRepository>(),
            Mock.Of<ILogger<AccountService>>());
        
        _mockLogger = new Mock<ILogger<AccountsController>>();
        _controller = new AccountsController(_mockAccountService.Object, _mockLogger.Object);

        // Setup mock user context
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "user-123"),
            new Claim(ClaimTypes.Role, "Customer")
        }, "mock"));

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = user }
        };
    }

    [Fact]
    public async Task GetAccount_ReturnsOk_WhenAccountExists()
    {
        // Arrange
        var accountId = 1;
        var accountResponse = new AccountResponse
        {
            Id = accountId,
            UserId = "user-123",
            AccountNumber = "ACC123456",
            Balance = 1000.00m
        };

        _mockAccountService
            .Setup(s => s.GetAccountByIdAsync(accountId, "user-123"))
            .ReturnsAsync(accountResponse);

        // Act
        var result = await _controller.GetAccount(accountId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnValue = Assert.IsType<AccountResponse>(okResult.Value);
        Assert.Equal(accountId, returnValue.Id);
    }

    [Fact]
    public async Task GetAccount_ReturnsNotFound_WhenAccountDoesNotExist()
    {
        // Arrange
        var accountId = 999;
        _mockAccountService
            .Setup(s => s.GetAccountByIdAsync(accountId, "user-123"))
            .ReturnsAsync((AccountResponse?)null);

        // Act
        var result = await _controller.GetAccount(accountId);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetAccount_ReturnsForbid_WhenUnauthorized()
    {
        // Arrange
        var accountId = 1;
        _mockAccountService
            .Setup(s => s.GetAccountByIdAsync(accountId, "user-123"))
            .ThrowsAsync(new UnauthorizedAccessException());

        // Act
        var result = await _controller.GetAccount(accountId);

        // Assert
        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Transfer_ReturnsOk_WhenTransferSuccessful()
    {
        // Arrange
        var transferRequest = new TransferRequest
        {
            FromAccountId = 1,
            ToAccountId = 2,
            Amount = 100.00m,
            Description = "Test transfer"
        };

        _mockAccountService
            .Setup(s => s.TransferFundsAsync(transferRequest, "user-123"))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.Transfer(transferRequest);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Transfer_ReturnsBadRequest_WhenInsufficientFunds()
    {
        // Arrange
        var transferRequest = new TransferRequest
        {
            FromAccountId = 1,
            ToAccountId = 2,
            Amount = 100.00m
        };

        _mockAccountService
            .Setup(s => s.TransferFundsAsync(transferRequest, "user-123"))
            .ThrowsAsync(new InvalidOperationException("Insufficient funds"));

        // Act
        var result = await _controller.Transfer(transferRequest);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }
}
