using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

namespace ThreeFatMenBusinessLogic.Implementations;

public class IngredientBusinessLogic : IIngredientBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IIngredientStorageContract _ingredientStorage;

    public IngredientBusinessLogic(IIngredientStorageContract ingredientStorage, ILogger<IngredientBusinessLogic> logger)
    {
        _ingredientStorage = ingredientStorage;
        _logger = logger;
    }

    public List<IngredientDataModel> GetAllIngredients()
    {
        return [];
    }

    public List<IngredientDataModel> GetLowStockIngredients(decimal threshold)
    {
        return [];
    }

    public IngredientDataModel GetIngredientByData(string data)
    {
        return new("", "", "", 0, 0);
    }

    public void InsertIngredient(IngredientDataModel ingredientDataModel)
    {
    }

    public void UpdateIngredient(IngredientDataModel ingredientDataModel)
    {
    }

    public void DeleteIngredient(string id)
    {
    }
}