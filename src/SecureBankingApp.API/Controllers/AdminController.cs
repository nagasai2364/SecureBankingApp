using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureBankingApp.Core.Interfaces;
using SecureBankingApp.Core.DTOs;

namespace SecureBankingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminPolicy")]
public class AdminController : ControllerBase
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IAuditLogRepository auditLogRepository, ILogger<AdminController> logger)
    {
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<List<AuditLogResponse>>> GetAuditLogs(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? userId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100)
    {
        try
        {
            var logs = await _auditLogRepository.GetLogsAsync(
                startDate ?? DateTime.UtcNow.AddDays(-30),
                endDate ?? DateTime.UtcNow,
                userId,
                page,
                pageSize);

            var response = logs.Select(log => new AuditLogResponse
            {
                Id = log.Id,
                UserId = log.UserId,
                Action = log.Action,
                Resource = log.Resource,
                IpAddress = log.IpAddress,
                Timestamp = log.Timestamp,
                Details = log.Details
            }).ToList();

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }

    [HttpGet("statistics")]
    public async Task<ActionResult> GetSystemStatistics()
    {
        try
        {
            var stats = new
            {
                totalUsers = await _auditLogRepository.GetTotalUsersAsync(),
                transactionsToday = await _auditLogRepository.GetTransactionCountAsync(DateTime.UtcNow.Date),
                activeSessionsCount = await _auditLogRepository.GetActiveSessionsCountAsync()
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving system statistics");
            return StatusCode(500, new { message = "An error occurred" });
        }
    }
}
