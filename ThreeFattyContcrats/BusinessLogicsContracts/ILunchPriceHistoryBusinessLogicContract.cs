using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface ILunchPriceHistoryBusinessLogicContract
{
    List<LunchPriceHistoryDataModel> GetHistoryByLunch(string lunchId);
    List<LunchPriceHistoryDataModel> GetHistoryByDateRange(DateTime startDate, DateTime endDate);
    LunchPriceHistoryDataModel? GetHistoryById(string id);
    void RecordPriceChange(string lunchId, decimal oldPrice, decimal newPrice, string changedBy, string reason = "");
}