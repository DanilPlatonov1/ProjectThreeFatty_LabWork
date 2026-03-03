using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

[Table("Ingredients")]
[Index(nameof(Name), IsUnique = true, Name = "IX_Ingredients_Name")]
public class Ingredient
{
    [Key]
    [Column("Id")]
    [StringLength(100)]
    public string Id { get; set; } = null!;

    [Required]
    [Column("Name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [Column("UnitOfMeasure")]
    [StringLength(20)]
    public string UnitOfMeasure { get; set; } = null!;

    [Column("CurrentStock")]
    [Range(0, double.MaxValue)]
    public decimal CurrentStock { get; set; }

    [Column("CostPerUnit")]
    [Range(0, double.MaxValue)]
    public decimal CostPerUnit { get; set; }

    public List<LunchIngredient>? LunchIngredients { get; set; }
    public List<IngredientWriteOff>? WriteOffs { get; set; }
}