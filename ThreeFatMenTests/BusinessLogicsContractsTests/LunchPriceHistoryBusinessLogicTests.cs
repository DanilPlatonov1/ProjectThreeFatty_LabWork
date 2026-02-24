using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class LunchPriceHistoryBusinessLogicTests
{
    private LunchPriceHistoryBusinessLogic _historyBusinessLogic;
    private Mock<ILunchPriceHistoryStorageContract> _historyStorageMock;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _historyStorageMock = new Mock<ILunchPriceHistoryStorageContract>();
        _historyBusinessLogic = new LunchPriceHistoryBusinessLogic(
            _historyStorageMock.Object,
            new Mock<ILogger<LunchPriceHistoryBusinessLogic>>().Object);
    }

    [SetUp]
    public void SetUp()
    {
        _historyStorageMock.Reset();
    }

    [Test]
    public void RecordPriceChange_ValidData_Success()
    {
        // Arrange
        var lunchId = Guid.NewGuid().ToString();
        var oldPrice = 350m;
        var newPrice = 400m;
        var changedBy = "Admin";
        var reason = "Сезонное повышение цен";

        var addedRecord = null as LunchPriceHistoryDataModel;

        _historyStorageMock.Setup(x => x.AddElement(It.IsAny<LunchPriceHistoryDataModel>()))
            .Callback((LunchPriceHistoryDataModel x) => addedRecord = x);

        // Act
        _historyBusinessLogic.RecordPriceChange(lunchId, oldPrice, newPrice, changedBy, reason);

        // Assert
        Assert.That(addedRecord, Is.Not.Null);
        Assert.That(addedRecord.LunchId, Is.EqualTo(lunchId));
        Assert.That(addedRecord.OldPrice, Is.EqualTo(oldPrice));
        Assert.That(addedRecord.NewPrice, Is.EqualTo(newPrice));
        Assert.That(addedRecord.ChangedBy, Is.EqualTo(changedBy));
        Assert.That(addedRecord.Reason, Is.EqualTo(reason));
        Assert.That(addedRecord.ChangeDate.Date, Is.EqualTo(DateTime.Now.Date));

        _historyStorageMock.Verify(x => x.AddElement(It.IsAny<LunchPriceHistoryDataModel>()), Times.Once);
    }

    [Test]
    public void RecordPriceChange_InvalidLunchId_ThrowException()
    {
        // Act & Assert
        Assert.That(() => _historyBusinessLogic.RecordPriceChange("invalid-guid", 350, 400, "Admin"),
            Throws.TypeOf<ValidationException>());

        _historyStorageMock.Verify(x => x.AddElement(It.IsAny<LunchPriceHistoryDataModel>()), Times.Never);
    }

    [Test]
    public void GetHistoryByLunch_ValidLunchId_ReturnsList()
    {
        // Arrange
        var lunchId = Guid.NewGuid().ToString();
        var expectedList = new List<LunchPriceHistoryDataModel>
        {
            new(Guid.NewGuid().ToString(), lunchId, 300, 350, DateTime.Now.AddDays(-10), "Admin", "Первое изменение"),
            new(Guid.NewGuid().ToString(), lunchId, 350, 400, DateTime.Now, "Admin", "Второе изменение")
        };

        _historyStorageMock.Setup(x => x.GetByLunchId(lunchId)).Returns(expectedList);

        // Act
        var result = _historyBusinessLogic.GetHistoryByLunch(lunchId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result, Is.EquivalentTo(expectedList));

        _historyStorageMock.Verify(x => x.GetByLunchId(lunchId), Times.Once);
    }
}