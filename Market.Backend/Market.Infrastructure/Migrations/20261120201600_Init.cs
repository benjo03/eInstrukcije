using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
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
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsTutor = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsStudent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TokenVersion = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.CheckConstraint("CK_Users_ExactlyOneRole", "(CAST([IsAdmin] AS int) + CAST([IsTutor] AS int) + CAST([IsStudent] AS int)) = 1");
                    table.ForeignKey(
                        name: "FK_Users_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderUserId = table.Column<int>(type: "int", nullable: false),
                    ReceiverUserId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Users_ReceiverUserId",
                        column: x => x.ReceiverUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Users_SenderUserId",
                        column: x => x.SenderUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TokenHash = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Fingerprint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false),
                    EducationLevel = table.Column<int>(type: "int", nullable: false),
                    PreferredMode = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tutors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Qualifications = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    Availability = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Policy = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IsLiveAvailable = table.Column<bool>(type: "bit", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tutors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tutors_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSubjects_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentSubjects_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TutorId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    CancelledAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lessons_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lessons_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lessons_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Tutors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TutorId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.CheckConstraint("CK_Reviews_Rating", "[Rating] >= 1 AND [Rating] <= 5");
                    table.ForeignKey(
                        name: "FK_Reviews_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Tutors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TutorSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TutorId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TutorSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TutorSubjects_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TutorSubjects_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TutorSubjects_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Tutors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LessonId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendances_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Attendances_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TutorId = table.Column<int>(type: "int", nullable: false),
                    LessonId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ApprovedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Tutors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReservationPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservationId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SystemFeeAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TutorExpensesAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TutorExpensesPaid = table.Column<bool>(type: "bit", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StripePaymentIntentId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IntentAttempt = table.Column<int>(type: "int", nullable: false),
                    StripeRefundId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RefundedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaidAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundRequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AdminNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationPayments", x => x.Id);
                    table.CheckConstraint("CK_ReservationPayments_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_ReservationPayments_RefundedAmount", "[RefundedAmount] >= 0 AND [RefundedAmount] <= [Amount]");
                    table.ForeignKey(
                        name: "FK_ReservationPayments_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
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
                name: "IX_Attendances_LessonId_StudentId",
                table: "Attendances",
                columns: new[] { "LessonId", "StudentId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_PostalCode",
                table: "Cities",
                column: "PostalCode");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_StudentId_StartTime",
                table: "Lessons",
                columns: new[] { "StudentId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_SubjectId",
                table: "Lessons",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_TutorId_StartTime",
                table: "Lessons",
                columns: new[] { "TutorId", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ReceiverUserId_IsRead",
                table: "Messages",
                columns: new[] { "ReceiverUserId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderUserId_ReceiverUserId",
                table: "Messages",
                columns: new[] { "SenderUserId", "ReceiverUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId_TokenHash",
                table: "RefreshTokens",
                columns: new[] { "UserId", "TokenHash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReservationPayments_ReservationId",
                table: "ReservationPayments",
                column: "ReservationId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationPayments_Status",
                table: "ReservationPayments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationPayments_StripePaymentIntentId",
                table: "ReservationPayments",
                column: "StripePaymentIntentId",
                unique: true,
                filter: "[IsDeleted] = 0 AND [StripePaymentIntentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_LessonId",
                table: "Reservations",
                column: "LessonId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_StudentId_Status",
                table: "Reservations",
                columns: new[] { "StudentId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TutorId_Status",
                table: "Reservations",
                columns: new[] { "TutorId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_StudentId",
                table: "Reviews",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TutorId",
                table: "Reviews",
                column: "TutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_UserId",
                table: "Students",
                column: "UserId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjects_StudentId_SubjectId",
                table: "StudentSubjects",
                columns: new[] { "StudentId", "SubjectId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSubjects_SubjectId",
                table: "StudentSubjects",
                column: "SubjectId");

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

            migrationBuilder.CreateIndex(
                name: "IX_Tutors_UserId",
                table: "Tutors",
                column: "UserId",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TutorSubjects_CategoryId",
                table: "TutorSubjects",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorSubjects_SubjectId",
                table: "TutorSubjects",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorSubjects_TutorId_SubjectId_CategoryId",
                table: "TutorSubjects",
                columns: new[] { "TutorId", "SubjectId", "CategoryId" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CityId",
                table: "Users",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "ReservationPayments");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "StudentSubjects");

            migrationBuilder.DropTable(
                name: "SubjectCategories");

            migrationBuilder.DropTable(
                name: "TutorSubjects");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Lessons");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Tutors");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
