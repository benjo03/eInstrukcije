using Market.Domain.Entities.Tutoring;

namespace Market.Infrastructure.Database.Configurations.Tutoring;

/// <summary>Entity only (D8). Surrogate Id because soft delete needs it; unique pair among non-deleted rows.</summary>
public class StudentSubjectConfiguration : IEntityTypeConfiguration<StudentSubjectEntity>
{
    public void Configure(EntityTypeBuilder<StudentSubjectEntity> builder)
    {
        builder.ToTable("StudentSubjects");

        builder
            .HasOne(x => x.Student)
            .WithMany(x => x.StudentSubjects)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(x => new { x.StudentId, x.SubjectId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.SubjectId);
    }
}
