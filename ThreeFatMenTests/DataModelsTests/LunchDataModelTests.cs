using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class LunchDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var lunch = CreateDataModel(null, "Борщ", "Наваристый борщ", 350, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());

        lunch = CreateDataModel(string.Empty, "Борщ", "Наваристый борщ", 350, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var lunch = CreateDataModel("123", "Борщ", "Наваристый борщ", 350, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void NameIsNullOrEmptyTest()
    {
        var lunch = CreateDataModel(Guid.NewGuid().ToString(), null, "Наваристый борщ", 350, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());

        lunch = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, "Наваристый борщ", 350, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void BasePriceIsLessOrZeroTest()
    {
        var lunch = CreateDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 0, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());

        lunch = CreateDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", -100, true, CreateSubDataModel());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IngredientsIsNullOrEmptyTest()
    {
        var lunch = CreateDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true, null);
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());

        lunch = CreateDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true, new List<LunchIngredientDataModel>());
        Assert.That(() => lunch.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var lunchId = Guid.NewGuid().ToString();
        var name = "Борщ";
        var description = "Наваристый борщ";
        var basePrice = 350m;
        var isActive = true;
        var ingredients = CreateSubDataModel();

        var lunch = CreateDataModel(lunchId, name, description, basePrice, isActive, ingredients);

        Assert.That(() => lunch.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(lunch.Id, Is.EqualTo(lunchId));
            Assert.That(lunch.Name, Is.EqualTo(name));
            Assert.That(lunch.Description, Is.EqualTo(description));
            Assert.That(lunch.BasePrice, Is.EqualTo(basePrice));
            Assert.That(lunch.IsActive, Is.EqualTo(isActive));
            Assert.That(lunch.Ingredients, Is.EquivalentTo(ingredients));
        });
    }

    private static LunchDataModel CreateDataModel(string? id, string? name, string? description,
        decimal basePrice, bool isActive, List<LunchIngredientDataModel>? ingredients) =>
        new(id!, name!, description!, basePrice, isActive, ingredients!);

    private static List<LunchIngredientDataModel> CreateSubDataModel()
    {
        var lunchId = Guid.NewGuid().ToString();
        return
        [
            new(lunchId, Guid.NewGuid().ToString(), 0.2m),
            new(lunchId, Guid.NewGuid().ToString(), 0.1m)
        ];
    }
}