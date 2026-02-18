using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class IngredientWriteOffDataModel : IValidation
{
    public string Id { get; private set; }
    public string OrderId { get; private set; }
    public string IngredientId { get; private set; }
    public decimal Quantity { get; private set; }
    public DateTime WriteOffDate { get; private set; }

    public IngredientWriteOffDataModel(string id, string orderId, string ingredientId,
                                      decimal quantity, DateTime writeOffDate)
    {
        Id = id;
        OrderId = orderId;
        IngredientId = ingredientId;
        Quantity = quantity;
        WriteOffDate = writeOffDate;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (OrderId.IsEmpty())
            throw new ValidationException("Поле OrderId не может быть пустым");
        if (!OrderId.IsGuid())
            throw new ValidationException("Значение в поле OrderId не является GUID");
        if (IngredientId.IsEmpty())
            throw new ValidationException("Поле IngredientId не может быть пустым");
        if (!IngredientId.IsGuid())
            throw new ValidationException("Значение в поле IngredientId не является GUID");
        if (Quantity <= 0)
            throw new ValidationException("Количество списываемого ингредиента должно быть положительным");
    }
}