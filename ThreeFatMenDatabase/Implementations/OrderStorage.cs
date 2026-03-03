using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase.Implementations;

public class OrderStorage : IOrderStorageContract
{
    private readonly ThreeFatMenDbContext _dbContext;
    private readonly IMapper _mapper;

    public OrderStorage(ThreeFatMenDbContext dbContext)
    {
        _dbContext = dbContext;

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Order, OrderDataModel>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems))
                .ConstructUsing(src => new OrderDataModel(
                    src.Id,
                    src.CreatedAt,
                    src.ClientId,
                    src.Status,
                    src.TotalAmount,
                    src.DiscountAmount,
                    src.FinalAmount,
                    new List<OrderItemDataModel>()));

            cfg.CreateMap<OrderDataModel, Order>()
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.Items))
                .ConstructUsing(src => new Order
                {
                    Id = src.Id,
                    CreatedAt = src.CreatedAt,
                    ClientId = src.ClientId,
                    Status = src.Status,
                    TotalAmount = src.TotalAmount,
                    DiscountAmount = src.DiscountAmount,
                    FinalAmount = src.FinalAmount
                });

            cfg.CreateMap<OrderItem, OrderItemDataModel>()
                .ConstructUsing(src => new OrderItemDataModel(
                    src.OrderId,
                    src.LunchId,
                    src.Quantity,
                    src.UnitPrice));

            cfg.CreateMap<OrderItemDataModel, OrderItem>()
                .ConstructUsing(src => new OrderItem
                {
                    OrderId = src.OrderId,
                    LunchId = src.LunchId,
                    Quantity = src.Quantity,
                    UnitPrice = src.UnitPrice
                });
        });

        _mapper = config.CreateMapper();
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
                var utcStartDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
                var utcEndDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);
                query = query.Where(x => x.CreatedAt >= utcStartDate && x.CreatedAt <= utcEndDate);
            }

            if (!string.IsNullOrWhiteSpace(clientId))
            {
                query = query.Where(x => x.ClientId == clientId);
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            var orders = query.ToList();
            var result = new List<OrderDataModel>();

            foreach (var order in orders)
            {
                var items = order.OrderItems?
                    .Select(oi => new OrderItemDataModel(
                        oi.OrderId,
                        oi.LunchId,
                        oi.Quantity,
                        oi.UnitPrice))
                    .ToList() ?? new List<OrderItemDataModel>();

                result.Add(new OrderDataModel(
                    order.Id,
                    order.CreatedAt,
                    order.ClientId,
                    order.Status,
                    order.TotalAmount,
                    order.DiscountAmount,
                    order.FinalAmount,
                    items));
            }

            return result;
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
            var order = _dbContext.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefault(x => x.Id == id);

            if (order == null) return null;

            var items = order.OrderItems?
                .Select(oi => new OrderItemDataModel(
                    oi.OrderId,
                    oi.LunchId,
                    oi.Quantity,
                    oi.UnitPrice))
                .ToList() ?? new List<OrderItemDataModel>();

            return new OrderDataModel(
                order.Id,
                order.CreatedAt,
                order.ClientId,
                order.Status,
                order.TotalAmount,
                order.DiscountAmount,
                order.FinalAmount,
                items);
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
            if (_dbContext.Orders.Any(x => x.Id == orderDataModel.Id))
            {
                throw new ElementExistsException("Id", orderDataModel.Id);
            }

            if (!string.IsNullOrWhiteSpace(orderDataModel.ClientId))
            {
                var client = _dbContext.Clients.FirstOrDefault(x => x.Id == orderDataModel.ClientId);
                if (client == null)
                {
                    throw new ElementNotFoundException($"Client with id {orderDataModel.ClientId} not found");
                }
            }

            foreach (var item in orderDataModel.Items)
            {
                var lunch = _dbContext.Lunches.FirstOrDefault(x => x.Id == item.LunchId);
                if (lunch == null)
                {
                    throw new ElementNotFoundException($"Lunch with id {item.LunchId} not found");
                }
            }

            var order = new Order
            {
                Id = orderDataModel.Id,
                CreatedAt = DateTime.SpecifyKind(orderDataModel.CreatedAt, DateTimeKind.Utc),
                ClientId = orderDataModel.ClientId,
                Status = orderDataModel.Status,
                TotalAmount = orderDataModel.TotalAmount,
                DiscountAmount = orderDataModel.DiscountAmount,
                FinalAmount = orderDataModel.FinalAmount
            };

            _dbContext.Orders.Add(order);
            _dbContext.SaveChanges();

            foreach (var item in orderDataModel.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = orderDataModel.Id,
                    LunchId = item.LunchId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                _dbContext.OrderItems.Add(orderItem);
            }
            _dbContext.SaveChanges();
        }
        catch (Exception ex) when (ex is ElementExistsException || ex is ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx)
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

    public void UpdateElement(OrderDataModel orderDataModel)
    {
        try
        {
            var existingOrder = _dbContext.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefault(x => x.Id == orderDataModel.Id);

            if (existingOrder == null)
            {
                throw new ElementNotFoundException(orderDataModel.Id);
            }

            if (!string.IsNullOrWhiteSpace(orderDataModel.ClientId))
            {
                var client = _dbContext.Clients.FirstOrDefault(x => x.Id == orderDataModel.ClientId);
                if (client == null)
                {
                    throw new ElementNotFoundException($"Client with id {orderDataModel.ClientId} not found");
                }
            }

            existingOrder.CreatedAt = DateTime.SpecifyKind(orderDataModel.CreatedAt, DateTimeKind.Utc);
            existingOrder.ClientId = orderDataModel.ClientId;
            existingOrder.Status = orderDataModel.Status;
            existingOrder.TotalAmount = orderDataModel.TotalAmount;
            existingOrder.DiscountAmount = orderDataModel.DiscountAmount;
            existingOrder.FinalAmount = orderDataModel.FinalAmount;

            var existingItems = _dbContext.OrderItems
                .Where(x => x.OrderId == orderDataModel.Id)
                .ToList();
            _dbContext.OrderItems.RemoveRange(existingItems);

            foreach (var item in orderDataModel.Items)
            {
                _dbContext.OrderItems.Add(new OrderItem
                {
                    OrderId = orderDataModel.Id,
                    LunchId = item.LunchId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            _dbContext.SaveChanges();
        }
        catch (ElementNotFoundException)
        {
            _dbContext.ChangeTracker.Clear();
            throw;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx)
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

    public void CancelElement(string id)
    {
        try
        {
            var order = _dbContext.Orders.FirstOrDefault(x => x.Id == id);
            if (order == null)
            {
                throw new ElementNotFoundException(id);
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                throw new ElementDeletedException(id);
            }

            order.Status = OrderStatus.Cancelled;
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
}