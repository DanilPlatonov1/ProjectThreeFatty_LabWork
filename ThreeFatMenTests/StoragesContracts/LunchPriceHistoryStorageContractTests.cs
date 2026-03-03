using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenDatabase.Implementations;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenTests.StoragesContracts;

[TestFixture]
internal class LunchPriceHistoryStorageContractTests : BaseStorageContractTest
{
    private LunchPriceHistoryStorage _historyStorage;
    private Lunch _lunch1;
    private Lunch _lunch2;
    private const string ChangedBy = "test@admin.ru";

    [SetUp]
    public void SetUp()
    {
        _historyStorage = new LunchPriceHistoryStorage(DbContext);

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
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"LunchPriceHistories\" CASCADE;");
        DbContext.Database.ExecuteSqlRaw("TRUNCATE \"Lunches\" CASCADE;");
    }

    [Test]
    public void Try_GetList_WhenHaveRecords_Test()
    {
        var history = InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy,
            "Первое повышение");

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            350,
            380,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Второе повышение");

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch2.Id,
            380,
            400,
            DateTime.UtcNow.AddDays(-2),
            ChangedBy,
            "Повышение");

        var list = _historyStorage.GetList();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        Assert.That(list.First().ChangeDate, Is.GreaterThanOrEqualTo(list.Last().ChangeDate));
        AssertElement(list.First(x => x.Id == history.Id), history);
    }

    [Test]
    public void Try_GetList_WhenNoRecords_Test()
    {
        var list = _historyStorage.GetList();
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetByLunchId_WhenHaveRecords_Test()
    {
        var history1 = InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            300,
            320,
            DateTime.UtcNow.AddDays(-20),
            ChangedBy,
            "Первое изменение");

        var history2 = InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy,
            "Второе изменение");

        var history3 = InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            350,
            380,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Третье изменение");

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch2.Id,
            380,
            400,
            DateTime.UtcNow.AddDays(-2),
            ChangedBy,
            "Повышение");

        var list = _historyStorage.GetByLunchId(_lunch1.Id);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(3));
        Assert.That(list.All(x => x.LunchId == _lunch1.Id), Is.True);
        Assert.That(list.First().ChangeDate, Is.GreaterThanOrEqualTo(list.Last().ChangeDate));
    }

    [Test]
    public void Try_GetByLunchId_WhenNoRecords_Test()
    {
        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy);

        var list = _historyStorage.GetByLunchId(Guid.NewGuid().ToString());
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetByLunchId_WithInvalidId_Test()
    {
        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy);

        var list = _historyStorage.GetByLunchId("not-a-guid");
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetByDateRange_WhenHaveRecords_Test()
    {
        var date1 = new DateTime(2025, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        var date2 = new DateTime(2025, 3, 2, 12, 0, 0, DateTimeKind.Utc);
        var date3 = new DateTime(2025, 3, 3, 12, 0, 0, DateTimeKind.Utc);
        var date4 = new DateTime(2025, 3, 4, 12, 0, 0, DateTimeKind.Utc);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            300,
            320,
            date1,
            ChangedBy);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            date2,
            ChangedBy);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch2.Id,
            350,
            380,
            date3,
            ChangedBy);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch2.Id,
            380,
            400,
            date4,
            ChangedBy);

        var list = _historyStorage.GetByDateRange(
            new DateTime(2025, 3, 2, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2025, 3, 3, 23, 59, 59, DateTimeKind.Utc));

        Assert.That(list, Has.Count.EqualTo(2));
        Assert.That(list.All(x => x.ChangeDate >= date2 && x.ChangeDate <= date3), Is.True);
    }

    [Test]
    public void Try_GetByDateRange_WhenNoRecords_Test()
    {
        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy);

        var list = _historyStorage.GetByDateRange(
            DateTime.UtcNow.AddDays(-20),
            DateTime.UtcNow.AddDays(-15));
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.Empty);
    }

    [Test]
    public void Try_GetElementById_WhenHaveRecord_Test()
    {
        var history = InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            300,
            320,
            DateTime.UtcNow.AddDays(-20),
            ChangedBy,
            "Тестовая запись");

        var result = _historyStorage.GetElementById(history.Id);
        AssertElement(result, history);
    }

    [Test]
    public void Try_GetElementById_WhenNoRecord_Test()
    {
        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy);

        Assert.That(() => _historyStorage.GetElementById(Guid.NewGuid().ToString()), Is.Null);
    }

    [Test]
    public void Try_AddElement_Test()
    {
        var historyId = Guid.NewGuid().ToString();
        var changeDate = DateTime.UtcNow.AddDays(-5);
        var historyModel = CreateModel(
            historyId,
            _lunch1.Id,
            320,
            350,
            changeDate,
            ChangedBy,
            "Тестовое изменение цены");

        _historyStorage.AddElement(historyModel);

        var addedHistory = GetHistoryFromDatabase(historyId);
        Assert.That(addedHistory, Is.Not.Null);
        Assert.That(addedHistory!.LunchId, Is.EqualTo(historyModel.LunchId));
        Assert.That(addedHistory.OldPrice, Is.EqualTo(historyModel.OldPrice));
        Assert.That(addedHistory.NewPrice, Is.EqualTo(historyModel.NewPrice));
        Assert.That(addedHistory.ChangeDate.ToUniversalTime().Date,
            Is.EqualTo(historyModel.ChangeDate.ToUniversalTime().Date));
        Assert.That(addedHistory.ChangedBy, Is.EqualTo(historyModel.ChangedBy));
        Assert.That(addedHistory.Reason, Is.EqualTo(historyModel.Reason));
    }

    [Test]
    public void Try_AddElement_WhenHaveRecordWithSameId_Test()
    {
        var historyId = Guid.NewGuid().ToString();
        var historyModel = CreateModel(
            historyId,
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Тестовое изменение");

        InsertHistoryToDatabaseAndReturn(
            historyId,
            _lunch1.Id,
            300,
            320,
            DateTime.UtcNow.AddDays(-10),
            ChangedBy);

        Assert.That(() => _historyStorage.AddElement(historyModel),
            Throws.TypeOf<ElementExistsException>());
    }

    [Test]
    public void Try_AddElement_WhenLunchNotFound_Test()
    {
        var historyModel = CreateModel(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            320,
            350,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Тестовое изменение");

        var ex = Assert.Throws<ElementNotFoundException>(() =>
            _historyStorage.AddElement(historyModel));

        Assert.That(ex.Message, Does.Contain("Lunch with id"));
    }

    [Test]
    public void Try_AddElement_WithInvalidData_ThrowValidationException_Test()
    {
        var invalidModel1 = CreateModel(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            0,
            350,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Тест");

        Assert.That(() => _historyStorage.AddElement(invalidModel1),
            Throws.TypeOf<ValidationException>());

        var invalidModel2 = CreateModel(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            0,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Тест");

        Assert.That(() => _historyStorage.AddElement(invalidModel2),
            Throws.TypeOf<ValidationException>());

        var invalidModel3 = CreateModel(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(5),
            ChangedBy,
            "Тест");

        Assert.That(() => _historyStorage.AddElement(invalidModel3),
            Throws.TypeOf<ValidationException>());

        var invalidModel4 = CreateModel(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-5),
            "",
            "Тест");

        Assert.That(() => _historyStorage.AddElement(invalidModel4),
            Throws.TypeOf<ValidationException>());

        var invalidModel5 = CreateModel(
            "",
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy,
            "Тест");

        Assert.That(() => _historyStorage.AddElement(invalidModel5),
            Throws.TypeOf<ValidationException>());
    }

    [Test]
    public void Try_AddElement_WithoutReason_Test()
    {
        var historyId = Guid.NewGuid().ToString();
        var historyModel = CreateModel(
            historyId,
            _lunch1.Id,
            320,
            350,
            DateTime.UtcNow.AddDays(-5),
            ChangedBy);

        _historyStorage.AddElement(historyModel);

        var addedHistory = GetHistoryFromDatabase(historyId);
        Assert.That(addedHistory, Is.Not.Null);
        Assert.That(addedHistory!.Reason, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Verify_Ordering_ByChangeDate_Test()
    {
        var date1 = DateTime.UtcNow.AddDays(-10);
        var date2 = DateTime.UtcNow.AddDays(-5);
        var date3 = DateTime.UtcNow.AddDays(-2);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            300,
            320,
            date1,
            ChangedBy);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            320,
            350,
            date2,
            ChangedBy);

        InsertHistoryToDatabaseAndReturn(
            Guid.NewGuid().ToString(),
            _lunch1.Id,
            350,
            380,
            date3,
            ChangedBy);

        var list = _historyStorage.GetByLunchId(_lunch1.Id);

        Assert.That(list, Has.Count.EqualTo(3));
        Assert.That(list[0].ChangeDate.ToUniversalTime().Date, Is.EqualTo(date3.Date));
        Assert.That(list[1].ChangeDate.ToUniversalTime().Date, Is.EqualTo(date2.Date));
        Assert.That(list[2].ChangeDate.ToUniversalTime().Date, Is.EqualTo(date1.Date));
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

    private LunchPriceHistory InsertHistoryToDatabaseAndReturn(
        string id,
        string lunchId,
        decimal oldPrice,
        decimal newPrice,
        DateTime changeDate,
        string changedBy,
        string? reason = null)
    {
        var history = new LunchPriceHistory
        {
            Id = id,
            LunchId = lunchId,
            OldPrice = oldPrice,
            NewPrice = newPrice,
            ChangeDate = DateTime.SpecifyKind(changeDate, DateTimeKind.Utc),
            ChangedBy = changedBy,
            Reason = reason
        };
        DbContext.LunchPriceHistories.Add(history);
        DbContext.SaveChanges();
        return history;
    }

    private static void AssertElement(LunchPriceHistoryDataModel? actual, LunchPriceHistory expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.LunchId, Is.EqualTo(expected.LunchId));
            Assert.That(actual.OldPrice, Is.EqualTo(expected.OldPrice));
            Assert.That(actual.NewPrice, Is.EqualTo(expected.NewPrice));
            Assert.That(actual.ChangeDate.ToUniversalTime().Date,
                Is.EqualTo(expected.ChangeDate.ToUniversalTime().Date));
            Assert.That(actual.ChangedBy, Is.EqualTo(expected.ChangedBy));
            Assert.That(actual.Reason, Is.EqualTo(expected.Reason));
        });
    }

    private static void AssertElement(LunchPriceHistory? actual, LunchPriceHistoryDataModel expected)
    {
        Assert.That(actual, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(actual!.Id, Is.EqualTo(expected.Id));
            Assert.That(actual.LunchId, Is.EqualTo(expected.LunchId));
            Assert.That(actual.OldPrice, Is.EqualTo(expected.OldPrice));
            Assert.That(actual.NewPrice, Is.EqualTo(expected.NewPrice));
            Assert.That(actual.ChangeDate.ToUniversalTime().Date,
                Is.EqualTo(expected.ChangeDate.ToUniversalTime().Date));
            Assert.That(actual.ChangedBy, Is.EqualTo(expected.ChangedBy));
            Assert.That(actual.Reason, Is.EqualTo(expected.Reason));
        });
    }

    private static LunchPriceHistoryDataModel CreateModel(
        string id,
        string lunchId,
        decimal oldPrice,
        decimal newPrice,
        DateTime changeDate,
        string changedBy,
        string? reason = null) =>
        new(id, lunchId, oldPrice, newPrice, changeDate, changedBy, reason ?? "");

    private LunchPriceHistory? GetHistoryFromDatabase(string id) =>
        DbContext.LunchPriceHistories.FirstOrDefault(x => x.Id == id);
}