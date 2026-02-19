using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface IIngredientWriteOffBusinessLogicContract
{
    List<IngredientWriteOffDataModel> GetAllWriteOffs(DateTime? startDate = null, DateTime? endDate = null,
                                                      string? orderId = null, string? ingredientId = null);
    void RecordWriteOff(IngredientWriteOffDataModel writeOffDataModel);
    Dictionary<string, decimal> GetTotalWriteOffsByIngredient(DateTime startDate, DateTime endDate);
}