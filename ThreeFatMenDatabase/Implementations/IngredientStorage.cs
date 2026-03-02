using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class IngredientStorage : IIngredientStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly Mapper _mapper;

    public IngredientStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Ingredient, IngredientDataModel>();
            cfg.CreateMap<IngredientDataModel, Ingredient>();
        });
        _mapper = new Mapper(config);
    }

    public List<IngredientDataModel> GetList()
    {
        try
        {
            return [.. _dbContext.Ingredients.Select(x => _mapper.Map<IngredientDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<IngredientDataModel> GetLowStockList(decimal threshold)
    {
        try
        {
            return [.. _dbContext.Ingredients
                .Where(x => x.CurrentStock < threshold)
                .Select(x => _mapper.Map<IngredientDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public IngredientDataModel? GetElementById(string id)
    {
        try
        {
            return _mapper.Map<IngredientDataModel>(GetIngredientById(id));
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public IngredientDataModel? GetElementByName(string name)
    {
        try
        {
            return _mapper.Map<IngredientDataModel>(_dbContext.Ingredients.FirstOrDefault(x => x.Name == name));
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(IngredientDataModel ingredientDataModel)
    {
        try
        {
            _dbContext.Ingredients.Add(_mapper.Map<Ingredient>(ingredientDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", ingredientDataModel.Id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "IX_Ingredients_Name" })
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Name", ingredientDataModel.Name);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void UpdateElement(IngredientDataModel ingredientDataModel)
    {
        try
        {
            var element = GetIngredientById(ingredientDataModel.Id) ?? throw new ElementNotFoundException(ingredientDataModel.Id);
            _dbContext.Ingredients.Update(_mapper.Map(ingredientDataModel, element));
            _dbContext.SaveChanges();
        }
        catch (ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { ConstraintName: "IX_Ingredients_Name" })
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Name", ingredientDataModel.Name);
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
            var element = GetIngredientById(id) ?? throw new ElementNotFoundException(id);
            _dbContext.Ingredients.Remove(element);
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

    private Ingredient? GetIngredientById(string id) => _dbContext.Ingredients.FirstOrDefault(x => x.Id == id);
}