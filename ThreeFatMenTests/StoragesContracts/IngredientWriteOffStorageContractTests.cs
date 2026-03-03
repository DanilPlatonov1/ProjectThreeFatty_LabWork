using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class IngredientWriteOffStorageContractTests : BaseStorageContractTest
{
    private IngredientWriteOffStorage _writeOffStorage;
    private Client _client;
    private Lunch _lunch1;
    private Lunch _lunch2;
    private Ingredient _ingredient1;
    private Ingredient _ingredient2;
    private Order _order1;
    private Order _order2;

    [SetUp]
    public void SetUp()
    {
        _writeOffStorage = new IngredientWriteOffStorage(DbContext);

        _client = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Тестовый клиент",
            "+7-901-111-11-11",
            "client@mail.ru");

        _ingredient1 = InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Свекла",
            "кг",
            100,
            50);

        _ingredient2 = InsertIngredientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Картофель",
            "кг",
            200,
            30);

        _lunch1 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Борщ",
            350);

        _lunch2 = InsertLunchToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Солянка",
            400);

        _order1 = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            750,
            37.5m,
            712.5m);

        _order2 = InsertOrderToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            OrderStatus.Paid,
            400,
            0,
            400);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"IngredientWriteOffs\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"OrderItems\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Orders\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"LunchIngredients\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Lunches\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Ingredients\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Clients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var writeOff = InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            1.5m,
            DateTime.UtcNow.AddDays(-2));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient2.Id,
            2.0m,
            DateTime.UtcNow.AddDays(-1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order2.Id,
            _ingredient1.Id,
            0.8m,
            DateTime.UtcNow);

        var list = _writeOffStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        AssertElement(list.First(x => x.Id == writeOff.Id), writeOff);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _writeOffStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetList_ByDatePeriod_Test()
    {
        var date1 = new DateTime(2025, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        var date2 = new DateTime(2025, 3, 2, 12, 0, 0, DateTimeKind.Utc);
        var date3 = new DateTime(2025, 3, 3, 12, 0, 0, DateTimeKind.Utc);

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            1.0m,
            date1);

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient2.Id,
            2.0m,
            date2);

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order2.Id,
            _ingredient1.Id,
            0.5m,
            date3);

        var list = _writeOffStorage.GetList(
            startDate: new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc),
            endDate: new DateTime(2025, 3, 2, 23, 59, 59, DateTimeKind.Utc));

        Assert.That(list, Has.Count.EqualTo(2));
    }

    [Test]
    public void Try_GetList_ByOrderId_Test()
    {
        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            1.0m,
            DateTime.UtcNow.AddDays(-1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient2.Id,
            2.0m,
            DateTime.UtcNow.AddDays(-1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order2.Id,
            _ingredient1.Id,
            0.5m,
            DateTime.UtcNow);

        var list = _writeOffStorage.GetList(orderId: _order1.Id);

        Assert.That(list, Has.Count.EqualTo(2));
        Assert.That(list.All(x => x.OrderId == _order1.Id), Is.True);
    }

    [Test]
    public void Try_GetList_ByIngredientId_Test()
    {
        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            1.0m,
            DateTime.UtcNow.AddDays(-1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient2.Id,
            2.0m,
            DateTime.UtcNow.AddDays(-1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order2.Id,
            _ingredient1.Id,
            0.5m,
            DateTime.UtcNow);

        var list = _writeOffStorage.GetList(ingredientId: _ingredient1.Id);

        Assert.That(list, Has.Count.EqualTo(2));
        Assert.That(list.All(x => x.IngredientId == _ingredient1.Id), Is.True);
    }

    [Test]
    public void Try_GetList_ByAllParameters_Test()
    {
        var targetDate = new DateTime(2025, 3, 2, 12, 0, 0, DateTimeKind.Utc);

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            1.0m,
            targetDate);

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient2.Id,
            2.0m,
            targetDate.AddDays(1));

        InsertWriteOffToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _order2.Id,
            _ingredient1.Id,
            0.5m,
            targetDate);

        var list = _writeOffStorage.GetList(
            startDate: targetDate.AddDays(-1),
            endDate: targetDate.AddDays(1),
            orderId: _order1.Id,
            ingredientId: _ingredient1.Id);

        Assert.That(list, Has.Count.EqualTo(1));
        var item = list.First();
        Assert.That(item.OrderId, Is.EqualTo(_order1.Id));
        Assert.That(item.IngredientId, Is.EqualTo(_ingredient1.Id));
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var writeOffId = Guid.NewGuid().ToString();
        var writeOffModel = CreateModel(
            writeOffId,
            _order1.Id,
            _ingredient1.Id,
            2.5m,
            DateTime.UtcNow);

        _writeOffStorage.AddElement(writeOffModel);

        var addedWriteOff = GetWriteOffFromDatabase(writeOffId);
        Assert.That(addedWriteOff, Is.Not.Null);
        Assert.That(addedWriteOff!.OrderId, Is.EqualTo(writeOffModel.OrderId));
        Assert.That(addedWriteOff.IngredientId, Is.EqualTo(writeOffModel.IngredientId));
        Assert.That(addedWriteOff.Quantity, Is.EqualTo(writeOffModel.Quantity));
        Assert.That(addedWriteOff.WriteOffDate.ToUniversalTime().Date,
            Is.EqualTo(writeOffModel.WriteOffDate.ToUniversalTime().Date));
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var writeOffId = Guid.NewGuid().ToString();
        var writeOffModel = CreateModel(
            writeOffId,
            _order1.Id,
            _ingredient1.Id,
            2.5m,
            DateTime.UtcNow);

        InsertWriteOffToDatabaseAndReturn(
            writeOffId,
            _order1.Id,
            _ingredient1.Id,
            1.0m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(writeOffModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenOrderNotFound_Test()
    {
        var writeOffModel = CreateModel(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            _ingredient1.Id,
            2.5m,
            DateTime.UtcNow);

        var ex = Assert.Throws<ElementNotFoundException>(() =>
            _writeOffStorage.AddElement(writeOffModel));

        Assert.That(ex.Message, Does.Contain("Order with id"));
    }

    [Test]
    public void Try_AddElement_WhenIngredientNotFound_Test()
    {
        var writeOffModel = CreateModel(
            Guid.NewGuid().ToString(),
            _order1.Id,
            Guid.NewGuid().ToString(),
            2.5m,
            DateTime.UtcNow);

        var ex = Assert.Throws<ElementNotFoundException>(() =>
            _writeOffStorage.AddElement(writeOffModel));

        Assert.That(ex.Message, Does.Contain("Ingredient with id"));
    }

    [Test]
    public void Try_AddElement_WithInvalidData_ThrowValidationException_Test()
    {
        var invalidModel1 = CreateModel(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            0m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel1),
            Throws.TypeOf<ValidationException>());

        var invalidModel2 = CreateModel(
            "",
            _order1.Id,
            _ingredient1.Id,
            1.5m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel2),
            Throws.TypeOf<ValidationException>());

        var invalidModel3 = CreateModel(
            Guid.NewGuid().ToString(),
            "",
            _ingredient1.Id,
            1.5m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel3),
            Throws.TypeOf<ValidationException>());

        var invalidModel4 = CreateModel(
            Guid.NewGuid().ToString(),
            _order1.Id,
            "",
            1.5m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel4),
            Throws.TypeOf<ValidationException>());

        var invalidModel5 = CreateModel(
            Guid.NewGuid().ToString(),
            _order1.Id,
            _ingredient1.Id,
            -1.5m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel5),
            Throws.TypeOf<ValidationException>());

        var invalidModel6 = CreateModel(
            "not-a-guid",
            _order1.Id,
            _ingredient1.Id,
            1.5m,
            DateTime.UtcNow);

        Assert.That(() => _writeOffStorage.AddElement(invalidModel6),
            Throws.TypeOf<ValidationException>());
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

    private Ingredient InsertIngredientToDatabaseAndReturn(
        string id,
        string name,
        string unitOfMeasure,
        decimal currentStock,
        decimal costPerUnit)
    {
        var ingredient = new Ingredient
        {
            Id = id,
            Name = name,
            UnitOfMeasure = unitOfMeasure,
            CurrentStock = currentStock,
            CostPerUnit = costPerUnit
        };
        DbContext.Ingredients.Add(ingredient);
        DbContext.SaveChanges();
        return ingredient;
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

        return order;
    }

    private IngredientWriteOff InsertWriteOffToDatabaseAndReturn(
        string id,
        string orderId,
        string ingredientId,
        decimal quantity,
        DateTime writeOffDate)
    {
        var writeOff = new IngredientWriteOff
        {
            Id = id,
            OrderId = orderId,
            IngredientId = ingredientId,
            Quantity = quantity,
            WriteOffDate = DateTime.SpecifyKind(writeOffDate, DateTimeKind.Utc)
        };
        DbContext.IngredientWriteOffs.Add(writeOff);
        DbContext.SaveChanges();
        return writeOff;
    }

    private static void AssertElement(IngredientWriteOffDataModel? actual, IngredientWriteOff expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.OrderId, Is.EqualTo(expected.OrderId));
            Assert.That(actual.IngredientId, Is.EqualTo(expected.IngredientId));
            Assert.That(actual.Quantity, Is.EqualTo(expected.Quantity));
            Assert.That(actual.WriteOffDate.ToUniversalTime().Date,
                Is.EqualTo(expected.WriteOffDate.ToUniversalTime().Date));
        });
    }

    private static void AssertElement(IngredientWriteOff? actual, IngredientWriteOffDataModel expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.OrderId, Is.EqualTo(expected.OrderId));
            Assert.That(actual.IngredientId, Is.EqualTo(expected.IngredientId));
            Assert.That(actual.Quantity, Is.EqualTo(expected.Quantity));
            Assert.That(actual.WriteOffDate.ToUniversalTime().Date,
                Is.EqualTo(expected.WriteOffDate.ToUniversalTime().Date));
        });
    }

    private static IngredientWriteOffDataModel CreateModel(
        string id,
        string orderId,
        string ingredientId,
        decimal quantity,
        DateTime writeOffDate) =>
        new(id, orderId, ingredientId, quantity, writeOffDate);

    private IngredientWriteOff? GetWriteOffFromDatabase(string id) =>
        DbContext.IngredientWriteOffs.FirstOrDefault(x => x.Id == id);
}