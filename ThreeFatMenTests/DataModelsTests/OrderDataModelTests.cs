using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class OrderDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var order = CreateDataModel(null, DateTime.Now, Guid.NewGuid().ToString(),
            OrderStatus.Created, CreateSubDataModel());
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());

        order = CreateDataModel(string.Empty, DateTime.Now, Guid.NewGuid().ToString(),
            OrderStatus.Created, CreateSubDataModel());
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var order = CreateDataModel("123", DateTime.Now, Guid.NewGuid().ToString(),
            OrderStatus.Created, CreateSubDataModel());
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ClientIdIsNotGuidTest()
    {
        var order = CreateDataModel(Guid.NewGuid().ToString(), DateTime.Now, "client123",
            OrderStatus.Created, CreateSubDataModel());
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ItemsIsNullOrEmptyTest()
    {
        var order = CreateDataModel(Guid.NewGuid().ToString(), DateTime.Now, Guid.NewGuid().ToString(),
            OrderStatus.Created, null);
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());

        order = CreateDataModel(Guid.NewGuid().ToString(), DateTime.Now, Guid.NewGuid().ToString(),
            OrderStatus.Created, new List<OrderItemDataModel>());
        Assert.That(() => order.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var orderId = Guid.NewGuid().ToString();
        var createdAt = DateTime.Now;
        var clientId = Guid.NewGuid().ToString();
        var status = OrderStatus.Created;
        var items = CreateSubDataModel(orderId);

        var order = CreateDataModel(orderId, createdAt, clientId, status, items);

        Assert.That(() => order.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(order.Id, Is.EqualTo(orderId));
            Assert.That(order.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(order.ClientId, Is.EqualTo(clientId));
            Assert.That(order.Status, Is.EqualTo(status));
            Assert.That(order.Items, Is.EquivalentTo(items));
            Assert.That(order.TotalAmount, Is.GreaterThan(0));
            Assert.That(order.FinalAmount, Is.EqualTo(order.TotalAmount));
            Assert.That(order.DiscountAmount, Is.EqualTo(0));
        });
    }

    private static OrderDataModel CreateDataModel(string? id, DateTime createdAt, string? clientId,
        OrderStatus status, List<OrderItemDataModel>? items) =>
        new(id!, createdAt, clientId, status, items!);

    private static List<OrderItemDataModel> CreateSubDataModel(string? orderId = null)
    {
        orderId ??= Guid.NewGuid().ToString();
        return
        [
            new(orderId, Guid.NewGuid().ToString(), 2, 350),
            new(orderId, Guid.NewGuid().ToString(), 1, 280)
        ];
    }
}