namespace ThreeFatMenContracts.Enums;

[Flags]
public enum DiscountType
{
    None = 0,
    MonthlyLoyalty = 1,
    SpecialOffer = 2,
    Birthday = 4,
    Corporate = 8
}