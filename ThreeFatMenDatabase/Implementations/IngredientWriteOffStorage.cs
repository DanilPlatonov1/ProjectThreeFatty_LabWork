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
    private readonly IMapper _mapper;

    public IngredientWriteOffStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<IngredientWriteOff, IngredientWriteOffDataModel>();
            cfg.CreateMap<IngredientWriteOffDataModel, IngredientWriteOff>();
        });
        _mapper = config.CreateMapper();
    }

    public List<IngredientWriteOffDataModel> GetList(DateTime? startDate = null, DateTime? endDate = null,
                                                      string? orderId = null, string? ingredientId = null)
    {
        try
        {
            var query = _dbContext.IngredientWriteOffs.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                var utcStartDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
                var utcEndDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);
                query = query.Where(x => x.WriteOffDate >= utcStartDate && x.WriteOffDate <= utcEndDate);
            }

            if (!string.IsNullOrWhiteSpace(orderId))
            {
                query = query.Where(x => x.OrderId == orderId);
            }

            if (!string.IsNullOrWhiteSpace(ingredientId))
            {
                query = query.Where(x => x.IngredientId == ingredientId);
            }

            var writeOffs = query.ToList();
            return writeOffs.Select(x => _mapper.Map<IngredientWriteOffDataModel>(x)).ToList();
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
            writeOffDataModel.Validate();

            if (_dbContext.IngredientWriteOffs.Any(x => x.Id == writeOffDataModel.Id))
            {
                throw new ElementExistsException("Id", writeOffDataModel.Id);
            }

            var order = _dbContext.Orders.FirstOrDefault(x => x.Id == writeOffDataModel.OrderId);
            if (order == null)
            {
                throw new ElementNotFoundException($"Order with id {writeOffDataModel.OrderId} not found");
            }

            var ingredient = _dbContext.Ingredients.FirstOrDefault(x => x.Id == writeOffDataModel.IngredientId);
            if (ingredient == null)
            {
                throw new ElementNotFoundException($"Ingredient with id {writeOffDataModel.IngredientId} not found");
            }

            var writeOff = _mapper.Map<IngredientWriteOff>(writeOffDataModel);
            writeOff.WriteOffDate = DateTime.SpecifyKind(writeOffDataModel.WriteOffDate, DateTimeKind.Utc);

            _dbContext.IngredientWriteOffs.Add(writeOff);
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