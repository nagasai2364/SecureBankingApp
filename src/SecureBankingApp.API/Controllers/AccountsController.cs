using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureBankingApp.Services;
using SecureBankingApp.Core.DTOs;
using System.Security.Claims;

namespace SecureBankingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(AccountService accountService, ILogger<AccountsController> logger)
    {
        _accountService = accountService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "CustomerPolicy")]
    public async Task<ActionResult<AccountResponse>> GetAccount(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        try
        {
            var account = await _accountService.GetAccountByIdAsync(id, userId);
            if (account == null)
                return NotFound(new { message = "Account not found or access denied" });

            return Ok(account);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpGet("user/{userId}")]
    [Authorize(Policy = "CustomerPolicy")]
    public async Task<ActionResult<List<AccountResponse>>> GetUserAccounts(string userId)
    {
        var requestingUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (requestingUserId != userId && !User.IsInRole("Teller") && !User.IsInRole("Admin"))
            return Forbid();

        try
        {
            var accounts = await _accountService.GetAccountsByUserIdAsync(userId);
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving accounts for user {UserId}", userId);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpPost]
    [Authorize(Policy = "TellerPolicy")]
    public async Task<ActionResult<AccountResponse>> CreateAccount([FromBody] CreateAccountRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var account = await _accountService.CreateAccountAsync(request);
            return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpPost("transfer")]
    [Authorize(Policy = "CustomerPolicy")]
    public async Task<ActionResult> Transfer([FromBody] TransferRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        try
        {
            await _accountService.TransferFundsAsync(request, userId);
            return Ok(new { message = "Transfer completed successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing transfer");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpGet("{id}/balance")]
    [Authorize(Policy = "CustomerPolicy")]
    public async Task<ActionResult<decimal>> GetBalance(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        try
        {
            var balance = await _accountService.GetAccountBalanceAsync(id, userId);
            return Ok(new { accountId = id, balance });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving balance for account {AccountId}", id);
            return StatusCode(500, new { message = "An error occurred" });
        }
    }
}
