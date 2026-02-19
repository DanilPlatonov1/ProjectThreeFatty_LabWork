using ThreeFatMenContracts.DataModels;

namespace ThreeFatMenContracts.StoragesContracts;

public interface IClientStorageContract
{
    List<ClientDataModel> GetList();
    ClientDataModel? GetElementById(string id);
    ClientDataModel? GetElementByPhoneNumber(string phoneNumber);
    ClientDataModel? GetElementByFullName(string fullName);
    void AddElement(ClientDataModel clientDataModel);
    void UpdateElement(ClientDataModel clientDataModel);
    void DeleteElement(string id);
}