using ThreeFatMenContracts.BusinessLogicsContracts;
using ThreeFatMenContracts.DataModels;
using ThreeFatMenContracts.StoragesContracts;
using Microsoft.Extensions.Logging;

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
        return [];
    }

    public ClientDataModel GetClientByData(string data)
    {
        return new("", "", "", 0, 0);
    }

    public void InsertClient(ClientDataModel clientDataModel)
    {
    }

    public void UpdateClient(ClientDataModel clientDataModel)
    {
    }

    public void DeleteClient(string id)
    {
    }
}