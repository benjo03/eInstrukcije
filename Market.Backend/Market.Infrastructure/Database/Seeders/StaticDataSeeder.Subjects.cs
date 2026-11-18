using Market.Domain.Entities.Subjects;

namespace Market.Infrastructure.Database.Seeders;

// Static seed for Subjects, Categories and SubjectCategories (ids kept from the old eInstrukcije seed).
public partial class StaticDataSeeder
{
    private static void SeedSubjects(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SubjectEntity>().HasData(new List<SubjectEntity>
        {
            new SubjectEntity { Id = 1, Name = "Bosanski jezik", Description = "Gramatika, pisanje i analiza književnih djela", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 2, Name = "Engleski jezik", Description = "Osnovne vještine u govoru, čitanju i pisanju na engleskom jeziku", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 3, Name = "Fizika", Description = "Razumijevanje osnovnih principa fizike u svakodnevnom životu", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 4, Name = "Geografija", Description = "Proučavanje geografskih pojava i zemljopisnih karakteristika svijeta", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 5, Name = "Hemija", Description = "Osnovni koncepti hemijskih reakcija i svojstava materijala", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 6, Name = "Historija", Description = "Učenje o važnim događajima i ličnostima kroz historiju", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 7, Name = "Matematika", Description = "Osnovni koncepti brojeva, operacija i geometrije", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 8, Name = "Priroda i društvo", Description = "Osnovna saznanja o prirodi, društvu i svijetu", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 9, Name = "Likovna kultura", Description = "Razvijanje kreativnosti kroz crtanje, slikanje i izražavanje", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 10, Name = "Muzicka kultura", Description = "Upoznavanje sa osnovama muzike, notama i muzičkim izrazom", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 11, Name = "Tehnička kultura", Description = "Razvijanje tehničkih vještina i praktičnih sposobnosti", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 12, Name = "Njemački jezik", Description = "Osnove njemačkog jezika: govor, čitanje i pisanje", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 13, Name = "Turski jezik", Description = "Osnove turskog jezika: govor, čitanje i pisanje", DifficultyLevel = "osnovna skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 14, Name = "Osnove elektrotehnike", Description = "Napredna fizika, strujni krugovi, sheme", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 15, Name = "Anatomija", Description = "Osnove ljudske građe tijela, kosti, mišići, anatomija nervnog sistema", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 17, Name = "Tehničko crtanje", Description = "Tehničko pismo, kotiranje, tlocrt, nacrt, bokocrt", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 18, Name = "Mikrobiologija", Description = "Osnovni pojmovi u mikrobiologiji, imenovanje preparata, prepoznavanje mikrobioloskih organizama", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 19, Name = "Latinski jezik", Description = "Osnove klasičnog jezika i njegov utjecaj na savremene jezike", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 20, Name = "Njemački jezik", Description = "Napredna gramatika, vokabular i konverzacija", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 21, Name = "Francuski jezik", Description = "Analiza tekstova, napredno pisanje i komunikacija", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 23, Name = "Biologija", Description = "Osnovni koncepti bioloških nauka, ekologija, anatomija i evolucija", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 24, Name = "Fizika", Description = "Istraživanje naprednih principa u fizici i njihovih primjena", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 25, Name = "Hemija", Description = "Napredni koncepti hemije i njihova primjena", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 26, Name = "Informatika", Description = "Razumijevanje računarskih sistema, programiranja i tehnologije", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
            new SubjectEntity { Id = 27, Name = "Matematika", Description = "Napredne tehnike i metode u matematici (trigonometrija, analitička geometrija)", DifficultyLevel = "srednja skola", CreatedAtUtc = DateTime },
        });
    }

    private static void SeedCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CategoryEntity>().HasData(new List<CategoryEntity>
        {
            new CategoryEntity { Id = 1, Name = "Algebra", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 2, Name = "Geometrija", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 3, Name = "Gramatika", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 4, Name = "Pravopis", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 5, Name = "Optika", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 6, Name = "Kinematika", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 7, Name = "Termodinamika", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 8, Name = "Programiranje", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 9, Name = "Baze podataka", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 10, Name = "Web razvoj i dizajn", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 11, Name = "OOP", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 12, Name = "Neuroanatomija", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 13, Name = "Kosti", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 14, Name = "Kotiranje", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 15, Name = "Tehničko pismo", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 16, Name = "Nacrtna geometrija", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 17, Name = "Trigonometrija", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 18, Name = "Genetika", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 19, Name = "Deklinacije i komparacije pridjeva", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 20, Name = "Latinske poslovice", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 21, Name = "Ohmov zakon i Kirhofova pravila", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 22, Name = "Strujni krugovi", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 23, Name = "Hemijske jednačine", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 24, Name = "Hemijske veze", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 25, Name = "Organska hemija", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 26, Name = "Brojni sistemi", CreatedAtUtc = DateTime },
            new CategoryEntity { Id = 27, Name = "Konverzacija", CreatedAtUtc = DateTime },
        });
    }

    private static void SeedSubjectCategories(ModelBuilder modelBuilder)
    {
        // The old table had a composite key; the new join rows get Ids 1..N in the old file order.
        modelBuilder.Entity<SubjectCategoryEntity>().HasData(new List<SubjectCategoryEntity>
        {
            new SubjectCategoryEntity { Id = 1, SubjectId = 1, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 2, SubjectId = 1, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 3, SubjectId = 2, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 4, SubjectId = 2, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 5, SubjectId = 2, CategoryId = 27, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 6, SubjectId = 3, CategoryId = 5, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 7, SubjectId = 3, CategoryId = 6, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 8, SubjectId = 3, CategoryId = 7, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 9, SubjectId = 3, CategoryId = 22, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 10, SubjectId = 5, CategoryId = 23, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 11, SubjectId = 5, CategoryId = 24, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 12, SubjectId = 5, CategoryId = 25, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 13, SubjectId = 7, CategoryId = 1, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 14, SubjectId = 7, CategoryId = 2, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 15, SubjectId = 12, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 16, SubjectId = 12, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 17, SubjectId = 12, CategoryId = 27, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 18, SubjectId = 13, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 19, SubjectId = 13, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 20, SubjectId = 13, CategoryId = 27, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 21, SubjectId = 14, CategoryId = 21, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 22, SubjectId = 14, CategoryId = 22, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 23, SubjectId = 15, CategoryId = 12, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 24, SubjectId = 15, CategoryId = 13, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 25, SubjectId = 17, CategoryId = 14, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 26, SubjectId = 17, CategoryId = 15, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 27, SubjectId = 17, CategoryId = 16, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 28, SubjectId = 19, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 29, SubjectId = 19, CategoryId = 19, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 30, SubjectId = 19, CategoryId = 20, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 31, SubjectId = 20, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 32, SubjectId = 20, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 33, SubjectId = 20, CategoryId = 27, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 34, SubjectId = 21, CategoryId = 3, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 35, SubjectId = 21, CategoryId = 4, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 36, SubjectId = 21, CategoryId = 27, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 37, SubjectId = 24, CategoryId = 5, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 38, SubjectId = 24, CategoryId = 6, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 39, SubjectId = 24, CategoryId = 7, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 40, SubjectId = 24, CategoryId = 21, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 41, SubjectId = 24, CategoryId = 22, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 42, SubjectId = 25, CategoryId = 23, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 43, SubjectId = 25, CategoryId = 24, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 44, SubjectId = 25, CategoryId = 25, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 45, SubjectId = 26, CategoryId = 8, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 46, SubjectId = 26, CategoryId = 9, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 47, SubjectId = 26, CategoryId = 10, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 48, SubjectId = 26, CategoryId = 11, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 49, SubjectId = 26, CategoryId = 26, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 50, SubjectId = 27, CategoryId = 1, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 51, SubjectId = 27, CategoryId = 2, CreatedAtUtc = DateTime },
            new SubjectCategoryEntity { Id = 52, SubjectId = 27, CategoryId = 17, CreatedAtUtc = DateTime },
        });
    }
}
