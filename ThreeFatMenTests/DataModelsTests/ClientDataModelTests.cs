using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class ClientDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var client = CreateDataModel(null, "Иван Иванов", "+7-777-777-77-77", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(string.Empty, "Иван Иванов", "+7-777-777-77-77", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var client = CreateDataModel("123", "Иван Иванов", "+7-777-777-77-77", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void FullNameIsNullOrEmptyTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), null, "+7-777-777-77-77", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, "+7-777-777-77-77", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PhoneNumberIsNullOrEmptyTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", null, 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());

        client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", string.Empty, 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PhoneNumberIsIncorrectTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "12345", 1000, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void MonthlyPurchaseTotalIsNegativeTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", -100, 5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void DiscountPercentIsNegativeTest()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", 1000, -5);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void DiscountPercentIsMoreThan100Test()
    {
        var client = CreateDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-777-777-77-77", 1000, 150);
        Assert.That(() => client.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var clientId = Guid.NewGuid().ToString();
        var fullName = "Иван Иванов";
        var phoneNumber = "+7-777-777-77-77";
        var monthlyPurchaseTotal = 1500.50m;
        var currentDiscountPercent = 10.5m;

        var client = CreateDataModel(clientId, fullName, phoneNumber, monthlyPurchaseTotal, currentDiscountPercent);

        Assert.That(() => client.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(client.Id, Is.EqualTo(clientId));
            Assert.That(client.FullName, Is.EqualTo(fullName));
            Assert.That(client.PhoneNumber, Is.EqualTo(phoneNumber));
            Assert.That(client.MonthlyPurchaseTotal, Is.EqualTo(monthlyPurchaseTotal));
            Assert.That(client.CurrentDiscountPercent, Is.EqualTo(currentDiscountPercent));
        });
    }

    private static ClientDataModel CreateDataModel(string? id, string? fullName,
        string? phoneNumber, decimal monthlyPurchaseTotal, decimal currentDiscountPercent) =>
        new(id!, fullName!, phoneNumber!, monthlyPurchaseTotal, currentDiscountPercent);
}