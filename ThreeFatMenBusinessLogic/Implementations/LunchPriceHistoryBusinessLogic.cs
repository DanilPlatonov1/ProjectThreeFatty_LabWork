using Microsoft.Extensions.Logging;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using System.Text.Json;

namespace ThreeFatMenBusinessLogic.Implementations;

public class LunchPriceHistoryBusinessLogic : ILunchPriceHistoryBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly ILunchPriceHistoryStorageContract _historyStorage;

    public LunchPriceHistoryBusinessLogic(
        ILunchPriceHistoryStorageContract historyStorage,
        ILogger<LunchPriceHistoryBusinessLogic> logger)
    {
        _historyStorage = historyStorage;
        _logger = logger;
    }

    public List<LunchPriceHistoryDataModel> GetHistoryByLunch(string lunchId)
    {
        _logger.LogInformation("GetHistoryByLunch for lunchId: {lunchId}", lunchId);

        if (string.IsNullOrWhiteSpace(lunchId))
        {
            throw new ArgumentNullException(nameof(lunchId));
        }

        if (!Guid.TryParse(lunchId, out _))
        {
            throw new ValidationException("LunchId is not a unique identifier");
        }

        var list = _historyStorage.GetByLunchId(lunchId);
        return list ?? throw new NullListException();
    }

    public List<LunchPriceHistoryDataModel> GetHistoryByDateRange(DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("GetHistoryByDateRange from {startDate} to {endDate}", startDate, endDate);

        if (startDate > endDate)
        {
            throw new IncorrectDatesException(startDate, endDate);
        }

        var list = _historyStorage.GetByDateRange(startDate, endDate);
        return list ?? throw new NullListException();
    }

    public LunchPriceHistoryDataModel? GetHistoryById(string id)
    {
        _logger.LogInformation("GetHistoryById: {id}", id);

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        return _historyStorage.GetElementById(id);
    }

    public void RecordPriceChange(string lunchId, decimal oldPrice, decimal newPrice, string changedBy, string reason = "")
    {
        _logger.LogInformation("RecordPriceChange for lunch {lunchId}: {oldPrice} -> {newPrice} by {changedBy}",
            lunchId, oldPrice, newPrice, changedBy);

        if (string.IsNullOrWhiteSpace(lunchId))
        {
            throw new ArgumentNullException(nameof(lunchId));
        }

        if (!Guid.TryParse(lunchId, out _))
        {
            throw new ValidationException("LunchId is not a unique identifier");
        }

        if (oldPrice <= 0)
        {
            throw new ValidationException("OldPrice must be positive");
        }

        if (newPrice <= 0)
        {
            throw new ValidationException("NewPrice must be positive");
        }

        if (string.IsNullOrWhiteSpace(changedBy))
        {
            throw new ArgumentNullException(nameof(changedBy));
        }

        var historyRecord = new LunchPriceHistoryDataModel(
            Guid.NewGuid().ToString(),
            lunchId,
            oldPrice,
            newPrice,
            DateTime.Now,
            changedBy,
            reason ?? ""
        );

        historyRecord.Validate();
        _historyStorage.AddElement(historyRecord);

        _logger.LogInformation("Price change recorded with id: {id}", historyRecord.Id);
    }
}