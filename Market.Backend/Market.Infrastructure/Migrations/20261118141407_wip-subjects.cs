using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class wipsubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DifficultyLevel = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubjectCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubjectCategories_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAtUtc", "IsDeleted", "ModifiedAtUtc", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Algebra" },
                    { 2, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Geometrija" },
                    { 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Gramatika" },
                    { 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Pravopis" },
                    { 5, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Optika" },
                    { 6, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Kinematika" },
                    { 7, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Termodinamika" },
                    { 8, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Programiranje" },
                    { 9, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Baze podataka" },
                    { 10, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Web razvoj i dizajn" },
                    { 11, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "OOP" },
                    { 12, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Neuroanatomija" },
                    { 13, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Kosti" },
                    { 14, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Kotiranje" },
                    { 15, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Tehničko pismo" },
                    { 16, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Nacrtna geometrija" },
                    { 17, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Trigonometrija" },
                    { 18, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Genetika" },
                    { 19, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Deklinacije i komparacije pridjeva" },
                    { 20, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Latinske poslovice" },
                    { 21, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Ohmov zakon i Kirhofova pravila" },
                    { 22, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Strujni krugovi" },
                    { 23, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Hemijske jednačine" },
                    { 24, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Hemijske veze" },
                    { 25, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Organska hemija" },
                    { 26, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Brojni sistemi" },
                    { 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Konverzacija" }
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "CreatedAtUtc", "Description", "DifficultyLevel", "IsDeleted", "ModifiedAtUtc", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Gramatika, pisanje i analiza književnih djela", "osnovna skola", false, null, "Bosanski jezik" },
                    { 2, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovne vještine u govoru, čitanju i pisanju na engleskom jeziku", "osnovna skola", false, null, "Engleski jezik" },
                    { 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Razumijevanje osnovnih principa fizike u svakodnevnom životu", "osnovna skola", false, null, "Fizika" },
                    { 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Proučavanje geografskih pojava i zemljopisnih karakteristika svijeta", "osnovna skola", false, null, "Geografija" },
                    { 5, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovni koncepti hemijskih reakcija i svojstava materijala", "osnovna skola", false, null, "Hemija" },
                    { 6, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Učenje o važnim događajima i ličnostima kroz historiju", "osnovna skola", false, null, "Historija" },
                    { 7, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovni koncepti brojeva, operacija i geometrije", "osnovna skola", false, null, "Matematika" },
                    { 8, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovna saznanja o prirodi, društvu i svijetu", "osnovna skola", false, null, "Priroda i društvo" },
                    { 9, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Razvijanje kreativnosti kroz crtanje, slikanje i izražavanje", "osnovna skola", false, null, "Likovna kultura" },
                    { 10, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Upoznavanje sa osnovama muzike, notama i muzičkim izrazom", "osnovna skola", false, null, "Muzicka kultura" },
                    { 11, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Razvijanje tehničkih vještina i praktičnih sposobnosti", "osnovna skola", false, null, "Tehnička kultura" },
                    { 12, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnove njemačkog jezika: govor, čitanje i pisanje", "osnovna skola", false, null, "Njemački jezik" },
                    { 13, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnove turskog jezika: govor, čitanje i pisanje", "osnovna skola", false, null, "Turski jezik" },
                    { 14, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Napredna fizika, strujni krugovi, sheme", "srednja skola", false, null, "Osnove elektrotehnike" },
                    { 15, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnove ljudske građe tijela, kosti, mišići, anatomija nervnog sistema", "srednja skola", false, null, "Anatomija" },
                    { 17, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Tehničko pismo, kotiranje, tlocrt, nacrt, bokocrt", "srednja skola", false, null, "Tehničko crtanje" },
                    { 18, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovni pojmovi u mikrobiologiji, imenovanje preparata, prepoznavanje mikrobioloskih organizama", "srednja skola", false, null, "Mikrobiologija" },
                    { 19, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnove klasičnog jezika i njegov utjecaj na savremene jezike", "srednja skola", false, null, "Latinski jezik" },
                    { 20, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Napredna gramatika, vokabular i konverzacija", "srednja skola", false, null, "Njemački jezik" },
                    { 21, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Analiza tekstova, napredno pisanje i komunikacija", "srednja skola", false, null, "Francuski jezik" },
                    { 23, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Osnovni koncepti bioloških nauka, ekologija, anatomija i evolucija", "srednja skola", false, null, "Biologija" },
                    { 24, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Istraživanje naprednih principa u fizici i njihovih primjena", "srednja skola", false, null, "Fizika" },
                    { 25, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Napredni koncepti hemije i njihova primjena", "srednja skola", false, null, "Hemija" },
                    { 26, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Razumijevanje računarskih sistema, programiranja i tehnologije", "srednja skola", false, null, "Informatika" },
                    { 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), "Napredne tehnike i metode u matematici (trigonometrija, analitička geometrija)", "srednja skola", false, null, "Matematika" }
                });

            migrationBuilder.InsertData(
                table: "SubjectCategories",
                columns: new[] { "Id", "CategoryId", "CreatedAtUtc", "IsDeleted", "ModifiedAtUtc", "SubjectId" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 1 },
                    { 2, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 1 },
                    { 3, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 2 },
                    { 4, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 2 },
                    { 5, 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 2 },
                    { 6, 5, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 3 },
                    { 7, 6, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 3 },
                    { 8, 7, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 3 },
                    { 9, 22, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 3 },
                    { 10, 23, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 5 },
                    { 11, 24, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 5 },
                    { 12, 25, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 5 },
                    { 13, 1, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 7 },
                    { 14, 2, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 7 },
                    { 15, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 12 },
                    { 16, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 12 },
                    { 17, 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 12 },
                    { 18, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 13 },
                    { 19, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 13 },
                    { 20, 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 13 },
                    { 21, 21, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 14 },
                    { 22, 22, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 14 },
                    { 23, 12, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 15 },
                    { 24, 13, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 15 },
                    { 25, 14, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 17 },
                    { 26, 15, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 17 },
                    { 27, 16, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 17 },
                    { 28, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 19 },
                    { 29, 19, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 19 },
                    { 30, 20, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 19 },
                    { 31, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 20 },
                    { 32, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 20 },
                    { 33, 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 20 },
                    { 34, 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 21 },
                    { 35, 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 21 },
                    { 36, 27, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 21 },
                    { 37, 5, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 24 },
                    { 38, 6, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 24 },
                    { 39, 7, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 24 },
                    { 40, 21, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 24 },
                    { 41, 22, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 24 },
                    { 42, 23, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 25 },
                    { 43, 24, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 25 },
                    { 44, 25, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 25 },
                    { 45, 8, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 26 },
                    { 46, 9, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 26 },
                    { 47, 10, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 26 },
                    { 48, 11, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 26 },
                    { 49, 26, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 26 },
                    { 50, 1, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 27 },
                    { 51, 2, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 27 },
                    { 52, 17, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, 27 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectCategories_CategoryId",
                table: "SubjectCategories",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectCategories_SubjectId_CategoryId",
                table: "SubjectCategories",
                columns: new[] { "SubjectId", "CategoryId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_Name_DifficultyLevel",
                table: "Subjects",
                columns: new[] { "Name", "DifficultyLevel" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubjectCategories");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Subjects");
        }
    }
}
