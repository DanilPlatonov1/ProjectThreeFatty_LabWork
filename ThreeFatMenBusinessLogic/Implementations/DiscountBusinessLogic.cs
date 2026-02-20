using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

namespace ThreeFatMenBusinessLogic.Implementations;

public class DiscountBusinessLogic : IDiscountBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IDiscountStorageContract _discountStorage;
    private readonly IClientStorageContract _clientStorage;
    private readonly IOrderStorageContract _orderStorage;

    public DiscountBusinessLogic(
        IDiscountStorageContract discountStorage,
        IClientStorageContract clientStorage,
        IOrderStorageContract orderStorage,
        ILogger<DiscountBusinessLogic> logger)
    {
        _discountStorage = discountStorage;
        _clientStorage = clientStorage;
        _orderStorage = orderStorage;
        _logger = logger;
    }

    public List<DiscountDataModel> GetAllDiscounts()
    {
        return [];
    }

    public List<DiscountDataModel> GetClientDiscounts(string clientId)
    {
        return [];
    }

    public DiscountDataModel GetActiveDiscountForClient(string clientId, DiscountType type)
    {
        return new("", clientId, type, 0, DateTime.Now, DateTime.Now, false);
    }

    public void InsertDiscount(DiscountDataModel discountDataModel)
    {
    }

    public void UpdateDiscount(DiscountDataModel discountDataModel)
    {
    }

    public void DeleteDiscount(string id)
    {
    }

    public void CalculateMonthlyDiscounts(DateTime calculationDate)
    {
    }
}