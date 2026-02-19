using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;

namespace ThreeFatMenContracts.StoragesContracts;

public interface IOrderStorageContract
{
    List<OrderDataModel> GetList(DateTime? startDate = null, DateTime? endDate = null,
                                 string? clientId = null, OrderStatus? status = null);
    OrderDataModel? GetElementById(string id);
    void AddElement(OrderDataModel orderDataModel);
    void UpdateElement(OrderDataModel orderDataModel);
    void CancelElement(string id);
}