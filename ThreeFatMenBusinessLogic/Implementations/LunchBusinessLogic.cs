using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenBusinessLogic.Implementations;

public class LunchBusinessLogic : ILunchBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly ILunchStorageContract _lunchStorage;
    private readonly IIngredientStorageContract _ingredientStorage;
    private readonly ILunchPriceHistoryBusinessLogicContract _priceHistoryLogic;

    public LunchBusinessLogic(
        ILunchStorageContract lunchStorage,
        IIngredientStorageContract ingredientStorage,
        ILunchPriceHistoryBusinessLogicContract priceHistoryLogic,
        ILogger<LunchBusinessLogic> logger)
    {
        _lunchStorage = lunchStorage;
        _ingredientStorage = ingredientStorage;
        _priceHistoryLogic = priceHistoryLogic;
        _logger = logger;
    }

    public List<LunchDataModel> GetAllLunches(bool onlyActive = true)
    {
        _logger.LogInformation("GetAllLunches with onlyActive: {onlyActive}", onlyActive);
        return _lunchStorage.GetList(onlyActive) ?? throw new NullListException();
    }

    public List<LunchDataModel> GetLunchesByIngredient(string ingredientId)
    {
        _logger.LogInformation("GetLunchesByIngredient with ingredientId: {ingredientId}", ingredientId);
        if (string.IsNullOrWhiteSpace(ingredientId))
        {
            throw new ArgumentNullException(nameof(ingredientId));
        }

        if (!Guid.TryParse(ingredientId, out _))
        {
            throw new ValidationException("IngredientId is not a unique identifier");
        }

        return _lunchStorage.GetByIngredient(ingredientId) ?? throw new NullListException();
    }

    public LunchDataModel GetLunchByData(string data)
    {
        _logger.LogInformation("Get lunch by data: {data}", data);
        if (string.IsNullOrWhiteSpace(data))
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (Guid.TryParse(data, out _))
        {
            return _lunchStorage.GetElementById(data) ?? throw new ElementNotFoundException(data);
        }

        return _lunchStorage.GetElementByName(data) ?? throw new ElementNotFoundException(data);
    }

    public void InsertLunch(LunchDataModel lunchDataModel)
    {
        _logger.LogInformation("Insert lunch: {json}", JsonSerializer.Serialize(lunchDataModel));
        ArgumentNullException.ThrowIfNull(lunchDataModel);
        lunchDataModel.Validate();

        // Проверка на уникальность названия
        var existing = _lunchStorage.GetElementByName(lunchDataModel.Name);
        if (existing != null)
        {
            throw new ElementExistsException("Name", lunchDataModel.Name);
        }

        // Проверка существования ингредиентов
        foreach (var ingredient in lunchDataModel.Ingredients)
        {
            var ing = _ingredientStorage.GetElementById(ingredient.IngredientId);
            if (ing == null)
            {
                throw new ElementNotFoundException($"Ingredient with id {ingredient.IngredientId} not found");
            }
        }

        _lunchStorage.AddElement(lunchDataModel);
    }

    public void UpdateLunch(LunchDataModel lunchDataModel)
    {
        _logger.LogInformation("Update lunch: {json}", JsonSerializer.Serialize(lunchDataModel));
        ArgumentNullException.ThrowIfNull(lunchDataModel);
        lunchDataModel.Validate();

        // Проверка существования
        var existing = _lunchStorage.GetElementById(lunchDataModel.Id);
        if (existing == null)
        {
            throw new ElementNotFoundException(lunchDataModel.Id);
        }

        // Проверка на уникальность названия
        var sameName = _lunchStorage.GetElementByName(lunchDataModel.Name);
        if (sameName != null && sameName.Id != lunchDataModel.Id)
        {
            throw new ElementExistsException("Name", lunchDataModel.Name);
        }

        // Проверка существования ингредиентов
        foreach (var ingredient in lunchDataModel.Ingredients)
        {
            var ing = _ingredientStorage.GetElementById(ingredient.IngredientId);
            if (ing == null)
            {
                throw new ElementNotFoundException($"Ingredient with id {ingredient.IngredientId} not found");
            }
        }

        // Если изменилась цена - записываем в историю
        if (existing.BasePrice != lunchDataModel.BasePrice)
        {
            _priceHistoryLogic.RecordPriceChange(
                lunchDataModel.Id,
                existing.BasePrice,
                lunchDataModel.BasePrice,
                "System", // Здесь должен быть текущий пользователь
                "Изменение цены обеда"
            );
        }

        _lunchStorage.UpdateElement(lunchDataModel);
    }

    public void DeleteLunch(string id)
    {
        _logger.LogInformation("Delete lunch by id: {id}", id);
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        var existing = _lunchStorage.GetElementById(id);
        if (existing == null)
        {
            throw new ElementNotFoundException(id);
        }

        _lunchStorage.DeleteElement(id);
    }

    public bool CheckIngredientsAvailability(string lunchId, int quantity)
    {
        _logger.LogInformation("CheckIngredientsAvailability for lunch {lunchId} quantity {quantity}", lunchId, quantity);

        var lunch = _lunchStorage.GetElementById(lunchId);
        if (lunch == null)
        {
            throw new ElementNotFoundException(lunchId);
        }

        foreach (var lunchIngredient in lunch.Ingredients)
        {
            var ingredient = _ingredientStorage.GetElementById(lunchIngredient.IngredientId);
            if (ingredient == null)
            {
                return false;
            }

            var requiredQuantity = lunchIngredient.QuantityRequired * quantity;
            if (ingredient.CurrentStock < requiredQuantity)
            {
                return false;
            }
        }

        return true;
    }
}