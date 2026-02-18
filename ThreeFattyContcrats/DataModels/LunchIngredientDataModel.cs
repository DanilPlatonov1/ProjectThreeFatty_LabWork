using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class LunchIngredientDataModel : IValidation
{
    public string LunchId { get; private set; }
    public string IngredientId { get; private set; }
    public decimal QuantityRequired { get; private set; }

    public LunchIngredientDataModel(string lunchId, string ingredientId, decimal quantityRequired)
    {
        LunchId = lunchId;
        IngredientId = ingredientId;
        QuantityRequired = quantityRequired;
    }

    public void Validate()
    {
        if (LunchId.IsEmpty())
            throw new ValidationException("Поле LunchId не может быть пустым");
        if (!LunchId.IsGuid())
            throw new ValidationException("Значение в поле LunchId не является GUID");
        if (IngredientId.IsEmpty())
            throw new ValidationException("Поле IngredientId не может быть пустым");
        if (!IngredientId.IsGuid())
            throw new ValidationException("Значение в поле IngredientId не является GUID");
        if (QuantityRequired <= 0)
            throw new ValidationException("Количество ингредиента должно быть положительным");
    }
}