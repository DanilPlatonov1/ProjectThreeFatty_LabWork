using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class ClientBusinessLogicTests
{
    private ClientBusinessLogic _clientBusinessLogic;
    private Mock<IClientStorageContract> _clientStorageMock;
    private const string TestEmail = "test@mail.ru";

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _clientStorageMock = new Mock<IClientStorageContract>();
        _clientBusinessLogic = new ClientBusinessLogic(
            _clientStorageMock.Object,
            new Mock<ILogger<ClientBusinessLogic>>().Object);
    }

    [SetUp]
    public void SetUp()
    {
        _clientStorageMock.Reset();
    }

    [Test]
    public void GetAllClients_ReturnListOfRecords_Test()
    {
        // Arrange
        var listOriginal = new List<ClientDataModel>
        {
            new(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", "ivan@mail.ru", 1500, 5),
            new(Guid.NewGuid().ToString(), "Петр Петров", "+7-222-222-22-22", "petr@mail.ru", 2300, 7),
            new(Guid.NewGuid().ToString(), "Сергей Сергеев", "+7-333-333-33-33", "sergey@mail.ru", 800, 3)
        };
        _clientStorageMock.Setup(x => x.GetList()).Returns(listOriginal);

        // Act
        var list = _clientBusinessLogic.GetAllClients();

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
    }

    [Test]
    public void GetAllClients_ReturnEmptyList_Test()
    {
        // Arrange
        _clientStorageMock.Setup(x => x.GetList()).Returns([]);

        // Act
        var list = _clientBusinessLogic.GetAllClients();

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _clientStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetAllClients_ReturnNull_ThrowException_Test()
    {
        // Arrange
        _clientStorageMock.Setup(x => x.GetList()).Returns((List<ClientDataModel>)null!);

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetAllClients(), Throws.TypeOf<NullListException>());
        _clientStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetAllClients_StorageThrowError_ThrowException_Test()
    {
        // Arrange
        _clientStorageMock.Setup(x => x.GetList()).Throws(new StorageException(new InvalidOperationException()));

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetAllClients(), Throws.TypeOf<StorageException>());
        _clientStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetClientByData_GetById_ReturnRecord_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var record = new ClientDataModel(id, "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);
        _clientStorageMock.Setup(x => x.GetElementById(id)).Returns(record);

        // Act
        var element = _clientBusinessLogic.GetClientByData(id);

        // Assert
        Assert.That(element, Is.Not.Null);
        Assert.That(element.Id, Is.EqualTo(id));
        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientByData_GetByPhone_ReturnRecord_Test()
    {
        // Arrange
        var phone = "+7-111-111-11-11";
        var record = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", phone, TestEmail, 1500, 5);
        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(phone)).Returns(record);

        // Act
        var element = _clientBusinessLogic.GetClientByData(phone);

        // Assert
        Assert.That(element, Is.Not.Null);
        Assert.That(element.PhoneNumber, Is.EqualTo(phone));
        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientByData_GetByFullName_ReturnRecord_Test()
    {
        // Arrange
        var fullName = "Иван Иванов";
        var record = new ClientDataModel(Guid.NewGuid().ToString(), fullName, "+7-111-111-11-11", TestEmail, 1500, 5);
        _clientStorageMock.Setup(x => x.GetElementByFullName(fullName)).Returns(record);

        // Act
        var element = _clientBusinessLogic.GetClientByData(fullName);

        // Assert
        Assert.That(element, Is.Not.Null);
        Assert.That(element.FullName, Is.EqualTo(fullName));
        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void GetClientByData_EmptyData_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetClientByData(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _clientBusinessLogic.GetClientByData(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientByData_GetById_NotFoundRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetClientByData(Guid.NewGuid().ToString()),
            Throws.TypeOf<ElementNotFoundException>());

        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientByData_GetByPhone_NotFoundRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetClientByData("+7-999-999-99-99"),
            Throws.TypeOf<ElementNotFoundException>());

        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientByData_GetByFullName_NotFoundRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetClientByData("Неизвестное Имя"),
            Throws.TypeOf<ElementNotFoundException>());

        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Never);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void GetClientByData_StorageThrowError_ThrowException_Test()
    {
        // Arrange
        _clientStorageMock.Setup(x => x.GetElementById(It.IsAny<string>())).Throws(new StorageException(new InvalidOperationException()));
        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(It.IsAny<string>())).Throws(new StorageException(new InvalidOperationException()));
        _clientStorageMock.Setup(x => x.GetElementByFullName(It.IsAny<string>())).Throws(new StorageException(new InvalidOperationException()));

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.GetClientByData(Guid.NewGuid().ToString()),
            Throws.TypeOf<StorageException>());
        Assert.That(() => _clientBusinessLogic.GetClientByData("+7-999-999-99-99"),
            Throws.TypeOf<StorageException>());
        Assert.That(() => _clientBusinessLogic.GetClientByData("Неизвестное Имя"),
            Throws.TypeOf<StorageException>());

        _clientStorageMock.Verify(x => x.GetElementById(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByPhoneNumber(It.IsAny<string>()), Times.Once);
        _clientStorageMock.Verify(x => x.GetElementByFullName(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public void InsertClient_CorrectRecord_Test()
    {
        // Arrange
        var flag = false;
        var record = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);

        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(record.PhoneNumber)).Returns((ClientDataModel)null!);
        _clientStorageMock.Setup(x => x.GetElementByFullName(record.FullName)).Returns((ClientDataModel)null!);

        _clientStorageMock.Setup(x => x.AddElement(It.IsAny<ClientDataModel>()))
            .Callback((ClientDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.FullName == record.FullName &&
                       x.PhoneNumber == record.PhoneNumber &&
                       x.Email == record.Email &&  // Добавлена проверка email
                       x.MonthlyPurchaseTotal == record.MonthlyPurchaseTotal &&
                       x.CurrentDiscountPercent == record.CurrentDiscountPercent;
            });

        // Act
        _clientBusinessLogic.InsertClient(record);

        // Assert
        _clientStorageMock.Verify(x => x.AddElement(It.IsAny<ClientDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void InsertClient_NullRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.InsertClient(null), Throws.TypeOf<ArgumentNullException>());
        _clientStorageMock.Verify(x => x.AddElement(It.IsAny<ClientDataModel>()), Times.Never);
    }

    [Test]
    public void InsertClient_InvalidRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.InsertClient(new ClientDataModel("id", "", "phone", "", 1500, 5)),
            Throws.TypeOf<ValidationException>());
        _clientStorageMock.Verify(x => x.AddElement(It.IsAny<ClientDataModel>()), Times.Never);
    }

    [Test]
    public void InsertClient_StorageThrowError_ThrowException_Test()
    {
        // Arrange
        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(It.IsAny<string>())).Returns((ClientDataModel)null!);
        _clientStorageMock.Setup(x => x.GetElementByFullName(It.IsAny<string>())).Returns((ClientDataModel)null!);
        _clientStorageMock.Setup(x => x.AddElement(It.IsAny<ClientDataModel>())).Throws(new StorageException(new InvalidOperationException()));

        var record = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.InsertClient(record), Throws.TypeOf<StorageException>());
        _clientStorageMock.Verify(x => x.AddElement(It.IsAny<ClientDataModel>()), Times.Once);
    }

    [Test]
    public void UpdateClient_CorrectRecord_Test()
    {
        // Arrange
        var flag = false;
        var record = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);

        _clientStorageMock.Setup(x => x.GetElementById(record.Id)).Returns(record);
        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(record.PhoneNumber)).Returns(record);
        _clientStorageMock.Setup(x => x.GetElementByFullName(record.FullName)).Returns(record);

        _clientStorageMock.Setup(x => x.UpdateElement(It.IsAny<ClientDataModel>()))
            .Callback((ClientDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.FullName == record.FullName &&
                       x.PhoneNumber == record.PhoneNumber &&
                       x.Email == record.Email &&  // Добавлена проверка email
                       x.MonthlyPurchaseTotal == record.MonthlyPurchaseTotal &&
                       x.CurrentDiscountPercent == record.CurrentDiscountPercent;
            });

        // Act
        _clientBusinessLogic.UpdateClient(record);

        // Assert
        _clientStorageMock.Verify(x => x.UpdateElement(It.IsAny<ClientDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void UpdateClient_NullRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.UpdateClient(null), Throws.TypeOf<ArgumentNullException>());
        _clientStorageMock.Verify(x => x.UpdateElement(It.IsAny<ClientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateClient_InvalidRecord_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.UpdateClient(new ClientDataModel("id", "", "phone", "", 1500, 5)),
            Throws.TypeOf<ValidationException>());
        _clientStorageMock.Verify(x => x.UpdateElement(It.IsAny<ClientDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateClient_StorageThrowError_ThrowException_Test()
    {
        // Arrange
        var record = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);

        _clientStorageMock.Setup(x => x.GetElementById(record.Id)).Returns(record);
        _clientStorageMock.Setup(x => x.GetElementByPhoneNumber(record.PhoneNumber)).Returns(record);
        _clientStorageMock.Setup(x => x.GetElementByFullName(record.FullName)).Returns(record);
        _clientStorageMock.Setup(x => x.UpdateElement(It.IsAny<ClientDataModel>())).Throws(new StorageException(new InvalidOperationException()));

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.UpdateClient(record), Throws.TypeOf<StorageException>());
        _clientStorageMock.Verify(x => x.UpdateElement(It.IsAny<ClientDataModel>()), Times.Once);
    }

    [Test]
    public void DeleteClient_CorrectId_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var flag = false;

        var existingClient = new ClientDataModel(id, "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);
        _clientStorageMock.Setup(x => x.GetElementById(id)).Returns(existingClient);

        _clientStorageMock.Setup(x => x.DeleteElement(It.Is((string x) => x == id)))
            .Callback(() => { flag = true; });

        // Act
        _clientBusinessLogic.DeleteClient(id);

        // Assert
        _clientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _clientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void DeleteClient_IdIsNullOrEmpty_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.DeleteClient(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _clientBusinessLogic.DeleteClient(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _clientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteClient_IdIsNotGuid_ThrowException_Test()
    {
        // Act & Assert
        Assert.That(() => _clientBusinessLogic.DeleteClient("not-a-guid"), Throws.TypeOf<ValidationException>());
        _clientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteClient_NotFound_ThrowException_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        _clientStorageMock.Setup(x => x.GetElementById(id)).Returns((ClientDataModel)null!);

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.DeleteClient(id), Throws.TypeOf<ElementNotFoundException>());
        _clientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _clientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteClient_StorageThrowError_ThrowException_Test()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();

        var existingClient = new ClientDataModel(id, "Иван Иванов", "+7-111-111-11-11", TestEmail, 1500, 5);
        _clientStorageMock.Setup(x => x.GetElementById(id)).Returns(existingClient);

        _clientStorageMock.Setup(x => x.DeleteElement(It.IsAny<string>()))
            .Throws(new StorageException(new InvalidOperationException()));

        // Act & Assert
        Assert.That(() => _clientBusinessLogic.DeleteClient(id), Throws.TypeOf<StorageException>());
        _clientStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _clientStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Once);
    }
}