namespace EnumsDisplayValue;

public enum SupplementType
{
    [DisplayValue(typeof(SupplementsTypes), nameof(SupplementsTypes.Tonner))]
    Tonner = 1,
    [DisplayValue(typeof(SupplementsTypes), nameof(SupplementsTypes.ImageDrum))]
    ImageDrum = 2
}