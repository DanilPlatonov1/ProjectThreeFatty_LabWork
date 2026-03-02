using System.ComponentModel.DataAnnotations.Schema;

namespace ThreeFatMenDatabase.Models;

public class Client
{
    public required string Id { get; set; }
    public required string FullName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
    public decimal MonthlyPurchaseTotal { get; set; }
    public decimal CurrentDiscountPercent { get; set; }

    [ForeignKey("ClientId")]
    public List<Order>? Orders { get; set; }

    [ForeignKey("ClientId")]
    public List<Discount>? Discounts { get; set; }
}