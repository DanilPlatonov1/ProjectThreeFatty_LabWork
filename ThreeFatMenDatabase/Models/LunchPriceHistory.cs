namespace ThreeFatMenDatabase.Models;

public class LunchPriceHistory
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string LunchId { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public DateTime ChangeDate { get; set; }
    public required string ChangedBy { get; set; }
    public string? Reason { get; set; }

    public Lunch? Lunch { get; set; }
}