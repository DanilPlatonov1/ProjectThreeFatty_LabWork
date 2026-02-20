using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

namespace ThreeFatMenBusinessLogic.Implementations;

public class IngredientWriteOffBusinessLogic : IIngredientWriteOffBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IIngredientWriteOffStorageContract _writeOffStorage;

    public IngredientWriteOffBusinessLogic(
        IIngredientWriteOffStorageContract writeOffStorage,
        ILogger<IngredientWriteOffBusinessLogic> logger)
    {
        _writeOffStorage = writeOffStorage;
        _logger = logger;
    }

    public List<IngredientWriteOffDataModel> GetAllWriteOffs(DateTime? startDate = null, DateTime? endDate = null,
                                                             string? orderId = null, string? ingredientId = null)
    {
        return [];
    }

    public void RecordWriteOff(IngredientWriteOffDataModel writeOffDataModel)
    {
    }

    public Dictionary<string, decimal> GetTotalWriteOffsByIngredient(DateTime startDate, DateTime endDate)
    {
        return [];
    }
}