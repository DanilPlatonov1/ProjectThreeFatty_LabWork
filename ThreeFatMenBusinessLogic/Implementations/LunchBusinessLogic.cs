using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

namespace ThreeFatMenBusinessLogic.Implementations;

public class LunchBusinessLogic : ILunchBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly ILunchStorageContract _lunchStorage;
    private readonly IIngredientStorageContract _ingredientStorage;

    public LunchBusinessLogic(
        ILunchStorageContract lunchStorage,
        IIngredientStorageContract ingredientStorage,
        ILogger<LunchBusinessLogic> logger)
    {
        _lunchStorage = lunchStorage;
        _ingredientStorage = ingredientStorage;
        _logger = logger;
    }

    public List<LunchDataModel> GetAllLunches(bool onlyActive = true)
    {
        return [];
    }

    public List<LunchDataModel> GetLunchesByIngredient(string ingredientId)
    {
        return [];
    }

    public LunchDataModel GetLunchByData(string data)
    {
        return new("", "", "", 0, true, []);
    }

    public void InsertLunch(LunchDataModel lunchDataModel)
    {
    }

    public void UpdateLunch(LunchDataModel lunchDataModel)
    {
    }

    public void DeleteLunch(string id)
    {
    }

    public bool CheckIngredientsAvailability(string lunchId, int quantity)
    {
        return false;
    }
}