using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Lookups;
using Market.Domain.Entities.Subjects;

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
    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}