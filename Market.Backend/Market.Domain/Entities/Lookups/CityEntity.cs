using Market.Domain.Common;

namespace Market.Domain.Entities.Lookups;

/// <summary>
/// Represents a city (lookup table).
/// </summary>
public class CityEntity : BaseEntity
{
    /// <summary>
    /// Name of the city.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Postal code of the city.
    /// </summary>
    public string PostalCode { get; set; }

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int NameMaxLength = 100;
        public const int PostalCodeMaxLength = 10;
    }
}