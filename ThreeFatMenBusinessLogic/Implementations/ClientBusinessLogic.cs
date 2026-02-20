using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;
using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.StoragesContracts;


namespace ThreeFatMenBusinessLogic.Implementations;

public class ClientBusinessLogic : IClientBusinessLogicContract
{
    private readonly ILogger _logger;
    private readonly IClientStorageContract _clientStorage;

    public ClientBusinessLogic(IClientStorageContract clientStorage, ILogger<ClientBusinessLogic> logger)
    {
        _clientStorage = clientStorage;
        _logger = logger;
    }

    public List<ClientDataModel> GetAllClients()
    {
        _logger.LogInformation("GetAllClients");
        var list = _clientStorage.GetList();
        if (list == null)
        {
            throw new NullListException();
        }
        return list;
    }

    public ClientDataModel GetClientByData(string data)
    {
        _logger.LogInformation("Get element by data: {data}", data);

        if (string.IsNullOrWhiteSpace(data))
        {
            throw new ArgumentNullException(nameof(data));
        }

        // Проверка на GUID (идентификатор)
        if (Guid.TryParse(data, out _))
        {
            var client = _clientStorage.GetElementById(data);
            if (client == null)
            {
                throw new ElementNotFoundException(data);
            }
            return client;
        }

        // Проверка на номер телефона
        if (Regex.IsMatch(data, @"^((8|\+7)[\- ]?)?(\(?\d{3}\)?[\- ]?)?[\d\- ]{7,10}$"))
        {
            var client = _clientStorage.GetElementByPhoneNumber(data);
            if (client == null)
            {
                throw new ElementNotFoundException(data);
            }
            return client;
        }

        // Поиск по ФИО
        var clientByName = _clientStorage.GetElementByFullName(data);
        if (clientByName == null)
        {
            throw new ElementNotFoundException(data);
        }
        return clientByName;
    }

    public void InsertClient(ClientDataModel clientDataModel)
    {
        _logger.LogInformation("Insert client: {json}", JsonSerializer.Serialize(clientDataModel));

        ArgumentNullException.ThrowIfNull(clientDataModel);

        // Валидация данных
        clientDataModel.Validate();

        // Проверка на уникальность номера телефона
        var existingByPhone = _clientStorage.GetElementByPhoneNumber(clientDataModel.PhoneNumber);
        if (existingByPhone != null)
        {
            throw new ElementExistsException("PhoneNumber", clientDataModel.PhoneNumber);
        }

        // Проверка на уникальность ФИО (можно сделать необязательной, если в ресторане могут быть однофамильцы)
        var existingByName = _clientStorage.GetElementByFullName(clientDataModel.FullName);
        if (existingByName != null)
        {
            throw new ElementExistsException("FullName", clientDataModel.FullName);
        }

        _clientStorage.AddElement(clientDataModel);
        _logger.LogInformation("Client inserted successfully with id: {id}", clientDataModel.Id);
    }

    public void UpdateClient(ClientDataModel clientDataModel)
    {
        _logger.LogInformation("Update client: {json}", JsonSerializer.Serialize(clientDataModel));

        ArgumentNullException.ThrowIfNull(clientDataModel);

        // Валидация данных
        clientDataModel.Validate();

        // Проверка существования клиента
        var existingClient = _clientStorage.GetElementById(clientDataModel.Id);
        if (existingClient == null)
        {
            throw new ElementNotFoundException(clientDataModel.Id);
        }

        // Проверка на уникальность номера телефона (исключая текущего клиента)
        var existingByPhone = _clientStorage.GetElementByPhoneNumber(clientDataModel.PhoneNumber);
        if (existingByPhone != null && existingByPhone.Id != clientDataModel.Id)
        {
            throw new ElementExistsException("PhoneNumber", clientDataModel.PhoneNumber);
        }

        // Проверка на уникальность ФИО (исключая текущего клиента)
        var existingByName = _clientStorage.GetElementByFullName(clientDataModel.FullName);
        if (existingByName != null && existingByName.Id != clientDataModel.Id)
        {
            throw new ElementExistsException("FullName", clientDataModel.FullName);
        }

        _clientStorage.UpdateElement(clientDataModel);
        _logger.LogInformation("Client updated successfully with id: {id}", clientDataModel.Id);
    }

    public void DeleteClient(string id)
    {
        _logger.LogInformation("Delete client by id: {id}", id);

        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentNullException(nameof(id));
        }

        if (!Guid.TryParse(id, out _))
        {
            throw new ValidationException("Id is not a unique identifier");
        }

        // Проверка существования клиента
        var existingClient = _clientStorage.GetElementById(id);
        if (existingClient == null)
        {
            throw new ElementNotFoundException(id);
        }

        // Проверка, нет ли у клиента активных заказов
        // Этот функционал будет добавлен позже, когда будет готов OrderStorage

        _clientStorage.DeleteElement(id);
        _logger.LogInformation("Client deleted successfully with id: {id}", id);
    }
}