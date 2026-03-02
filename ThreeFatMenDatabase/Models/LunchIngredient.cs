namespace ThreeFatMenDatabase.Models;

public class LunchIngredient
{
    public required string LunchId { get; set; }
    public required string IngredientId { get; set; }
    public decimal QuantityRequired { get; set; }

    public Lunch? Lunch { get; set; }
    public Ingredient? Ingredient { get; set; }
}