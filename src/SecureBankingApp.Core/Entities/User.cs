using System.ComponentModel.DataAnnotations;

namespace SecureBankingApp.Core.Entities;

public class User
{
    [Key]
    [MaxLength(450)]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
