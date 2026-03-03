using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class OrderStorageContractTests : BaseStorageContractTest
{
    private OrderStorage _orderStorage;
    private Client _client;
    private Lunch _lunch1;
    private Lunch _lunch2;

    [SetUp]
    public void SetUp()
    {
        _orderStorage = new OrderStorage(DbContext);

        _client = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Тестовый клиент",
            "+7-901-111-11-11",
            "client@mail.ru");

        _lunch1 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Борщ",
            350);

        _lunch2 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Солянка",
            400);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"OrderItems\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Orders\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Lunches\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Clients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var order = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            750,
            37.5m,
            712.5m,
            new List<(string lunchId, int quantity, decimal price)>
            {
                (_lunch1.Id, 2, 350),
                (_lunch2.Id, 1, 400)
            });

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Created,
            400,
            0,
            400,
            new List<(string lunchId, int quantity, decimal price)>
            {
                (_lunch2.Id, 1, 400)
            });

        var list = _orderStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(2));
        AssertElement(list.First(x => x.Id == order.Id), order);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _orderStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetList_ByClientId_Test()
    {
        var otherClient = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Другой клиент",
            "+7-902-222-22-22",
            "other@mail.ru");

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            350,
            0,
            350);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            400,
            0,
            400);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            otherClient.Id,
            OrderStatus.Paid,
            320,
            0,
            320);

        var list = _orderStorage.GetList(clientId: _client.Id);

        Assert.That(list, Has.Count.EqualTo(2));
        Assert.That(list.All(x => x.ClientId == _client.Id), Is.True);
    }

    [Test]
    public void Try_GetList_ByStatus_Test()
    {
        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            350,
            0,
            350);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Created,
            400,
            0,
            400);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Served,
            320,
            0,
            320);

        var paidOrders = _orderStorage.GetList(status: OrderStatus.Paid);
        var createdOrders = _orderStorage.GetList(status: OrderStatus.Created);
        var servedOrders = _orderStorage.GetList(status: OrderStatus.Served);

        Assert.That(paidOrders, Has.Count.EqualTo(1));
        Assert.That(createdOrders, Has.Count.EqualTo(1));
        Assert.That(servedOrders, Has.Count.EqualTo(1));
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var order = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            750,
            37.5m,
            712.5m,
            new List<(string lunchId, int quantity, decimal price)>
            {
                (_lunch1.Id, 2, 350)
            });

        var result = _orderStorage.GetElementById(order.Id);
        AssertElement(result, order);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertOrderToDatabaseAndReturn(Guid.NewGuid().ToString(), _client.Id, OrderStatus.Paid, 350, 0, 350);
        Assert.That(() => _orderStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var orderId = Guid.NewGuid().ToString();
        var orderModel = CreateModel(
            orderId,
            _client.Id,
            OrderStatus.Created,
            750,
            37.5m,
            712.5m,
            new List<OrderItemDataModel>
            {
                new(orderId, _lunch1.Id, 2, 350),
                new(orderId, _lunch2.Id, 1, 400)
            });

        _orderStorage.AddElement(orderModel);

        var addedOrder = GetOrderFromDatabase(orderId);
        Assert.That(addedOrder, Is.Not.Null);
        Assert.That(addedOrder!.ClientId, Is.EqualTo(orderModel.ClientId));
        Assert.That(addedOrder.Status, Is.EqualTo(orderModel.Status));
        Assert.That(addedOrder.TotalAmount, Is.EqualTo(orderModel.TotalAmount));
        Assert.That(addedOrder.FinalAmount, Is.EqualTo(orderModel.FinalAmount));

        var items = DbContext.OrderItems
            .Where(x => x.OrderId == orderId)
            .ToList();
        Assert.That(items, Has.Count.EqualTo(2));
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var orderId = Guid.NewGuid().ToString();
        var orderModel = CreateModel(orderId, _client.Id, OrderStatus.Created, 350, 0, 350);

        InsertOrderToDatabaseAndReturn(orderId, _client.Id, OrderStatus.Created, 350, 0, 350);

        Assert.That(() => _orderStorage.AddElement(orderModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_UpdateElement_Test()
    {
        var orderId = Guid.NewGuid().ToString();
        var originalOrder = InsertOrderToDatabaseAndReturn(
            orderId,
            _client.Id,
            OrderStatus.Created,
            350,
            0,
            350);

        var updatedModel = CreateModel(
            orderId,
            _client.Id,
            OrderStatus.Paid,
            350,
            0,
            350);

        _orderStorage.UpdateElement(updatedModel);

        var updatedOrder = GetOrderFromDatabase(orderId);
        Assert.That(updatedOrder, Is.Not.Null);
        Assert.That(updatedOrder!.Status, Is.EqualTo(OrderStatus.Paid));
    }

    [Test]
    public void Try_UpdateElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _orderStorage.UpdateElement(CreateModel(Guid.NewGuid().ToString(), _client.Id, OrderStatus.Created, 350, 0, 350)),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_CancelElement_Test()
    {
        var order = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Created,
            350,
            0,
            350);

        _orderStorage.CancelElement(order.Id);

        var cancelledOrder = GetOrderFromDatabase(order.Id);
        Assert.That(cancelledOrder, Is.Not.Null);
        Assert.That(cancelledOrder!.Status, Is.EqualTo(OrderStatus.Cancelled));
    }

    [Test]
    public void Try_CancelElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _orderStorage.CancelElement(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_CancelElement_WhenAlreadyCancelled_Test()
    {
        var order = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Cancelled,
            350,
            0,
            350);

        Assert.That(() => _orderStorage.CancelElement(order.Id),
            Throws.TypeOf<ElementDeletedException>());
    }

    [Test]
    public void Try_GetList_ByDatePeriod_Test()
    {
        var date1 = new DateTime(2025, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        var date2 = new DateTime(2025, 3, 2, 12, 0, 0, DateTimeKind.Utc);
        var date3 = new DateTime(2025, 3, 3, 12, 0, 0, DateTimeKind.Utc);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            350,
            0,
            350,
            null,
            date1);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            400,
            0,
            400,
            null,
            date2);

        InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            320,
            0,
            320,
            null,
            date3);

        var list = _orderStorage.GetList(
            startDate: new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            endDate: new DateTime(2025, 3, 2, 23, 59, 59, DateTimeKind.Utc));

        Assert.That(list, Has.Count.EqualTo(2));
    }

    private Client InsertClientToDatabaseAndReturn(
        string id,
        string fullName,
        string phoneNumber,
        string email,
        decimal monthlyPurchaseTotal = 0,
        decimal currentDiscountPercent = 0)
    {
        var client = new Client
        {
            Id = id,
            FullName = fullName,
            PhoneNumber = phoneNumber,
            Email = email,
            MonthlyPurchaseTotal = monthlyPurchaseTotal,
            CurrentDiscountPercent = currentDiscountPercent
        };
        DbContext.Clients.Add(client);
        DbContext.SaveChanges();
        return client;
    }

    private Lunch InsertLunchToDatabaseAndReturn(
        string id,
        string name,
        decimal basePrice,
        bool isActive = true)
    {
        var lunch = new Lunch
        {
            Id = id,
            Name = name,
            Description = $"Описание {name}",
            BasePrice = basePrice,
            IsActive = isActive
        };
        DbContext.Lunches.Add(lunch);
        DbContext.SaveChanges();
        return lunch;
    }

    private Order InsertOrderToDatabaseAndReturn(
    string id,
    string? clientId,
    OrderStatus status,
    decimal totalAmount,
    decimal discountAmount,
    decimal finalAmount,
    List<(string lunchId, int quantity, decimal price)>? items = null,
    DateTime? createdAt = null)
    {
        var order = new Order
        {
            Id = id,
            CreatedAt = createdAt.HasValue
                ? DateTime.SpecifyKind(createdAt.Value, DateTimeKind.Utc)
                : DateTime.UtcNow,
            ClientId = clientId,
            Status = status,
            TotalAmount = totalAmount,
            DiscountAmount = discountAmount,
            FinalAmount = finalAmount
        };
        DbContext.Orders.Add(order);
        DbContext.SaveChanges();

        if (items != null)
        {
            foreach (var item in items)
            {
                DbContext.OrderItems.Add(new OrderItem
                {
                    OrderId = id,
                    LunchId = item.lunchId,
                    Quantity = item.quantity,
                    UnitPrice = item.price
                });
            }
            DbContext.SaveChanges();
        }

        return order;
    }

    private static void AssertElement(OrderDataModel? actual, Order expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.ClientId, Is.EqualTo(expected.ClientId));
            Assert.That(actual.Status, Is.EqualTo(expected.Status));
            Assert.That(actual.TotalAmount, Is.EqualTo(expected.TotalAmount));
            Assert.That(actual.DiscountAmount, Is.EqualTo(expected.DiscountAmount));
            Assert.That(actual.FinalAmount, Is.EqualTo(expected.FinalAmount));
        });

        if (expected.OrderItems != null && expected.OrderItems.Count > 0)
        {
            Assert.That(actual.Items, Is.Not.Null);
            Assert.That(actual.Items!.Count, Is.EqualTo(expected.OrderItems.Count));
        }
    }

    private static OrderDataModel CreateModel(
        string id,
        string? clientId,
        OrderStatus status,
        decimal totalAmount,
        decimal discountAmount,
        decimal finalAmount,
        List<OrderItemDataModel>? items = null)
    {
        items ??= new List<OrderItemDataModel>();
        return new OrderDataModel(id, DateTime.UtcNow, clientId, status,
            totalAmount, discountAmount, finalAmount, items);
    }

    private Order? GetOrderFromDatabase(string id) =>
        DbContext.Orders
            .Include(x => x.OrderItems)
            .FirstOrDefault(x => x.Id == id);
}