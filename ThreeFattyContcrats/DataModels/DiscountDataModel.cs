using ThreeFatMenContracts.Enums;
using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class DiscountDataModel : IValidation
{
    public string Id { get; private set; }
    public string ClientId { get; private set; }
    public DiscountType Type { get; private set; }
    public decimal Percent { get; private set; }
    public DateTime ValidFrom { get; private set; }
    public DateTime ValidTo { get; private set; }
    public bool IsApplied { get; private set; }

    public DiscountDataModel(string id, string clientId, DiscountType type,
                            decimal percent, DateTime validFrom, DateTime validTo,
                            bool isApplied)
    {
        Id = id;
        ClientId = clientId;
        Type = type;
        Percent = percent;
        ValidFrom = validFrom;
        ValidTo = validTo;
        IsApplied = isApplied;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");
        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");
        if (ClientId.IsEmpty())
            throw new ValidationException("Поле ClientId не может быть пустым");
        if (!ClientId.IsGuid())
            throw new ValidationException("Значение в поле ClientId не является GUID");

        // Изменено: проверка для флагового перечисления
        if (Type == DiscountType.None)
            throw new ValidationException("Должен быть указан хотя бы один тип скидки");

        if (Percent <= 0 || Percent > 100)
            throw new ValidationException("Процент скидки должен быть в диапазоне от 0 до 100");
        if (ValidFrom >= ValidTo)
            throw new ValidationException("Дата начала действия скидки должна быть раньше даты окончания");
    }

    // Добавлен вспомогательный метод для проверки наличия конкретного типа скидки
    public bool HasDiscountType(DiscountType discountType)
    {
        return Type.HasFlag(discountType);
    }

    // Добавлен метод для получения списка активных скидок
    public List<DiscountType> GetActiveDiscountTypes()
    {
        var result = new List<DiscountType>();
        foreach (DiscountType discountType in Enum.GetValues(typeof(DiscountType)))
        {
            if (discountType != DiscountType.None && Type.HasFlag(discountType))
            {
                result.Add(discountType);
            }
        }
        return result;
    }
}