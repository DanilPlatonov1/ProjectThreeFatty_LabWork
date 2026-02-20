using Microsoft.Extensions.Logging;
using System.Text.Json;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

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
        _logger.LogInformation("GetAllWriteOffs with startDate: {startDate}, endDate: {endDate}, orderId: {orderId}, ingredientId: {ingredientId}",
            startDate, endDate, orderId, ingredientId);

        // Проверка корректности дат
        if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
        {
            throw new IncorrectDatesException(startDate.Value, endDate.Value);
        }

        return _writeOffStorage.GetList(startDate, endDate, orderId, ingredientId) ?? throw new NullListException();
    }

    public void RecordWriteOff(IngredientWriteOffDataModel writeOffDataModel)
    {
        _logger.LogInformation("Record write off: {json}", JsonSerializer.Serialize(writeOffDataModel));
        ArgumentNullException.ThrowIfNull(writeOffDataModel);
        writeOffDataModel.Validate();

        _writeOffStorage.AddElement(writeOffDataModel);
    }

    public Dictionary<string, decimal> GetTotalWriteOffsByIngredient(DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("GetTotalWriteOffsByIngredient from {startDate} to {endDate}", startDate, endDate);

        // Проверка корректности дат
        if (startDate > endDate)
        {
            throw new IncorrectDatesException(startDate, endDate);
        }

        var writeOffs = _writeOffStorage.GetList(startDate, endDate, null, null);
        if (writeOffs == null)
        {
            throw new NullListException();
        }

        var result = new Dictionary<string, decimal>();

        foreach (var writeOff in writeOffs)
        {
            if (result.ContainsKey(writeOff.IngredientId))
            {
                result[writeOff.IngredientId] += writeOff.Quantity;
            }
            else
            {
                result[writeOff.IngredientId] = writeOff.Quantity;
            }
        }

        return result;
    }
}