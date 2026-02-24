using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class LunchBusinessLogicTests
{
    private LunchBusinessLogic _lunchBusinessLogic;
    private Mock<ILunchStorageContract> _lunchStorageMock;
    private Mock<IIngredientStorageContract> _ingredientStorageMock;
    private Mock<ILunchPriceHistoryBusinessLogicContract> _priceHistoryMock;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _lunchStorageMock = new Mock<ILunchStorageContract>();
        _ingredientStorageMock = new Mock<IIngredientStorageContract>();
        _priceHistoryMock = new Mock<ILunchPriceHistoryBusinessLogicContract>();

        _lunchBusinessLogic = new LunchBusinessLogic(
            _lunchStorageMock.Object,
            _ingredientStorageMock.Object,
            _priceHistoryMock.Object,
            new Mock<ILogger<LunchBusinessLogic>>().Object);
    }

    [TearDown]
    public void TearDown()
    {
        _lunchStorageMock.Reset();
        _ingredientStorageMock.Reset();
        _priceHistoryMock.Reset();
    }

    [Test]
    public void GetAllLunches_ReturnListOfRecords_Test()
    {
        var listOriginal = new List<LunchDataModel>
        {
            new(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true,
                new List<LunchIngredientDataModel>
                {
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0.2m),
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0.1m)
                }),
            new(Guid.NewGuid().ToString(), "Солянка", "Мясная солянка", 400, true,
                new List<LunchIngredientDataModel>
                {
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0.15m),
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0.2m)
                })
        };
        _lunchStorageMock.Setup(x => x.GetList(true)).Returns(listOriginal);

        var list = _lunchBusinessLogic.GetAllLunches(true);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _lunchStorageMock.Verify(x => x.GetList(true), Times.Once);
    }

    [Test]
    public void GetAllLunches_ReturnEmptyList_Test()
    {
        _lunchStorageMock.Setup(x => x.GetList(true)).Returns([]);

        var list = _lunchBusinessLogic.GetAllLunches(true);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _lunchStorageMock.Verify(x => x.GetList(true), Times.Once);
    }

    [Test]
    public void GetAllLunches_ReturnNull_ThrowException_Test()
    {
        _lunchStorageMock.Setup(x => x.GetList(true)).Returns((List<LunchDataModel>)null!);

        Assert.That(() => _lunchBusinessLogic.GetAllLunches(true), Throws.TypeOf<NullListException>());
        _lunchStorageMock.Verify(x => x.GetList(true), Times.Once);
    }

    [Test]
    public void GetLunchesByIngredient_ReturnList_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var listOriginal = new List<LunchDataModel>
        {
            new(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true,
                new List<LunchIngredientDataModel>())
        };
        _lunchStorageMock.Setup(x => x.GetByIngredient(ingredientId)).Returns(listOriginal);

        var list = _lunchBusinessLogic.GetLunchesByIngredient(ingredientId);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _lunchStorageMock.Verify(x => x.GetByIngredient(ingredientId), Times.Once);
    }

    [Test]
    public void GetLunchesByIngredient_InvalidIngredientId_ThrowException_Test()
    {
        var ingredientId = "not-a-guid";

        Assert.That(() => _lunchBusinessLogic.GetLunchesByIngredient(ingredientId),
            Throws.TypeOf<ValidationException>());
        _lunchStorageMock.Verify(x => x.GetByIngredient(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetLunchesByIngredient_ReturnNull_ThrowException_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        _lunchStorageMock.Setup(x => x.GetByIngredient(ingredientId)).Returns((List<LunchDataModel>)null!);

        Assert.That(() => _lunchBusinessLogic.GetLunchesByIngredient(ingredientId), Throws.TypeOf<NullListException>());
        _lunchStorageMock.Verify(x => x.GetByIngredient(ingredientId), Times.Once);
    }

    [Test]
    public void GetLunchByData_GetById_ReturnRecord_Test()
    {
        var id = Guid.NewGuid().ToString();
        var record = new LunchDataModel(id, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>());
        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(record);

        var element = _lunchBusinessLogic.GetLunchByData(id);

        Assert.That(element, Is.Not.Null);
        Assert.That(element.Id, Is.EqualTo(id));
        _lunchStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetLunchByData_GetByName_ReturnRecord_Test()
    {
        var name = "Борщ";
        var record = new LunchDataModel(Guid.NewGuid().ToString(), name, "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>());
        _lunchStorageMock.Setup(x => x.GetElementByName(name)).Returns(record);

        var element = _lunchBusinessLogic.GetLunchByData(name);

        Assert.That(element, Is.Not.Null);
        Assert.That(element.Name, Is.EqualTo(name));
        _lunchStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _lunchStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void GetLunchByData_EmptyData_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.GetLunchByData(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _lunchBusinessLogic.GetLunchByData(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _lunchStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _lunchStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetLunchByData_GetById_NotFoundRecord_ThrowException_Test()
    {
        var id = Guid.NewGuid().ToString();
        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns((LunchDataModel)null!);

        Assert.That(() => _lunchBusinessLogic.GetLunchByData(id), Throws.TypeOf<ElementNotFoundException>());
        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
    }

    [Test]
    public void GetLunchByData_GetByName_NotFoundRecord_ThrowException_Test()
    {
        var name = "Несуществующий обед";
        _lunchStorageMock.Setup(x => x.GetElementByName(name)).Returns((LunchDataModel)null!);

        Assert.That(() => _lunchBusinessLogic.GetLunchByData(name), Throws.TypeOf<ElementNotFoundException>());
        _lunchStorageMock.Verify(x => x.GetElementByName(name), Times.Once);
    }

    [Test]
    public void CheckIngredientsAvailability_AllIngredientsAvailable_ReturnTrue_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId1 = Guid.NewGuid().ToString();
        var ingredientId2 = Guid.NewGuid().ToString();

        var lunch = new LunchDataModel(lunchId, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(lunchId, ingredientId1, 0.2m),
                new(lunchId, ingredientId2, 0.1m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns(lunch);

        var ingredient1 = new IngredientDataModel(ingredientId1, "Свекла", "кг", 10, 50);
        var ingredient2 = new IngredientDataModel(ingredientId2, "Капуста", "кг", 15, 30);

        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId1)).Returns(ingredient1);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId2)).Returns(ingredient2);

        var result = _lunchBusinessLogic.CheckIngredientsAvailability(lunchId, 2);

        Assert.That(result, Is.True);
    }

    [Test]
    public void CheckIngredientsAvailability_NotEnoughIngredients_ReturnFalse_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId1 = Guid.NewGuid().ToString();

        var lunch = new LunchDataModel(lunchId, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(lunchId, ingredientId1, 0.5m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns(lunch);

        var ingredient = new IngredientDataModel(ingredientId1, "Свекла", "кг", 0.3m, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId1)).Returns(ingredient);

        var result = _lunchBusinessLogic.CheckIngredientsAvailability(lunchId, 2);

        Assert.That(result, Is.False);
    }

    [Test]
    public void CheckIngredientsAvailability_IngredientNotFound_ReturnFalse_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId1 = Guid.NewGuid().ToString();

        var lunch = new LunchDataModel(lunchId, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(lunchId, ingredientId1, 0.5m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns(lunch);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId1)).Returns((IngredientDataModel)null!);

        var result = _lunchBusinessLogic.CheckIngredientsAvailability(lunchId, 1);

        Assert.That(result, Is.False);
    }

    [Test]
    public void CheckIngredientsAvailability_LunchNotFound_ThrowException_Test()
    {
        var lunchId = Guid.NewGuid().ToString();
        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns((LunchDataModel)null!);

        Assert.That(() => _lunchBusinessLogic.CheckIngredientsAvailability(lunchId, 1),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void InsertLunch_CorrectRecord_Test()
    {
        var flag = false;
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(Guid.NewGuid().ToString(), ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns((LunchDataModel)null!);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        _lunchStorageMock.Setup(x => x.AddElement(It.IsAny<LunchDataModel>()))
            .Callback((LunchDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.Name == record.Name &&
                       x.Description == record.Description &&
                       x.BasePrice == record.BasePrice &&
                       x.IsActive == record.IsActive;
            });

        _lunchBusinessLogic.InsertLunch(record);

        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Once);
        _lunchStorageMock.Verify(x => x.AddElement(It.IsAny<LunchDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void InsertLunch_NullRecord_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.InsertLunch(null), Throws.TypeOf<ArgumentNullException>());
        _lunchStorageMock.Verify(x => x.AddElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void InsertLunch_InvalidRecord_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.InsertLunch(
            new LunchDataModel("id", "", "", 0, true, new List<LunchIngredientDataModel>())),
            Throws.TypeOf<ValidationException>());
        _lunchStorageMock.Verify(x => x.AddElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void InsertLunch_DuplicateName_ThrowException_Test()
    {
        var existingId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 0.2m)
            });
        var existing = new LunchDataModel(existingId, "Борщ", "Существующий борщ", 300, true,
            new List<LunchIngredientDataModel>());

        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);

        var ex = Assert.Throws<ElementExistsException>(() => _lunchBusinessLogic.InsertLunch(record));
        Assert.That(ex.ParamName, Is.EqualTo("Name"));
        Assert.That(ex.ParamValue, Is.EqualTo(record.Name));

        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _lunchStorageMock.Verify(x => x.AddElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void InsertLunch_IngredientNotFound_ThrowException_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(Guid.NewGuid().ToString(), "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(Guid.NewGuid().ToString(), ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns((LunchDataModel)null!);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns((IngredientDataModel)null!);

        Assert.That(() => _lunchBusinessLogic.InsertLunch(record), Throws.TypeOf<ElementNotFoundException>());

        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Once);
        _lunchStorageMock.Verify(x => x.AddElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateLunch_CorrectRecord_Test()
    {
        var flag = false;
        var id = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(id, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });
        var existing = new LunchDataModel(id, "Борщ", "Старый борщ", 300, true,
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        _priceHistoryMock.Setup(x => x.RecordPriceChange(
            It.IsAny<string>(),
            It.IsAny<decimal>(),
            It.IsAny<decimal>(),
            It.IsAny<string>(),
            It.IsAny<string>()))
            .Verifiable();

        _lunchStorageMock.Setup(x => x.UpdateElement(It.IsAny<LunchDataModel>()))
            .Callback((LunchDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.Name == record.Name &&
                       x.Description == record.Description &&
                       x.BasePrice == record.BasePrice &&
                       x.IsActive == record.IsActive;
            });

        _lunchBusinessLogic.UpdateLunch(record);

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Once);
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Once);

        _priceHistoryMock.Verify(x => x.RecordPriceChange(
            id,
            300,
            350,
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Once);

        Assert.That(flag, Is.True);
    }

    [Test]
    public void UpdateLunch_NullRecord_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.UpdateLunch(null), Throws.TypeOf<ArgumentNullException>());
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateLunch_InvalidRecord_ThrowException_Test()
    {
        var record = new LunchDataModel(Guid.NewGuid().ToString(), "", "", 0, true,
            new List<LunchIngredientDataModel>());

        Assert.That(() => _lunchBusinessLogic.UpdateLunch(record), Throws.TypeOf<ValidationException>());
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateLunch_PriceNotChanged_NoHistoryRecord_Test()
    {
        var flag = false;
        var id = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(id, "Борщ", "Наваристый борщ", 300, true,  // Цена 300 (как и была)
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });
        var existing = new LunchDataModel(id, "Борщ", "Старый борщ", 300, true,    // Старая цена тоже 300
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        _lunchStorageMock.Setup(x => x.UpdateElement(It.IsAny<LunchDataModel>()))
            .Callback((LunchDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.Name == record.Name &&
                       x.Description == record.Description &&
                       x.BasePrice == record.BasePrice &&
                       x.IsActive == record.IsActive;
            });

        _lunchBusinessLogic.UpdateLunch(record);

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Once);
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Once);

        _priceHistoryMock.Verify(x => x.RecordPriceChange(
            It.IsAny<string>(),
            It.IsAny<decimal>(),
            It.IsAny<decimal>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);

        Assert.That(flag, Is.True);
    }

    [Test]
    public void UpdateLunch_NotFound_ThrowException_Test()
    {
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(
            Guid.NewGuid().ToString(),
            "Борщ",
            "Наваристый борщ",
            350,
            true,
            new List<LunchIngredientDataModel>
            {
            new(Guid.NewGuid().ToString(), ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(record.Id)).Returns((LunchDataModel)null!);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        var ex = Assert.Throws<ElementNotFoundException>(() => _lunchBusinessLogic.UpdateLunch(record));
        Assert.That(ex.Value, Is.EqualTo(record.Id));

        _lunchStorageMock.Verify(x => x.GetElementById(record.Id), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(It.IsAny<string>()), Times.Never);
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Never);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Never);
    }

    [Test]
    public void UpdateLunch_DuplicateName_ThrowException_Test()
    {
        var id = Guid.NewGuid().ToString();
        var existingId = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();

        var record = new LunchDataModel(
            id,
            "Борщ",
            "Наваристый борщ",
            350,
            true,
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });

        var existing = new LunchDataModel(
            id,
            "Борщ",
            "Старый борщ",
            300,
            true,
            new List<LunchIngredientDataModel>
            {
            new(id, ingredientId, 0.2m)
            });

        var sameName = new LunchDataModel(
            existingId,
            "Борщ",
            "Другой борщ",
            400,
            true,
            new List<LunchIngredientDataModel>
            {
            new(existingId, Guid.NewGuid().ToString(), 0.3m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);

        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(sameName);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        var ex = Assert.Throws<ElementExistsException>(() => _lunchBusinessLogic.UpdateLunch(record));
        Assert.That(ex.ParamName, Is.EqualTo("Name"));
        Assert.That(ex.ParamValue, Is.EqualTo(record.Name));

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Never);

        _ingredientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void UpdateLunch_IngredientNotFound_ThrowException_Test()
    {
        var id = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var record = new LunchDataModel(id, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(id, ingredientId, 0.2m)
            });
        var existing = new LunchDataModel(id, "Борщ", "Старый борщ", 300, true,
            new List<LunchIngredientDataModel>());

        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _lunchStorageMock.Setup(x => x.GetElementByName(record.Name)).Returns(existing);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns((IngredientDataModel)null!);

        Assert.That(() => _lunchBusinessLogic.UpdateLunch(record), Throws.TypeOf<ElementNotFoundException>());

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.GetElementByName(record.Name), Times.Once);
        _ingredientStorageMock.Verify(x => x.GetElementById(ingredientId), Times.Once);
        _lunchStorageMock.Verify(x => x.UpdateElement(It.IsAny<LunchDataModel>()), Times.Never);
    }

    [Test]
    public void DeleteLunch_CorrectId_Test()
    {
        var id = Guid.NewGuid().ToString();
        var flag = false;
        var existing = new LunchDataModel(id, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>());

        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns(existing);
        _lunchStorageMock.Setup(x => x.DeleteElement(It.Is((string x) => x == id)))
            .Callback(() => { flag = true; });

        _lunchBusinessLogic.DeleteLunch(id);

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void DeleteLunch_IdIsNullOrEmpty_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.DeleteLunch(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _lunchBusinessLogic.DeleteLunch(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _lunchStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteLunch_IdIsNotGuid_ThrowException_Test()
    {
        Assert.That(() => _lunchBusinessLogic.DeleteLunch("not-a-guid"), Throws.TypeOf<ValidationException>());
        _lunchStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteLunch_NotFound_ThrowException_Test()
    {
        var id = Guid.NewGuid().ToString();
        _lunchStorageMock.Setup(x => x.GetElementById(id)).Returns((LunchDataModel)null!);

        var ex = Assert.Throws<ElementNotFoundException>(() => _lunchBusinessLogic.DeleteLunch(id));
        Assert.That(ex.Value, Is.EqualTo(id));

        _lunchStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _lunchStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }
}