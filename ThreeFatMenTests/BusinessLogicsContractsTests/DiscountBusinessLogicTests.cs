using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class DiscountBusinessLogicTests
{
    private DiscountBusinessLogic _discountBusinessLogic;
    private Mock<IDiscountStorageContract> _discountStorageMock;
    private Mock<IClientStorageContract> _clientStorageMock;
    private Mock<IOrderStorageContract> _orderStorageMock;
    private const string TestEmail = "test@mail.ru";

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _discountStorageMock = new Mock<IDiscountStorageContract>();
        _clientStorageMock = new Mock<IClientStorageContract>();
        _orderStorageMock = new Mock<IOrderStorageContract>();
        _discountBusinessLogic = new DiscountBusinessLogic(
            _discountStorageMock.Object,
            _clientStorageMock.Object,
            _orderStorageMock.Object,
            new Mock<ILogger<DiscountBusinessLogic>>().Object);
    }

    [TearDown]
    public void TearDown()
    {
        _discountStorageMock.Reset();
        _clientStorageMock.Reset();
        _orderStorageMock.Reset();
    }

    [Test]
    public void GetAllDiscounts_ReturnListOfRecords_Test()
    {
        var listOriginal = new List<DiscountDataModel>
        {
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), DiscountType.MonthlyLoyalty, 10,
                DateTime.Now, DateTime.Now.AddMonths(1), false),
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), DiscountType.Birthday, 15,
                DateTime.Now, DateTime.Now.AddMonths(1), false),
            new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), DiscountType.SpecialOffer, 20,
                DateTime.Now, DateTime.Now.AddMonths(1), true)
        };
        _discountStorageMock.Setup(x => x.GetList()).Returns(listOriginal);

        var list = _discountBusinessLogic.GetAllDiscounts();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
    }

    [Test]
    public void GetAllDiscounts_ReturnEmptyList_Test()
    {
        _discountStorageMock.Setup(x => x.GetList()).Returns([]);

        var list = _discountBusinessLogic.GetAllDiscounts();

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _discountStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetAllDiscounts_ReturnNull_ThrowException_Test()
    {
        _discountStorageMock.Setup(x => x.GetList()).Returns((List<DiscountDataModel>)null!);

        Assert.That(() => _discountBusinessLogic.GetAllDiscounts(), Throws.TypeOf<NullListException>());
        _discountStorageMock.Verify(x => x.GetList(), Times.Once);
    }

    [Test]
    public void GetClientDiscounts_ReturnList_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        var listOriginal = new List<DiscountDataModel>
        {
            new(Guid.NewGuid().ToString(), clientId, DiscountType.MonthlyLoyalty, 10,
                DateTime.Now, DateTime.Now.AddMonths(1), false),
            new(Guid.NewGuid().ToString(), clientId, DiscountType.Birthday, 15,
                DateTime.Now, DateTime.Now.AddMonths(1), false)
        };
        _discountStorageMock.Setup(x => x.GetListByClient(clientId)).Returns(listOriginal);

        var list = _discountBusinessLogic.GetClientDiscounts(clientId);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _discountStorageMock.Verify(x => x.GetListByClient(clientId), Times.Once);
    }

    [Test]
    public void GetClientDiscounts_EmptyList_ReturnEmptyList_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        _discountStorageMock.Setup(x => x.GetListByClient(clientId)).Returns([]);

        var list = _discountBusinessLogic.GetClientDiscounts(clientId);

        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _discountStorageMock.Verify(x => x.GetListByClient(clientId), Times.Once);
    }

    [Test]
    public void GetClientDiscounts_ClientIdIsNullOrEmpty_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.GetClientDiscounts(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _discountBusinessLogic.GetClientDiscounts(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _discountStorageMock.Verify(x => x.GetListByClient(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void GetClientDiscounts_ReturnNull_ThrowException_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        _discountStorageMock.Setup(x => x.GetListByClient(clientId)).Returns((List<DiscountDataModel>)null!);

        Assert.That(() => _discountBusinessLogic.GetClientDiscounts(clientId), Throws.TypeOf<NullListException>());
        _discountStorageMock.Verify(x => x.GetListByClient(clientId), Times.Once);
    }

    [Test]
    public void GetActiveDiscountForClient_ReturnDiscount_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        var currentDate = DateTime.Now;
        var discount = new DiscountDataModel(Guid.NewGuid().ToString(), clientId,
            DiscountType.MonthlyLoyalty, 10, currentDate.AddDays(-5), currentDate.AddDays(10), false);

        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, It.IsAny<DateTime>()))
            .Returns([discount]);

        var result = _discountBusinessLogic.GetActiveDiscountForClient(clientId, DiscountType.MonthlyLoyalty);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(discount.Id));
        Assert.That(result.Type.HasFlag(DiscountType.MonthlyLoyalty), Is.True);
    }

    [Test]
    public void GetActiveDiscountForClient_DiscountNotFound_ReturnNull_Test()
    {
        var clientId = Guid.NewGuid().ToString();

        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, It.IsAny<DateTime>()))
            .Returns([]);

        var result = _discountBusinessLogic.GetActiveDiscountForClient(clientId, DiscountType.MonthlyLoyalty);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetActiveDiscountForClient_ClientIdIsNullOrEmpty_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.GetActiveDiscountForClient(null, DiscountType.MonthlyLoyalty),
            Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _discountBusinessLogic.GetActiveDiscountForClient(string.Empty, DiscountType.MonthlyLoyalty),
            Throws.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void InsertDiscount_CorrectRecord_Test()
    {
        var flag = false;
        var clientId = Guid.NewGuid().ToString();
        var client = new ClientDataModel(clientId, "Иван Иванов", "+7-111-111-11-11", TestEmail, 5000, 0); // Добавлен email
        var record = new DiscountDataModel(
            Guid.NewGuid().ToString(),
            clientId,
            DiscountType.MonthlyLoyalty | DiscountType.Birthday,
            15,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            false);

        _clientStorageMock.Setup(x => x.GetElementById(clientId)).Returns(client);
        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, record.ValidFrom))
            .Returns([]);
        _discountStorageMock.Setup(x => x.AddElement(It.IsAny<DiscountDataModel>()))
            .Callback((DiscountDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.ClientId == record.ClientId &&
                       x.Type == record.Type &&
                       x.Percent == record.Percent &&
                       x.ValidFrom.Date == record.ValidFrom.Date &&
                       x.ValidTo.Date == record.ValidTo.Date &&
                       x.IsApplied == record.IsApplied;
            });

        _discountBusinessLogic.InsertDiscount(record);

        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void InsertDiscount_NullRecord_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.InsertDiscount(null), Throws.TypeOf<ArgumentNullException>());
        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void InsertDiscount_InvalidRecord_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.InsertDiscount(
            new DiscountDataModel("id", "", DiscountType.None, -5, DateTime.Now, DateTime.Now, false)),
            Throws.TypeOf<ValidationException>());
        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void InsertDiscount_ClientNotFound_ThrowException_Test()
    {
        var record = new DiscountDataModel(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty,
            15,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            false);

        _clientStorageMock.Setup(x => x.GetElementById(record.ClientId)).Returns((ClientDataModel)null!);

        Assert.That(() => _discountBusinessLogic.InsertDiscount(record), Throws.TypeOf<ElementNotFoundException>());
        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void InsertDiscount_DiscountExists_ThrowException_Test()
    {
        var clientId = Guid.NewGuid().ToString();
        var client = new ClientDataModel(clientId, "Иван Иванов", "+7-111-111-11-11", TestEmail, 5000, 0); // Добавлен email
        var record = new DiscountDataModel(
            Guid.NewGuid().ToString(),
            clientId,
            DiscountType.MonthlyLoyalty,
            15,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            false);

        var existingDiscount = new DiscountDataModel(
            Guid.NewGuid().ToString(),
            clientId,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.Now.AddDays(-5),
            DateTime.Now.AddDays(10),
            false);

        _clientStorageMock.Setup(x => x.GetElementById(clientId)).Returns(client);
        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, record.ValidFrom))
            .Returns([existingDiscount]);

        Assert.That(() => _discountBusinessLogic.InsertDiscount(record), Throws.TypeOf<ElementExistsException>());
        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateDiscount_CorrectRecord_Test()
    {
        var flag = false;
        var clientId = Guid.NewGuid().ToString();
        var client = new ClientDataModel(clientId, "Иван Иванов", "+7-111-111-11-11", TestEmail, 5000, 0); // Добавлен email
        var discountId = Guid.NewGuid().ToString();
        var record = new DiscountDataModel(
            discountId,
            clientId,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            true);

        _discountStorageMock.Setup(x => x.GetElementById(discountId)).Returns(record);
        _clientStorageMock.Setup(x => x.GetElementById(clientId)).Returns(client);
        _discountStorageMock.Setup(x => x.UpdateElement(It.IsAny<DiscountDataModel>()))
            .Callback((DiscountDataModel x) =>
            {
                flag = x.Id == record.Id &&
                       x.ClientId == record.ClientId &&
                       x.Type == record.Type &&
                       x.Percent == record.Percent &&
                       x.IsApplied == record.IsApplied;
            });

        _discountBusinessLogic.UpdateDiscount(record);

        _discountStorageMock.Verify(x => x.UpdateElement(It.IsAny<DiscountDataModel>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void UpdateDiscount_DiscountNotFound_ThrowException_Test()
    {
        var record = new DiscountDataModel(
            Guid.NewGuid().ToString(),
            Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            true);

        _discountStorageMock.Setup(x => x.GetElementById(record.Id)).Returns((DiscountDataModel)null!);

        Assert.That(() => _discountBusinessLogic.UpdateDiscount(record), Throws.TypeOf<ElementNotFoundException>());
        _discountStorageMock.Verify(x => x.UpdateElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateDiscount_ClientNotFound_ThrowException_Test()
    {
        var discountId = Guid.NewGuid().ToString();
        var clientId = Guid.NewGuid().ToString();
        var existingDiscount = new DiscountDataModel(
            discountId,
            clientId,
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            true);
        var record = new DiscountDataModel(
            discountId,
            clientId,
            DiscountType.MonthlyLoyalty,
            15,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            true);

        _discountStorageMock.Setup(x => x.GetElementById(discountId)).Returns(existingDiscount);
        _clientStorageMock.Setup(x => x.GetElementById(clientId)).Returns((ClientDataModel)null!);

        Assert.That(() => _discountBusinessLogic.UpdateDiscount(record), Throws.TypeOf<ElementNotFoundException>());
        _discountStorageMock.Verify(x => x.UpdateElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void DeleteDiscount_CorrectId_Test()
    {
        var id = Guid.NewGuid().ToString();
        var flag = false;
        var existingDiscount = new DiscountDataModel(
            id,
            Guid.NewGuid().ToString(),
            DiscountType.MonthlyLoyalty,
            10,
            DateTime.Now,
            DateTime.Now.AddMonths(1),
            false);

        _discountStorageMock.Setup(x => x.GetElementById(id)).Returns(existingDiscount);
        _discountStorageMock.Setup(x => x.DeleteElement(It.Is((string x) => x == id)))
            .Callback(() => { flag = true; });

        _discountBusinessLogic.DeleteDiscount(id);

        _discountStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _discountStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Once);
        Assert.That(flag, Is.True);
    }

    [Test]
    public void DeleteDiscount_IdIsNullOrEmpty_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.DeleteDiscount(null), Throws.TypeOf<ArgumentNullException>());
        Assert.That(() => _discountBusinessLogic.DeleteDiscount(string.Empty), Throws.TypeOf<ArgumentNullException>());

        _discountStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteDiscount_IdIsNotGuid_ThrowException_Test()
    {
        Assert.That(() => _discountBusinessLogic.DeleteDiscount("not-a-guid"), Throws.TypeOf<ValidationException>());
        _discountStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void DeleteDiscount_NotFound_ThrowException_Test()
    {
        var id = Guid.NewGuid().ToString();
        _discountStorageMock.Setup(x => x.GetElementById(id)).Returns((DiscountDataModel)null!);

        Assert.That(() => _discountBusinessLogic.DeleteDiscount(id), Throws.TypeOf<ElementNotFoundException>());
        _discountStorageMock.Verify(x => x.GetElementById(id), Times.Once);
        _discountStorageMock.Verify(x => x.DeleteElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void CalculateMonthlyDiscounts_ValidDate_Test()
    {
        var calculationDate = new DateTime(2024, 1, 1);

        var client1 = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 5000, 0); // Добавлен email
        var client2 = new ClientDataModel(Guid.NewGuid().ToString(), "Петр Петров", "+7-222-222-22-22", TestEmail, 3000, 0); // Добавлен email
        var clients = new List<ClientDataModel> { client1, client2 };

        _clientStorageMock.Setup(x => x.GetList()).Returns(clients);

        var startDate = new DateTime(2023, 12, 1);
        var endDate = new DateTime(2023, 12, 31);
        var orders1 = new List<OrderDataModel>
        {
            new(Guid.NewGuid().ToString(), DateTime.Now, client1.Id, OrderStatus.Paid,
                new List<OrderItemDataModel> { new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 2, 350) })
        };
        var orders2 = new List<OrderDataModel>
        {
            new(Guid.NewGuid().ToString(), DateTime.Now, client2.Id, OrderStatus.Paid,
                new List<OrderItemDataModel> { new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 1, 400) })
        };

        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, client1.Id, OrderStatus.Paid))
            .Returns(orders1);
        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, client2.Id, OrderStatus.Paid))
            .Returns(orders2);

        var addElementCallCount = 0;
        _discountStorageMock.Setup(x => x.AddElement(It.IsAny<DiscountDataModel>()))
            .Callback(() => addElementCallCount++);

        _discountBusinessLogic.CalculateMonthlyDiscounts(calculationDate);

        Assert.That(addElementCallCount, Is.EqualTo(0));
        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void CalculateMonthlyDiscounts_NoOrders_NoDiscountsCreated_Test()
    {
        var calculationDate = new DateTime(2024, 1, 1);

        var client = new ClientDataModel(Guid.NewGuid().ToString(), "Иван Иванов", "+7-111-111-11-11", TestEmail, 500, 0); // Добавлен email
        var clients = new List<ClientDataModel> { client };

        _clientStorageMock.Setup(x => x.GetList()).Returns(clients);

        var startDate = new DateTime(2023, 12, 1);
        var endDate = new DateTime(2023, 12, 31);

        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, client.Id, OrderStatus.Paid))
            .Returns([]);

        _discountBusinessLogic.CalculateMonthlyDiscounts(calculationDate);

        _discountStorageMock.Verify(x => x.AddElement(It.IsAny<DiscountDataModel>()), Times.Never);
    }

    [Test]
    public void CalculateMonthlyDiscounts_ExceptionInStorage_ThrowException_Test()
    {
        var calculationDate = new DateTime(2024, 1, 1);

        _clientStorageMock.Setup(x => x.GetList()).Throws(new StorageException(new InvalidOperationException()));

        Assert.That(() => _discountBusinessLogic.CalculateMonthlyDiscounts(calculationDate),
            Throws.TypeOf<StorageException>());
    }
}