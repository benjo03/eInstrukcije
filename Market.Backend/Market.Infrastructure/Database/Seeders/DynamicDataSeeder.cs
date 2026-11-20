using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
        // The schema already exists here: DatabaseInitializer calls EnsureCreatedAsync (Test) or MigrateAsync (Development) first.
        await SeedUsersAsync(context);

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

        var tutorUser = new MarketUserEntity
        {
            Username = "tutor",
            Email = "tutor@market.local",
            PasswordHash = hasher.HashPassword(null!, "Tutor123!"),
            IsTutor = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var studentUser = new MarketUserEntity
        {
            Username = "student",
            Email = "student@market.local",
            PasswordHash = hasher.HashPassword(null!, "Student123!"),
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

        // Extra demo students (they get a student profile in SeedStudentsAsync)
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
            tutorUser,
            studentUser,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }
}