using ThreeFatMenContracts.Exceptions;
using ThreeFatMenContracts.Extensions;
using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenContracts.DataModels;

public class LunchPriceHistoryDataModel : IValidation
{
    public string Id { get; private set; }
    public string LunchId { get; private set; }
    public decimal OldPrice { get; private set; }
    public decimal NewPrice { get; private set; }
    public DateTime ChangeDate { get; private set; }
    public string ChangedBy { get; private set; }
    public string Reason { get; private set; }

    public LunchPriceHistoryDataModel(
        string id,
        string lunchId,
        decimal oldPrice,
        decimal newPrice,
        DateTime changeDate,
        string changedBy,
        string reason = "")
    {
        Id = id;
        LunchId = lunchId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
        ChangeDate = changeDate;
        ChangedBy = changedBy;
        Reason = reason;
    }

    public void Validate()
    {
        if (Id.IsEmpty())
            throw new ValidationException("Поле Id не может быть пустым");

        if (!Id.IsGuid())
            throw new ValidationException("Значение в поле Id не является GUID");

        if (LunchId.IsEmpty())
            throw new ValidationException("Поле LunchId не может быть пустым");

        if (!LunchId.IsGuid())
            throw new ValidationException("Значение в поле LunchId не является GUID");

        if (OldPrice <= 0)
            throw new ValidationException("Старая цена должна быть положительной");

        if (NewPrice <= 0)
            throw new ValidationException("Новая цена должна быть положительной");

        if (ChangeDate > DateTime.Now)
            throw new ValidationException("Дата изменения не может быть в будущем");

        if (ChangedBy.IsEmpty())
            throw new ValidationException("Поле ChangedBy не может быть пустым");
    }
}