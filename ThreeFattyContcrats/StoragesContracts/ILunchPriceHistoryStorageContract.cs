using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface ILunchPriceHistoryStorageContract
{
    List<LunchPriceHistoryDataModel> GetList();
    List<LunchPriceHistoryDataModel> GetByLunchId(string lunchId);
    List<LunchPriceHistoryDataModel> GetByDateRange(DateTime startDate, DateTime endDate);
    LunchPriceHistoryDataModel? GetElementById(string id);
    void AddElement(LunchPriceHistoryDataModel historyDataModel);
}