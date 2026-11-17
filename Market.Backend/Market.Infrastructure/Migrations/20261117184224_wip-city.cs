using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class wipcity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CreatedAtUtc", "IsDeleted", "ModifiedAtUtc", "Name", "PostalCode" },
                values: new object[,]
                {
                    { 1, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Sarajevo", "71000" },
                    { 2, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Tuzla", "75000" },
                    { 3, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Zenica", "72000" },
                    { 4, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Mostar", "88000" },
                    { 5, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Bijeljina", "76300" },
                    { 6, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Brčko", "76100" },
                    { 7, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Livno", "80200" },
                    { 8, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Doboj", "74000" },
                    { 9, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Travnik", "72290" },
                    { 10, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Bihać", "77000" },
                    { 11, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Goražde", "73000" },
                    { 12, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Prijedor", "79101" },
                    { 13, new DateTime(2022, 4, 13, 1, 22, 18, 866, DateTimeKind.Local), false, null, "Banja Luka", "78000" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_PostalCode",
                table: "Cities",
                column: "PostalCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
