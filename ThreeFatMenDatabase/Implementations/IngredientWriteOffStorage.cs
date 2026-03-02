using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class IngredientWriteOffStorage : IIngredientWriteOffStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly Mapper _mapper;

    public IngredientWriteOffStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<IngredientWriteOff, IngredientWriteOffDataModel>();
            cfg.CreateMap<IngredientWriteOffDataModel, IngredientWriteOff>();
        });
        _mapper = new Mapper(config);
    }

    public List<IngredientWriteOffDataModel> GetList(DateTime? startDate = null, DateTime? endDate = null,
                                                      string? orderId = null, string? ingredientId = null)
    {
        try
        {
            var query = _dbContext.IngredientWriteOffs.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(x => x.WriteOffDate >= startDate && x.WriteOffDate <= endDate);
            }

            if (!string.IsNullOrWhiteSpace(orderId))
            {
                query = query.Where(x => x.OrderId == orderId);
            }

            if (!string.IsNullOrWhiteSpace(ingredientId))
            {
                query = query.Where(x => x.IngredientId == ingredientId);
            }

            return [.. query.Select(x => _mapper.Map<IngredientWriteOffDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(IngredientWriteOffDataModel writeOffDataModel)
    {
        try
        {
            _dbContext.IngredientWriteOffs.Add(_mapper.Map<IngredientWriteOff>(writeOffDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", writeOffDataModel.Id);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }
}