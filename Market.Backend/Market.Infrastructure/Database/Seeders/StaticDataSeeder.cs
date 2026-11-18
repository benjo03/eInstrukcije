using Market.Domain.Entities.Lookups;

namespace Market.Infrastructure.Database.Seeders;

public partial class StaticDataSeeder
{
    private static DateTime DateTime { get; set; } = new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local);

    public static void Seed(ModelBuilder modelBuilder)
    {
        // Static data is added in the migration
        // if it does not exist in the DB at the time of creating the migration
        // example of static data: roles
        SeedProductCategories(modelBuilder);
        SeedCities(modelBuilder);
        SeedSubjects(modelBuilder);
        SeedCategories(modelBuilder);
        SeedSubjectCategories(modelBuilder);
    }

    private static void SeedCities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CityEntity>().HasData(new List<CityEntity>
        {
            new CityEntity { Id = 1, Name = "Sarajevo", PostalCode = "71000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 2, Name = "Tuzla", PostalCode = "75000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 3, Name = "Zenica", PostalCode = "72000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 4, Name = "Mostar", PostalCode = "88000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 5, Name = "Bijeljina", PostalCode = "76300", CreatedAtUtc = DateTime },
            new CityEntity { Id = 6, Name = "Brčko", PostalCode = "76100", CreatedAtUtc = DateTime },
            new CityEntity { Id = 7, Name = "Livno", PostalCode = "80200", CreatedAtUtc = DateTime },
            new CityEntity { Id = 8, Name = "Doboj", PostalCode = "74000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 9, Name = "Travnik", PostalCode = "72290", CreatedAtUtc = DateTime },
            new CityEntity { Id = 10, Name = "Bihać", PostalCode = "77000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 11, Name = "Goražde", PostalCode = "73000", CreatedAtUtc = DateTime },
            new CityEntity { Id = 12, Name = "Prijedor", PostalCode = "79101", CreatedAtUtc = DateTime },
            new CityEntity { Id = 13, Name = "Banja Luka", PostalCode = "78000", CreatedAtUtc = DateTime },
        });
    }

    private static void SeedProductCategories(ModelBuilder modelBuilder)
    {
        // todo: user roles

        //modelBuilder.Entity<UserRoles>().HasData(new List<UserRoleEntity>
        //{
        //    new UserRoleEntity{
        //        Id = 1,
        //        Name = "Admin",
        //        CreatedAt = dateTime,
        //        ModifiedAt = null,
        //    },
        //    new UserRoleEntity{
        //        Id = 2,
        //        Name = "Employee",
        //        CreatedAt = dateTime,
        //        ModifiedAt = null,
        //    },
        //});
    }
}