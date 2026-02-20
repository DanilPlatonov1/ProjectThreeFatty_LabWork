using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

namespace ThreeFatMenBusinessLogic.Implementations;

public class OrderBusinessLogic : IOrderBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IOrderStorageContract _orderStorage;
    private readonly ILunchStorageContract _lunchStorage;
    private readonly IIngredientStorageContract _ingredientStorage;
    private readonly IIngredientWriteOffBusinessLogicContract _writeOffLogic;
    private readonly IClientStorageContract _clientStorage;
    private readonly IDiscountStorageContract _discountStorage;

    public OrderBusinessLogic(
        IOrderStorageContract orderStorage,
        ILunchStorageContract lunchStorage,
        IIngredientStorageContract ingredientStorage,
        IIngredientWriteOffBusinessLogicContract writeOffLogic,
        IClientStorageContract clientStorage,
        IDiscountStorageContract discountStorage,
        ILogger<OrderBusinessLogic> logger)
    {
        _orderStorage = orderStorage;
        _lunchStorage = lunchStorage;
        _ingredientStorage = ingredientStorage;
        _writeOffLogic = writeOffLogic;
        _clientStorage = clientStorage;
        _discountStorage = discountStorage;
        _logger = logger;
    }

    public List<OrderDataModel> GetAllOrders(DateTime? startDate = null, DateTime? endDate = null,
                                             string? clientId = null)
    {
        return [];
    }

    public OrderDataModel GetOrderById(string id)
    {
        return new("", DateTime.Now, null, OrderStatus.Created, []);
    }

    public void CreateOrder(OrderDataModel orderDataModel)
    {
    }

    public void UpdateOrderStatus(string orderId, string status)
    {
    }

    public void CancelOrder(string id)
    {
    }

    public decimal CalculateOrderTotal(OrderDataModel orderDataModel)
    {
        return 0;
    }

    public decimal ApplyDiscounts(OrderDataModel orderDataModel, string? clientId)
    {
        return 0;
    }
}