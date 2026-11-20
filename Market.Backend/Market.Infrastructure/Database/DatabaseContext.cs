using Market.Application.Abstractions;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Scheduling;
using Market.Domain.Entities.Lookups;
using Market.Domain.Entities.Subjects;
using Market.Domain.Entities.Tutoring;

namespace Market.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<MarketUserEntity> Users => Set<MarketUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();
    public DbSet<CityEntity> Cities => Set<CityEntity>();
    public DbSet<SubjectEntity> Subjects => Set<SubjectEntity>();
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<SubjectCategoryEntity> SubjectCategories => Set<SubjectCategoryEntity>();

    public DbSet<TutorEntity> Tutors => Set<TutorEntity>();
    public DbSet<TutorSubjectEntity> TutorSubjects => Set<TutorSubjectEntity>();
    public DbSet<StudentEntity> Students => Set<StudentEntity>();
    public DbSet<StudentSubjectEntity> StudentSubjects => Set<StudentSubjectEntity>();
    public DbSet<LessonEntity> Lessons => Set<LessonEntity>();
    public DbSet<AttendanceEntity> Attendances => Set<AttendanceEntity>();
    public DbSet<ReservationEntity> Reservations => Set<ReservationEntity>();
    public DbSet<ReviewEntity> Reviews => Set<ReviewEntity>();
    public DbSet<Market.Domain.Entities.Payments.ReservationPaymentEntity> ReservationPayments => Set<Market.Domain.Entities.Payments.ReservationPaymentEntity>();

    public DbSet<Market.Domain.Entities.Chat.MessageEntity> Messages => Set<Market.Domain.Entities.Chat.MessageEntity>();

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}