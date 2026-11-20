using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Scheduling;
using Market.Domain.Entities.Lookups;
using Market.Domain.Entities.Subjects;
using Market.Domain.Entities.Tutoring;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<CityEntity> Cities { get; }
    DbSet<SubjectEntity> Subjects { get; }
    DbSet<CategoryEntity> Categories { get; }
    DbSet<SubjectCategoryEntity> SubjectCategories { get; }
    DbSet<TutorEntity> Tutors { get; }
    DbSet<TutorSubjectEntity> TutorSubjects { get; }
    DbSet<StudentEntity> Students { get; }
    DbSet<StudentSubjectEntity> StudentSubjects { get; }
    DbSet<LessonEntity> Lessons { get; }
    DbSet<AttendanceEntity> Attendances { get; }
    DbSet<ReservationEntity> Reservations { get; }
    DbSet<ReviewEntity> Reviews { get; }
    DbSet<Market.Domain.Entities.Payments.ReservationPaymentEntity> ReservationPayments { get; }
    DbSet<Market.Domain.Entities.Chat.MessageEntity> Messages { get; }
    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}