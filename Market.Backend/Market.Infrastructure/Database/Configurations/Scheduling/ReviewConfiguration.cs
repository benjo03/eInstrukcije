using Market.Domain.Entities.Scheduling;

namespace Market.Infrastructure.Database.Configurations.Scheduling;

/// <summary>Entity only (D8).</summary>
public class ReviewConfiguration : IEntityTypeConfiguration<ReviewEntity>
{
    public void Configure(EntityTypeBuilder<ReviewEntity> builder)
    {
        builder.ToTable("Reviews", t => t.HasCheckConstraint(
            "CK_Reviews_Rating",
            $"[Rating] >= {ReviewEntity.Constraints.MinRating} AND [Rating] <= {ReviewEntity.Constraints.MaxRating}"));

        builder.Property(x => x.Text).HasMaxLength(ReviewEntity.Constraints.TextMaxLength);

        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Tutor)
            .WithMany()
            .HasForeignKey(x => x.TutorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TutorId);
        builder.HasIndex(x => x.StudentId);
    }
}
