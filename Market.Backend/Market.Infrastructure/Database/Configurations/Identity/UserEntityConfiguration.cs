namespace Market.Infrastructure.Database.Configurations.Identity;

public sealed class UserEntityConfiguration : IEntityTypeConfiguration<MarketUserEntity>
{
    public void Configure(EntityTypeBuilder<MarketUserEntity> b)
    {
        // Exactly one role per user (Admin, Tutor or Student); also enforced by the register handlers and the seeders.
        b.ToTable("Users", t => t.HasCheckConstraint(
            "CK_Users_ExactlyOneRole",
            "(CAST([IsAdmin] AS int) + CAST([IsTutor] AS int) + CAST([IsStudent] AS int)) = 1"));

        b.HasKey(x => x.Id);

        b.Property(x => x.Firstname)
            .IsRequired()
            .HasMaxLength(MarketUserEntity.Constraints.NameMaxLength);

        b.Property(x => x.Lastname)
            .IsRequired()
            .HasMaxLength(MarketUserEntity.Constraints.NameMaxLength);

        b.HasIndex(x => x.Email)
            .IsUnique();

        b.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(MarketUserEntity.Constraints.EmailMaxLength);

        b.HasIndex(x => x.Username)
            .IsUnique();

        b.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(MarketUserEntity.Constraints.UsernameMaxLength);

        b.Property(x => x.PhoneNumber)
            .HasMaxLength(MarketUserEntity.Constraints.PhoneNumberMaxLength);

        b.Property(x => x.Gender)
            .HasMaxLength(MarketUserEntity.Constraints.GenderMaxLength);

        b.Property(x => x.ProfileImageUrl)
            .HasMaxLength(MarketUserEntity.Constraints.ProfileImageUrlMaxLength);

        b.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Property(x => x.PasswordHash)
            .IsRequired();

        // Roles
        b.Property(x => x.IsAdmin)
            .HasDefaultValue(false);

        b.Property(x => x.IsTutor)
            .HasDefaultValue(false);

        b.Property(x => x.IsStudent)
            .HasDefaultValue(false);

        b.Property(x => x.TokenVersion)
            .HasDefaultValue(0);

        b.Property(x => x.IsEnabled)
            .HasDefaultValue(true);

        // Navigation
        b.HasMany(x => x.RefreshTokens)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);
    }
}