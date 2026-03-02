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
    private readonly Mapper _mapper;

    public LunchPriceHistoryStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<LunchPriceHistory, LunchPriceHistoryDataModel>();
            cfg.CreateMap<LunchPriceHistoryDataModel, LunchPriceHistory>();
        });
        _mapper = new Mapper(config);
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
            return [.. _dbContext.LunchPriceHistories
                .Where(x => x.ChangeDate >= startDate && x.ChangeDate <= endDate)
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
            return _mapper.Map<LunchPriceHistoryDataModel>(GetHistoryById(id));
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
            _dbContext.LunchPriceHistories.Add(_mapper.Map<LunchPriceHistory>(historyDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", historyDataModel.Id);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    private LunchPriceHistory? GetHistoryById(string id) => _dbContext.LunchPriceHistories.FirstOrDefault(x => x.Id == id);
}