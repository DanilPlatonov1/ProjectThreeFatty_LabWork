using Microsoft.Extensions.Logging;
using System.Text.Json;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenBusinessLogic.Implementations;

public class DiscountBusinessLogic : IDiscountBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IDiscountStorageContract _discountStorage;
    private readonly IClientStorageContract _clientStorage;
    private readonly IOrderStorageContract _orderStorage;

    public DiscountBusinessLogic(
        IDiscountStorageContract discountStorage,
        IClientStorageContract clientStorage,
        IOrderStorageContract orderStorage,
        ILogger<DiscountBusinessLogic> logger)
    {
        _discountStorage = discountStorage;
        _clientStorage = clientStorage;
        _orderStorage = orderStorage;
        _logger = logger;
    }

    public List<DiscountDataModel> GetAllDiscounts()
    {
        _logger.LogInformation("GetAllDiscounts");
        var list = _discountStorage.GetList();
        if (list == null)
        {
            throw new NullListException();
        }
        return list;
    }

    public List<DiscountDataModel> GetClientDiscounts(string clientId)
    {
        _logger.LogInformation("GetClientDiscounts for client {clientId}", clientId);

        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentNullException(nameof(clientId));
        }

        if (!Guid.TryParse(clientId, out _))
        {
            throw new ValidationException("ClientId is not a unique identifier");
        }

        var list = _discountStorage.GetListByClient(clientId);
        if (list == null)
        {
            throw new NullListException();
        }
        return list;
    }

    public DiscountDataModel? GetActiveDiscountForClient(string clientId, DiscountType type)
    {
        _logger.LogInformation("GetActiveDiscountForClient for client {clientId} of type {type}", clientId, type);

        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentNullException(nameof(clientId));
        }

        var activeDiscounts = _discountStorage.GetActiveDiscountsForClient(clientId, DateTime.Now);
        if (activeDiscounts == null)
        {
            return null;
        }

        return activeDiscounts.FirstOrDefault(d => d.Type.HasFlag(type));
    }

    public void InsertDiscount(DiscountDataModel discountDataModel)
    {
        _logger.LogInformation("Insert discount: {json}", JsonSerializer.Serialize(discountDataModel));
        ArgumentNullException.ThrowIfNull(discountDataModel);
        discountDataModel.Validate();

        // Проверка существования клиента
        var client = _clientStorage.GetElementById(discountDataModel.ClientId);
        if (client == null)
        {
            throw new ElementNotFoundException($"Client with id {discountDataModel.ClientId} not found");
        }

        // Проверка на пересечение с активными скидками
        var activeDiscounts = _discountStorage.GetActiveDiscountsForClient(discountDataModel.ClientId, discountDataModel.ValidFrom);
        if (activeDiscounts != null && activeDiscounts.Any(d => d.Type.HasFlag(discountDataModel.Type)))
        {
            throw new ElementExistsException("Discount type", discountDataModel.Type.ToString());
        }

        _discountStorage.AddElement(discountDataModel);
    }

    public void UpdateDiscount(DiscountDataModel discountDataModel)
    {
        _logger.LogInformation("Update discount: {json}", JsonSerializer.Serialize(discountDataModel));
        ArgumentNullException.ThrowIfNull(discountDataModel);
        discountDataModel.Validate();

        // Проверка существования скидки
        var existing = _discountStorage.GetElementById(discountDataModel.Id);
        if (existing == null)
        {
            throw new ElementNotFoundException(discountDataModel.Id);
        }

        // Проверка существования клиента
        var client = _clientStorage.GetElementById(discountDataModel.ClientId);
        if (client == null)
        {
            throw new ElementNotFoundException($"Client with id {discountDataModel.ClientId} not found");
        }

        _discountStorage.UpdateElement(discountDataModel);
    }

    public void DeleteDiscount(string id)
    {
        _logger.LogInformation("Delete discount by id: {id}", id);

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        // Проверка существования скидки
        var existing = _discountStorage.GetElementById(id);
        if (existing == null)
        {
            throw new ElementNotFoundException(id);
        }

        _discountStorage.DeleteElement(id);
    }

    public void CalculateMonthlyDiscounts(DateTime calculationDate)
    {
        _logger.LogInformation("CalculateMonthlyDiscounts for date: {calculationDate}", calculationDate);

        // Берем первый день месяца для расчета
        var startDate = new DateTime(calculationDate.Year, calculationDate.Month, 1).AddMonths(-1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var clients = _clientStorage.GetList();
        if (clients == null)
        {
            throw new NullListException();
        }

        foreach (var client in clients)
        {
            // Получаем все оплаченные заказы клиента за предыдущий месяц
            var orders = _orderStorage.GetList(startDate, endDate, client.Id, OrderStatus.Paid);
            if (orders == null || orders.Count == 0)
            {
                continue;
            }

            // Суммируем все покупки
            var totalSpent = orders.Sum(o => o.FinalAmount);

            // Рассчитываем скидку (например, 1% за каждые 1000 рублей)
            var discountPercent = Math.Floor(totalSpent / 1000);
            if (discountPercent > 0)
            {
                var discount = new DiscountDataModel(
                    Guid.NewGuid().ToString(),
                    client.Id,
                    DiscountType.MonthlyLoyalty,
                    discountPercent,
                    calculationDate,
                    calculationDate.AddMonths(1),
                    false
                );

                _discountStorage.AddElement(discount);
                _logger.LogInformation("Created discount for client {clientId}: {discountPercent}%", client.Id, discountPercent);
            }
        }
    }
}