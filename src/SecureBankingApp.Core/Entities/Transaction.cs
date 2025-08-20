using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureBankingApp.Core.Entities;

public class Transaction
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int FromAccountId { get; set; }

    [Required]
    public int ToAccountId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "USD";

    [Required]
    [MaxLength(50)]
    public string TransactionType { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Completed";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(450)]
    public string InitiatedBy { get; set; } = string.Empty;

    [ForeignKey("FromAccountId")]
    public virtual Account FromAccount { get; set; } = null!;

    [ForeignKey("ToAccountId")]
    public virtual Account ToAccount { get; set; } = null!;
}
