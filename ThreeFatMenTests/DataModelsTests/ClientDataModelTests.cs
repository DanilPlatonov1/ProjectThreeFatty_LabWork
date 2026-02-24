using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class ClientDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var client = CreateDataModel(null, "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(string.Empty, "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var client = CreateDataModel("123", "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void FullNameIsNullOrEmptyTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), null, "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PhoneNumberIsNullOrEmptyTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", null, "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", string.Empty, "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PhoneNumberIsIncorrectTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "12345", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void MonthlyPurchaseTotalIsNegativeTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", -100, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void DiscountPercentIsNegativeTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, -5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void DiscountPercentIsMoreThan100Test()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, 150);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void EmailIsInvalidTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "invalid-email", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void EmailIsValidTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "ivan@mail.ru", 1000, 5);
        Assert.That(() => client.Validate(), Throws.Nothing);
    }

    [Test]
    public void EmailCanBeEmptyTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", "", 1000, 5);
        Assert.That(() => client.Validate(), Throws.Nothing);

        client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", null!, 1000, 5);
        Assert.That(() => client.Validate(), Throws.Nothing);
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var clientId = Guid.NewGuid().ToString();
        var fullName = "Иван Иванов";
        var phoneNumber = "+7-777-777-77-77";
        var email = "ivan@mail.ru";  // Добавлено!
        var monthlyPurchaseTotal = 1500.50m;
        var currentDiscountPercent = 10.5m;

        var client = CreateDataModel(clientId, fullName, phoneNumber, email, monthlyPurchaseTotal, currentDiscountPercent);

        Assert.That(() => client.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(client.Id, Is.EqualTo(clientId));
            Assert.That(client.FullName, Is.EqualTo(fullName));
            Assert.That(client.PhoneNumber, Is.EqualTo(phoneNumber));
            Assert.That(client.Email, Is.EqualTo(email));  // Добавлено!
            Assert.That(client.MonthlyPurchaseTotal, Is.EqualTo(monthlyPurchaseTotal));
            Assert.That(client.CurrentDiscountPercent, Is.EqualTo(currentDiscountPercent));
        });
    }

    private static ClientDataModel CreateDataModel(string? id, string? fullName,
        string? phoneNumber, string? email, decimal monthlyPurchaseTotal, decimal currentDiscountPercent) =>
        new(id!, fullName!, phoneNumber!, email!, monthlyPurchaseTotal, currentDiscountPercent);
}