using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class LunchDataModel : IValidation
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal BasePrice { get; private set; }
    public bool IsActive { get; private set; }
    public List<LunchIngredientDataModel> Ingredients { get; private set; }

    public LunchDataModel(string id, string name, string description,
                          decimal basePrice, bool isActive,
                          List<LunchIngredientDataModel> ingredients)
    {
        Id = id;
        Name = name;
        Description = description;
        BasePrice = basePrice;
        IsActive = isActive;
        Ingredients = ingredients;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (Name.IsEmpty())
            throw new ValidationException("Поле Name не может быть пустым");
        if (BasePrice <= 0)
            throw new ValidationException("Базовая цена должна быть положительной");
        if (Ingredients == null || Ingredients.Count == 0)
            throw new ValidationException("Обед должен содержать хотя бы один ингредиент");

        // Валидируем все ингредиенты
        foreach (var ingredient in Ingredients)
        {
            ingredient.Validate();
        }
    }
}