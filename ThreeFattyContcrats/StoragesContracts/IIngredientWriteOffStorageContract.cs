using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface IIngredientWriteOffStorageContract
{
    List<IngredientWriteOffDataModel> GetList(DateTime? startDate = null, DateTime? endDate = null,
                                              string? orderId = null, string? ingredientId = null);
    void AddElement(IngredientWriteOffDataModel writeOffDataModel);
}