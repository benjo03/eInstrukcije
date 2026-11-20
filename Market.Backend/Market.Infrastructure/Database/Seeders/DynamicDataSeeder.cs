using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Identity;
using Market.Application.Common.Time;
using Market.Application.Modules.Scheduling.Reservations.Shared;
using Market.Domain.Entities.Payments;
using Market.Domain.Entities.Scheduling;
using Market.Domain.Entities.Tutoring;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // Osiguraj da baza postoji (bez migracija)
        await context.Database.EnsureCreatedAsync();

        await SeedProductCategoriesAsync(context);
        await SeedUsersAsync(context);
        await SeedProductsAsync(context);
        await SeedOrdersAsync(context);

        // After orders on purpose: the order seeder picks users by list position,
        // so the users added here must come after the existing ones.
        await SeedTutorsAsync(context);
        await SeedStudentsAsync(context);
        await SeedLessonsAsync(context);
        await SeedReservationsAsync(context);
        await SeedReservationPaymentsAsync(context);
        await SeedMessagesAsync(context);
    }

    /// <summary>
    /// Demo chat (Chat step): a short conversation for up to 3 tutor/student pairs that have a Pending, Approved or Paid
    /// reservation, so the rule "you may write only with an open reservation" holds for the seed too. The last message of each
    /// conversation is from the tutor and unread. Idempotent: nothing is added once any message exists.
    /// </summary>
    private static async Task SeedMessagesAsync(DatabaseContext context)
    {
        if (await context.Messages.AnyAsync())
            return;

        var pairs = await context.Reservations
            .Where(r => r.Status == ReservationStatus.Pending
                        || r.Status == ReservationStatus.Approved
                        || r.Status == ReservationStatus.Paid)
            .Select(r => new { TutorUserId = r.Tutor.UserId, StudentUserId = r.Student.UserId })
            .Distinct()
            .OrderBy(p => p.TutorUserId).ThenBy(p => p.StudentUserId)
            .Take(3)
            .ToListAsync();

        if (pairs.Count == 0)
            return;

        var script = new (bool FromStudent, string Text, bool IsRead)[]
        {
            (true,  "Hello, I booked a lesson with you. Is the time okay?", true),
            (false, "Hi! Yes, that works for me.", true),
            (true,  "Great, do I need to bring anything?", true),
            (false, "Just your notebook and the exercises you find hardest.", false)
        };

        foreach (var pair in pairs)
        {
            foreach (var line in script)
            {
                context.Messages.Add(new Market.Domain.Entities.Chat.MessageEntity
                {
                    SenderUserId = line.FromStudent ? pair.StudentUserId : pair.TutorUserId,
                    ReceiverUserId = line.FromStudent ? pair.TutorUserId : pair.StudentUserId,
                    Content = line.Text,
                    IsRead = line.IsRead
                });
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Dynamic seed: chat messages added ({pairs.Count} conversations).");
    }

    /// <summary>
    /// Gives every Approved or Paid reservation without a payment one (the Payment step), so a Paid reservation always has a
    /// payment. Idempotent: reservations that already have a payment are skipped. Stripe is never called.
    /// - Approved with a Held lesson: the reservation becomes Paid and the payment Succeeded (no intent id, the lesson is over,
    ///   so it can never be refunded); the tutor share is marked paid out for every other one.
    /// - The first Approved lesson that has not started: a Failed payment (so the admin list has that state too).
    /// - Every other Approved reservation: a Pending payment (payable with a Stripe test card; a past, unmarked lesson is
    ///   Pending but expired, so create-intent refuses it).
    /// </summary>
    private static async Task SeedReservationPaymentsAsync(DatabaseContext context)
    {
        var nowUtc = DateTime.UtcNow;
        var nowLocal = SarajevoClock.ToLocal(nowUtc);

        var reservations = await context.Reservations
            .Include(r => r.Lesson)
            .Include(r => r.Tutor)
            .Where(r => (r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.Paid)
                        && !context.ReservationPayments.Any(p => p.ReservationId == r.Id))
            .OrderBy(r => r.Id)
            .ToListAsync();

        if (reservations.Count == 0)
            return;

        bool failedSeeded = false;
        int paidIndex = 0;

        foreach (var reservation in reservations)
        {
            var lesson = reservation.Lesson;
            var price = ReservationPricing.Calculate(reservation.Tutor.HourlyRate, lesson.StartTime, lesson.EndTime);

            // A free lesson cannot have a payment (amount must be positive).
            if (price.Amount <= 0)
                continue;

            var payment = new ReservationPaymentEntity
            {
                ReservationId = reservation.Id,
                Amount = price.Amount,
                SystemFeeAmount = price.SystemFee,
                TutorExpensesAmount = price.TutorAmount,
                Currency = ReservationPaymentEntity.Constraints.Currency,
                Status = ReservationPaymentStatus.Pending
            };

            bool paid = reservation.Status == ReservationStatus.Paid
                        || (reservation.Status == ReservationStatus.Approved && lesson.Status == LessonStatus.Held);

            if (paid)
            {
                reservation.Status = ReservationStatus.Paid;
                payment.Status = ReservationPaymentStatus.Succeeded;
                payment.PaidAtUtc = nowUtc;
                payment.TutorExpensesPaid = paidIndex++ % 2 == 1;
            }
            else if (!failedSeeded && lesson.Status == LessonStatus.Scheduled && lesson.StartTime > nowLocal)
            {
                failedSeeded = true;
                payment.Status = ReservationPaymentStatus.Failed;
                payment.FailureReason = "Your card was declined. (demo data)";
            }

            context.ReservationPayments.Add(payment);
        }

        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Dynamic seed: reservation payments added.");
    }

    /// <summary>
    /// Gives every lesson without a reservation one (D9), so the 12 demo lessons from before the Reservation step and any
    /// lesson booked earlier get one. Idempotent: lessons that already have a reservation are skipped.
    /// Held, Missed and past Scheduled lessons -> Approved; Cancelled -> Rejected; future Scheduled alternate
    /// Pending (odd id) and Approved (even id), so both the tutor and the student screens have data.
    /// No payments are seeded: the Payment step must create payment records for the seeded Approved reservations (backfill or seed).
    /// </summary>
    private static async Task SeedReservationsAsync(DatabaseContext context)
    {
        var nowUtc = DateTime.UtcNow;
        var nowLocal = SarajevoClock.ToLocal(nowUtc);

        var lessons = await context.Lessons
            .Where(l => !context.Reservations.Any(r => r.LessonId == l.Id))
            .ToListAsync();

        if (lessons.Count == 0)
            return;

        foreach (var lesson in lessons)
        {
            var status = lesson.Status switch
            {
                LessonStatus.Cancelled => ReservationStatus.Rejected,
                LessonStatus.Held or LessonStatus.Missed => ReservationStatus.Approved,
                _ => lesson.StartTime <= nowLocal || lesson.Id % 2 == 0 ? ReservationStatus.Approved : ReservationStatus.Pending
            };

            context.Reservations.Add(new ReservationEntity
            {
                LessonId = lesson.Id,
                StudentId = lesson.StudentId,
                TutorId = lesson.TutorId,
                Status = status,
                ApprovedAtUtc = status == ReservationStatus.Approved ? nowUtc : null,
                RejectedAtUtc = status == ReservationStatus.Rejected ? nowUtc : null
            });
        }

        await context.SaveChangesAsync();
        Console.WriteLine($"✅ Dynamic seed: {lessons.Count} reservation(s) added.");
    }

    private sealed record TutorSeed(
        string Username, string Email, string Password, string FirstName, string LastName,
        int Age, string Phone, string Gender, int CityId,
        string Qualifications, int YearsOfExperience, string Availability, string Policy,
        decimal HourlyRate, bool IsLiveAvailable, int[] SubjectIds);

    /// <summary>
    /// Tutors from the old eInstrukcije seed (rates converted from "25KM/h" to 25m, passwords hashed),
    /// plus a profile for the existing tutor@market.local. Subject ids are the static seed ids.
    /// Runs once: skipped when any tutor exists. IsLiveAvailable was empty in the old seed; set here so the in-person filter has data.
    /// </summary>
    private static async Task SeedTutorsAsync(DatabaseContext context)
    {
        if (await context.Tutors.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var seeds = new List<TutorSeed>
        {
            new("liamTutor", "liam.brown@example.com", "liam123", "Liam", "Brown", 40, "060000102", "Muško", 1,
                "Profesor matematike", 10, "Radnim danima od 17:00 do 20:00", "Potrebno otkazati 24 sata ranije", 25m, true, [1, 10, 11]),
            new("oliviaTutor", "olivia.davis@example.com", "olivia123", "Olivia", "Davis", 29, "060000103", "Žensko", 1,
                "Magistar Engleskog jezika", 4, "Vikendom od 14:00 - 18:00", "Otkazivanje u roku od 48 sati", 30m, false, [2, 4, 21]),
            new("mirzaProf", "mirza.omerovic@example.com", "mirza123", "Mirza", "Omerović", 34, "062222201", "Muško", 2,
                "Diplomirani fizičar", 7, "Ponedjeljak - Srijeda od 16:00 do 19:00", "Bez otkazivanja u istom danu", 28m, true, [7, 17, 18]),
            new("sabinaProf", "sabina.delic@example.com", "sabina123", "Sabina", "Delić", 42, "062222202", "Žensko", 3,
                "Profesorica hemije", 12, "Radnim danima poslije 18:00", "Otkazivanje najkasnije 24h ranije", 35m, false, [9, 12, 13]),
            new("edinProf", "edin.colic@example.com", "edin123", "Edin", "Čolić", 39, "062222203", "Muško", 9,
                "Master informatike", 6, "Subotom i nedjeljom 09:00-14:00", "Mogućnost pomjeranja termina", 32m, true, [3, 6, 5]),
        };

        var existingEmails = await context.Users.Select(x => x.Email).ToListAsync();
        var existingUsernames = await context.Users.Select(x => x.Username).ToListAsync();

        foreach (var s in seeds)
        {
            if (existingEmails.Contains(s.Email) || existingUsernames.Contains(s.Username))
                continue;

            var user = new MarketUserEntity
            {
                Username = s.Username,
                Email = s.Email,
                Firstname = s.FirstName,
                Lastname = s.LastName,
                Age = s.Age,
                PhoneNumber = s.Phone,
                Gender = s.Gender,
                CityId = s.CityId,
                IsTutor = true,
                IsEnabled = true
            };
            user.PasswordHash = hasher.HashPassword(user, s.Password);

            var tutor = new TutorEntity
            {
                User = user,
                Qualifications = s.Qualifications,
                YearsOfExperience = s.YearsOfExperience,
                Availability = s.Availability,
                Policy = s.Policy,
                HourlyRate = s.HourlyRate,
                IsLiveAvailable = s.IsLiveAvailable
            };
            context.Tutors.Add(tutor);

            foreach (var subjectId in s.SubjectIds)
                context.TutorSubjects.Add(new TutorSubjectEntity { Tutor = tutor, SubjectId = subjectId });
        }

        // The existing demo tutor login (tutor@market.local) also needs a profile.
        var demoUser = await context.Users.FirstOrDefaultAsync(x => x.Email == "tutor@market.local" && x.IsTutor);
        if (demoUser is not null)
        {
            if (string.IsNullOrWhiteSpace(demoUser.Firstname)) demoUser.Firstname = "Demo";
            if (string.IsNullOrWhiteSpace(demoUser.Lastname)) demoUser.Lastname = "Tutor";
            demoUser.CityId ??= 1;

            var demoTutor = new TutorEntity
            {
                User = demoUser,
                Qualifications = "Profesor matematike i fizike",
                YearsOfExperience = 5,
                Availability = "Radnim danima od 16:00 do 20:00",
                Policy = "Otkazivanje najkasnije 24h ranije",
                HourlyRate = 20m,
                IsLiveAvailable = true
            };
            context.Tutors.Add(demoTutor);

            foreach (var subjectId in new[] { 7, 27 })
                context.TutorSubjects.Add(new TutorSubjectEntity { Tutor = demoTutor, SubjectId = subjectId });
        }

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: tutors added.");
    }

    private sealed record StudentSeed(
        string Username, string Email, string Password, string FirstName, string LastName,
        int Age, string Phone, string Gender, int CityId,
        int Grade, EducationLevel EducationLevel, PreferredLessonMode PreferredMode);

    private sealed record DemoStudentProfile(
        string FirstName, string LastName, string Gender, int Age, string Phone, int CityId,
        int Grade, EducationLevel EducationLevel, PreferredLessonMode PreferredMode);

    /// <summary>
    /// Students from the old eInstrukcije seed (passwords hashed, grade words converted to numbers,
    /// "InClass" to InPerson, genders written with the form select values Muški / Ženski),
    /// plus a profile for every existing user with IsStudent and no profile (answer 1a).
    /// Runs once: skipped when any student exists. Rows whose email or username already exists are skipped.
    /// StudentSubjects are entity-only (D8) and not seeded (the old seed was commented out and used subject 22, which does not exist).
    /// </summary>
    private static async Task SeedStudentsAsync(DatabaseContext context)
    {
        if (await context.Students.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var seeds = new List<StudentSeed>
        {
            new("maida", "maida@gmail.com", "maida123", "Maida", "Tucović", 7, "060000100", "Ženski", 2,
                2, EducationLevel.ElementarySchool, PreferredLessonMode.Online),
            new("emmaStudent", "emma.johnson@example.com", "emma123", "Emma", "Johnson", 10, "060000101", "Ženski", 9,
                5, EducationLevel.ElementarySchool, PreferredLessonMode.InPerson),
            new("ajlaStudent", "ajla.hadzic@example.com", "ajla123", "Ajla", "Hadžić", 19, "061111101", "Ženski", 12,
                4, EducationLevel.HighSchool, PreferredLessonMode.InPerson),
            new("nedimStudent", "nedim.selimovic@example.com", "nedim123", "Nedim", "Selimović", 17, "061111102", "Muški", 7,
                3, EducationLevel.HighSchool, PreferredLessonMode.Online),
            new("lamijaStudent", "lamija.mehic@example.com", "lamija123", "Lamija", "Mehić", 15, "061111103", "Ženski", 8,
                1, EducationLevel.HighSchool, PreferredLessonMode.Online),
            new("adinStudent", "adin.mujic@example.com", "adin123", "Adin", "Mujić", 12, "061111104", "Muški", 13,
                7, EducationLevel.ElementarySchool, PreferredLessonMode.Online),
            new("nejraStudent", "nejra.alihodzic@example.com", "nejra123", "Nejra", "Alihodžić", 7, "061111105", "Ženski", 11,
                2, EducationLevel.ElementarySchool, PreferredLessonMode.InPerson),
        };

        var existingEmails = await context.Users.Select(x => x.Email).ToListAsync();
        var existingUsernames = await context.Users.Select(x => x.Username).ToListAsync();

        foreach (var s in seeds)
        {
            if (existingEmails.Contains(s.Email) || existingUsernames.Contains(s.Username))
                continue;

            var user = new MarketUserEntity
            {
                Username = s.Username,
                Email = s.Email,
                Firstname = s.FirstName,
                Lastname = s.LastName,
                Age = s.Age,
                PhoneNumber = s.Phone,
                Gender = s.Gender,
                CityId = s.CityId,
                IsStudent = true,
                IsEnabled = true
            };
            user.PasswordHash = hasher.HashPassword(user, s.Password);

            context.Students.Add(new StudentEntity
            {
                User = user,
                Grade = s.Grade,
                EducationLevel = s.EducationLevel,
                PreferredMode = s.PreferredMode
            });
        }

        // Existing template users with IsStudent (student, string, test and the 3 demo customers) get a profile too,
        // so none of them gets 404 on Students/me. Empty account fields are filled; filled ones are kept.
        var demoProfiles = new Dictionary<string, DemoStudentProfile>
        {
            ["student"] = new("Demo", "Student", "Muški", 15, "061000001", 1, 1, EducationLevel.HighSchool, PreferredLessonMode.Online),
            ["string"] = new("Swagger", "Student", "Muški", 16, "061000002", 1, 2, EducationLevel.HighSchool, PreferredLessonMode.Online),
            ["test"] = new("Test", "Student", "Ženski", 12, "061000003", 2, 6, EducationLevel.ElementarySchool, PreferredLessonMode.InPerson),
            ["nina.bijedic"] = new("Nina", "Bijedić", "Ženski", 17, "061000004", 1, 3, EducationLevel.HighSchool, PreferredLessonMode.InPerson),
            ["iris.memic"] = new("Iris", "Memić", "Ženski", 14, "061000005", 2, 8, EducationLevel.ElementarySchool, PreferredLessonMode.Online),
            ["azra.smajic"] = new("Azra", "Smajić", "Ženski", 18, "061000006", 3, 4, EducationLevel.HighSchool, PreferredLessonMode.InPerson),
        };

        var usersWithoutProfile = await context.Users
            .Where(u => u.IsStudent && !context.Students.IgnoreQueryFilters().Any(s => s.UserId == u.Id))
            .ToListAsync();

        foreach (var user in usersWithoutProfile)
        {
            var p = demoProfiles.TryGetValue(user.Username, out var known)
                ? known
                : new DemoStudentProfile("Demo", "Student", "Muški", 15, "061000000", 1, 1, EducationLevel.HighSchool, PreferredLessonMode.Online);

            if (string.IsNullOrWhiteSpace(user.Firstname)) user.Firstname = p.FirstName;
            if (string.IsNullOrWhiteSpace(user.Lastname)) user.Lastname = p.LastName;
            if (string.IsNullOrWhiteSpace(user.Gender)) user.Gender = p.Gender;
            if (string.IsNullOrWhiteSpace(user.PhoneNumber)) user.PhoneNumber = p.Phone;
            user.Age ??= p.Age;
            user.CityId ??= p.CityId;

            context.Students.Add(new StudentEntity
            {
                User = user,
                Grade = p.Grade,
                EducationLevel = p.EducationLevel,
                PreferredMode = p.PreferredMode
            });
        }

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: students added.");
    }

    private sealed record LessonSeed(
        int TutorIndex, int StudentIndex, int DayOffset, int Hour, int Minute, int DurationMinutes,
        LessonMode Mode, LessonStatus Status);

    /// <summary>
    /// Demo lessons placed relative to today (Europe/Sarajevo wall-clock), so the calendars always have data:
    /// past lessons (Held, Missed and one still Scheduled, to test marking), one cancelled, and upcoming ones.
    /// Uses the first 3 tutors that teach a subject and the first 4 students. Runs once: skipped when any lesson exists.
    /// The old LessonData seed (fixed dates in 2025) is not ported (D15). No attendance rows (D8).
    /// </summary>
    private static async Task SeedLessonsAsync(DatabaseContext context)
    {
        if (await context.Lessons.AnyAsync())
            return;

        var tutors = await context.Tutors
            .Where(t => t.TutorSubjects.Any())
            .OrderBy(t => t.Id)
            .Take(3)
            .Select(t => new
            {
                t.Id,
                t.IsLiveAvailable,
                SubjectId = t.TutorSubjects.OrderBy(s => s.Id).First().SubjectId
            })
            .ToListAsync();

        var studentIds = await context.Students
            .OrderBy(s => s.Id)
            .Take(4)
            .Select(s => s.Id)
            .ToListAsync();

        if (tutors.Count == 0 || studentIds.Count == 0)
            return;

        var nowUtc = DateTime.UtcNow;
        var today = SarajevoClock.ToLocal(nowUtc).Date;

        var seeds = new List<LessonSeed>
        {
            new(0, 0, -3, 10, 0, 60, LessonMode.Online, LessonStatus.Held),
            new(1, 1, -2, 15, 0, 60, LessonMode.InPerson, LessonStatus.Held),
            new(0, 2, -1, 12, 0, 60, LessonMode.Online, LessonStatus.Missed),
            new(1, 0, -1, 16, 0, 60, LessonMode.Online, LessonStatus.Scheduled),
            new(0, 1, 1, 10, 0, 60, LessonMode.Online, LessonStatus.Cancelled),
            new(0, 0, 1, 14, 0, 90, LessonMode.Online, LessonStatus.Scheduled),
            new(1, 2, 2, 9, 0, 60, LessonMode.InPerson, LessonStatus.Scheduled),
            new(1, 0, 2, 16, 0, 60, LessonMode.Online, LessonStatus.Scheduled),
            new(2, 3, 3, 17, 0, 60, LessonMode.Online, LessonStatus.Scheduled),
            new(0, 3, 4, 11, 0, 60, LessonMode.InPerson, LessonStatus.Scheduled),
            new(2, 1, 5, 15, 30, 45, LessonMode.Online, LessonStatus.Scheduled),
            new(0, 2, 0, 20, 0, 60, LessonMode.Online, LessonStatus.Scheduled),
        };

        foreach (var s in seeds)
        {
            var tutor = tutors[s.TutorIndex % tutors.Count];
            var start = today.AddDays(s.DayOffset).AddHours(s.Hour).AddMinutes(s.Minute);

            context.Lessons.Add(new LessonEntity
            {
                TutorId = tutor.Id,
                StudentId = studentIds[s.StudentIndex % studentIds.Count],
                SubjectId = tutor.SubjectId,
                StartTime = start,
                EndTime = start.AddMinutes(s.DurationMinutes),
                // In-person only when the tutor gives in-person lessons.
                Mode = s.Mode == LessonMode.InPerson && !tutor.IsLiveAvailable ? LessonMode.Online : s.Mode,
                Status = s.Status,
                CancelledAtUtc = s.Status == LessonStatus.Cancelled ? nowUtc : null
            });
        }

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: lessons added.");
    }

    private static async Task SeedProductCategoriesAsync(DatabaseContext context)
    {
        if (!await context.ProductCategories.AnyAsync())
        {
            context.ProductCategories.AddRange(
                new ProductCategoryEntity
                {
                    Name = "Računari",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Mobilni uređaji",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Periferija",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Komponente",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Audio oprema",
                    IsEnabled = false,
                    CreatedAtUtc = DateTime.UtcNow
                }
            );
            await context.SaveChangesAsync();
            Console.WriteLine("✅ Dynamic seed: product categories added.");
        }
    }

    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        // Every user has exactly one role: Admin, Tutor or Student.
        var admin = new MarketUserEntity
        {
            Username = "admin",
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var manager = new MarketUserEntity
        {
            Username = "tutor",
            Email = "tutor@market.local",
            PasswordHash = hasher.HashPassword(null!, "Tutor123!"),
            IsTutor = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var employee = new MarketUserEntity
        {
            Username = "student",
            Email = "employee@market.local",
            PasswordHash = hasher.HashPassword(null!, "Employee123!"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Username = "string",
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForTests = new MarketUserEntity
        {
            Username = "test",
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Demo customers for orders
        var customer1 = new MarketUserEntity
        {
            Username = "nina.bijedic",
            Email = "nina.bijedic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var customer2 = new MarketUserEntity
        {
            Username = "iris.memic",
            Email = "iris.memic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
        };

        var customer3 = new MarketUserEntity
        {
            Username = "azra.smajic",
            Email = "azra.smajic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        context.Users.AddRange(
            admin,
            manager,
            employee,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    /// <summary>
    /// Kreira demo proizvode ako ih još nema u bazi.
    /// </summary>
    private static async Task SeedProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        // Učitaj kategorije
        var categories = await context.ProductCategories
            .Where(c => c.IsEnabled)
            .ToListAsync();

        if (!categories.Any())
        {
            Console.WriteLine("⚠️  No categories found. Skipping product seed.");
            return;
        }

        var racunariCat = categories.FirstOrDefault(c => c.Name.Contains("Računari"));
        var mobilniCat = categories.FirstOrDefault(c => c.Name.Contains("Mobilni"));
        var periferijaCat = categories.FirstOrDefault(c => c.Name.Contains("Periferija"));
        var komponenteCat = categories.FirstOrDefault(c => c.Name.Contains("Komponente"));

        var products = new List<ProductEntity>();

        // Računari
        if (racunariCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Lenovo ThinkPad X1 Carbon Gen 11",
                    Description = "14\" FHD+ IPS, Intel i7-1365U, 16GB RAM, 512GB SSD, Windows 11 Pro",
                    Price = 2899.00m,
                    StockQuantity = 15,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
                },
                new ProductEntity
                {
                    Name = "Dell XPS 15 9530",
                    Description = "15.6\" 4K OLED Touch, Intel i9-13900H, 32GB RAM, 1TB SSD, RTX 4070",
                    Price = 3499.00m,
                    StockQuantity = 8,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-18)
                },
                new ProductEntity
                {
                    Name = "HP Pavilion Gaming Desktop",
                    Description = "AMD Ryzen 7 5700G, 16GB RAM, 512GB SSD, RTX 3060 Ti, Windows 11",
                    Price = 1899.00m,
                    StockQuantity = 12,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
                },
                new ProductEntity
                {
                    Name = "ASUS ROG Zephyrus G14",
                    Description = "14\" QHD 165Hz, AMD Ryzen 9 7940HS, 32GB RAM, 1TB SSD, RTX 4060",
                    Price = 2699.00m,
                    StockQuantity = 6,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-12)
                }
            });
        }

        // Mobilni uređaji
        if (mobilniCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "6.8\" AMOLED 2X, 12GB RAM, 512GB, Snapdragon 8 Gen 3, S Pen",
                    Price = 1699.00m,
                    StockQuantity = 25,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
                },
                new ProductEntity
                {
                    Name = "Apple iPhone 15 Pro Max",
                    Description = "6.7\" Super Retina XDR, A17 Pro, 256GB, Titanium Design",
                    Price = 1899.00m,
                    StockQuantity = 18,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-9)
                },
                new ProductEntity
                {
                    Name = "Google Pixel 8 Pro",
                    Description = "6.7\" LTPO OLED, Google Tensor G3, 12GB RAM, 256GB",
                    Price = 1299.00m,
                    StockQuantity = 20,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-8)
                },
                new ProductEntity
                {
                    Name = "Xiaomi 14 Pro",
                    Description = "6.73\" AMOLED, Snapdragon 8 Gen 3, 12GB RAM, 512GB, Leica Camera",
                    Price = 1099.00m,
                    StockQuantity = 30,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-7)
                }
            });
        }

        // Periferija
        if (periferijaCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Logitech MX Master 3S",
                    Description = "Wireless Performance Mouse, 8K DPI, USB-C, Bluetooth",
                    Price = 149.00m,
                    StockQuantity = 50,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-6)
                },
                new ProductEntity
                {
                    Name = "Keychron K8 Pro Mechanical Keyboard",
                    Description = "Wireless TKL, Hot-swappable, RGB Backlight, Gateron Switch",
                    Price = 189.00m,
                    StockQuantity = 35,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-5)
                },
                new ProductEntity
                {
                    Name = "Dell UltraSharp U2723DE",
                    Description = "27\" QHD IPS Monitor, USB-C Hub, 90W Power Delivery",
                    Price = 749.00m,
                    StockQuantity = 22,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
                },
                new ProductEntity
                {
                    Name = "Blue Yeti USB Microphone",
                    Description = "Professional USB Condenser Microphone, Multiple Patterns",
                    Price = 169.00m,
                    StockQuantity = 40,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
                }
            });
        }

        // Komponente
        if (komponenteCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "AMD Ryzen 9 7950X",
                    Description = "16-Core, 32-Thread Desktop Processor, 5.7 GHz Max Boost",
                    Price = 899.00m,
                    StockQuantity = 15,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
                },
                new ProductEntity
                {
                    Name = "NVIDIA GeForce RTX 4080",
                    Description = "16GB GDDR6X, Ray Tracing, DLSS 3, Ada Lovelace Architecture",
                    Price = 1899.00m,
                    StockQuantity = 10,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
                },
                new ProductEntity
                {
                    Name = "Corsair Vengeance DDR5 32GB",
                    Description = "2x16GB DDR5-6000 CL30, Intel XMP 3.0, AMD EXPO",
                    Price = 249.00m,
                    StockQuantity = 45,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductEntity
                {
                    Name = "Samsung 990 PRO NVMe SSD 2TB",
                    Description = "PCIe 4.0, 7450/6900 MB/s Read/Write, V-NAND Technology",
                    Price = 299.00m,
                    StockQuantity = 38,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                }
            });
        }

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {products.Count} products added.");
    }

    /// <summary>
    /// Kreira demo narudžbe (orders) sa order items.
    /// </summary>
    private static async Task SeedOrdersAsync(DatabaseContext context)
    {
        if (await context.Orders.AnyAsync())
            return;

        // Učitaj korisnike i proizvode
        var customers = await context.Users
            .ToListAsync();

        var products = await context.Products
            .Where(p => p.IsEnabled)
            .ToListAsync();

        if (!customers.Any() || !products.Any())
        {
            Console.WriteLine("⚠️  No customers or products found. Skipping orders seed.");
            return;
        }

        var orders = new List<OrderEntity>();
        var orderCounter = 1;

        // Order 1 - Completed (customer1, 15 dana prije)
        var customer1 = customers[0];
        var order1Date = DateTime.UtcNow.AddDays(-15);
        var order1Products = products.Take(3).ToList();

        var order1Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order1Products[0], 1, 0m), // Laptop
            CreateOrderItem(order1Products[1], 1, 10m), // Desktop sa 10% popustom
            CreateOrderItem(order1Products[2], 2, 0m)  // 2x monitor
        };

        var order1 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer1.Id,
            OrderedAtUtc = order1Date,
            PaidAtUtc = order1Date.AddHours(2),
            Status = OrderStatusType.Completed,
            TotalAmount = order1Items.Sum(i => i.Total),
            Note = "Brza dostava molim.",
            Items = order1Items,
            CreatedAtUtc = order1Date
        };

        orders.Add(order1);

        // Order 2 - Paid (customer2, 10 dana prije)
        var customer2 = customers[1];
        var order2Date = DateTime.UtcNow.AddDays(-10);
        var order2Products = products.Skip(4).Take(2).ToList(); // Phone + accessories

        var order2Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order2Products[0], 1, 5m), // Phone sa 5% popustom
            CreateOrderItem(order2Products[1], 1, 0m)  // Accessories
        };

        var order2 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer2.Id,
            OrderedAtUtc = order2Date,
            PaidAtUtc = order2Date.AddMinutes(30),
            Status = OrderStatusType.Paid,
            TotalAmount = order2Items.Sum(i => i.Total),
            Note = null,
            Items = order2Items,
            CreatedAtUtc = order2Date
        };

        orders.Add(order2);

        // Order 3 - Confirmed (customer3, 5 dana prije)
        var customer3 = customers[2];
        var order3Date = DateTime.UtcNow.AddDays(-5);
        var order3Products = products.Skip(8).Take(4).ToList(); // PC components

        var order3Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order3Products[0], 1, 0m), // CPU
            CreateOrderItem(order3Products[1], 1, 0m), // GPU
            CreateOrderItem(order3Products[2], 2, 15m), // 2x RAM sa 15% popustom
            CreateOrderItem(order3Products[3], 1, 0m)  // SSD
        };

        var order3 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer3.Id,
            OrderedAtUtc = order3Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Confirmed,
            TotalAmount = order3Items.Sum(i => i.Total),
            Note = "Kontaktirajte me prije dostave.",
            Items = order3Items,
            CreatedAtUtc = order3Date
        };

        orders.Add(order3);

        // Order 4 - Draft (customer1, 2 dana prije)
        var order4Date = DateTime.UtcNow.AddDays(-2);
        var order4Products = products.Skip(6).Take(2).ToList();

        var order4Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order4Products[0], 1, 0m),
            CreateOrderItem(order4Products[1], 3, 20m) // 3x keyboards sa 20% popustom
        };

        var order4 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer1.Id,
            OrderedAtUtc = order4Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Draft,
            TotalAmount = order4Items.Sum(i => i.Total),
            Note = "Još razmišljam o boji...",
            Items = order4Items,
            CreatedAtUtc = order4Date
        };

        orders.Add(order4);

        // Order 5 - Cancelled (customer2, 7 dana prije)
        var order5Date = DateTime.UtcNow.AddDays(-7);
        var order5Products = products.Skip(3).Take(1).ToList();

        var order5Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order5Products[0], 1, 0m)
        };

        var order5 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer2.Id,
            OrderedAtUtc = order5Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Cancelled,
            TotalAmount = order5Items.Sum(i => i.Total),
            Note = "Otkazan na zahtjev korisnika.",
            Items = order5Items,
            CreatedAtUtc = order5Date
        };

        orders.Add(order5);

        // Order 6 - Recent Paid (customer3, 1 dan prije)
        var order6Date = DateTime.UtcNow.AddDays(-1);
        var order6Products = products.Skip(10).Take(2).ToList();

        var order6Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order6Products[0], 2, 0m),
            CreateOrderItem(order6Products[1], 1, 5m)
        };

        var order6 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer3.Id,
            OrderedAtUtc = order6Date,
            PaidAtUtc = order6Date.AddHours(1),
            Status = OrderStatusType.Paid,
            TotalAmount = order6Items.Sum(i => i.Total),
            Note = "Express dostava.",
            Items = order6Items,
            CreatedAtUtc = order6Date
        };

        orders.Add(order6);

        context.Orders.AddRange(orders);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {orders.Count} orders added with {orders.Sum(o => o.Items.Count)} total items.");
    }

    /// <summary>
    /// Helper metoda za kreiranje order itema sa kalkulacijama.
    /// </summary>
    private static OrderItemEntity CreateOrderItem(
        ProductEntity product,
        decimal quantity,
        decimal discountPercent)
    {
        var unitPrice = product.Price;
        var subtotal = quantity * unitPrice;
        var discountAmount = discountPercent > 0
            ? Math.Round(subtotal * (discountPercent / 100), 2)
            : 0m;
        var total = subtotal - discountAmount;

        return new OrderItemEntity
        {
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Subtotal = subtotal,
            DiscountPercent = discountPercent > 0 ? discountPercent : null,
            DiscountAmount = discountAmount > 0 ? discountAmount : null,
            Total = total,
            Order = null!,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}