using Market.Domain.Entities.Scheduling;

namespace Market.Infrastructure.Database.Configurations.Scheduling;

public class LessonConfiguration : IEntityTypeConfiguration<LessonEntity>
{
    public void Configure(EntityTypeBuilder<LessonEntity> builder)
    {
        builder.ToTable("Lessons");

        // Enums are stored as int (EF default): Status 0..3, Mode 0/1.
        // StartTime / EndTime are wall-clock datetime2 values (D17).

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

        builder
            .HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Overlap checks and calendar ranges filter by person and time.
        builder.HasIndex(x => new { x.TutorId, x.StartTime });
        builder.HasIndex(x => new { x.StudentId, x.StartTime });
        builder.HasIndex(x => x.SubjectId);
    }
}
