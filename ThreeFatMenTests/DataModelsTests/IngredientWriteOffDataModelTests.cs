using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class IngredientWriteOffDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var writeOff = CreateDataModel(null, Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());

        writeOff = CreateDataModel(string.Empty, Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var writeOff = CreateDataModel("123", Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void OrderIdIsNullOrEmptyTest()
    {
        var writeOff = CreateDataModel(Guid.NewGuid().ToString(), null,
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());

        writeOff = CreateDataModel(Guid.NewGuid().ToString(), string.Empty,
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void OrderIdIsNotGuidTest()
    {
        var writeOff = CreateDataModel(Guid.NewGuid().ToString(), "order123",
            Guid.NewGuid().ToString(), 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IngredientIdIsNullOrEmptyTest()
    {
        var writeOff = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            null, 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());

        writeOff = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            string.Empty, 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IngredientIdIsNotGuidTest()
    {
        var writeOff = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            "ingredient456", 0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void QuantityIsLessOrZeroTest()
    {
        var writeOff = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(), 0, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());

        writeOff = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(), -0.5m, DateTime.Now);
        Assert.That(() => writeOff.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var writeOffId = Guid.NewGuid().ToString();
        var orderId = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var quantity = 1.5m;
        var writeOffDate = DateTime.Now;

        var writeOff = CreateDataModel(writeOffId, orderId, ingredientId, quantity, writeOffDate);

        Assert.That(() => writeOff.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(writeOff.Id, Is.EqualTo(writeOffId));
            Assert.That(writeOff.OrderId, Is.EqualTo(orderId));
            Assert.That(writeOff.IngredientId, Is.EqualTo(ingredientId));
            Assert.That(writeOff.Quantity, Is.EqualTo(quantity));
            Assert.That(writeOff.WriteOffDate, Is.EqualTo(writeOffDate));
        });
    }

    private static IngredientWriteOffDataModel CreateDataModel(string? id, string? orderId,
        string? ingredientId, decimal quantity, DateTime writeOffDate) =>
        new(id!, orderId!, ingredientId!, quantity, writeOffDate);
}