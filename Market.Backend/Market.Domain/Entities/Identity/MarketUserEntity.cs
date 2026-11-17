// MarketUserEntity.cs
using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Lookups;

namespace Market.Domain.Entities.Identity;

public sealed class MarketUserEntity : BaseEntity
{
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Gender { get; set; }

    /// <summary>
    /// Relative URL of the profile image (never a full host URL).
    /// </summary>
    public string? ProfileImageUrl { get; set; }

    public int? CityId { get; set; }
    public CityEntity? City { get; set; }

    // Roles (exactly one is expected to be true)
    public bool IsAdmin { get; set; }
    public bool IsTutor { get; set; }
    public bool IsStudent { get; set; }

    public int TokenVersion { get; set; } = 0;// For global revocation
    public bool IsEnabled { get; set; }
    public ICollection<RefreshTokenEntity> RefreshTokens { get; private set; } = new List<RefreshTokenEntity>();

    // Many-to-many: User's favorite products
    public ICollection<UserProductFavoriteEntity> FavoriteProducts { get; private set; } = new List<UserProductFavoriteEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int UsernameMaxLength = 50;
        public const int EmailMaxLength = 200;
        public const int PhoneNumberMaxLength = 30;
        public const int GenderMaxLength = 20;
        public const int ProfileImageUrlMaxLength = 500;
    }
}
