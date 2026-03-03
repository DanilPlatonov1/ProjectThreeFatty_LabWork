using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

[Table("Clients")]
[Index(nameof(PhoneNumber), IsUnique = true, Name = "IX_Clients_PhoneNumber")]
[Index(nameof(Email), IsUnique = true, Name = "IX_Clients_Email")]
public class Client
{
    [Key]
    [Column("Id")]
    [StringLength(100)]
    public string Id { get; set; } = null!;

    [Required]
    [Column("FullName")]
    [StringLength(200)]
    public string FullName { get; set; } = null!;

    [Required]
    [Column("PhoneNumber")]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    [Column("Email")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Column("MonthlyPurchaseTotal")]
    [Range(0, double.MaxValue)]
    public decimal MonthlyPurchaseTotal { get; set; }

    [Column("CurrentDiscountPercent")]
    [Range(0, 100)]
    public decimal CurrentDiscountPercent { get; set; }

    public List<Order>? Orders { get; set; }
    public List<Discount>? Discounts { get; set; }
}