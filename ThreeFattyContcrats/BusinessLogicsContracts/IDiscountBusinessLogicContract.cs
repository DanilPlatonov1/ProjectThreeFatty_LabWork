using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface IDiscountBusinessLogicContract
{
    List<DiscountDataModel> GetAllDiscounts();
    List<DiscountDataModel> GetClientDiscounts(string clientId);
    DiscountDataModel GetActiveDiscountForClient(string clientId, DiscountType type);
    void InsertDiscount(DiscountDataModel discountDataModel);
    void UpdateDiscount(DiscountDataModel discountDataModel);
    void DeleteDiscount(string id);
    void CalculateMonthlyDiscounts(DateTime calculationDate);
}