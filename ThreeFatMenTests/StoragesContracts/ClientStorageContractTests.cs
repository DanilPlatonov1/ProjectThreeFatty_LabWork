using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class ClientStorageContractTests : BaseStorageContractTest
{
    private ClientStorage _clientStorage;
    private const string TestEmail = "test@mail.ru";

    [SetUp]
    public void SetUp()
    {
        _clientStorage = new ClientStorage(DbContext);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Orders\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Discounts\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Clients\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var client = InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            phoneNumber: "+5-555-555-55-55",
            email: "client1@mail.ru");

        InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            phoneNumber: "+6-666-666-66-66",
            email: "client2@mail.ru");

        InsertClientToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            phoneNumber: "+7-777-777-77-77",
            email: "client3@mail.ru");

        var list = _clientStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        AssertElement(list.First(x => x.Id == client.Id), client);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _clientStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var client = InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        var result = _clientStorage.GetElementById(client.Id);
        AssertElement(result, client);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        Assert.That(() => _clientStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_GetElementByPhoneNumber_WhenHaveRecord_Test()
    {
        var client = InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        var result = _clientStorage.GetElementByPhoneNumber(client.PhoneNumber);
        AssertElement(result, client);
    }

    [Test]
    public void Try_GetElementByPhoneNumber_WhenNoRecord_Test()
    {
        InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        Assert.That(() => _clientStorage.GetElementByPhoneNumber("+8-888-888-88-88"), Is.Null);
    }

    [Test]
    public void Try_GetElementByFullName_WhenHaveRecord_Test()
    {
        var client = InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        var result = _clientStorage.GetElementByFullName(client.FullName);
        AssertElement(result, client);
    }

    [Test]
    public void Try_GetElementByFullName_WhenNoRecord_Test()
    {
        InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());
        Assert.That(() => _clientStorage.GetElementByFullName("New Full Name"), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var client = CreateModel(Guid.NewGuid().ToString());
        _clientStorage.AddElement(client);
        AssertElement(GetClientFromDatabase(client.Id), client);
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var client = CreateModel(Guid.NewGuid().ToString());
        InsertClientToDatabaseAndReturn(client.Id);

        Assert.That(() => _clientStorage.AddElement(client),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSamePhoneNumber_Test()
    {
        var client = CreateModel(Guid.NewGuid().ToString(), phoneNumber: "+5-555-555-55-55");
        InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString(), phoneNumber: client.PhoneNumber);

        Assert.That(() => _clientStorage.AddElement(client),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameEmail_Test()
    {
        var client = CreateModel(Guid.NewGuid().ToString(), email: "same@mail.ru");
        InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString(), email: client.Email);

        Assert.That(() => _clientStorage.AddElement(client),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_UpdateElement_Test()
    {
        var client = CreateModel(Guid.NewGuid().ToString(), "New Name", "+5-555-555-55-55", "new@mail.ru");
        InsertClientToDatabaseAndReturn(client.Id);

        _clientStorage.UpdateElement(client);
        AssertElement(GetClientFromDatabase(client.Id), client);
    }

    [Test]
    public void Try_UpdateElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _clientStorage.UpdateElement(CreateModel(Guid.NewGuid().ToString())),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void Try_UpdateElement_WhenHaveRecordWithSamePhoneNumber_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        var existingClientId = Guid.NewGuid().ToString();
        var phoneNumber = "+5-555-555-55-55";

        var client = CreateModel(
            clientId,
            "Test Client",
            phoneNumber,
            "unique@mail.ru");

        InsertClientToDatabaseAndReturn(
            clientId,
            phoneNumber: "+7-777-777-77-77",
            email: "existing@mail.ru");

        InsertClientToDatabaseAndReturn(
            existingClientId,
            phoneNumber: phoneNumber,
            email: "other@mail.ru");

        var ex = Assert.Throws<ElementExistsException>(() =>
            _clientStorage.UpdateElement(client));

        Assert.That(ex.ParamName, Is.EqualTo("PhoneNumber"));
    }

    [Test]
    public void Try_DeleteElement_Test()
    {
        var client = InsertClientToDatabaseAndReturn(Guid.NewGuid().ToString());

        _clientStorage.DeleteElement(client.Id);
        var element = GetClientFromDatabase(client.Id);
        Assert.That(element, Is.Null);
    }

    [Test]
    public void Try_DeleteElement_WhenNoRecordWithThisId_Test()
    {
        Assert.That(() => _clientStorage.DeleteElement(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());
    }

    private Client InsertClientToDatabaseAndReturn(
        string id,
        string fullName = "Test Client",
        string phoneNumber = "+7-777-777-77-77",
        string email = "test@mail.ru",
        decimal monthlyPurchaseTotal = 1000,
        decimal currentDiscountPercent = 5)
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

    private static void AssertElement(ClientDataModel? actual, Client expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.FullName, Is.EqualTo(expected.FullName));
            Assert.That(actual.PhoneNumber, Is.EqualTo(expected.PhoneNumber));
            Assert.That(actual.Email, Is.EqualTo(expected.Email));
            Assert.That(actual.MonthlyPurchaseTotal, Is.EqualTo(expected.MonthlyPurchaseTotal));
            Assert.That(actual.CurrentDiscountPercent, Is.EqualTo(expected.CurrentDiscountPercent));
        });
    }

    private static void AssertElement(Client? actual, ClientDataModel expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.FullName, Is.EqualTo(expected.FullName));
            Assert.That(actual.PhoneNumber, Is.EqualTo(expected.PhoneNumber));
            Assert.That(actual.Email, Is.EqualTo(expected.Email));
            Assert.That(actual.MonthlyPurchaseTotal, Is.EqualTo(expected.MonthlyPurchaseTotal));
            Assert.That(actual.CurrentDiscountPercent, Is.EqualTo(expected.CurrentDiscountPercent));
        });
    }

    private static ClientDataModel CreateModel(
        string id,
        string fullName = "Test Client",
        string phoneNumber = "+7-777-777-77-77",
        string email = "test@mail.ru",
        decimal monthlyPurchaseTotal = 1000,
        decimal currentDiscountPercent = 5)
        => new(id, fullName, phoneNumber, email, monthlyPurchaseTotal, currentDiscountPercent);

    private Client? GetClientFromDatabase(string id) =>
        DbContext.Clients.FirstOrDefault(x => x.Id == id);
}