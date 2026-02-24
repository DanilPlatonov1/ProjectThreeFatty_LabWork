using Microsoft.Extensions.Logging;
using System.Text.Json;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenBusinessLogic.Implementations;

public class OrderBusinessLogic : IOrderBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IOrderStorageContract _orderStorage;
    private readonly ILunchStorageContract _lunchStorage;
    private readonly IIngredientStorageContract _ingredientStorage;
    private readonly IIngredientWriteOffBusinessLogicContract _writeOffLogic;
    private readonly IClientStorageContract _clientStorage;
    private readonly IDiscountStorageContract _discountStorage;

    public OrderBusinessLogic(
        IOrderStorageContract orderStorage,
        ILunchStorageContract lunchStorage,
        IIngredientStorageContract ingredientStorage,
        IIngredientWriteOffBusinessLogicContract writeOffLogic,
        IClientStorageContract clientStorage,
        IDiscountStorageContract discountStorage,
        ILogger<OrderBusinessLogic> logger)
    {
        _orderStorage = orderStorage;
        _lunchStorage = lunchStorage;
        _ingredientStorage = ingredientStorage;
        _writeOffLogic = writeOffLogic;
        _clientStorage = clientStorage;
        _discountStorage = discountStorage;
        _logger = logger;
    }

    public List<OrderDataModel> GetAllOrders(DateTime? startDate = null, DateTime? endDate = null,
                                             string? clientId = null)
    {
        _logger.LogInformation("GetAllOrders with startDate: {startDate}, endDate: {endDate}, clientId: {clientId}",
            startDate, endDate, clientId);

        // Проверка корректности дат
        if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
        {
            throw new IncorrectDatesException(startDate.Value, endDate.Value);
        }

        // Проверка clientId, если он указан
        if (!string.IsNullOrWhiteSpace(clientId) && !Guid.TryParse(clientId, out _))
        {
            throw new ValidationException("ClientId is not a unique identifier");
        }

        return _orderStorage.GetList(startDate, endDate, clientId, null) ?? throw new NullListException();
    }

    public OrderDataModel GetOrderById(string id)
    {
        _logger.LogInformation("GetOrderById: {id}", id);

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        return _orderStorage.GetElementById(id) ?? throw new ElementNotFoundException(id);
    }

    public void CreateOrder(OrderDataModel orderDataModel)
    {
        _logger.LogInformation("Create order: {json}", JsonSerializer.Serialize(orderDataModel));
        ArgumentNullException.ThrowIfNull(orderDataModel);

        // Валидация заказа
        orderDataModel.Validate();

        // Проверка наличия всех ингредиентов
        if (!CheckIngredientsAvailability(orderDataModel))
        {
            throw new ValidationException("Недостаточно ингредиентов для приготовления заказа");
        }

        // Если указан клиент, проверяем его существование
        if (!string.IsNullOrWhiteSpace(orderDataModel.ClientId))
        {
            var client = _clientStorage.GetElementById(orderDataModel.ClientId);
            if (client == null)
            {
                throw new ElementNotFoundException($"Client with id {orderDataModel.ClientId} not found");
            }
        }

        // Сохраняем заказ
        _orderStorage.AddElement(orderDataModel);

        // Списание ингредиентов
        WriteOffIngredients(orderDataModel);

        // Обновляем сумму покупок клиента, если он есть
        if (!string.IsNullOrWhiteSpace(orderDataModel.ClientId))
        {
            UpdateClientPurchaseTotal(orderDataModel.ClientId, orderDataModel.FinalAmount);
        }

        _logger.LogInformation("Order {orderId} created successfully", orderDataModel.Id);
    }

    public void UpdateOrderStatus(string orderId, string status)
    {
        _logger.LogInformation("UpdateOrderStatus: {orderId} to {status}", orderId, status);

        var order = GetOrderById(orderId);

        if (!Enum.TryParse<OrderStatus>(status, out var newStatus))
        {
            throw new ValidationException($"Некорректный статус заказа: {status}");
        }

        // Проверка возможности смены статуса
        if (order.Status == OrderStatus.Served || order.Status == OrderStatus.Paid)
        {
            throw new ValidationException("Нельзя изменить статус поданного или оплаченного заказа");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new ValidationException("Нельзя изменить статус отмененного заказа");
        }

        // Создаем обновленный заказ
        var updatedOrder = new OrderDataModel(
            order.Id,
            order.CreatedAt,
            order.ClientId,
            newStatus,
            order.Items
        );

        _orderStorage.UpdateElement(updatedOrder);
        _logger.LogInformation("Order {orderId} status updated to {status}", orderId, status);
    }

    public void CancelOrder(string id)
    {
        _logger.LogInformation("CancelOrder: {id}", id);

        var order = GetOrderById(id);

        // Проверка возможности отмены
        if (order.Status == OrderStatus.Served || order.Status == OrderStatus.Paid)
        {
            throw new ValidationException("Нельзя отменить поданный или оплаченный заказ");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new ValidationException("Заказ уже отменен");
        }

        _orderStorage.CancelElement(id);
        _logger.LogInformation("Order {id} cancelled", id);
    }

    public decimal CalculateOrderTotal(OrderDataModel orderDataModel)
    {
        return orderDataModel.Items?.Sum(x => x.TotalPrice) ?? 0;
    }

    public decimal ApplyDiscounts(OrderDataModel orderDataModel, string? clientId)
    {
        if (string.IsNullOrEmpty(clientId))
        {
            return 0;
        }

        // Получаем активные скидки клиента
        var activeDiscounts = _discountStorage.GetActiveDiscountsForClient(clientId, DateTime.Now);

        if (activeDiscounts == null || activeDiscounts.Count == 0)
        {
            return 0;
        }

        // Суммируем проценты скидок
        decimal totalDiscountPercent = activeDiscounts.Sum(x => x.Percent);
        if (totalDiscountPercent > 100) totalDiscountPercent = 100;

        return orderDataModel.TotalAmount * totalDiscountPercent / 100;
    }

    private bool CheckIngredientsAvailability(OrderDataModel orderDataModel)
    {
        // Собираем все необходимые ингредиенты
        var requiredIngredients = new Dictionary<string, decimal>();

        foreach (var item in orderDataModel.Items)
        {
            var lunch = _lunchStorage.GetElementById(item.LunchId);
            if (lunch == null)
            {
                throw new ValidationException($"Обед с id {item.LunchId} не найден");
            }

            foreach (var lunchIngredient in lunch.Ingredients)
            {
                var ingredientId = lunchIngredient.IngredientId;
                var requiredQuantity = lunchIngredient.QuantityRequired * item.Quantity;

                if (requiredIngredients.ContainsKey(ingredientId))
                {
                    requiredIngredients[ingredientId] += requiredQuantity;
                }
                else
                {
                    requiredIngredients[ingredientId] = requiredQuantity;
                }
            }
        }

        // Проверяем наличие каждого ингредиента
        foreach (var required in requiredIngredients)
        {
            var ingredient = _ingredientStorage.GetElementById(required.Key);
            if (ingredient == null || ingredient.CurrentStock < required.Value)
            {
                _logger.LogWarning("Not enough ingredient {ingredientId}. Required: {required}, Available: {available}",
                    required.Key, required.Value, ingredient?.CurrentStock ?? 0);
                return false;
            }
        }

        return true;
    }

    private void WriteOffIngredients(OrderDataModel orderDataModel)
    {
        foreach (var item in orderDataModel.Items)
        {
            var lunch = _lunchStorage.GetElementById(item.LunchId);
            if (lunch == null) continue;

            foreach (var lunchIngredient in lunch.Ingredients)
            {
                var writeOff = new IngredientWriteOffDataModel(
                    Guid.NewGuid().ToString(),
                    orderDataModel.Id,
                    lunchIngredient.IngredientId,
                    lunchIngredient.QuantityRequired * item.Quantity,
                    DateTime.Now
                );

                _writeOffLogic.RecordWriteOff(writeOff);

                // Обновляем остаток ингредиента
                var ingredient = _ingredientStorage.GetElementById(lunchIngredient.IngredientId);
                if (ingredient != null)
                {
                    var updatedIngredient = new IngredientDataModel(
                        ingredient.Id,
                        ingredient.Name,
                        ingredient.UnitOfMeasure,
                        ingredient.CurrentStock - (lunchIngredient.QuantityRequired * item.Quantity),
                        ingredient.CostPerUnit
                    );
                    _ingredientStorage.UpdateElement(updatedIngredient);
                }
            }
        }

        _logger.LogInformation("Ingredients written off for order {orderId}", orderDataModel.Id);
    }

    private void UpdateClientPurchaseTotal(string clientId, decimal amount)
    {
        var client = _clientStorage.GetElementById(clientId);
        if (client != null)
        {
            var updatedClient = new ClientDataModel(
                client.Id,
                client.FullName,
                client.PhoneNumber,
                client.Email,
                client.MonthlyPurchaseTotal + amount,
                client.CurrentDiscountPercent
            );
            _clientStorage.UpdateElement(updatedClient);
        }
    }
}