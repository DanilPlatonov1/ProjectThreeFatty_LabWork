using ThreeFatMenContracts.Enums;

namespace ThreeFatMenDatabase.Models;

public class Discount
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string ClientId { get; set; }
    public DiscountType Type { get; set; }
    public decimal Percent { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsApplied { get; set; }

    public Client? Client { get; set; }
}