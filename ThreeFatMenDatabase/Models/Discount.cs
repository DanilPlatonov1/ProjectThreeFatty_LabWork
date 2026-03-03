using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ThreeFatMenContracts.Enums;

namespace ThreeFatMenDatabase.Models;

[Table("Discounts")]
[Index(nameof(ClientId), nameof(ValidFrom), nameof(ValidTo), Name = "IX_Discounts_ClientId_ValidFrom_ValidTo")]
public class Discount
{
    [Key]
    [Column("Id")]
    [StringLength(100)]
    public string Id { get; set; } = null!;

    [Required]
    [Column("ClientId")]
    [StringLength(100)]
    public string ClientId { get; set; } = null!;

    [Column("Type")]
    public DiscountType Type { get; set; }

    [Column("Percent")]
    [Range(0, 100)]
    public decimal Percent { get; set; }

    [Column("ValidFrom")]
    public DateTime ValidFrom { get; set; }

    [Column("ValidTo")]
    public DateTime ValidTo { get; set; }

    [Column("IsApplied")]
    public bool IsApplied { get; set; }

    [ForeignKey(nameof(ClientId))]
    public Client? Client { get; set; }
}