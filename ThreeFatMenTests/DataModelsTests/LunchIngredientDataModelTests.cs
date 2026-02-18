using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class LunchIngredientDataModelTests
{
    [Test]
    public void LunchIdIsNullOrEmptyTest()
    {
        var lunchIngredient = CreateDataModel(null, Guid.NewGuid().ToString(), 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());

        lunchIngredient = CreateDataModel(string.Empty, Guid.NewGuid().ToString(), 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void LunchIdIsNotGuidTest()
    {
        var lunchIngredient = CreateDataModel("123", Guid.NewGuid().ToString(), 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IngredientIdIsNullOrEmptyTest()
    {
        var lunchIngredient = CreateDataModel(Guid.NewGuid().ToString(), null, 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());

        lunchIngredient = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IngredientIdIsNotGuidTest()
    {
        var lunchIngredient = CreateDataModel(Guid.NewGuid().ToString(), "456", 0.2m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void QuantityRequiredIsLessOrZeroTest()
    {
        var lunchIngredient = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());

        lunchIngredient = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), -0.5m);
        Assert.That(() => lunchIngredient.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var quantityRequired = 0.25m;

        var lunchIngredient = CreateDataModel(lunchId, ingredientId, quantityRequired);

        Assert.That(() => lunchIngredient.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(lunchIngredient.LunchId, Is.EqualTo(lunchId));
            Assert.That(lunchIngredient.IngredientId, Is.EqualTo(ingredientId));
            Assert.That(lunchIngredient.QuantityRequired, Is.EqualTo(quantityRequired));
        });
    }

    private static LunchIngredientDataModel CreateDataModel(string? lunchId, string? ingredientId, decimal quantityRequired) =>
        new(lunchId!, ingredientId!, quantityRequired);
}