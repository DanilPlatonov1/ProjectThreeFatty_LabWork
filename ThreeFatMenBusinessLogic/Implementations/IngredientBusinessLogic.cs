using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;

namespace ThreeFatMenBusinessLogic.Implementations;

public class IngredientBusinessLogic : IIngredientBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IIngredientStorageContract _ingredientStorage;

    public IngredientBusinessLogic(IIngredientStorageContract ingredientStorage, ILogger<IngredientBusinessLogic> logger)
    {
        _ingredientStorage = ingredientStorage;
        _logger = logger;
    }

    public List<IngredientDataModel> GetAllIngredients()
    {
        _logger.LogInformation("GetAllIngredients");
        return _ingredientStorage.GetList() ?? throw new NullListException();
    }

    public List<IngredientDataModel> GetLowStockIngredients(decimal threshold)
    {
        _logger.LogInformation("GetLowStockIngredients with threshold: {threshold}", threshold);
        return _ingredientStorage.GetLowStockList(threshold) ?? throw new NullListException();
    }

    public IngredientDataModel GetIngredientByData(string data)
    {
        _logger.LogInformation("Get ingredient by data: {data}", data);
        if (string.IsNullOrWhiteSpace(data))
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (Guid.TryParse(data, out _))
        {
            return _ingredientStorage.GetElementById(data) ?? throw new ElementNotFoundException(data);
        }

        return _ingredientStorage.GetElementByName(data) ?? throw new ElementNotFoundException(data);
    }

    public void InsertIngredient(IngredientDataModel ingredientDataModel)
    {
        _logger.LogInformation("Insert ingredient: {json}", JsonSerializer.Serialize(ingredientDataModel));
        ArgumentNullException.ThrowIfNull(ingredientDataModel);
        ingredientDataModel.Validate();

        // Проверка на уникальность имени
        var existing = _ingredientStorage.GetElementByName(ingredientDataModel.Name);
        if (existing != null && existing.Id != ingredientDataModel.Id)
        {
            throw new ElementExistsException("Name", ingredientDataModel.Name);
        }

        _ingredientStorage.AddElement(ingredientDataModel);
    }

    public void UpdateIngredient(IngredientDataModel ingredientDataModel)
    {
        _logger.LogInformation("Update ingredient: {json}", JsonSerializer.Serialize(ingredientDataModel));
        ArgumentNullException.ThrowIfNull(ingredientDataModel);
        ingredientDataModel.Validate();

        // Проверка существования
        var existing = _ingredientStorage.GetElementById(ingredientDataModel.Id);
        if (existing == null)
        {
            throw new ElementNotFoundException(ingredientDataModel.Id);
        }

        // Проверка на уникальность имени
        var sameName = _ingredientStorage.GetElementByName(ingredientDataModel.Name);
        if (sameName != null && sameName.Id != ingredientDataModel.Id)
        {
            throw new ElementExistsException("Name", ingredientDataModel.Name);
        }

        _ingredientStorage.UpdateElement(ingredientDataModel);
    }

    public void DeleteIngredient(string id)
    {
        _logger.LogInformation("Delete ingredient by id: {id}", id);
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        var existing = _ingredientStorage.GetElementById(id);
        if (existing == null)
        {
            throw new ElementNotFoundException(id);
        }

        _ingredientStorage.DeleteElement(id);
    }
}