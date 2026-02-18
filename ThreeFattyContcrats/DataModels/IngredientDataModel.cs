using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class IngredientDataModel : IValidation
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string UnitOfMeasure { get; private set; }
    public decimal CurrentStock { get; private set; }
    public decimal CostPerUnit { get; private set; }

    public IngredientDataModel(string id, string name, string unitOfMeasure,
                               decimal currentStock, decimal costPerUnit)
    {
        Id = id;
        Name = name;
        UnitOfMeasure = unitOfMeasure;
        CurrentStock = currentStock;
        CostPerUnit = costPerUnit;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (Name.IsEmpty())
            throw new ValidationException("Поле Name не может быть пустым");
        if (UnitOfMeasure.IsEmpty())
            throw new ValidationException("Поле UnitOfMeasure не может быть пустым");
        if (CurrentStock < 0)
            throw new ValidationException("Текущий остаток не может быть отрицательным");
        if (CostPerUnit <= 0)
            throw new ValidationException("Стоимость за единицу должна быть положительной");
    }
}