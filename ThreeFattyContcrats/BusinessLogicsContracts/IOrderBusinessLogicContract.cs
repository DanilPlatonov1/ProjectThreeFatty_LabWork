using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface IOrderBusinessLogicContract
{
    List<OrderDataModel> GetAllOrders(DateTime? startDate = null, DateTime? endDate = null,
                                      string? clientId = null);
    OrderDataModel GetOrderById(string id);
    void CreateOrder(OrderDataModel orderDataModel);
    void UpdateOrderStatus(string orderId, string status);
    void CancelOrder(string id);
    decimal CalculateOrderTotal(OrderDataModel orderDataModel);
    decimal ApplyDiscounts(OrderDataModel orderDataModel, string? clientId);
}