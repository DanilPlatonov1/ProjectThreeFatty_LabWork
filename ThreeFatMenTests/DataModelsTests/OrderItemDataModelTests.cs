using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class OrderItemDataModelTests
{
    [Test]
    public void OrderIdIsNullOrEmptyTest()
    {
        var orderItem = CreateDataModel(null, Guid.NewGuid().ToString(), 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());

        orderItem = CreateDataModel(string.Empty, Guid.NewGuid().ToString(), 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void OrderIdIsNotGuidTest()
    {
        var orderItem = CreateDataModel("123", Guid.NewGuid().ToString(), 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void LunchIdIsNullOrEmptyTest()
    {
        var orderItem = CreateDataModel(Guid.NewGuid().ToString(), null, 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());

        orderItem = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void LunchIdIsNotGuidTest()
    {
        var orderItem = CreateDataModel(Guid.NewGuid().ToString(), "456", 2, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void QuantityIsLessOrZeroTest()
    {
        var orderItem = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());

        orderItem = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), -1, 350);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void UnitPriceIsLessOrZeroTest()
    {
        var orderItem = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 2, 0);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());

        orderItem = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 2, -50);
        Assert.That(() => orderItem.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var orderId = Guid.NewGuid().ToString();
        var lunchId = Guid.NewGuid().ToString();
        var quantity = 3;
        var unitPrice = 320.50m;

        var orderItem = CreateDataModel(orderId, lunchId, quantity, unitPrice);

        Assert.That(() => orderItem.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(orderItem.OrderId, Is.EqualTo(orderId));
            Assert.That(orderItem.LunchId, Is.EqualTo(lunchId));
            Assert.That(orderItem.Quantity, Is.EqualTo(quantity));
            Assert.That(orderItem.UnitPrice, Is.EqualTo(unitPrice));
            Assert.That(orderItem.TotalPrice, Is.EqualTo(quantity * unitPrice));
        });
    }

    private static OrderItemDataModel CreateDataModel(string? orderId, string? lunchId, int quantity, decimal unitPrice) =>
        new(orderId!, lunchId!, quantity, unitPrice);
}