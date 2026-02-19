using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.BusinessLogicsContracts;

public interface IClientBusinessLogicContract
{
    List<ClientDataModel> GetAllClients();
    ClientDataModel GetClientByData(string data);
    void InsertClient(ClientDataModel clientDataModel);
    void UpdateClient(ClientDataModel clientDataModel);
    void DeleteClient(string id);
}