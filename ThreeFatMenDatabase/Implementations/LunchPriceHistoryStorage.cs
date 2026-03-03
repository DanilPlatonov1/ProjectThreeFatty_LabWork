using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class LunchPriceHistoryStorage : ILunchPriceHistoryStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly IMapper _mapper;

    public LunchPriceHistoryStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<LunchPriceHistory, LunchPriceHistoryDataModel>();
            cfg.CreateMap<LunchPriceHistoryDataModel, LunchPriceHistory>();
        });
        _mapper = config.CreateMapper();
    }

    public List<LunchPriceHistoryDataModel> GetList()
    {
        try
        {
            return [.. _dbContext.LunchPriceHistories
                .OrderByDescending(x => x.ChangeDate)
                .Select(x => _mapper.Map<LunchPriceHistoryDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<LunchPriceHistoryDataModel> GetByLunchId(string lunchId)
    {
        try
        {
            return [.. _dbContext.LunchPriceHistories
                .Where(x => x.LunchId == lunchId)
                .OrderByDescending(x => x.ChangeDate)
                .Select(x => _mapper.Map<LunchPriceHistoryDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<LunchPriceHistoryDataModel> GetByDateRange(DateTime startDate, DateTime endDate)
    {
        try
        {
            var utcStartDate = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
            var utcEndDate = DateTime.SpecifyKind(endDate, DateTimeKind.Utc);

            return [.. _dbContext.LunchPriceHistories
                .Where(x => x.ChangeDate >= utcStartDate && x.ChangeDate <= utcEndDate)
                .OrderByDescending(x => x.ChangeDate)
                .Select(x => _mapper.Map<LunchPriceHistoryDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public LunchPriceHistoryDataModel? GetElementById(string id)
    {
        try
        {
            var history = _dbContext.LunchPriceHistories.FirstOrDefault(x => x.Id == id);
            return history == null ? null : _mapper.Map<LunchPriceHistoryDataModel>(history);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(LunchPriceHistoryDataModel historyDataModel)
    {
        try
        {
            historyDataModel.Validate();

            if (_dbContext.LunchPriceHistories.Any(x => x.Id == historyDataModel.Id))
            {
                throw new ElementExistsException("Id", historyDataModel.Id);
            }

            var lunch = _dbContext.Lunches.FirstOrDefault(x => x.Id == historyDataModel.LunchId);
            if (lunch == null)
            {
                throw new ElementNotFoundException($"Lunch with id {historyDataModel.LunchId} not found");
            }

            var history = _mapper.Map<LunchPriceHistory>(historyDataModel);
            history.ChangeDate = DateTime.SpecifyKind(historyDataModel.ChangeDate, DateTimeKind.Utc);

            _dbContext.LunchPriceHistories.Add(history);
            _dbContext.SaveChanges();
        }
        catch (Exception ex) when (ex is ValidationException || ex is ElementExistsException || ex is ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }
}