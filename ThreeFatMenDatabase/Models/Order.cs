using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ThreeFatMenContracts.Enums;

namespace ThreeFatMenDatabase.Models;

[Table("Orders")]
[Index(nameof(ClientId), Name = "IX_Orders_ClientId")]
[Index(nameof(CreatedAt), Name = "IX_Orders_CreatedAt")]
[Index(nameof(Status), Name = "IX_Orders_Status")]
public class Order
{
    [Key]
    [Column("Id")]
    [StringLength(100)]
    public string Id { get; set; } = null!;

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [Column("ClientId")]
    [StringLength(100)]
    public string? ClientId { get; set; }

    [Column("Status")]
    public OrderStatus Status { get; set; }

    [Column("TotalAmount")]
    public decimal TotalAmount { get; set; }

    [Column("DiscountAmount")]
    public decimal DiscountAmount { get; set; }

    [Column("FinalAmount")]
    public decimal FinalAmount { get; set; }

    [ForeignKey(nameof(ClientId))]
    public Client? Client { get; set; }

    public List<OrderItem>? OrderItems { get; set; }
    public List<IngredientWriteOff>? WriteOffs { get; set; }
}