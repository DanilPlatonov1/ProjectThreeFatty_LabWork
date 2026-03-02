using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class DiscountStorage : IDiscountStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly Mapper _mapper;

    public DiscountStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Discount, DiscountDataModel>();
            cfg.CreateMap<DiscountDataModel, Discount>();
        });
        _mapper = new Mapper(config);
    }

    public List<DiscountDataModel> GetList()
    {
        try
        {
            return [.. _dbContext.Discounts.Select(x => _mapper.Map<DiscountDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<DiscountDataModel> GetListByClient(string clientId)
    {
        try
        {
            return [.. _dbContext.Discounts
                .Where(x => x.ClientId == clientId)
                .Select(x => _mapper.Map<DiscountDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public List<DiscountDataModel> GetActiveDiscountsForClient(string clientId, DateTime currentDate)
    {
        try
        {
            return [.. _dbContext.Discounts
                .Where(x => x.ClientId == clientId &&
                            x.ValidFrom <= currentDate &&
                            x.ValidTo >= currentDate)
                .Select(x => _mapper.Map<DiscountDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public DiscountDataModel? GetElementById(string id)
    {
        try
        {
            return _mapper.Map<DiscountDataModel>(GetDiscountById(id));
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(DiscountDataModel discountDataModel)
    {
        try
        {
            _dbContext.Discounts.Add(_mapper.Map<Discount>(discountDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", discountDataModel.Id);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void UpdateElement(DiscountDataModel discountDataModel)
    {
        try
        {
            var element = GetDiscountById(discountDataModel.Id) ?? throw new ElementNotFoundException(discountDataModel.Id);
            _dbContext.Discounts.Update(_mapper.Map(discountDataModel, element));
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

    public void DeleteElement(string id)
    {
        try
        {
            var element = GetDiscountById(id) ?? throw new ElementNotFoundException(id);
            _dbContext.Discounts.Remove(element);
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

    private Discount? GetDiscountById(string id) => _dbContext.Discounts.FirstOrDefault(x => x.Id == id);
}