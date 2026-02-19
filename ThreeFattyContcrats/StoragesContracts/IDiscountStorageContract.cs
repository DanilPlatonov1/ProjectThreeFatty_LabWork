using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface IDiscountStorageContract
{
    List<DiscountDataModel> GetList();
    List<DiscountDataModel> GetListByClient(string clientId);
    List<DiscountDataModel> GetActiveDiscountsForClient(string clientId, DateTime currentDate);
    DiscountDataModel? GetElementById(string id);
    void AddElement(DiscountDataModel discountDataModel);
    void UpdateElement(DiscountDataModel discountDataModel);
    void DeleteElement(string id);
}