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
    private readonly IMapper _mapper;

    public DiscountStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Discount, DiscountDataModel>();
            cfg.CreateMap<DiscountDataModel, Discount>();
        });

        _mapper = config.CreateMapper();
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
            var discount = _dbContext.Discounts.FirstOrDefault(x => x.Id == id);
            return discount == null ? null : _mapper.Map<DiscountDataModel>(discount);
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
            var client = _dbContext.Clients.FirstOrDefault(x => x.Id == discountDataModel.ClientId);
            if (client == null)
            {
                throw new ElementNotFoundException($"Client with id {discountDataModel.ClientId} not found");
            }

            if (_dbContext.Discounts.Any(x => x.Id == discountDataModel.Id))
            {
                throw new ElementExistsException("Id", discountDataModel.Id);
            }

            var discount = _mapper.Map<Discount>(discountDataModel);
            _dbContext.Discounts.Add(discount);
            _dbContext.SaveChanges();
        }
        catch (Exception ex) when (ex is ElementNotFoundException || ex is ElementExistsException)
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

    public void UpdateElement(DiscountDataModel discountDataModel)
    {
        try
        {
            var existingDiscount = _dbContext.Discounts.FirstOrDefault(x => x.Id == discountDataModel.Id);
            if (existingDiscount == null)
            {
                throw new ElementNotFoundException(discountDataModel.Id);
            }

            var client = _dbContext.Clients.FirstOrDefault(x => x.Id == discountDataModel.ClientId);
            if (client == null)
            {
                throw new ElementNotFoundException($"Client with id {discountDataModel.ClientId} not found");
            }

            _mapper.Map(discountDataModel, existingDiscount);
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
            var discount = _dbContext.Discounts.FirstOrDefault(x => x.Id == id);
            if (discount == null)
            {
                throw new ElementNotFoundException(id);
            }

            _dbContext.Discounts.Remove(discount);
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