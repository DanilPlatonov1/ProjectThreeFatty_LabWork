using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

public class Ingredient
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string UnitOfMeasure { get; set; }
    public decimal CurrentStock { get; set; }
    public decimal CostPerUnit { get; set; }

    [ForeignKey("IngredientId")]
    public List<LunchIngredient>? LunchIngredients { get; set; }

    [ForeignKey("IngredientId")]
    public List<IngredientWriteOff>? WriteOffs { get; set; }
}