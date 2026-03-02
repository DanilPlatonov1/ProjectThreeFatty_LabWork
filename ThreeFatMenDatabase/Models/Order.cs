using ThreeFatMenContracts.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime CreatedAt { get; set; }
    public string? ClientId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }

    public Client? Client { get; set; }

    [ForeignKey("OrderId")]
    public List<OrderItem>? OrderItems { get; set; }

    [ForeignKey("OrderId")]
    public List<IngredientWriteOff>? WriteOffs { get; set; }
}