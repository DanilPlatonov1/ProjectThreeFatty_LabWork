using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;

namespace ThreeFatMenTests.DataModelsTests;

[TestFixture]
internal class LunchPriceHistoryDataModelTests
{
    [Test]
    public void IdIsNullOrEmptyTest()
    {
        var history = CreateDataModel(null, Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());

        history = CreateDataModel(string.Empty, Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void IdIsNotGuidTest()
    {
        var history = CreateDataModel("123", Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void LunchIdIsNullOrEmptyTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), null, 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());

        history = CreateDataModel(Guid.NewGuid().ToString(), string.Empty, 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void LunchIdIsNotGuidTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), "456", 350, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void OldPriceIsLessOrZeroTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());

        history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), -50, 400, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void NewPriceIsLessOrZeroTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 350, 0, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());

        history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 350, -100, DateTime.Now.AddHours(-1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ChangeDateInFutureTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddDays(1), "Admin", "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void ChangedByIsNullOrEmptyTest()
    {
        var history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddHours(-1), null, "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());

        history = CreateDataModel(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 350, 400, DateTime.Now.AddHours(-1), string.Empty, "Test");
        Assert.That(() => history.Validate(), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void AllFieldsIsCorrectWithReasonTest()
    {
        var historyId = Guid.NewGuid().ToString();
        var lunchId = Guid.NewGuid().ToString();
        var oldPrice = 350.50m;
        var newPrice = 400.75m;
        var changeDate = DateTime.Now.AddHours(-2);
        var changedBy = "Admin";
        var reason = "Сезонное повышение цен";

        var history = CreateDataModel(historyId, lunchId, oldPrice, newPrice, changeDate, changedBy, reason);

        Assert.That(() => history.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(history.Id, Is.EqualTo(historyId));
            Assert.That(history.LunchId, Is.EqualTo(lunchId));
            Assert.That(history.OldPrice, Is.EqualTo(oldPrice));
            Assert.That(history.NewPrice, Is.EqualTo(newPrice));
            Assert.That(history.ChangeDate, Is.EqualTo(changeDate));
            Assert.That(history.ChangedBy, Is.EqualTo(changedBy));
            Assert.That(history.Reason, Is.EqualTo(reason));
        });
    }

    [Test]
    public void AllFieldsIsCorrectWithoutReasonTest()
    {
        var historyId = Guid.NewGuid().ToString();
        var lunchId = Guid.NewGuid().ToString();
        var oldPrice = 350.50m;
        var newPrice = 400.75m;
        var changeDate = DateTime.Now.AddHours(-2);
        var changedBy = "Admin";

        var history = CreateDataModel(historyId, lunchId, oldPrice, newPrice, changeDate, changedBy);

        Assert.That(() => history.Validate(), Throws.Nothing);
        Assert.Multiple(() =>
        {
            Assert.That(history.Id, Is.EqualTo(historyId));
            Assert.That(history.LunchId, Is.EqualTo(lunchId));
            Assert.That(history.OldPrice, Is.EqualTo(oldPrice));
            Assert.That(history.NewPrice, Is.EqualTo(newPrice));
            Assert.That(history.ChangeDate, Is.EqualTo(changeDate));
            Assert.That(history.ChangedBy, Is.EqualTo(changedBy));
            Assert.That(history.Reason, Is.EqualTo(string.Empty));
        });
    }

    private static LunchPriceHistoryDataModel CreateDataModel(string? id, string? lunchId,
        decimal oldPrice, decimal newPrice, DateTime changeDate, string? changedBy, string? reason = null)
    {
        if (reason != null)
            return new LunchPriceHistoryDataModel(id!, lunchId!, oldPrice, newPrice, changeDate, changedBy!, reason);
        else
            return new LunchPriceHistoryDataModel(id!, lunchId!, oldPrice, newPrice, changeDate, changedBy!);
    }
}