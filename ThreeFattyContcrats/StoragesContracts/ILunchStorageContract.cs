using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface ILunchStorageContract
{
    List<LunchDataModel> GetList(bool onlyActive = true);
    List<LunchDataModel> GetByIngredient(string ingredientId);
    LunchDataModel? GetElementById(string id);
    LunchDataModel? GetElementByName(string name);
    void AddElement(LunchDataModel lunchDataModel);
    void UpdateElement(LunchDataModel lunchDataModel);
    void DeleteElement(string id);
}