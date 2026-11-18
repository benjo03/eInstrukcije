using Market.Domain.Entities.Subjects;

namespace Market.Infrastructure.Database.Configurations.Subjects;

public class CategoryConfiguration : IEntityTypeConfiguration<CategoryEntity>
{
    public void Configure(EntityTypeBuilder<CategoryEntity> builder)
    {
        builder
            .ToTable("Categories");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(CategoryEntity.Constraints.NameMaxLength);

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
