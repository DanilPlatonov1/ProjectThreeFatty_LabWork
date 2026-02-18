using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class DiscountDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var discount = CreateDataModel(null, Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());

        discount = CreateDataModel(string.Empty, Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var discount = CreateDataModel("123", Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ClientIdIsNullOrEmptyTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), null,
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());

        discount = CreateDataModel(Guid.NewGuid().ToString(), string.Empty,
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ClientIdIsNotGuidTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), "456",
            DiscountType.MonthlyLoyalty, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void TypeIsNoneTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.None, 10, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PercentIsLessOrZeroTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 0, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());

        discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, -5, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void PercentIsMoreThan100Test()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 150, DateTime.Now, DateTime.Now.AddMonths(1), false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ValidFromGreaterOrEqualValidToTest()
    {
        var validFrom = DateTime.Now;
        var validTo = DateTime.Now.AddDays(-1);

        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 10, validFrom, validTo, false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());

        validTo = validFrom;
        discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty, 10, validFrom, validTo, false);
        Assert.That(() => discount.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void HasDiscountTypeTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty | DiscountType.Birthday, 15,
            DateTime.Now, DateTime.Now.AddMonths(1), false);

        Assert.Multiple(() =>
        {
            Assert.That(discount.HasDiscountType(DiscountType.MonthlyLoyalty), Is.True);
            Assert.That(discount.HasDiscountType(DiscountType.Birthday), Is.True);
            Assert.That(discount.HasDiscountType(DiscountType.SpecialOffer), Is.False);
        });
    }

    [Test]
    public void GetActiveDiscountTypesTest()
    {
        var discount = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty | DiscountType.Birthday | DiscountType.Corporate, 20,
            DateTime.Now, DateTime.Now.AddMonths(1), false);

        var activeTypes = discount.GetActiveDiscountTypes();

        Assert.Multiple(() =>
        {
            Assert.That(activeTypes, Contains.Item(DiscountType.MonthlyLoyalty));
            Assert.That(activeTypes, Contains.Item(DiscountType.Birthday));
            Assert.That(activeTypes, Contains.Item(DiscountType.Corporate));
            Assert.That(activeTypes, Does.Not.Contain(DiscountType.SpecialOffer));
            Assert.That(activeTypes, Does.Not.Contain(DiscountType.None));
            Assert.That(activeTypes.Count, Is.EqualTo(3));
        });
    }

    [Test]
    public void AllFieldsIsCorrectTest()
    {
        var discountId = Guid.NewGuid().ToString();
        var clientId = Guid.NewGuid().ToString();
        var type = DiscountType.MonthlyLoyalty | DiscountType.SpecialOffer;
        var percent = 15.5m;
        var validFrom = DateTime.Now;
        var validTo = DateTime.Now.AddMonths(1);
        var isApplied = false;

        var discount = CreateDataModel(discountId, clientId, type, percent, validFrom, validTo, isApplied);

        Assert.That(() => discount.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(discount.Id, Is.EqualTo(discountId));
            Assert.That(discount.ClientId, Is.EqualTo(clientId));
            Assert.That(discount.Type, Is.EqualTo(type));
            Assert.That(discount.Percent, Is.EqualTo(percent));
            Assert.That(discount.ValidFrom, Is.EqualTo(validFrom));
            Assert.That(discount.ValidTo, Is.EqualTo(validTo));
            Assert.That(discount.IsApplied, Is.EqualTo(isApplied));
        });
    }

    private static DiscountDataModel CreateDataModel(string? id, string? clientId, DiscountType type,
        decimal percent, DateTime validFrom, DateTime validTo, bool isApplied) =>
        new(id!, clientId!, type, percent, validFrom, validTo, isApplied);
}