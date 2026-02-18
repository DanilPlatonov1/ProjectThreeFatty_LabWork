using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class IngredientDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var ingredient = CreateDataModel(null, "Помидор", "кг", 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());

        ingredient = CreateDataModel(string.Empty, "Помидор", "кг", 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var ingredient = CreateDataModel("123", "Помидор", "кг", 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void NameIsNullOrEmptyTest()
    {
        var ingredient = CreateDataModel(Guid.NewGuid().ToString(), null, "кг", 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());

        ingredient = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, "кг", 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void UnitOfMeasureIsNullOrEmptyTest()
    {
        var ingredient = CreateDataModel(Guid.NewGuid().ToString(), "Помидор", null, 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());

        ingredient = CreateDataModel(Guid.NewGuid().ToString(), "Помидор", string.Empty, 10.5m, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void CurrentStockIsNegativeTest()
    {
        var ingredient = CreateDataModel(Guid.NewGuid().ToString(), "Помидор", "кг", -5, 50);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void CostPerUnitIsLessOrZeroTest()
    {
        var ingredient = CreateDataModel(Guid.NewGuid().ToString(), "Помидор", "кг", 10.5m, 0);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());

        ingredient = CreateDataModel(Guid.NewGuid().ToString(), "Помидор", "кг", 10.5m, -10);
        Assert.That(() => ingredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var name = "Помидор";
        var unitOfMeasure = "кг";
        var currentStock = 15.5m;
        var costPerUnit = 80.50m;

        var ingredient = CreateDataModel(ingredientId, name, unitOfMeasure, currentStock, costPerUnit);

        Assert.That(() => ingredient.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(ingredient.Id, Is.EqualTo(ingredientId));
            Assert.That(ingredient.Name, Is.EqualTo(name));
            Assert.That(ingredient.UnitOfMeasure, Is.EqualTo(unitOfMeasure));
            Assert.That(ingredient.CurrentStock, Is.EqualTo(currentStock));
            Assert.That(ingredient.CostPerUnit, Is.EqualTo(costPerUnit));
        });
    }

    private static IngredientDataModel CreateDataModel(string? id, string? name,
        string? unitOfMeasure, decimal currentStock, decimal costPerUnit) =>
        new(id!, name!, unitOfMeasure!, currentStock, costPerUnit);
}