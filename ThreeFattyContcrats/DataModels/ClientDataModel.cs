using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;
using System.Text.RegularExpressions;

namespace ThreeFatMenContracts.DataModels;

public class ClientDataModel : IValidation
{
    public string Id { get; private set; }
    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }
    public decimal MonthlyPurchaseTotal { get; private set; }
    public decimal CurrentDiscountPercent { get; private set; }

    public ClientDataModel(string id, string fullName, string phoneNumber,
                           decimal monthlyPurchaseTotal, decimal currentDiscountPercent)
    {
        Id = id;
        FullName = fullName;
        PhoneNumber = phoneNumber;
        MonthlyPurchaseTotal = monthlyPurchaseTotal;
        CurrentDiscountPercent = currentDiscountPercent;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (FullName.IsEmpty())
            throw new ValidationException("Поле FullName не может быть пустым");
        if (PhoneNumber.IsEmpty())
            throw new ValidationException("Поле PhoneNumber не может быть пустым");
        if (!Regex.IsMatch(PhoneNumber, @"^((8|\+7)[\- ]?)?(\(?\d{3}\)?[\- ]?)?[\d\- ]{7,10}$"))
            throw new ValidationException("Поле PhoneNumber не является корректным номером телефона");
        if (MonthlyPurchaseTotal < 0)
            throw new ValidationException("Накопленная сумма покупок не может быть отрицательной");
        if (CurrentDiscountPercent < 0 || CurrentDiscountPercent > 100)
            throw new ValidationException("Процент скидки должен быть в диапазоне от 0 до 100");
    }
}