using Market.Domain.Entities.Scheduling;

namespace Market.Infrastructure.Database.Configurations.Scheduling;

/// <summary>Entity only (D8). Surrogate Id because soft delete needs it; unique pair among non-deleted rows.</summary>
public class AttendanceConfiguration : IEntityTypeConfiguration<AttendanceEntity>
{
    public void Configure(EntityTypeBuilder<AttendanceEntity> builder)
    {
        builder.ToTable("Attendances");

        builder
            .HasOne(x => x.Lesson)
            .WithMany(x => x.Attendances)
            .HasForeignKey(x => x.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.LessonId, x.StudentId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.StudentId);
    }
}
