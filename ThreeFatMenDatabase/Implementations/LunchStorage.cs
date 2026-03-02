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
    private readonly Mapper _mapper;

    public LunchStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Lunch, LunchDataModel>()
                .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.LunchIngredients));
            cfg.CreateMap<LunchDataModel, Lunch>()
                .ForMember(dest => dest.LunchIngredients, opt => opt.MapFrom(src => src.Ingredients));
            cfg.CreateMap<LunchIngredient, LunchIngredientDataModel>();
            cfg.CreateMap<LunchIngredientDataModel, LunchIngredient>();
        });
        _mapper = new Mapper(config);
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

            return [.. query.Select(x => _mapper.Map<LunchDataModel>(x))];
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
            return [.. _dbContext.LunchIngredients
                .Where(li => li.IngredientId == ingredientId)
                .Include(li => li.Lunch)
                .ThenInclude(l => l.LunchIngredients)
                .Select(li => li.Lunch)
                .Where(l => l != null && l.IsActive)
                .Select(l => _mapper.Map<LunchDataModel>(l))];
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
            return _mapper.Map<LunchDataModel>(GetLunchById(id));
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
            return _mapper.Map<LunchDataModel>(_dbContext.Lunches
                .Include(x => x.LunchIngredients)
                .FirstOrDefault(x => x.Name == name));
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
            _dbContext.Lunches.Add(_mapper.Map<Lunch>(lunchDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", lunchDataModel.Id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "IX_Lunches_Name" })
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
            var element = GetLunchById(lunchDataModel.Id) ?? throw new ElementNotFoundException(lunchDataModel.Id);

            element.Name = lunchDataModel.Name;
            element.Description = lunchDataModel.Description;
            element.BasePrice = lunchDataModel.BasePrice;
            element.IsActive = lunchDataModel.IsActive;

            var existingIngredients = _dbContext.LunchIngredients.Where(li => li.LunchId == lunchDataModel.Id).ToList();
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
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "IX_Lunches_Name" })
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
            var element = GetLunchById(id) ?? throw new ElementNotFoundException(id);
            _dbContext.Lunches.Remove(element);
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

    private Lunch? GetLunchById(string id) => _dbContext.Lunches
        .Include(x => x.LunchIngredients)
        .FirstOrDefault(x => x.Id == id);
}