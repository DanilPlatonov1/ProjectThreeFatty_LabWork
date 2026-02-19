using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface IIngredientStorageContract
{
    List<IngredientDataModel> GetList();
    List<IngredientDataModel> GetLowStockList(decimal threshold);
    IngredientDataModel? GetElementById(string id);
    IngredientDataModel? GetElementByName(string name);
    void AddElement(IngredientDataModel ingredientDataModel);
    void UpdateElement(IngredientDataModel ingredientDataModel);
    void DeleteElement(string id);
}