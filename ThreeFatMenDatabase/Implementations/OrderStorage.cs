using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class OrderStorage : IOrderStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly Mapper _mapper;

    public OrderStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Order, OrderDataModel>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
            cfg.CreateMap<OrderDataModel, Order>()
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.Items));
            cfg.CreateMap<OrderItem, OrderItemDataModel>();
            cfg.CreateMap<OrderItemDataModel, OrderItem>();
        });
        _mapper = new Mapper(config);
    }

    public List<OrderDataModel> GetList(DateTime? startDate = null, DateTime? endDate = null,
                                         string? clientId = null, OrderStatus? status = null)
    {
        try
        {
            var query = _dbContext.Orders
                .Include(x => x.OrderItems)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= startDate && x.CreatedAt <= endDate);
            }

            if (!string.IsNullOrWhiteSpace(clientId))
            {
                query = query.Where(x => x.ClientId == clientId);
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            return [.. query.Select(x => _mapper.Map<OrderDataModel>(x))];
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public OrderDataModel? GetElementById(string id)
    {
        try
        {
            return _mapper.Map<OrderDataModel>(GetOrderById(id));
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void AddElement(OrderDataModel orderDataModel)
    {
        try
        {
            _dbContext.Orders.Add(_mapper.Map<Order>(orderDataModel));
            _dbContext.SaveChanges();
        }
        catch (InvalidOperationException ex) when (ex.TargetSite?.Name == "ThrowIdentityConflict")
        {
            _dbContext.ChangeTracker.Clear();
            throw new ElementExistsException("Id", orderDataModel.Id);
        }
        catch (Exception ex)
        {
            _dbContext.ChangeTracker.Clear();
            throw new StorageException(ex);
        }
    }

    public void UpdateElement(OrderDataModel orderDataModel)
    {
        try
        {
            var element = GetOrderById(orderDataModel.Id) ?? throw new ElementNotFoundException(orderDataModel.Id);
            _dbContext.Orders.Update(_mapper.Map(orderDataModel, element));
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

    public void CancelElement(string id)
    {
        try
        {
            var element = GetOrderById(id) ?? throw new ElementNotFoundException(id);
            if (element.Status == OrderStatus.Cancelled)
            {
                throw new ElementDeletedException(id);
            }
            element.Status = OrderStatus.Cancelled;
            _dbContext.SaveChanges();
        }
        catch (Exception ex) when (ex is ElementNotFoundException || ex is ElementDeletedException)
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

    private Order? GetOrderById(string id) => _dbContext.Orders
        .Include(x => x.OrderItems)
        .FirstOrDefault(x => x.Id == id);
}