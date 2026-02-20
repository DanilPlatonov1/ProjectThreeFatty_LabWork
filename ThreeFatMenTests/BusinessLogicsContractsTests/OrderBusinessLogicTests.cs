using Microsoft.Extensions.Logging;
using Moq;
using ThreeFatMenBusinessLogic.Implementations;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenTests.BusinessLogicsContractsTests;

[TestFixture]
internal class OrderBusinessLogicTests
{
    private OrderBusinessLogic _orderBusinessLogic;
    private Mock<IOrderStorageContract> _orderStorageMock;
    private Mock<ILunchStorageContract> _lunchStorageMock;
    private Mock<IIngredientStorageContract> _ingredientStorageMock;
    private Mock<IIngredientWriteOffBusinessLogicContract> _writeOffLogicMock;
    private Mock<IClientStorageContract> _clientStorageMock;
    private Mock<IDiscountStorageContract> _discountStorageMock;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _orderStorageMock = new Mock<IOrderStorageContract>();
        _lunchStorageMock = new Mock<ILunchStorageContract>();
        _ingredientStorageMock = new Mock<IIngredientStorageContract>();
        _writeOffLogicMock = new Mock<IIngredientWriteOffBusinessLogicContract>();
        _clientStorageMock = new Mock<IClientStorageContract>();
        _discountStorageMock = new Mock<IDiscountStorageContract>();

        _orderBusinessLogic = new OrderBusinessLogic(
            _orderStorageMock.Object,
            _lunchStorageMock.Object,
            _ingredientStorageMock.Object,
            _writeOffLogicMock.Object,
            _clientStorageMock.Object,
            _discountStorageMock.Object,
            new Mock<ILogger<OrderBusinessLogic>>().Object);
    }

    [SetUp]
    public void SetUp()
    {
        _orderStorageMock.Reset();
        _lunchStorageMock.Reset();
        _ingredientStorageMock.Reset();
        _writeOffLogicMock.Reset();
        _clientStorageMock.Reset();
        _discountStorageMock.Reset();
    }

    [Test]
    public void GetAllOrders_ReturnList_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;
        var clientId = Guid.NewGuid().ToString();

        var listOriginal = new List<OrderDataModel>
        {
            new(Guid.NewGuid().ToString(), DateTime.Now.AddDays(-5), clientId, OrderStatus.Paid,
                new List<OrderItemDataModel>
                {
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 2, 350)
                }),
            new(Guid.NewGuid().ToString(), DateTime.Now.AddDays(-3), clientId, OrderStatus.Served,
                new List<OrderItemDataModel>
                {
                    new(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), 1, 400)
                })
        };

        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, clientId, null))
            .Returns(listOriginal);

        // Act
        var list = _orderBusinessLogic.GetAllOrders(startDate, endDate, clientId);

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Is.EquivalentTo(listOriginal));
        _orderStorageMock.Verify(x => x.GetList(startDate, endDate, clientId, null), Times.Once);
    }

    [Test]
    public void GetAllOrders_ReturnEmptyList_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;

        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns([]);

        // Act
        var list = _orderBusinessLogic.GetAllOrders(startDate, endDate, null);

        // Assert
        Assert.That(list, Is.Not.Null);
        Assert.That(list, Has.Count.EqualTo(0));
        _orderStorageMock.Verify(x => x.GetList(startDate, endDate, null, null), Times.Once);
    }

    [Test]
    public void GetAllOrders_ReturnNull_ThrowException_Test()
    {
        // Arrange
        var startDate = DateTime.Now.AddDays(-30);
        var endDate = DateTime.Now;

        _orderStorageMock.Setup(x => x.GetList(startDate, endDate, null, null))
            .Returns((List<OrderDataModel>)null!);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.GetAllOrders(startDate, endDate, null),
            Throws.TypeOf<NullListException>());
        _orderStorageMock.Verify(x => x.GetList(startDate, endDate, null, null), Times.Once);
    }

    [Test]
    public void GetAllOrders_IncorrectDates_ThrowException_Test()
    {
        // Arrange
        var startDate = DateTime.Now;
        var endDate = DateTime.Now.AddDays(-30);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.GetAllOrders(startDate, endDate, null),
            Throws.TypeOf<IncorrectDatesException>());
        _orderStorageMock.Verify(x => x.GetList(It.IsAny<DateTime>(), It.IsAny<DateTime>(),
            It.IsAny<string>(), It.IsAny<OrderStatus?>()), Times.Never);
    }

    [Test]
    public void GetOrderById_ReturnOrder_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act
        var result = _orderBusinessLogic.GetOrderById(orderId);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(orderId));
        _orderStorageMock.Verify(x => x.GetElementById(orderId), Times.Once);
    }

    [Test]
    public void GetOrderById_OrderNotFound_ThrowException_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns((OrderDataModel)null!);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.GetOrderById(orderId),
            Throws.TypeOf<ElementNotFoundException>());
    }

    [Test]
    public void CreateOrder_Success_Test()
    {
        // Arrange
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var orderId = Guid.NewGuid().ToString();

        var lunch = new LunchDataModel(lunchId, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(lunchId, ingredientId, 0.2m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns(lunch);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 10, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, lunchId, 2, 350)
            });

        // Act
        _orderBusinessLogic.CreateOrder(order);

        // Assert
        _orderStorageMock.Verify(x => x.AddElement(It.IsAny<OrderDataModel>()), Times.Once);
        _writeOffLogicMock.Verify(x => x.RecordWriteOff(It.IsAny<IngredientWriteOffDataModel>()), Times.Once);
    }

    [Test]
    public void CreateOrder_NotEnoughIngredients_ThrowException_Test()
    {
        // Arrange
        var lunchId = Guid.NewGuid().ToString();
        var ingredientId = Guid.NewGuid().ToString();
        var orderId = Guid.NewGuid().ToString();

        var lunch = new LunchDataModel(lunchId, "Борщ", "Наваристый борщ", 350, true,
            new List<LunchIngredientDataModel>
            {
                new(lunchId, ingredientId, 0.5m)
            });

        _lunchStorageMock.Setup(x => x.GetElementById(lunchId)).Returns(lunch);

        var ingredient = new IngredientDataModel(ingredientId, "Свекла", "кг", 0.3m, 50);
        _ingredientStorageMock.Setup(x => x.GetElementById(ingredientId)).Returns(ingredient);

        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, lunchId, 2, 350)
            });

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.CreateOrder(order),
            Throws.TypeOf<ValidationException>().With.Message.Contains("Недостаточно ингредиентов"));

        _orderStorageMock.Verify(x => x.AddElement(It.IsAny<OrderDataModel>()), Times.Never);
        _writeOffLogicMock.Verify(x => x.RecordWriteOff(It.IsAny<IngredientWriteOffDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateOrderStatus_Success_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act
        _orderBusinessLogic.UpdateOrderStatus(orderId, "InProgress");

        // Assert
        _orderStorageMock.Verify(x => x.UpdateElement(It.Is<OrderDataModel>(o =>
            o.Status == OrderStatus.InProgress)), Times.Once);
    }

    [Test]
    public void UpdateOrderStatus_InvalidStatus_ThrowException_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.UpdateOrderStatus(orderId, "InvalidStatus"),
            Throws.TypeOf<ValidationException>());
        _orderStorageMock.Verify(x => x.UpdateElement(It.IsAny<OrderDataModel>()), Times.Never);
    }

    [Test]
    public void UpdateOrderStatus_OrderAlreadyPaid_ThrowException_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Paid,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.UpdateOrderStatus(orderId, "InProgress"),
            Throws.TypeOf<ValidationException>());
        _orderStorageMock.Verify(x => x.UpdateElement(It.IsAny<OrderDataModel>()), Times.Never);
    }

    [Test]
    public void CancelOrder_Success_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act
        _orderBusinessLogic.CancelOrder(orderId);

        // Assert
        _orderStorageMock.Verify(x => x.CancelElement(orderId), Times.Once);
    }

    [Test]
    public void CancelOrder_OrderAlreadyServed_ThrowException_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Served,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _orderStorageMock.Setup(x => x.GetElementById(orderId)).Returns(order);

        // Act & Assert
        Assert.That(() => _orderBusinessLogic.CancelOrder(orderId),
            Throws.TypeOf<ValidationException>());
        _orderStorageMock.Verify(x => x.CancelElement(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void CalculateOrderTotal_ReturnsCorrectSum_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350),
                new(orderId, Guid.NewGuid().ToString(), 1, 400)
            });

        // Act
        var total = _orderBusinessLogic.CalculateOrderTotal(order);

        // Assert
        Assert.That(total, Is.EqualTo(1100)); // 2*350 + 1*400
    }

    [Test]
    public void ApplyDiscounts_ClientWithDiscount_ReturnsDiscountedAmount_Test()
    {
        // Arrange
        var clientId = Guid.NewGuid().ToString();
        var orderId = Guid.NewGuid().ToString();

        var order = new OrderDataModel(orderId, DateTime.Now, clientId, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        var discounts = new List<DiscountDataModel>
        {
            new(Guid.NewGuid().ToString(), clientId, DiscountType.MonthlyLoyalty, 10,
                DateTime.Now.AddDays(-5), DateTime.Now.AddDays(10), false)
        };

        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, It.IsAny<DateTime>()))
            .Returns(discounts);

        // Act
        var discountAmount = _orderBusinessLogic.ApplyDiscounts(order, clientId);

        // Assert
        Assert.That(discountAmount, Is.EqualTo(70)); // 700 * 0.1
    }

    [Test]
    public void ApplyDiscounts_ClientWithoutDiscount_ReturnsZero_Test()
    {
        // Arrange
        var clientId = Guid.NewGuid().ToString();
        var orderId = Guid.NewGuid().ToString();

        var order = new OrderDataModel(orderId, DateTime.Now, clientId, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        _discountStorageMock.Setup(x => x.GetActiveDiscountsForClient(clientId, It.IsAny<DateTime>()))
            .Returns([]);

        // Act
        var discountAmount = _orderBusinessLogic.ApplyDiscounts(order, clientId);

        // Assert
        Assert.That(discountAmount, Is.EqualTo(0));
    }

    [Test]
    public void ApplyDiscounts_NoClient_ReturnsZero_Test()
    {
        // Arrange
        var orderId = Guid.NewGuid().ToString();
        var order = new OrderDataModel(orderId, DateTime.Now, null, OrderStatus.Created,
            new List<OrderItemDataModel>
            {
                new(orderId, Guid.NewGuid().ToString(), 2, 350)
            });

        // Act
        var discountAmount = _orderBusinessLogic.ApplyDiscounts(order, null);

        // Assert
        Assert.That(discountAmount, Is.EqualTo(0));
        _discountStorageMock.Verify(x => x.GetActiveDiscountsForClient(It.IsAny<string>(), It.IsAny<DateTime>()),
            Times.Never);
    }
}