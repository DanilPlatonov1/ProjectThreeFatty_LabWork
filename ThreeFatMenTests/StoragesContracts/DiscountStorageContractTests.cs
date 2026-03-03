using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class DiscountStorageContractTests : BaseStorageContractTest
{
    private DiscountStorage _discountStorage;
    private Client _client;

    [SetUp]
    public void SetUp()
    {
        _discountStorage = new DiscountStorage(DbContext);

        _client = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Тестовый клиент",
            "+7-901-111-11-11",
            "client@mail.ru");
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Discounts\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Clients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var discount = InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.Birthday,
            15,
            DateTime.UtcNow.AddDays(-5),
            DateTime.UtcNow.AddDays(15),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.SpecialOffer,
            20,
            DateTime.UtcNow.AddDays(-20),
            DateTime.UtcNow.AddDays(-5),
            true);

        var list = _discountStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        AssertElement(list.First(x => x.Id == discount.Id), discount);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _discountStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetListByClient_Test()
    {
        var otherClient = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            "Другой клиент",
            "+7-902-222-22-22",
            "other@mail.ru");

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.Birthday,
            15,
            DateTime.UtcNow.AddDays(-5),
            DateTime.UtcNow.AddDays(15),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            otherClient.Id,
            DiscountType.SpecialOffer,
            20,
            DateTime.UtcNow.AddDays(-20),
            DateTime.UtcNow.AddDays(-5),
            true);

        var clientDiscounts = _discountStorage.GetListByClient(_client.Id);

        Assert.That(clientDiscounts, Is.Not.Null);
        Assert.That(clientDiscounts, Has.Count.EqualTo(2));
        Assert.That(clientDiscounts.All(x => x.ClientId == _client.Id), Is.True);
    }

    [Test]
    public void Try_GetActiveDiscountsForClient_Test()
    {
        var now = DateTime.UtcNow;

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            now.AddDays(-10),
            now.AddDays(10),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.Birthday,
            15,
            now.AddDays(-5),
            now.AddDays(5),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.SpecialOffer,
            20,
            now.AddDays(-20),
            now.AddDays(-5),
            false);

        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.Corporate,
            25,
            now.AddDays(5),
            now.AddDays(20),
            false);

        var activeDiscounts = _discountStorage.GetActiveDiscountsForClient(_client.Id, now);

        Assert.That(activeDiscounts, Is.Not.Null);
        Assert.That(activeDiscounts, Has.Count.EqualTo(2));
        Assert.That(activeDiscounts.All(x => x.ValidFrom <= now && x.ValidTo >= now), Is.True);
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var discount = InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        var result = _discountStorage.GetElementById(discount.Id);
        AssertElement(result, discount);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        Assert.That(() => _discountStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var discountModel = CreateModel(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty | DiscountType.Birthday,
            15,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(1),
            false);

        _discountStorage.AddElement(discountModel);

        var addedDiscount = GetDiscountFromDatabase(discountModel.Id);
        Assert.That(addedDiscount, Is.Not.Null);
        Assert.That(addedDiscount!.ClientId, Is.EqualTo(discountModel.ClientId));
        Assert.That(addedDiscount.Type, Is.EqualTo(discountModel.Type));
        Assert.That(addedDiscount.Percent, Is.EqualTo(discountModel.Percent));
        Assert.That(addedDiscount.ValidFrom.Date, Is.EqualTo(discountModel.ValidFrom.Date));
        Assert.That(addedDiscount.ValidTo.Date, Is.EqualTo(discountModel.ValidTo.Date));
        Assert.That(addedDiscount.IsApplied, Is.EqualTo(discountModel.IsApplied));
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var discountId = Guid.NewGuid().ToString();
        var discountModel = CreateModel(
            discountId,
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(1),
            false);

        InsertDiscountToDatabaseAndReturn(
            discountId,
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(1),
            false);

        Assert.That(() => _discountStorage.AddElement(discountModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_UpdateElement_Test()
    {
        var discountId = Guid.NewGuid().ToString();
        var originalDiscount = InsertDiscountToDatabaseAndReturn(
            discountId,
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        var updatedModel = CreateModel(
            discountId,
            _client.Id,
            DiscountType.MonthlyLoyalty | DiscountType.Birthday,
            15,
            DateTime.UtcNow.AddDays(-5),
            DateTime.UtcNow.AddDays(15),
            true);

        _discountStorage.UpdateElement(updatedModel);

        var updatedDiscount = GetDiscountFromDatabase(discountId);
        Assert.That(updatedDiscount, Is.Not.Null);
        Assert.That(updatedDiscount!.Type, Is.EqualTo(updatedModel.Type));
        Assert.That(updatedDiscount.Percent, Is.EqualTo(updatedModel.Percent));
        Assert.That(updatedDiscount.ValidFrom.Date, Is.EqualTo(updatedModel.ValidFrom.Date));
        Assert.That(updatedDiscount.ValidTo.Date, Is.EqualTo(updatedModel.ValidTo.Date));
        Assert.That(updatedDiscount.IsApplied, Is.EqualTo(updatedModel.IsApplied));
    }

    [Test]
    public void Try_UpdateElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _discountStorage.UpdateElement(CreateModel(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow,
            DateTime.UtcNow.AddMonths(1),
            false)),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_UpdateElement_WhenClientNotFound_Test()
    {
        var discountId = Guid.NewGuid().ToString();
        InsertDiscountToDatabaseAndReturn(
            discountId,
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        var updatedModel = CreateModel(
            discountId,
            Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty,
            15,
            DateTime.UtcNow.AddDays(-5),
            DateTime.UtcNow.AddDays(15),
            true);

        Assert.That(() => _discountStorage.UpdateElement(updatedModel),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_DeleteElement_Test()
    {
        var discount = InsertDiscountToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _client.Id,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(10),
            false);

        _discountStorage.DeleteElement(discount.Id);

        var deletedDiscount = GetDiscountFromDatabase(discount.Id);
        Assert.That(deletedDiscount, Is.Null);
    }

    [Test]
    public void Try_DeleteElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _discountStorage.DeleteElement(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());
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

    private Discount InsertDiscountToDatabaseAndReturn(
        string id,
        string clientId,
        DiscountType type,
        decimal percent,
        DateTime validFrom,
        DateTime validTo,
        bool isApplied)
    {
        var discount = new Discount
        {
            Id = id,
            ClientId = clientId,
            Type = type,
            Percent = percent,
            ValidFrom = validFrom,
            ValidTo = validTo,
            IsApplied = isApplied
        };
        DbContext.Discounts.Add(discount);
        DbContext.SaveChanges();
        return discount;
    }

    private static void AssertElement(DiscountDataModel? actual, Discount expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.ClientId, Is.EqualTo(expected.ClientId));
            Assert.That(actual.Type, Is.EqualTo(expected.Type));
            Assert.That(actual.Percent, Is.EqualTo(expected.Percent));
            Assert.That(actual.ValidFrom.Date, Is.EqualTo(expected.ValidFrom.Date));
            Assert.That(actual.ValidTo.Date, Is.EqualTo(expected.ValidTo.Date));
            Assert.That(actual.IsApplied, Is.EqualTo(expected.IsApplied));
        });
    }

    private static void AssertElement(Discount? actual, DiscountDataModel expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.ClientId, Is.EqualTo(expected.ClientId));
            Assert.That(actual.Type, Is.EqualTo(expected.Type));
            Assert.That(actual.Percent, Is.EqualTo(expected.Percent));
            Assert.That(actual.ValidFrom.Date, Is.EqualTo(expected.ValidFrom.Date));
            Assert.That(actual.ValidTo.Date, Is.EqualTo(expected.ValidTo.Date));
            Assert.That(actual.IsApplied, Is.EqualTo(expected.IsApplied));
        });
    }

    private static DiscountDataModel CreateModel(
        string id,
        string clientId,
        DiscountType type,
        decimal percent,
        DateTime validFrom,
        DateTime validTo,
        bool isApplied) =>
        new(id, clientId, type, percent, validFrom, validTo, isApplied);

    private Discount? GetDiscountFromDatabase(string id) =>
        DbContext.Discounts.FirstOrDefault(x => x.Id == id);
}