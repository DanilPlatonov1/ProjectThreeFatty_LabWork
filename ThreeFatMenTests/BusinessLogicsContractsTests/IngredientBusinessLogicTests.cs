using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class IngredientBusinessLogicTests
{
    private IngredientBusinessLogic _ingredientBusinessLogic;
    private Mock<IIngredientStorageContract> _ingredientStorageMock;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _ingredientStorageMock = new Mock<IIngredientStorageContract>();
        _ingredientBusinessLogic = new IngredientBusinessLogic(
            _ingredientStorageMock.Object,
            new Mock<ILogger<IngredientBusinessLogic>>().Object);
    }

    [SetUp]
    public void SetUp()
    {
        _ingredientStorageMock.Reset();
    }

    [Test]
    public void GetAllIngredients_ReturnListOfRecords_Test()
    {
        // Arrange
        var listOriginal = new List<IngredientDataModel>
        {
            new(Guid.NewGuid().ToString(), "Помидоры", "кг", 50.5m, 120),
            new(Guid.NewGuid().ToString(), "Огурцы", "кг", 30.2m, 80),
            new(Guid.NewGuid().ToString(), "Лук", "кг", 25.0m, 40)
        };
        _ingredientStorageMock.Setup(x => x.GetList()).Returns(listOriginal);

        // Act
        var list = _ingredientBusinessLogic.GetAllIngredients();

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
    }

    [Test]
    public void GetAllIngredients_ReturnEmptyList_Test()
    {
        // Arrange
        _ingredientStorageMock.Setup(x => x.GetList()).Returns([]);

        // Act
        var list = _ingredientBusinessLogic.GetAllIngredients();

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _ingredientStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetAllIngredients_ReturnNull_ThrowException_Test()
    {
        // Arrange
        _ingredientStorageMock.Setup(x => x.GetList()).Returns((List<IngredientDataModel>)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.GetAllIngredients(), Throws.TypeOf<NullListException>());
        _ingredientStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetLowStockIngredients_ReturnList_Test()
    {
        // Arrange
        var threshold = 30m;
        var listOriginal = new List<IngredientDataModel>
        {
            new(Guid.NewGuid().ToString(), "Лук", "кг", 25.0m, 40),
            new(Guid.NewGuid().ToString(), "Чеснок", "кг", 10.0m, 150)
        };
        _ingredientStorageMock.Setup(x => x.GetLowStockList(threshold)).Returns(listOriginal);

        // Act
        var list = _ingredientBusinessLogic.GetLowStockIngredients(threshold);

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _ingredientStorageMock.Verify(x => x.GetLowStockList(threshold), Times.Once);
    }

    [Test]
    public void GetLowStockIngredients_ReturnNull_ThrowException_Test()
    {
        // Arrange
        var threshold = 30m;
        _ingredientStorageMock.Setup(x => x.GetLowStockList(threshold)).Returns((List<IngredientDataModel>)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.GetLowStockIngredients(threshold), Throws.TypeOf<NullListException>());
        _ingredientStorageMock.Verify(x => x.GetLowStockList(threshold), Times.Once);
    }

    [Test]
    public void GetIngredientByData_GetById_ReturnRecord_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var record = new IngredientDataModel(id, "Помидоры", "кг", 50.5m, 120);
        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns(record);

        // Act
        var element = _ingredientBusinessLogic.GetIngredientByData(id);

        // Assert
        Assert.That(element, Is.Not.Null);
        Assert.That(element.Id, Is.EqualTo(id));
        _ingredientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetIngredientByData_GetByName_ReturnRecord_Test()
    {
        // Arrange
        var name = "Помидоры";
        var record = new IngredientDataModel(Guid.NewGuid().ToString(), name, "кг", 50.5m, 120);
        _ingredientStorageMock.Setup(x => x.GetElementByName(name)).Returns(record);

        // Act
        var element = _ingredientBusinessLogic.GetIngredientByData(name);

        // Assert
        Assert.That(element, Is.Not.Null);
        Assert.That(element.Name, Is.EqualTo(name));
        _ingredientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _ingredientStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void GetIngredientByData_EmptyData_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.GetIngredientByData(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _ingredientBusinessLogic.GetIngredientByData(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _ingredientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _ingredientStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetIngredientByData_GetById_NotFoundRecord_ThrowException_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns((IngredientDataModel)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.GetIngredientByData(id), Throws.TypeOf<ElementNotFoundException>());

        _ingredientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetIngredientByData_GetByName_NotFoundRecord_ThrowException_Test()
    {
        // Arrange
        var name = "Несуществующий ингредиент";
        _ingredientStorageMock.Setup(x => x.GetElementByName(name)).Returns((IngredientDataModel)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.GetIngredientByData(name), Throws.TypeOf<ElementNotFoundException>());

        _ingredientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _ingredientStorageMock.Verify(x => x.GetElementByName(name), Times.Once);
    }

    [Test]
    public void InsertIngredient_CorrectRecord_Test()
    {
        // Arrange
        var flag = false;
        var record = new IngredientDataModel(Guid.NewGuid().ToString(), "Помидоры", "кг", 50.5m, 120);

        _ingredientStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns((IngredientDataModel)null!);
        _ingredientStorageMock.Setup(x => x.AddElement(It.IsAny<IngredientDataModel>()))
            .Callback((IngredientDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.Name == record.Name &&
                       x.UnitOfMeasure == record.UnitOfMeasure &&
                       x.CurrentStock == record.CurrentStock &&
                       x.CostPerUnit == record.CostPerUnit;
            });

        // Act
        _ingredientBusinessLogic.InsertIngredient(record);

        // Assert
        _ingredientStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void InsertIngredient_NullRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.InsertIngredient(null), Throws.TypeOf<ArgumentNullException>());
        _ingredientStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void InsertIngredient_InvalidRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.InsertIngredient(new IngredientDataModel("id", "", "", -5, -10)),
            Throws.TypeOf<ValidationException>());
        _ingredientStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void InsertIngredient_DuplicateName_ThrowException_Test()
    {
        // Arrange
        var existingId = Guid.NewGuid().ToString();
        var record = new IngredientDataModel(Guid.NewGuid().ToString(), "Помидоры", "кг", 50.5m, 120);
        var existing = new IngredientDataModel(existingId, "Помидоры", "кг", 30.0m, 100);

        _ingredientStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.InsertIngredient(record), Throws.TypeOf<ElementExistsException>());
        _ingredientStorageMock.Verify(x => x.AddElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateIngredient_CorrectRecord_Test()
    {
        // Arrange
        var flag = false;
        var id = Guid.NewGuid().ToString();
        var record = new IngredientDataModel(id, "Помидоры", "кг", 50.5m, 120);
        var existing = new IngredientDataModel(id, "Помидоры", "кг", 30.0m, 100);

        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _ingredientStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);
        _ingredientStorageMock.Setup(x => x.UpdateElement(It.IsAny<IngredientDataModel>()))
            .Callback((IngredientDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.Name == record.Name &&
                       x.UnitOfMeasure == record.UnitOfMeasure &&
                       x.CurrentStock == record.CurrentStock &&
                       x.CostPerUnit == record.CostPerUnit;
            });

        // Act
        _ingredientBusinessLogic.UpdateIngredient(record);

        // Assert
        _ingredientStorageMock.Verify(x => x.UpdateElement(It.IsAny<IngredientDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void UpdateIngredient_NullRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.UpdateIngredient(null), Throws.TypeOf<ArgumentNullException>());
        _ingredientStorageMock.Verify(x => x.UpdateElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateIngredient_InvalidRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.UpdateIngredient(new IngredientDataModel("id", "", "", -5, -10)),
            Throws.TypeOf<ValidationException>());
        _ingredientStorageMock.Verify(x => x.UpdateElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateIngredient_NotFound_ThrowException_Test()
    {
        // Arrange
        var record = new IngredientDataModel(Guid.NewGuid().ToString(), "Помидоры", "кг", 50.5m, 120);
        _ingredientStorageMock.Setup(x => x.GetElementById(record.Id)).Returns((IngredientDataModel)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.UpdateIngredient(record), Throws.TypeOf<ElementNotFoundException>());
        _ingredientStorageMock.Verify(x => x.UpdateElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateIngredient_DuplicateName_ThrowException_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var existingId = Guid.NewGuid().ToString();
        var record = new IngredientDataModel(id, "Помидоры", "кг", 50.5m, 120);
        var existing = new IngredientDataModel(id, "Помидоры", "кг", 30.0m, 100);
        var sameName = new IngredientDataModel(existingId, "Помидоры", "кг", 40.0m, 90);

        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _ingredientStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(sameName);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.UpdateIngredient(record), Throws.TypeOf<ElementExistsException>());
        _ingredientStorageMock.Verify(x => x.UpdateElement(It.IsAny<IngredientDataModel>()), Times.Never);
    }

    [Test]
    public void DeleteIngredient_CorrectId_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var flag = false;
        var existing = new IngredientDataModel(id, "Помидоры", "кг", 50.5m, 120);

        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _ingredientStorageMock.Setup(x => x.DeleteElement(It.Is((string x) => x == id)))
            .Callback(() => { flag = true; });

        // Act
        _ingredientBusinessLogic.DeleteIngredient(id);

        // Assert
        _ingredientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _ingredientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void DeleteIngredient_IdIsNullOrEmpty_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.DeleteIngredient(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _ingredientBusinessLogic.DeleteIngredient(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _ingredientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteIngredient_IdIsNotGuid_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.DeleteIngredient("not-a-guid"), Throws.TypeOf<ValidationException>());
        _ingredientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteIngredient_NotFound_ThrowException_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        _ingredientStorageMock.Setup(x => x.GetElementById(id)).Returns((IngredientDataModel)null!);

        // Act & Assert
        Assert.That(() => _ingredientBusinessLogic.DeleteIngredient(id), Throws.TypeOf<ElementNotFoundException>());
        _ingredientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _ingredientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }
}