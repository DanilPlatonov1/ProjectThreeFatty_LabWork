using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface IIngredientBusinessLogicContract
{
    List<IngredientDataModel> GetAllIngredients();
    List<IngredientDataModel> GetLowStockIngredients(decimal threshold);
    IngredientDataModel GetIngredientByData(string data);
    void InsertIngredient(IngredientDataModel ingredientDataModel);
    void UpdateIngredient(IngredientDataModel ingredientDataModel);
    void DeleteIngredient(string id);
}