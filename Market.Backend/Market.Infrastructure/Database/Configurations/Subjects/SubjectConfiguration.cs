using Market.Domain.Entities.Subjects;

namespace Market.Infrastructure.Database.Configurations.Subjects;

public class SubjectConfiguration : IEntityTypeConfiguration<SubjectEntity>
{
    public void Configure(EntityTypeBuilder<SubjectEntity> builder)
    {
        builder
            .ToTable("Subjects");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(SubjectEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.Description)
            .HasMaxLength(SubjectEntity.Constraints.DescriptionMaxLength);

        builder
            .Property(x => x.DifficultyLevel)
            .IsRequired()
            .HasMaxLength(SubjectEntity.Constraints.DifficultyLevelMaxLength);

        builder
            .HasIndex(x => new { x.Name, x.DifficultyLevel })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
