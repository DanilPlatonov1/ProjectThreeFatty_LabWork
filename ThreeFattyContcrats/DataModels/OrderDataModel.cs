using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class OrderDataModel : IValidation
{
    public string Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? ClientId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal FinalAmount { get; private set; }
    public List<OrderItemDataModel> Items { get; private set; }

    public OrderDataModel(string id, DateTime createdAt, string? clientId,
                         OrderStatus status, List<OrderItemDataModel> items)
    {
        Id = id;
        CreatedAt = createdAt;
        ClientId = clientId;
        Status = status;
        Items = items;

        CalculateAmounts();
    }

    public OrderDataModel(string id, DateTime createdAt, string? clientId,
                         OrderStatus status, decimal totalAmount,
                         decimal discountAmount, decimal finalAmount,
                         List<OrderItemDataModel> items)
    {
        Id = id;
        CreatedAt = createdAt;
        ClientId = clientId;
        Status = status;
        TotalAmount = totalAmount;
        DiscountAmount = discountAmount;
        FinalAmount = finalAmount;
        Items = items;
    }

    private void CalculateAmounts()
    {
        TotalAmount = Items?.Sum(x => x.TotalPrice) ?? 0;
        DiscountAmount = 0;
        FinalAmount = TotalAmount - DiscountAmount;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (!ClientId?.IsGuid() ?? !string.IsNullOrEmpty(ClientId))
            throw new ValidationException("Значение в поле ClientId не является GUID");
        if (Items == null || Items.Count == 0)
            throw new ValidationException("Заказ должен содержать хотя бы одну позицию");
        if (TotalAmount <= 0)
            throw new ValidationException("Общая сумма заказа должна быть положительной");
        if (DiscountAmount < 0)
            throw new ValidationException("Сумма скидки не может быть отрицательной");
        if (FinalAmount <= 0)
            throw new ValidationException("Итоговая сумма должна быть положительной");

        foreach (var item in Items)
        {
            item.Validate();
        }
    }
}