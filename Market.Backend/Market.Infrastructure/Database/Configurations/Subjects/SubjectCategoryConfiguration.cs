using Market.Domain.Entities.Subjects;

namespace Market.Infrastructure.Database.Configurations.Subjects;

public class SubjectCategoryConfiguration : IEntityTypeConfiguration<SubjectCategoryEntity>
{
    public void Configure(EntityTypeBuilder<SubjectCategoryEntity> builder)
    {
        builder
            .ToTable("SubjectCategories");

        builder
            .HasOne(x => x.Subject)
            .WithMany(x => x.SubjectCategories)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Category)
            .WithMany(x => x.SubjectCategories)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.SubjectId, x.CategoryId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
