namespace ThreeFatMenDatabase.Models;

public class IngredientWriteOff
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string OrderId { get; set; }
    public required string IngredientId { get; set; }
    public decimal Quantity { get; set; }
    public DateTime WriteOffDate { get; set; }

    public Order? Order { get; set; }
    public Ingredient? Ingredient { get; set; }
}