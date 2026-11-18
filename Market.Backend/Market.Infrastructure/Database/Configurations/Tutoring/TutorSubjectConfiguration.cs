using Market.Domain.Entities.Tutoring;

namespace Market.Infrastructure.Database.Configurations.Tutoring;

public class TutorSubjectConfiguration : IEntityTypeConfiguration<TutorSubjectEntity>
{
    public void Configure(EntityTypeBuilder<TutorSubjectEntity> builder)
    {
        builder.ToTable("TutorSubjects");

        builder
            .HasOne(x => x.Tutor)
            .WithMany(x => x.TutorSubjects)
            .HasForeignKey(x => x.TutorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Subject)
            .WithMany(x => x.TutorSubjects)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // SQL Server treats NULL as one value in a unique index, so a second "whole subject" row is rejected too.
        builder
            .HasIndex(x => new { x.TutorId, x.SubjectId, x.CategoryId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(x => x.SubjectId);
    }
}
