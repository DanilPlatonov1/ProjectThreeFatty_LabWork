using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class LunchStorage : ILunchStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly IMapper _mapper;

    public LunchStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Lunch, LunchDataModel>()
                .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.LunchIngredients))
                .ConstructUsing(src => new LunchDataModel(
                    src.Id,
                    src.Name,
                    src.Description,
                    src.BasePrice,
                    src.IsActive,
                    new List<LunchIngredientDataModel>()));

            cfg.CreateMap<LunchDataModel, Lunch>()
                .ForMember(dest => dest.LunchIngredients, opt => opt.MapFrom(src => src.Ingredients))
                .ConstructUsing(src => new Lunch
                {
                    Id = src.Id,
                    Name = src.Name,
                    Description = src.Description,
                    BasePrice = src.BasePrice,
                    IsActive = src.IsActive
                });

            cfg.CreateMap<LunchIngredient, LunchIngredientDataModel>()
                .ConstructUsing(src => new LunchIngredientDataModel(
                    src.LunchId,
                    src.IngredientId,
                    src.QuantityRequired));

            cfg.CreateMap<LunchIngredientDataModel, LunchIngredient>()
                .ConstructUsing(src => new LunchIngredient
                {
                    LunchId = src.LunchId,
                    IngredientId = src.IngredientId,
                    QuantityRequired = src.QuantityRequired
                });
        });

        _mapper = config.CreateMapper();
    }

    public List<LunchDataModel> GetList(bool onlyActive = true)
    {
        try
        {
            var query = _dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .AsQueryable();

            if (onlyActive)
            {
                query = query.Where(x => x.IsActive);
            }

            var lunches = query.ToList();
            var result = new List<LunchDataModel>();

            foreach (var lunch in lunches)
            {
                var ingredients = lunch.LunchIngredients?
                    .Select(li => new LunchIngredientDataModel(
                        li.LunchId,
                        li.IngredientId,
                        li.QuantityRequired))
                    .ToList() ?? new List<LunchIngredientDataModel>();

                result.Add(new LunchDataModel(
                    lunch.Id,
                    lunch.Name,
                    lunch.Description,
                    lunch.BasePrice,
                    lunch.IsActive,
                    ingredients));
            }

            return result;
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<LunchDataModel> GetByIngredient(string ingredientId)
    {
        try
        {
            var lunchIds = _dbContext.LunchIngredients
                .Where(li => li.IngredientId == ingredientId)
                .Select(li => li.LunchId)
                .Distinct()
                .ToList();

            var lunches = _dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .Where(x => lunchIds.Contains(x.Id) && x.IsActive)
                .ToList();

            var result = new List<LunchDataModel>();

            foreach (var lunch in lunches)
            {
                var ingredients = lunch.LunchIngredients?
                    .Select(li => new LunchIngredientDataModel(
                        li.LunchId,
                        li.IngredientId,
                        li.QuantityRequired))
                    .ToList() ?? new List<LunchIngredientDataModel>();

                result.Add(new LunchDataModel(
                    lunch.Id,
                    lunch.Name,
                    lunch.Description,
                    lunch.BasePrice,
                    lunch.IsActive,
                    ingredients));
            }

            return result;
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public LunchDataModel? GetElementById(string id)
    {
        try
        {
            var lunch = _dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .FirstOrDefault(x => x.Id == id);

            if (lunch == null) return null;

            var ingredients = lunch.LunchIngredients?
                .Select(li => new LunchIngredientDataModel(
                    li.LunchId,
                    li.IngredientId,
                    li.QuantityRequired))
                .ToList() ?? new List<LunchIngredientDataModel>();

            return new LunchDataModel(
                lunch.Id,
                lunch.Name,
                lunch.Description,
                lunch.BasePrice,
                lunch.IsActive,
                ingredients);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public LunchDataModel? GetElementByName(string name)
    {
        try
        {
            var lunch = _dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .FirstOrDefault(x => x.Name == name);

            if (lunch == null) return null;

            var ingredients = lunch.LunchIngredients?
                .Select(li => new LunchIngredientDataModel(
                    li.LunchId,
                    li.IngredientId,
                    li.QuantityRequired))
                .ToList() ?? new List<LunchIngredientDataModel>();

            return new LunchDataModel(
                lunch.Id,
                lunch.Name,
                lunch.Description,
                lunch.BasePrice,
                lunch.IsActive,
                ingredients);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(LunchDataModel lunchDataModel)
    {
        try
        {
            if (_dbContext.Lunches.Any(x => x.Id == lunchDataModel.Id))
            {
                throw new ElementExistsException("Id", lunchDataModel.Id);
            }

            if (_dbContext.Lunches.Any(x => x.Name == lunchDataModel.Name))
            {
                throw new ElementExistsException("Name", lunchDataModel.Name);
            }

            var lunch = new Lunch
            {
                Id = lunchDataModel.Id,
                Name = lunchDataModel.Name,
                Description = lunchDataModel.Description,
                BasePrice = lunchDataModel.BasePrice,
                IsActive = lunchDataModel.IsActive
            };

            _dbContext.Lunches.Add(lunch);
            _dbContext.SaveChanges();

            foreach (var ingredient in lunchDataModel.Ingredients)
            {
                var lunchIngredient = new LunchIngredient
                {
                    LunchId = lunchDataModel.Id,
                    IngredientId = ingredient.IngredientId,
                    QuantityRequired = ingredient.QuantityRequired
                };
                _dbContext.LunchIngredients.Add(lunchIngredient);
            }
            _dbContext.SaveChanges();
        }
        catch (Exception ex) when (ex is ElementExistsException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.ConstraintName == "IX_Lunches_Name")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Name", lunchDataModel.Name);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void UpdateElement(LunchDataModel lunchDataModel)
    {
        try
        {
            var existingLunch = _dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .FirstOrDefault(x => x.Id == lunchDataModel.Id);

            if (existingLunch == null)
            {
                throw new ElementNotFoundException(lunchDataModel.Id);
            }

            if (_dbContext.Lunches.Any(x => x.Name == lunchDataModel.Name && x.Id != lunchDataModel.Id))
            {
                throw new ElementExistsException("Name", lunchDataModel.Name);
            }

            existingLunch.Name = lunchDataModel.Name;
            existingLunch.Description = lunchDataModel.Description;
            existingLunch.BasePrice = lunchDataModel.BasePrice;
            existingLunch.IsActive = lunchDataModel.IsActive;

            var existingIngredients = _dbContext.LunchIngredients
                .Where(x => x.LunchId == lunchDataModel.Id)
                .ToList();
            _dbContext.LunchIngredients.RemoveRange(existingIngredients);

            foreach (var ingredient in lunchDataModel.Ingredients)
            {
                _dbContext.LunchIngredients.Add(new LunchIngredient
                {
                    LunchId = lunchDataModel.Id,
                    IngredientId = ingredient.IngredientId,
                    QuantityRequired = ingredient.QuantityRequired
                });
            }

            _dbContext.SaveChanges();
        }
        catch (ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (ElementExistsException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.ConstraintName == "IX_Lunches_Name")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Name", lunchDataModel.Name);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void DeleteElement(string id)
    {
        try
        {
            var lunch = _dbContext.Lunches.FirstOrDefault(x => x.Id == id);
            if (lunch == null)
            {
                throw new ElementNotFoundException(id);
            }

            _dbContext.Lunches.Remove(lunch);
            _dbContext.SaveChanges();
        }
        catch (ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }
}