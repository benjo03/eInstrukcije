using Market.Domain.Entities.Scheduling;

namespace Market.Infrastructure.Database.Configurations.Scheduling;

public class ReservationConfiguration : IEntityTypeConfiguration<ReservationEntity>
{
    public void Configure(EntityTypeBuilder<ReservationEntity> builder)
    {
        builder.ToTable("Reservations");

        // Status is stored as int (EF default): Pending 0, Approved 1, Paid 2, Rejected 3, Cancelled 4.

        builder
            .HasOne(x => x.Lesson)
            .WithOne(x => x.Reservation)
            .HasForeignKey<ReservationEntity>(x => x.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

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

        // One reservation per lesson among the non-deleted rows (soft delete keeps old rows).
        builder
            .HasIndex(x => x.LessonId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => new { x.TutorId, x.Status });
        builder.HasIndex(x => new { x.StudentId, x.Status });
    }
}
