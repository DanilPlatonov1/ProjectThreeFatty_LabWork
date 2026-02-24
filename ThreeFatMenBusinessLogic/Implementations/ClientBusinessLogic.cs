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

        if (Guid.TryParse(data, out _))
        {
            var client = _clientStorage.GetElementById(data);
            if (client == null)
            {
                throw new ElementNotFoundException(data);
            }
            return client;
        }

        if (Regex.IsMatch(data, @"^((8|\+7)[\- ]?)?(\(?\d{3}\)?[\- ]?)?[\d\- ]{7,10}$"))
        {
            var client = _clientStorage.GetElementByPhoneNumber(data);
            if (client == null)
            {
                throw new ElementNotFoundException(data);
            }
            return client;
        }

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

        clientDataModel.Validate();

        var existingByPhone = _clientStorage.GetElementByPhoneNumber(clientDataModel.PhoneNumber);
        if (existingByPhone != null)
        {
            throw new ElementExistsException("PhoneNumber", clientDataModel.PhoneNumber);
        }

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

        clientDataModel.Validate();

        var existingClient = _clientStorage.GetElementById(clientDataModel.Id);
        if (existingClient == null)
        {
            throw new ElementNotFoundException(clientDataModel.Id);
        }

        var existingByPhone = _clientStorage.GetElementByPhoneNumber(clientDataModel.PhoneNumber);
        if (existingByPhone != null && existingByPhone.Id != clientDataModel.Id)
        {
            throw new ElementExistsException("PhoneNumber", clientDataModel.PhoneNumber);
        }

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

        var existingClient = _clientStorage.GetElementById(id);
        if (existingClient == null)
        {
            throw new ElementNotFoundException(id);
        }

        _clientStorage.DeleteElement(id);
        _logger.LogInformation("Client deleted successfully with id: {id}", id);
    }
}