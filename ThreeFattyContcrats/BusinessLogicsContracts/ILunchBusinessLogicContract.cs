using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface ILunchBusinessLogicContract
{
    List<LunchDataModel> GetAllLunches(bool onlyActive = true);
    List<LunchDataModel> GetLunchesByIngredient(string ingredientId);
    LunchDataModel GetLunchByData(string data);
    void InsertLunch(LunchDataModel lunchDataModel);
    void UpdateLunch(LunchDataModel lunchDataModel);
    void DeleteLunch(string id);
    bool CheckIngredientsAvailability(string lunchId, int quantity);
}