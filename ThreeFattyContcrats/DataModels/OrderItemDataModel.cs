using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class OrderItemDataModel : IValidation
{
    public string OrderId { get; private set; }
    public string LunchId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    public OrderItemDataModel(string orderId, string lunchId, int quantity, decimal unitPrice)
    {
        OrderId = orderId;
        LunchId = lunchId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public void Validate()
    {
        if (OrderId.IsEmpty())
            throw new ValidationException("Поле OrderId не может быть пустым");
        if (!OrderId.IsGuid())
            throw new ValidationException("Значение в поле OrderId не является GUID");
        if (LunchId.IsEmpty())
            throw new ValidationException("Поле LunchId не может быть пустым");
        if (!LunchId.IsGuid())
            throw new ValidationException("Значение в поле LunchId не является GUID");
        if (Quantity <= 0)
            throw new ValidationException("Количество должно быть положительным");
        if (UnitPrice <= 0)
            throw new ValidationException("Цена за единицу должна быть положительной");
    }
}