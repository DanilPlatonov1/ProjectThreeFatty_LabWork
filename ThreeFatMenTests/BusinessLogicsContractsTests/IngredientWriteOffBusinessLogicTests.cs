using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class IngredientWriteOffBusinessLogicTests
{
    private IngredientWriteOffBusinessLogic _writeOffBusinessLogic;
    private Mock<IIngredientWriteOffStorageContract> _writeOffStorageMock;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _writeOffStorageMock = new Mock<IIngredientWriteOffStorageContract>();
        _writeOffBusinessLogic = new IngredientWriteOffBusinessLogic(
            _writeOffStorageMock.Object,
            new Mock<ILogger<IngredientWriteOffBusinessLogic>>().Object);
    }

    [SetUp]
    public void SetUp()
    {
        _writeOffStorageMock.Reset();
    }

    [Test]
    public void GetAllWriteOffs_ReturnList_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;
        var orderId = Guid.NewGuid().ToString();

        var listOriginal = new List<IngredientWriteOffDataModel>
        {
            new(Guid.NewGuid().ToString(), orderId, Guid.NewGuid().ToString(), 0.5m, DateTime.Now.AddDays(-5)),
            new(Guid.NewGuid().ToString(), orderId, Guid.NewGuid().ToString(), 0.3m, DateTime.Now.AddDays(-3))
        };

        _writeOffStorageMock.Setup(x => x.GetList(startDate, endDate, orderId, null))
            .Returns(listOriginal);

        // Act
        var list = _writeOffBusinessLogic.GetAllWriteOffs(startDate, endDate, orderId, null);

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _writeOffStorageMock.Verify(x => x.GetList(startDate, endDate, orderId, null), Times.Once);
    }

    [Test]
    public void GetAllWriteOffs_ReturnEmptyList_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;

        _writeOffStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns([]);

        // Act
        var list = _writeOffBusinessLogic.GetAllWriteOffs(startDate, endDate, null, null);

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _writeOffStorageMock.Verify(x => x.GetList(startDate, endDate, null, null), Times.Once);
    }

    [Test]
    public void GetAllWriteOffs_ReturnNull_ThrowException_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;

        _writeOffStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns((List<IngredientWriteOffDataModel>)null!);

        // Act & Assert
        Assert.That(() => _writeOffBusinessLogic.GetAllWriteOffs(startDate, endDate, null, null),
            Throws.TypeOf<NullListException>());
        _writeOffStorageMock.Verify(x => x.GetList(startDate, endDate, null, null), Times.Once);
    }

    [Test]
    public void GetAllWriteOffs_IncorrectDates_ThrowException_Test()
    {
        // Arrange
        var startDate = DateTime.Now;
        var endDate = DateTime.Now.AddDays(-30); // endDate меньше startDate

        // Act & Assert
        Assert.That(() => _writeOffBusinessLogic.GetAllWriteOffs(startDate, endDate, null, null),
            Throws.TypeOf<IncorrectDatesException>());
        _writeOffStorageMock.Verify(x => x.GetList(It.IsAny<DateTime>(), It.IsAny<DateTime>(),
            It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void RecordWriteOff_CorrectRecord_Test()
    {
        // Arrange
        var flag = false;
        var record = new IngredientWriteOffDataModel(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            0.5m,
            DateTime.Now);

        _writeOffStorageMock.Setup(x => x.AddElement(It.IsAny<IngredientWriteOffDataModel>()))
            .Callback((IngredientWriteOffDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.OrderId == record.OrderId &&
                       x.IngredientId == record.IngredientId &&
                       x.Quantity == record.Quantity;
            });

        // Act
        _writeOffBusinessLogic.RecordWriteOff(record);

        // Assert
        _writeOffStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientWriteOffDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void RecordWriteOff_NullRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _writeOffBusinessLogic.RecordWriteOff(null), Throws.TypeOf<ArgumentNullException>());
        _writeOffStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientWriteOffDataModel>()), Times.Never);
    }

    [Test]
    public void RecordWriteOff_InvalidRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _writeOffBusinessLogic.RecordWriteOff(
            new IngredientWriteOffDataModel("id", "", "", -5, DateTime.Now)),
            Throws.TypeOf<ValidationException>());
        _writeOffStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientWriteOffDataModel>()), Times.Never);
    }

    [Test]
    public void GetTotalWriteOffsByIngredient_ReturnDictionary_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;
        var ingredientId1 = Guid.NewGuid().ToString();
        var ingredientId2 = Guid.NewGuid().ToString();

        var writeOffs = new List<IngredientWriteOffDataModel>
        {
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), ingredientId1, 0.5m, DateTime.Now.AddDays(-5)),
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), ingredientId1, 0.3m, DateTime.Now.AddDays(-3)),
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), ingredientId2, 0.2m, DateTime.Now.AddDays(-2))
        };

        _writeOffStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns(writeOffs);

        // Act
        var result = _writeOffBusinessLogic.GetTotalWriteOffsByIngredient(startDate, endDate);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[ingredientId1], Is.EqualTo(0.8m)); // 0.5 + 0.3
        Assert.That(result[ingredientId2], Is.EqualTo(0.2m));
        _writeOffStorageMock.Verify(x => x.GetList(startDate, endDate, null, null), Times.Once);
    }

    [Test]
    public void GetTotalWriteOffsByIngredient_EmptyList_ReturnEmptyDictionary_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;

        _writeOffStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns([]);

        // Act
        var result = _writeOffBusinessLogic.GetTotalWriteOffsByIngredient(startDate, endDate);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(0));
    }

    [Test]
    public void GetTotalWriteOffsByIngredient_IncorrectDates_ThrowException_Test()
    {
        // Arrange
        var startDate = DateTime.Now;
        var endDate = DateTime.Now.AddDays(-30); // endDate меньше startDate

        // Act & Assert
        Assert.That(() => _writeOffBusinessLogic.GetTotalWriteOffsByIngredient(startDate, endDate),
            Throws.TypeOf<IncorrectDatesException>());
        _writeOffStorageMock.Verify(x => x.GetList(It.IsAny<DateTime>(), It.IsAny<DateTime>(),
            It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}