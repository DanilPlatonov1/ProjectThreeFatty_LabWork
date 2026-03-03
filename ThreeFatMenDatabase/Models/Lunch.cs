using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

[Table("Lunches")]
[Index(nameof(Name), IsUnique = true, Name = "IX_Lunches_Name")]
public class Lunch
{
    [Key]
    [Column("Id")]
    [StringLength(100)]
    public string Id { get; set; } = null!;

    [Required]
    [Column("Name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("Description")]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column("BasePrice")]
    [Range(0, double.MaxValue)]
    public decimal BasePrice { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; }

    public List<LunchIngredient>? LunchIngredients { get; set; }
    public List<OrderItem>? OrderItems { get; set; }
    public List<LunchPriceHistory>? PriceHistory { get; set; }
}