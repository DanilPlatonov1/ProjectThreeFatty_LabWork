namespace ThreeFatMenDatabase.Models;

public class OrderItem
{
    public required string OrderId { get; set; }
    public required string LunchId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
    public Lunch? Lunch { get; set; }
}