using Market.Domain.Entities.Tutoring;

namespace Market.Infrastructure.Database.Configurations.Tutoring;

public class TutorConfiguration : IEntityTypeConfiguration<TutorEntity>
{
    public void Configure(EntityTypeBuilder<TutorEntity> builder)
    {
        builder.ToTable("Tutors");

        builder.Property(x => x.Qualifications).IsRequired().HasMaxLength(TutorEntity.Constraints.QualificationsMaxLength);
        builder.Property(x => x.Availability).IsRequired().HasMaxLength(TutorEntity.Constraints.AvailabilityMaxLength);
        builder.Property(x => x.Policy).IsRequired().HasMaxLength(TutorEntity.Constraints.PolicyMaxLength);
        builder.Property(x => x.HourlyRate).HasPrecision(10, 2);

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
