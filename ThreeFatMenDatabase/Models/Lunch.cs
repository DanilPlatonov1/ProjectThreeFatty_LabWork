using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

public class Lunch
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal BasePrice { get; set; }
    public bool IsActive { get; set; }

    [ForeignKey("LunchId")]
    public List<LunchIngredient>? LunchIngredients { get; set; }

    [ForeignKey("LunchId")]
    public List<OrderItem>? OrderItems { get; set; }

    [ForeignKey("LunchId")]
    public List<LunchPriceHistory>? PriceHistory { get; set; }
}