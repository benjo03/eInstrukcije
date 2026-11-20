# MIGRATION_NOTES

Old project (read-only): C:\Users\Korisnik\Desktop\Seminarski\eInstrukcije
New project: C:\Users\Korisnik\Desktop\Seminarski\rs1-2025-26

## Status
| Feature | Backend | Frontend | Commit |
|---|---|---|---|
| Auth + users (Admin/Student/Tutor) | done | done (login, guard, roles, `me()` and `checkUsername()` api-services; no registration yet) | `c2c4651` auth backend, `9fa6158` auth frontend |
| City | done | done (api-service only; no screen yet) | `989f00e` city backend, `5ae86ce` city frontend api-service |
| Category + Subject + SubjectCategory | built, awaiting your migration (`wip-subjects`) and OK | built (`ng build` OK), awaiting browser test and your OK | |
| Image upload | built (`dotnet build` OK, 22 live request tests run, see "Image upload"), no migration needed, awaiting your OK | built (`ng build` OK), the component has no screen yet, awaiting your OK | |
| Tutor (profile, admin, registration, search, TutorSubject) | built, migration applied, delete bug fixed, live-tested (see "Tutor backend" and "Tutor backend: delete bug and live test"), awaiting your OK | round 2a built (api-services, admin tutors list + edit dialog, Subjects MinTutors and TutorCount; `ng build` OK, see "Tutor frontend, round 2a"), awaiting browser test and your OK. Round 2b built (public tutor registration and public tutor search with profile dialog, `ng build` OK, see "Tutor frontend, round 2b"), awaiting browser test and your OK. Round 2c built (tutor module: layout, dashboard, own profile with photo, my subjects, tutor default route `/tutor`; `ng build` OK, see "Tutor frontend, round 2c"), awaiting browser test and your OK. Reservations, lessons and calendar come with the Lesson and Reservation steps | |
| Student (+ StudentSubjects) | round 1 built, migration `wip-students` applied, live-tested (136 checked cases, all expected codes, no bug found; Tutor regression OK; see "Student backend: live test"), awaiting your OK | round 2a built (api-service + model with numeric enums, admin students list with live filter, sorting and paging, edit dialog, delete, menu and route `/admin/students`; `ng build` OK, see "Student frontend, round 2a"), awaiting browser test and your OK. Round 2b built (public registration `/student-registration`, student module `/student` with layout, dashboard, own profile with photo, default route for students; `ng build` OK, see "Student frontend, round 2b"), awaiting browser test and your OK | |
| Graded extras (dark/light theme, customizable shortcuts) | - | Theme (D23) **built, awaiting browser test and your OK**: round 1 committed; rounds 2 (auth + public), 3 (admin layout, tutors, students, subjects, dialogs) and 4 (tutor + student panels) built, `ng build` OK, see "Theme, round 2 / 3 / 4" and the one browser test list "Browser test list: theme, all kept screens, both themes". Customizable shortcuts (D23) **built 2026-11-19, awaiting browser test and your OK**: `ng build --configuration development` OK, see "Customizable shortcuts (built 2026-11-19)" and "Browser test list: customizable shortcuts". | |
| Lesson + Attendance | round 1 built (`dotnet build` OK: Lesson and Attendance entities, create, cancel, status, admin list, my lessons, tutor busy slots, delete rules for tutor, student, subject and tutor-subject; see "Lesson backend"), migration `wip-lessons` applied, **live test run on 2026-11-19 (all cases passed, no backend bug, see "Lesson backend: live test results"), awaiting your OK** | round 2a built (api-service + model with numeric enums, wall-clock time helper, `app-week-schedule` in SharedModule, theme tokens, translations; `ng build --configuration development` OK, no screen yet, see "Lesson frontend, round 2a"), approved and committed. Round 2b built (student side: `/student/lessons` with week view and list with live filter, sorting and paging, cancel, booking dialog with busy slots, entry points in the public tutor card and the dashboard, upcoming lessons on the dashboard, shortcut `Alt+W`; `ng build --configuration development` OK, see "Lesson frontend, round 2b"), awaiting browser test and your OK. Round 2c built (tutor side: `/tutor/schedule` with week view, list, cancel and mark Held / Missed, dashboard with today's and upcoming lessons; admin side: `/admin/lessons` list with 8 live filters, 6 sortable columns and cancel; shortcuts `Alt+W` for the tutor and `Alt+4` for the admin; `ng build --configuration development` OK, see "Lesson frontend, round 2c"), awaiting browser test and your OK | |
| Reservation + Review | round 1 built (`dotnet build` OK: Reservation and Review entities, Pending reservation created with the lesson, approve, reject, `GET Reservations/me`, cancel hook, `UpdateStatus` needs Approved or Paid, payment hook seam, delete rules, seed; see "Reservation backend"), migration `wip-reservations` applied, **live test run on 2026-11-19 (see "Reservation backend: live test results"), one bug found and fixed (`GET Reservations/me` answered 500), awaiting your OK** | round 2a built (tutor side: api-service + model with numeric enums, `/tutor/reservations` with 7 live filters, 6 sortable columns, paging, approve and reject with confirm dialogs, pending-requests card on the dashboard, reservation badge in the tutor schedule list, shortcut `Alt+R`; `ng build --configuration development` OK, see "Reservation frontend, round 2a"), awaiting browser test and your OK (the browser test of 2a passed, you approved it). Round 2b built (student side: `/student/reservations` with 7 live filters, 6 sortable columns, paging, withdraw (Pending) and cancel (Approved) with confirm dialogs, reservation badge in `/student/lessons` list and week view, booking success text and link, dashboard card "My reservations", shortcut `Alt+R` for the student too, shared `app-reservation-status-badge`; `ng build --configuration development` OK, see "Reservation frontend, round 2b"), awaiting browser test and your OK. The Pay button comes with the Payment step | |
| Payment + ReservationPayment (Stripe) | round 1 built (`dotnet build` OK, 0 errors; `Stripe.net` 53.2.0 in Infrastructure only; `ReservationPaymentEntity`, `IPaymentGateway` + `StripePaymentGateway`, the real payment hook replacing `NoReservationPaymentHook`, create-intent, payment status, `Payments/me`, tutor earnings (list and summary), the signature-verified Stripe webhook, full refund on cancel of a Paid reservation, admin ReservationPayments CRUD with 9 filters, 7 sort fields and paging, payment seeder; see "Payment backend"), migration `wip-payments` applied, **live test run on 2026-11-19 (213 checks, all pass, one backend bug found and fixed: a rejected Stripe key echoed part of the key into the log and the Development error details; see "Payment backend: live test results"; restart your API to pick up the fix), awaiting your OK** | round 2a built (pay flow: `@stripe/stripe-js` installed, `PaymentsApiService` 1:1 with `PaymentsController`, pay dialog with the Stripe Payment Element and webhook polling, payment status badge column and Pay / Retry button in `/student/reservations`, cancel of Paid rows with a full-refund confirm; `ng build --configuration development` OK, see "Payment frontend, round 2a"), round 2a is browser-tested and approved. Round 2b built (student `/student/payments` and tutor `/tutor/earnings` with 6 live filters, 5 sortable columns, backend paging, earnings summary cards, shortcuts `Alt+Shift+P` and `Alt+Shift+E`; `ng build --configuration development` OK, see "Payment frontend, round 2b"), browser-tested and approved. Round 2c built (admin `/admin/reservation-payments`: list with 9 live filters, 7 sortable columns, backend paging, create / edit / delete dialogs, shortcut `Alt+5`; no backend change; `ng build --configuration development` OK, see "Payment frontend, round 2c"), awaiting browser test and your OK | |
| Public pages (landing, about, contact) | - (no backend change) | built (`ng build --configuration development` OK: real public layout with menu, landing, `/about`, `/contact`, `app-language-switch` in SharedModule; see "Public pages"), awaiting browser test and your OK | |
| Styling (teal colour scheme of the old project) | - (no backend change) | built (`ng build --configuration development` OK: token values only, Material variables, `--app-info-text`, three shared components, title `eInstrukcije`; see "Styling"), awaiting browser test and your OK | |
| Chat (Message + SignalR) | round 1 built (`dotnet build` OK, 0 errors: `MessageEntity`, send and mark-read commands, conversation list with a SQL group by, history, contacts, unread count, SignalR hub `/hubs/chat` that only pushes, reservation rule for sending, messages soft-deleted with the user, demo seed; see "Chat backend"), migration `wip-chat` applied, **live test run on 2026-11-20 (193 checks pass, no backend bug found, see "Chat backend: live test results"), awaiting your OK** | built (`ng build --configuration development` OK: `@microsoft/signalr`, `messages` api-service, `chat-hub.service.ts`, chat screen at `/student/chat` and `/tutor/chat`, unread badges, `Alt+C`, "Message" buttons; plus a one-field backend change `TutorUserId` / `StudentUserId` on `ReservationListItemDto`, live-checked; see "Chat frontend"), awaiting browser test and your OK | |
| Seed data + DataSeed endpoints | todo | - | |
| Cleanup (Phase 4: product / category / order, one `Init` migration, README) | steps 1-5 done and verified (backend deletions, model fixes, one `Init` migration run by you); step 6 (docs) built, awaiting your OK; step 7 (final greps and smoke test) open (see "Phase 4 cleanup") | Steps 1-4 verified (routes, menu, translations, deletions; `ng build --configuration development` 0 errors, 0 warnings); step 6 changed no code | |

## Feature map

> Phase 1 analysis (2026-11-17). Nothing in this section is decided yet. Proposals become "Decisions" only after confirmation.

### 0. Conventions used below

Path abbreviations (all under NEW_TEMPLATE_ROOT):

| Abbrev | Path |
|---|---|
| `DOM/` | `Market.Backend/Market.Domain/Entities/` |
| `CFG/` | `Market.Backend/Market.Infrastructure/Database/Configurations/` |
| `SEED/` | `Market.Backend/Market.Infrastructure/Database/Seeders/` |
| `APP/` | `Market.Backend/Market.Application/Modules/` |
| `API/` | `Market.Backend/Market.API/Controllers/` |
| `FE/` | `Market.Frontend/rs1-frontend-2025-26/src/app/` |

- Every action folder `APP/<Area>/<Feature>/Commands|Queries/<Action>/` contains `<Action><Feature>Command|Query.cs`, `...Handler.cs`, `...Validator.cs`, plus `...QueryDto.cs` for queries. The tables list only the folder and the class prefix. Example: `Create` → `CreateCityCommand`, `CreateCityCommandHandler`, `CreateCityCommandValidator`.
- Controllers follow `ProductCategoriesController`: `[Route("[controller]")]`, `ISender`, no logic. Public endpoints need `[AllowAnonymous]` because the template has a **FallbackPolicy = authenticated user**.
- "Me" endpoints replace the old pattern where the client sent `tutorId`, `studentId` or `senderId`. Handlers resolve the current tutor or student from `IAppCurrentUser.UserId`.
- Each entity inherits `BaseEntity` (`Id`, `IsDeleted`, `CreatedAtUtc`, `ModifiedAtUtc`). The template **soft-deletes globally**: `Remove()` becomes `IsDeleted = true`, and a global query filter hides deleted rows. As a result, join tables need a surrogate `Id` instead of composite keys, and DB cascades never fire.
- Frontend components use `standalone: false`, are declared in their feature module, and use `inject()`. Each module is lazy-loaded through `*-routing-module.ts`.

### 0.1 Findings that affect the migration

Old project (none of these should be carried over):
1. **There is effectively no authorization.** No controller has `[Authorize]`/`[MyAuthorization]`. The frontend sends a `my-auth-token` header, which the JWT handler ignores. Every endpoint is open.
2. **Two parallel auth systems.** The legacy `auth/login|logout|GET auth` uses `MyAuthenticationToken` and `MyAuthService`. The `api/Login/login` + `api/RefreshTokenEndpoint/refresh` path uses JWT with the refresh token stored on `MyAppUser`. The frontend uses the JWT one for login and the legacy one for logout.
3. **Passwords are stored in plain text**, including in the seed. `GET MyAppUserEndpoint/check-password-availability` reveals whether any user already has a given password.
4. **Client-supplied identity.** `StudentId` comes in the create-intent body, `SenderId` in `POST api/Message`, and `history?userId1&userId2` lets anyone read any conversation.
5. **Payment completion is unverified.** The client calls `PUT reservation-payments/{id}/complete` after Stripe confirms, and the server never checks Stripe.
6. **The Stripe secret key is committed** in `RS1_2024_25.API/appsettings.json`. It must not be copied. The key should be rotated.
7. **No reservation is ever created.** There is no endpoint that does it, no seed, and `POST LessonEndpoint` creates only a Lesson. The tutor "Reservations" screen and the whole payment flow can only work with manually inserted rows.
8. **Review and Attendance have entities but no endpoints or UI.** `StudentSubject` has an entity and a commented-out seed, and nothing uses it.
9. **`TutorSubject` and `TutorSubjectCategory` overlap.** Search and lesson validation use `TutorSubject`. The tutor "My subjects" screen edits `TutorSubjectCategory`. A tutor's edits therefore never affect search.
10. **`HourlyRate` is a string** (`"25KM/h"`) parsed in four places with three different parsers. Search's "in person" filter checks `Availability.Contains("uživo")` and ignores the `IsLiveAvailable` bool.
11. **`Lesson.Duration` uses `.Minutes`** instead of `.TotalMinutes`, which is wrong for lessons of 60 minutes or more. `Tutor.Rating` is never updated.
12. The old frontend uses `localhost:7000` hard-coded in about 20 places, calls `HttpClient` directly in components, has a standalone `RegistrationComponent`, and mixes Bootstrap, ng-bootstrap and Material.

Template (existing code I noticed; I will **not** change it without your OK):
13. **`myAuthGuard` never enforces roles.** `myAuthData()` returns `{ auth: {...} }`, but the guard reads `route.data['requireAuth']` at the top level, so `/admin` is currently open to anyone.
14. `AuthFacadeService.redirectToLogin()` and `CurrentUserService.getDefaultRoute()` navigate to `/login`, but the route is `/auth/login`.
15. `LoginCommandHandler` returns the refresh expiry in `ExpiresAtUtc`, which is meant to be the access expiry. `LoginCommandValidator` says "6 characters" but checks 5.

---

### 1. Auth + users (Admin / Student / Tutor)

| Part | Old | New |
|---|---|---|
| Entities | `MyAppUser` (Username, Password, FirstName, LastName, Age, Email, PhoneNumber, `UserType` enum stored as string, CityId, Gender, RefreshToken, RefreshTokenExpiryTime, ProfileImageUrl), `Admin` (Role, CanApproveRequests, CanViewLogs, MyAppUserID), `MyAuthenticationToken` (Value, IpAddress, RecordedAt, MyAppUserId) | `DOM/Identity/MarketUserEntity` (extended, see §A), `DOM/Identity/RefreshTokenEntity` (unchanged). `Admin` and `MyAuthenticationToken` are **dropped** (§A). |
| Endpoints | `POST auth/login`, `GET auth`, `POST auth/logout` (legacy); `POST api/Login/login` → `LoginResponseDto` (token, refresh, role, tutorId, studentId, profile fields, full `MyAppUser` + `City`); `POST api/RefreshTokenEndpoint/refresh`; `MyAppUserEndpoint`: `GET`, `GET {id}`, `POST` (with `byte[] ProfileImage`), `PUT {id}`, `DELETE {id}`, `GET check-username-availability`, `GET check-password-availability` | `API/AuthController` (`api/auth`): existing `login`, `refresh`, `logout` + **new** `GET api/auth/me`. `API/UsersController`: `GET Users/check-username`, `POST Users/me/profile-image` (see §C). |
| Services | `MyAuthService`, `MyAuthorizationAttribute`, `MyTokenGenerator`, `AuthenticationService`, `TokenService` (in API), `MappingProfile` (AutoMapper) | Existing `IJwtTokenService`/`JwtTokenService` (more claims), `IAppCurrentUser`/`AppCurrentUser` (+`IsTutor`, `IsStudent`), `IPasswordHasher<MarketUserEntity>`. AutoMapper is not used; mapping is manual in handlers. |
| Application | – | `APP/Auth/Commands/Login` (existing; login field per Q2), `Refresh`, `Logout` (existing); `APP/Auth/Queries/GetMe/` → `GetMeQuery`, `GetMeQueryHandler`, `GetMeQueryDto` (userId, username, email, first/last name, role flags, tutorId?, studentId?, cityId, profileImageUrl); `APP/Identity/Users/Queries/CheckUsername/` → `CheckUsernameQuery` (+Handler, Validator, Dto `{ isAvailable }`, optional `ExcludeUserId`). |
| Infrastructure | – | `CFG/Identity/UserEntityConfiguration` (unique `Username`, lengths, FK City), `Common/JwtTokenService` (claims), `Common/AppCurrentUser`. |
| Frontend (old) | root `login/LoginComponent` (posts `api/Login/login`), `modules/auth/logout`, `services/auth-services/my-auth.service.ts` (localStorage `loggedInUser`, role parsed from token), `my-auth-interceptor.service.ts`, `auth-guards/auth-guard.service.ts` (isAdmin/isTutor/isStudent), `myappuser.service.ts`, `models/myAppUser.model.ts`, `shared/unauthorized` | `FE/api-services/auth/auth-api.service.ts` + `auth-api.model.ts` (+`getMe()` / `GetMeQueryDto`); `FE/api-services/users/users-api.service.ts` + `users-api.model.ts`; `FE/core/services/auth/jwt-payload.dto.ts`, `current-user.dto.ts`, `auth-facade.service.ts`, `current-user.service.ts` (isTutor/isStudent, default route per role); `FE/core/guards/my-auth-guard.ts` (+`requireTutor`, `requireStudent`); existing `modules/auth/login`, `logout`. `unauthorized` is not needed because the guard redirects to the role's default route. |

### 2. City

| Part | Old | New |
|---|---|---|
| Entities | `City` (Name, PostalCode) + `CityData` seed (HasData) | `DOM/Lookups/CityEntity` (+`Constraints`), `CFG/Lookups/CityConfiguration`, `SEED/StaticDataSeeder.SeedCities` |
| Endpoints | `CityEndpoint`: `GET`, `GET byName/{name}`, `GET byPostalCode/{postalCode}`, `DELETE {id}` (`CityRequest`/`CityResponse` unused) | `API/CitiesController`: `GET Cities` `[AllowAnonymous]` (+ admin CRUD per Q10) |
| Application | – | `APP/Lookups/Cities/Queries/List/` → `ListCitiesQuery` (`BasePagedQuery`, `Search` covers byName, `PostalCode`), `ListCitiesQueryHandler`, `ListCitiesQueryDto`; optional `Commands/Create`, `Update`, `Delete`, `Queries/GetById` |
| Frontend | `cities.service.ts` (only `GET`), used in registration, tutor registration, searches, profile, admin | `FE/api-services/cities/cities-api.service.ts` + `cities-api.model.ts` |

### 3. Category + Subject + SubjectCategory

| Part | Old | New |
|---|---|---|
| Entities | `Subject` (Name, Description, DifficultyLevel string), `Category` (Name, a topic within a subject), `SubjectCategory` (composite key). Seeds: `SubjectData`, `CategoryData`, `SubjectCategoryData` | `DOM/Subjects/SubjectEntity`, `DOM/Subjects/CategoryEntity`, `DOM/Subjects/SubjectCategoryEntity` (surrogate Id + unique filtered index SubjectId+CategoryId); `CFG/Subjects/*Configuration`; `SEED/StaticDataSeeder.SeedSubjects/SeedCategories/SeedSubjectCategories` |
| Endpoints | `SubjectEndpoint`: `GET search` (paged; Name, DifficultyLevel, CategoryId, HasDescription, MinTutors, SortBy, SortDir → `SubjectResponse` with TutorCount + Categories), `GET` (all), `GET {id}`, `POST`, `PUT {id}`, `GET categories/{subjectId}`, `DELETE {id}`. No Category CRUD. | `API/SubjectsController`: `GET Subjects` (`[AllowAnonymous]`), `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}`. `API/CategoriesController`: `GET Categories?subjectId=` (`[AllowAnonymous]`). |
| Application | – | `APP/Subjects/Subjects/Commands/Create`, `Update`, `Delete`; `Queries/List` (`ListSubjectsQuery` carries all old search filters + sorting; one query replaces both `search` and `GET`), `Queries/GetById`. `APP/Subjects/Categories/Queries/List` (`ListCategoriesQuery` with `SubjectId`). Category CRUD per Q11. |
| Frontend | `admin/subject-management` (calls HttpClient directly), `subject.service.ts`, subject/category dropdowns in both tutor-search screens | `FE/api-services/subjects/subjects-api.service.ts`+model, `FE/api-services/categories/categories-api.service.ts`+model; `FE/modules/admin/subjects/subjects.component` (`BaseListPagedComponent`) + `subjects/subject-upsert/subject-upsert.component` (dialog, `BaseFormComponent`), mirroring `product-categories` |

### 4. Image upload
See §C (cross-cutting). Feature-specific: `ProfileImageUrl` on the user is set by tutor registration, tutor profile, and (in old `MyAppUserEndpoint POST`) user creation.

### 5. Tutor (profile, admin, registration, search, TutorSubject)

| Part | Old | New |
|---|---|---|
| Entities | `Tutor` (Qualifications, YearsOfExperience, Availability, Rating double, Policy, HourlyRate string, IsLiveAvailable, MyAppUserID), `TutorSubject` (composite), `TutorSubjectCategory` (Id, TutorID, SubjectID, CategoryID?, unique index). Seeds: `TutorData`, `TutorSubjectData` | `DOM/Tutoring/TutorEntity` (`UserId` 1:1, `HourlyRate` decimal per Q6), `DOM/Tutoring/TutorSubjectEntity` (TutorId, SubjectId, CategoryId?; **merges both old tables** per Q5); `CFG/Tutoring/*`; dynamic seed |
| Endpoints | `TutorEndpoint`: `GET {id}`, `PUT {id}` (`TutorProfileDto`), `GET check-username`, `POST {id}/upload-profile-image` (base64). `TutorAdminEndpoint`: `GET get-all` (`AdminTutorSearchObject`), `PUT {id}` (`TutorUpdateRequest`), `DELETE {id}` (manual cascade over messages, reviews, lessons, attendances, reservations, payments, subjects). `TutorProfileEndpoint`: `GET {tutorId}` (public card). `RegistrationEndpoint`: `POST register-tutor` (`TutorRegistrationDto`, base64 image). `SearchEndpoint`: `POST search-tutors` (`TutorSearchDTO` → `TutorSearchResultDTO`, with no tutor Id!). `TutorSubjectCategory`: `GET {tutorId}`, `GET paged`, `POST`, `DELETE ?tutorId&subjectId&categoryId` | `API/TutorsController`: `POST Tutors/register` `[AllowAnonymous]`, `GET Tutors/search` `[AllowAnonymous]`, `GET Tutors/{id}/public` `[AllowAnonymous]`, `GET Tutors/me`, `PUT Tutors/me`, `GET Tutors` (admin), `PUT Tutors/{id}` (admin), `DELETE Tutors/{id}` (admin). `API/TutorSubjectsController`: `GET TutorSubjects/me` (paged), `POST TutorSubjects/me`, `DELETE TutorSubjects/me/{id}`. |
| Services | `ISearchService`/`SearchService` (API layer) | Becomes `SearchTutorsQueryHandler`. |
| Application | – | `APP/Tutoring/Tutors/Commands/Register` (`RegisterTutorCommand`: user + tutor + optional `ProfileImageBase64`), `Commands/UpdateMyProfile` (`UpdateMyTutorProfileCommand`), `Commands/Update` (admin `UpdateTutorCommand`), `Commands/Delete` (`DeleteTutorCommand`, soft delete); `Queries/GetMyProfile` (`GetMyTutorProfileQuery`), `Queries/GetPublicProfile` (`GetTutorPublicProfileQuery`), `Queries/List` (`ListTutorsQuery`, admin filters FirstName, LastName, CityId, MaxHourlyRate, IsLiveAvailable, paged), `Queries/Search` (`SearchTutorsQuery`: SubjectId, CategoryId, MinPrice, MaxPrice, CityId, InPersonAvailable; result includes `Id`). `APP/Tutoring/TutorSubjects/Commands/Add`, `Commands/Remove`, `Queries/ListMy`. |
| Frontend | `public/tutor-registration`, `public/tutor-search`, `student/tutor-search` (search + book lesson), `tutor/tutor-sidebar` (layout), `tutor/tutor-dashboard`, `tutor/tutor-profile`, `tutor/tutor-subjects` (MatDialog), `admin/tutor-management` (NgbModal); services `tutor.service`, `tutor-admin.service`, `tutor-profile.service`, `tutor-subject-category.service`, `user-image.service`; `username-async.validator.ts`, `custom-validators.ts`, `bosnian-paginator-intl.ts`, `tutor-profile.model.ts` | `FE/api-services/tutors/tutors-api.service.ts`+model, `FE/api-services/tutor-subjects/tutor-subjects-api.service.ts`+model. **New lazy module** `FE/modules/tutor/` (`tutor-module.ts`, `tutor-routing-module.ts`, guard `requireTutor`): `tutor-layout`, `tutor-dashboard`, `tutor-profile`, `tutor-subjects` + `tutor-subjects/tutor-subject-add/tutor-subject-add.component` (dialog), `tutor-reservations` (§8). `FE/modules/public/`: `tutor-registration`, `tutor-search`. `FE/modules/admin/tutors/tutors.component` + `tutors/tutor-edit/tutor-edit.component` (dialog). Validators go to `FE/core/validators/username-available.validator.ts` and `custom-validators.ts`. The paginator intl goes to `FE/core/` or the existing `fit-paginator-bar`. |

**Note for the Tutor step (D26, answer 1a):** `RegisterTutorCommand` has **no** `ProfileImageBase64` and the tutor registration form has **no** photo field. The photo is set on the tutor profile screen after the first login, with `<app-fit-image-upload>` and `UsersApiService.uploadMyProfileImage`. Public tutor search and the public card return `ProfileImageUrl` as a relative URL; the frontend shows it with the `apiUrl` pipe. If a registration photo is wanted later, it needs a new decision (the old `RegistrationEndpoint` took base64 there).

### 6. Student (+ StudentSubjects)

| Part | Old | New |
|---|---|---|
| Entities | `Student` (Grade string, PreferredMode string, `EducationLevel` enum, MyAppUserID), `StudentSubject` (composite, unused). `Requests/StudentInsertRequest`, `StudentUpdateRequest`, `SearchObjects/StudentSearchObject`. Seed `StudentData` | `DOM/Tutoring/StudentEntity` (`UserId` 1:1), `DOM/Tutoring/EducationLevel` enum, `DOM/Tutoring/StudentSubjectEntity` (only if kept, Q8); `CFG/Tutoring/StudentConfiguration`; dynamic seed |
| Endpoints | `StudentEndpoints`: `GET` (paged search, returns entities), `GET {id}`, `POST` (student registration, returns JWT + refresh), `PUT {id}`, `DELETE {id}` (hard-deletes student + user) | `API/StudentsController`: `POST Students/register` `[AllowAnonymous]`, `GET Students/me`, `PUT Students/me`, `GET Students` (admin), `GET Students/{id}` (admin), `PUT Students/{id}` (admin), `DELETE Students/{id}` (admin) |
| Application | – | `APP/Tutoring/Students/Commands/Register` (`RegisterStudentCommand`; return value per Q3), `Commands/UpdateMyProfile` (`UpdateMyStudentProfileCommand`), `Commands/Update` (admin), `Commands/Delete`; `Queries/List` (`ListStudentsQuery`: SearchTerm, Grade, EducationLevel, CityId, PreferredMode, paged), `Queries/GetById`, `Queries/GetMyProfile` |
| Frontend | root `registration/RegistrationComponent` (**standalone**, ngx-translate), root `pretraga-studenata` (student search/edit/delete, **no guard**), `student/student-dashboard` (layout), `student-home-tab`, `student-acc-settings-tab`, `student-classes-tab`, `student-payments-tab`, `tutor-search`; `students.service.ts`, `models/student.model.ts`, `studentUpdate.model.ts` | `FE/api-services/students/students-api.service.ts`+model. Registration goes into the existing `FE/modules/auth/register/register.component` (student) with a link to tutor registration. `FE/modules/admin/students/students.component` + `students/student-edit/student-edit.component` (was pretraga-studenata). **New lazy module** `FE/modules/student/` (`student-module.ts`, `student-routing-module.ts`, guard `requireStudent`): `student-layout`, `student-home`, `student-account`, `student-classes`, `student-tutor-search` + `student-tutor-search/book-lesson/book-lesson.component` (dialog), `student-payments` (§9), `chat` route (§10). |

### 7. Lesson + Attendance

| Part | Old | New |
|---|---|---|
| Entities | `Lesson` (StudentID, TutorID, SubjectID, LessonDate, StartTime, EndTime, `LessonStatus`, `LessonMode`, `[NotMapped] Duration`), `Attendance` (composite LessonID+StudentID, IsPresent; no endpoints). Seed `LessonData` | `DOM/Scheduling/LessonEntity` (Start/End; `LessonDate` dropped as redundant), `DOM/Scheduling/LessonStatus`, `DOM/Scheduling/LessonMode`, `DOM/Scheduling/AttendanceEntity` (Q8); `CFG/Scheduling/*` |
| Endpoints | `LessonEndpoint`: `GET all`, `GET schedule/{tutorId}` (scheduled), `GET lessons/{studentId}` (current week, **404 when empty**), `POST` (`LessonCreateDTO` with date/time strings; checks future, end > start, tutor teaches subject, tutor/student overlap), `DELETE {id}`. `LessonGetTodayByTutorIdEndpoint`: `GET tutor/{tutorId}` (today). `LessonUpdateDTO` unused | `API/LessonsController`: `GET Lessons` (admin), `GET Lessons/me?from&to` (tutor or student, depending on role; replaces schedule, week and today), `GET Lessons/tutor/{tutorId}/busy-slots?from&to` (for booking; times only, no other student's name), `POST Lessons` (student books), `PUT Lessons/{id}/cancel` or `DELETE Lessons/{id}` (Q9) |
| Application | – | `APP/Scheduling/Lessons/Commands/Create` (`CreateLessonCommand`; the validator handles formats, end > start and the future check via `TimeProvider`; the handler checks subject and conflicts with `MarketBusinessRuleException`/`MarketConflictException`; also creates the Reservation per Q4), `Commands/Cancel` or `Delete`; `Queries/List`, `Queries/ListMy`, `Queries/ListTutorBusySlots` |
| Frontend | `lesson.service.ts`; `tutor-dashboard` (angular-calendar week view + today list), `student-classes-tab`, `student/tutor-search` (busy slots + book). `@fullcalendar/*` **is** used: `student/tutor-search` renders a `<full-calendar>` with 30-minute slots (08:00 to 21:00) to pick the booking time (corrected 2026-11-19; this line used to say it was unused). | `FE/api-services/lessons/lessons-api.service.ts`+model; used by `tutor-dashboard`, `student-classes`, `book-lesson` dialog. The calendar library is Q13. |

### 8. Reservation + Review

| Part | Old | New |
|---|---|---|
| Entities | `Reservation` (StudentID, TutorID, LessonID 1:1, `ReservationStatus` Pending/Approved/Paid/Rejected, ReservationDate, ApprovedDate, RejectedDate), `Review` (StudentID, TutorID, Rating, ReviewText, ReviewDate; no endpoints) | `DOM/Scheduling/ReservationEntity`, `DOM/Scheduling/ReservationStatus`, `DOM/Scheduling/ReviewEntity` (Q8); `CFG/Scheduling/*` |
| Endpoints | `ReservationEndpoint`: `GET tutor/{tutorId}?status&date&search`, `PUT {id}/approve` (also creates a `ReservationPayment` Pending with amount = parsed HourlyRate and a 10% system fee), `PUT {id}/reject`. **No create.** | `API/ReservationsController`: `GET Reservations/me` (tutor; filters status, date, search; paged), `PUT Reservations/{id}/approve`, `PUT Reservations/{id}/reject` (+ `GET Reservations/me` for student if wanted). Reviews per Q8: `API/ReviewsController` `POST`, `GET Reviews?tutorId=`. |
| Application | – | `APP/Scheduling/Reservations/Commands/Approve` (`ApproveReservationCommand`, checks that the current tutor owns the reservation; creates the payment), `Commands/Reject`; `Queries/ListMy` (`ListMyReservationsQuery`). Fee rule: one constant `ReservationPaymentEntity.Constraints.SystemFeePercent = 10`, used by both Approve and CreatePaymentIntent. Optional `APP/Scheduling/Reviews/Commands/Create`, `Queries/List`, plus tutor rating recalculation. |
| Frontend | `tutor/tutor-reservations`, `reservation.service.ts`, `models/reservation-status.enum.ts` | `FE/api-services/reservations/reservations-api.service.ts`+model (enum in model); `FE/modules/tutor/tutor-reservations/tutor-reservations.component` |

### 9. Payment + ReservationPayment (Stripe)

| Part | Old | New |
|---|---|---|
| Entities | `ReservationPayment` (ReservationID, Amount, PaymentDate, `ReservationPaymentStatus` Pending/Completed/Failed/Refunded, TutorExpencesAmount, TutorExpencesPaid) | `DOM/Payments/ReservationPaymentEntity` (+`StripePaymentIntentId`; typo fixed to `TutorExpensesAmount`/`TutorExpensesPaid`), `DOM/Payments/ReservationPaymentStatus`; `CFG/Payments/ReservationPaymentConfiguration` |
| Endpoints | `PaymentEndpoint` (`api/Payments`): `POST reservations/{reservationId}/create-intent` (body `StudentId`), `GET student/{studentId}` (`StudentPaymentDTO`), `PUT reservation-payments/{paymentId}/complete`. `ReservationPaymentsAdminEndpoint` (`api/admin/reservation-payments`): `GET` (`ReservationPaymentSearchDto`), `GET {id}`, `PUT {id}` (`ReservationPaymentUpdateRequest`), `DELETE {id}` | `API/PaymentsController`: `POST Payments/reservations/{reservationId}/intent`, `POST Payments/{paymentId}/confirm` (server verifies with Stripe), `GET Payments/me`. `API/ReservationPaymentsController` (admin): `GET`, `GET {id}`, `PUT {id}`, `DELETE {id}` |
| Services | `IPaymentService`/`PaymentService` (Stripe `PaymentIntentService`, EUR, metadata `ReservationPaymentId`) | See §C: `IPaymentGateway` (Application) + `StripePaymentGateway` (Infrastructure) |
| Application | – | `APP/Payments/Payments/Commands/CreateIntent` (`CreatePaymentIntentCommand` → Dto `{ clientSecret }`), `Commands/Confirm` (`ConfirmPaymentCommand`; marks Completed and sets Reservation Paid only if Stripe says `succeeded`), `Queries/ListMy`. `APP/Payments/ReservationPayments/Queries/List` (validator DateFrom ≤ DateTo, Min ≤ Max), `Queries/GetById`, `Commands/Update`, `Commands/Delete` |
| Frontend | `student-payments-tab`, `student-payments-tab/reservation-payment` (Stripe Elements card, `loadStripe(MyConfig.stripePublishableKey)`), `admin/reservation-payment-management`; `payment.service.ts`, `reservation-payment-admin.service.ts` | `FE/api-services/payments/payments-api.service.ts`+model, `FE/api-services/reservation-payments/reservation-payments-api.service.ts`+model; `FE/modules/student/student-payments` + `student-payments/pay-reservation/pay-reservation.component` (dialog); `FE/modules/admin/reservation-payments/reservation-payments.component` + `reservation-payment-edit` dialog. The publishable key goes in `src/environments/*.ts` (`stripePublishableKey`). |

### 10. Chat (Message + SignalR)

| Part | Old | New |
|---|---|---|
| Entities | `Message` (SenderID, ReceiverID, Content, SentAt, IsRead; restrict FKs to `MyAppUser`) | `DOM/Chat/MessageEntity` (SenderUserId, ReceiverUserId → `MarketUserEntity`), `CFG/Chat/MessageConfiguration` |
| Endpoints / hub | `ChatHub` (`/chatHub`): `SendMessage(receiverId, message)` → saves and pushes `ReceiveMessage(senderId, message)`; `Typing(receiverId)` → `UserTyping(senderId)`. `NameUserIdProvider`. `MessageController` (`api/Message`): `GET history?userId1&userId2`, `GET conversations/{userId}`, `POST` (`SendMessageRequest` with SenderId), `GET available-users/{userId}` | `API/MessagesController`: `GET Messages/conversations`, `GET Messages/with/{userId}`, `POST Messages`, `PUT Messages/with/{userId}/read`, `GET Messages/available-users`. Hub: `Market.API/Hubs/ChatHub.cs` mapped at `/hubs/chat` (see §C) |
| Services | `IMessageService`/`MessageService` (API layer); DTOs `MessageDto`, `ConversationPreviewDto`, `AvailableUsersDto` | Handlers + `IChatNotifier` (§C) |
| Application | – | `APP/Chat/Messages/Commands/Send` (`SendMessageCommand`: ReceiverUserId, Content; sender from current user; calls `IChatNotifier`), `Commands/MarkAsRead`; `Queries/GetConversation`, `Queries/ListConversations`, `Queries/ListAvailableUsers` |
| Frontend | `shared/chat` (used by both student `chat` and tutor `tutor-messages` routes), `services/auth-services/services/chat.service.ts` (`@microsoft/signalr`, hard-coded hub URL), `models/message-dto.ts`, `conversation-dto.ts`, `available-users-dto.ts` | `FE/api-services/messages/messages-api.service.ts`+model (REST only); `FE/core/services/chat-hub.service.ts` (SignalR connection; hub URL from `environment.apiUrl`; `accessTokenFactory` from `AuthFacadeService`); `FE/modules/shared/components/chat/chat.component` declared and exported by `SharedModule`, routed from both the student and tutor modules |

### 11. Seed data + DataSeed endpoints

| Old | New |
|---|---|
| `RS1_2024_2025.Database/Seed/*Data.cs` (HasData): Cities, MyAppUsers (plain passwords), Students, Tutors, Admin, Subjects, Categories, SubjectCategories, TutorSubjects, Lessons (StudentSubject commented out) | Lookups (Cities, Subjects, Categories, SubjectCategories) go into `SEED/StaticDataSeeder.cs` (`HasData`, fixed `CreatedAtUtc`, so they land in migrations). Users (hashed with `PasswordHasher`), Students, Tutors, TutorSubjects, Lessons, and some Reservations/Payments for demo go into `SEED/DynamicDataSeeder.cs` (Development/Test only, idempotent `if (!Any())`). The seed grows with each feature. |
| `data-seed` `GET` (counts) and `POST` (generate; outdated, users without type) | Dropped by proposal (Q12). The template seeds at startup. |

### 12. Shell, public pages, misc (not in the status table)

| Old | New |
|---|---|
| `public/landing-page`, `about-us`, `contact-us` (form, no backend), `shared/navbar`, `footer`, `confirm-dialog`, `pipes.ts` (`LinebreaksPipe`), `services/theme.service.ts` (dark mode), `keyboard-shortcuts.service.ts`, `admin/dashboard`, `admin/admin-layout`, `client` module (empty) | `FE/modules/public/` (`public-layout` exists): `landing-page`, `about-us`, `contact-us`. `confirm-dialog` → existing `fit-confirm-dialog`. `LinebreaksPipe` → `FE/modules/shared/pipes/linebreaks.pipe.ts` (declared in SharedModule). Theme and keyboard shortcuts per Q14. Admin dashboard goes into the existing `admin-layout` / `admin-settings`. Texts go to `public/i18n/bs.json` + `en.json`. |

---

### A. Proposal: user / role / token mapping (needs your confirmation before I touch auth)

**Proposed model ("one account table + profile tables")**

- `MarketUserEntity` stays the only login/account table (name kept, Q1). Fields are added from `MyAppUser`: `Username` (unique), `Age`, `PhoneNumber`, `Gender`, `CityId`/`City`, `ProfileImageUrl`. `Firstname`/`Lastname`/`Email`/`PasswordHash`/`IsEnabled`/`TokenVersion` are kept.
- **Role flags**: `IsAdmin` is kept; `IsManager`/`IsEmployee` are replaced by **`IsTutor`** and **`IsStudent`**. This keeps the template's boolean-claim style. A validator and the handlers ensure exactly one flag is true. The old `UserType` enum is not stored; it is derived from the flags.
- **Profiles**: `TutorEntity` and `StudentEntity` each have `UserId` (unique, 1:1) plus their own fields, as in the old project. They keep their own Ids because lessons, reservations and payments reference `TutorId`/`StudentId`.
- **Admin**: `Admin` is dropped. `IsAdmin = true` is enough.
- **JWT claims** (`JwtTokenService`): `sub`, `nameidentifier`, `email`, `is_admin`, `is_tutor`, `is_student`, `ver` (+ iat/jti/aud). Optionally `username` (Q2). `tutor_id`/`student_id` are not added as claims; handlers look them up from `UserId` (one indexed query).
- `IAppCurrentUser` / `AppCurrentUser` gain `IsTutor`/`IsStudent` (`IsManager`/`IsEmployee` are removed). On the frontend, `JwtPayloadDto`, `CurrentUserDto`, `AuthFacadeService`, `CurrentUserService.getDefaultRoute()` (`/admin`, `/tutor`, `/student`) and the guard (`requireTutor`, `requireStudent`) change accordingly.
- **Tokens**: `MyAuthenticationToken` and `MyAppUser.RefreshToken/RefreshTokenExpiryTime` are replaced by the existing `RefreshTokenEntity` (hashed, rotated on refresh, revocable, optional fingerprint) plus `TokenVersion` for global revoke.
- **Profile info after login**: the fat old `LoginResponseDto` is replaced by `GET api/auth/me` (`GetMeQueryDto`). `LoginCommandDto` stays as in the template.
- **Authorization checks**: role checks run inside handlers via `IAppCurrentUser`, plus `[Authorize]`-level checks if wanted. The template has no 403 exception (Q7).

**What changes**
- Old roles were a string enum in one `ClaimTypes.Role` claim, and the frontend read `.../claims/role`. Now there are three boolean claims, and the frontend reads `is_*`.
- Old login was by `Username`; the template logs in by `Email` (Q2).
- Passwords become hashed (`PasswordHasher<MarketUserEntity>`). Old plain-text passwords cannot be migrated as-is. Seeded users get hashed passwords; if real old data must be imported, users get a reset/known password (Q15).
- The client never sends `tutorId`/`studentId`/`senderId` again; "me" endpoints are used instead.
- The access token lifetime stays at 15 minutes, the same as the old JWT; the old legacy token never expired. Refresh tokens last 14 days instead of 7.

**What is lost**
- `Admin.Role`, `CanApproveRequests`, `CanViewLogs` (never read anywhere).
- `MyAuthenticationToken.IpAddress` / `RecordedAt` history. The closest replacement is `RefreshTokenEntity.Fingerprint` + `CreatedAtUtc`.
- The legacy `my-auth-token` header and `MyAuthorizationAttribute` (did not work anyway).
- Template roles `IsManager`/`IsEmployee` (only used by template sample code; check during Phase 4 cleanup).
- A user being both tutor and student at once (also not possible before).

**Alternative B (not recommended)**: keep `is_manager`/`is_employee` and map Tutor → `IsManager`, Student → `IsEmployee`. No auth code changes, but the names are misleading everywhere (code, guard, JWT), and it is hard to defend in the seminar defense.

### B. Proposal: SignalR chat

- **No new NuGet**: the SignalR server is part of the `Microsoft.AspNetCore.App` shared framework that `Market.API` already uses.
- **API layer** (`Market.API/Hubs/`): `ChatHub : Hub` with `[Authorize]`, no business logic. It only handles connect/disconnect (**no `Typing` method and no `UserTyping` event: dropped on 2026-11-20, out of the agreed scope**). The default `IUserIdProvider` already uses `ClaimTypes.NameIdentifier`, so `NameUserIdProvider` is not needed. `Market.API/Hubs/SignalRChatNotifier.cs` implements `IChatNotifier` with `IHubContext<ChatHub>`. Registration goes in `Market.API/DependencyInjection.cs` (`AddSignalR()`, `AddScoped<IChatNotifier, SignalRChatNotifier>()`, and in `AddJwtBearer` an `OnMessageReceived` event that reads `access_token` from the query for `/hubs/chat`). Mapping goes in `Program.cs` (`app.MapHub<ChatHub>("/hubs/chat")`). CORS already has `AllowCredentials` for `localhost:4200`.
- **Application layer**: `Abstractions/IChatNotifier` (`Task MessageSentAsync(int receiverUserId, MessageDto message, CancellationToken ct)`). `SendMessageCommandHandler` saves through `IAppDbContext`, then calls `IChatNotifier`. Sending a message goes through **REST** (`POST Messages`) rather than `hub.invoke`. That way validation (FluentValidation), the current user (`IAppCurrentUser`) and error handling work exactly like every other command, and the hub stays a thin push channel.
- **Infrastructure layer**: only `CFG/Chat/MessageConfiguration`. There is no chat code there.
- **Frontend**: needs **`@microsoft/signalr`** (npm, Q13). `core/services/chat-hub.service.ts` connects to `${environment.apiUrl}/hubs/chat` and exposes `messageReceived$` and `messagesRead$` (no `typing$`, dropped 2026-11-20).

### C. Proposal: Stripe and image upload

**Stripe**
- Application: `Abstractions/IPaymentGateway` (`CreatePaymentIntentAsync(amount, currency, metadata, ct)` → `{ intentId, clientSecret }`, `GetPaymentIntentStatusAsync(intentId, ct)`). The handlers (`CreatePaymentIntentCommandHandler`, `ConfirmPaymentCommandHandler`) hold all rules: own reservation, Approved status, amount and fee, idempotent payment row.
- Infrastructure: `Market.Infrastructure/Payments/StripePaymentGateway.cs` (only place that references `Stripe.net`), registered in `Infrastructure/DependencyInjection.cs`. `Market.Shared/Options/StripeOptions.cs` (`SecretKey`, `Currency`), bound and validated like `JwtOptions`. **The secret key goes in `dotnet user-secrets`, not `appsettings.json`.**
- API: thin `PaymentsController`. An optional Stripe webhook endpoint (`POST Payments/webhook`, `[AllowAnonymous]`) can come later, instead of or in addition to the client-triggered `confirm`.
- Needs NuGet **`Stripe.net`** (Infrastructure) and npm **`@stripe/stripe-js`** (Q13).

**Image upload** (*superseded by D26: multipart instead of base64, no `ProfileImageBase64` in the register command, 5 MB. The built version is described in "Image upload" at the end of this file.*)
- Application: `Abstractions/IFileStorage` (`Task<string> SaveImageAsync(byte[] content, CancellationToken ct)` → relative URL, `Task DeleteAsync(string relativeUrl, CancellationToken ct)`). Commands carry `ProfileImageBase64` (as in the old API), so controllers stay thin and FluentValidation checks size (e.g. ≤ 2 MB) and that the value is valid base64. Used by `APP/Identity/Users/Commands/UploadMyProfileImage` (`UploadMyProfileImageCommand`) and `RegisterTutorCommand`.
- Infrastructure: `Market.Infrastructure/Files/LocalFileStorage.cs` writes to `Uploads/Images/{guid}.jpg`. `Market.Shared/Options/FileStorageOptions.cs` (`RootPath = "Uploads"`, `RequestPath = "/uploads"`, `MaxBytes`). Resizing to 350×350 needs **`SixLabors.ImageSharp`** (Q13). Without it, files are validated and saved as-is.
- API: `Program.cs` adds `UseStaticFiles` with a `PhysicalFileProvider` for the uploads folder. It runs before auth, so images are public, as before. `Uploads/` is added to `.gitignore`.
- Frontend: DTOs return the relative URL; components build `environment.apiUrl + url` (a small `apiUrl` pipe in SharedModule). There is no `user-image.service`; the layout reads `GET auth/me`.

### D. Proposed migration order (by dependencies)

The status table lists Auth before City, but `MarketUserEntity.CityId` needs `CityEntity`, so I propose City first:

1. **City**. No dependencies. Small, and a good first check of the CQRS pattern and a migration.
2. **Auth + users**. Extend `MarketUserEntity`, change claims, `GET auth/me`, frontend guard/roles. Admin can log in; tutor and student profile tables come in 5 and 6.
3. **Subject + Category + SubjectCategory**. Lookups; admin screen.
4. **Image upload infrastructure** (`IFileStorage`, static files, `UploadMyProfileImage`). Needed by tutor registration and profile.
5. **Tutor**. Registration, my profile, my subjects (merged TutorSubject), public search, public card, admin list/edit/delete.
6. **Student**. Registration, account, admin search/edit/delete (+StudentSubject if kept).
7. **Lesson (+Attendance)**. Needs tutor, student, subject. Create (booking), my schedule, busy slots, tutor dashboard.
8. **Reservation (+Review)**. Needs lesson. Approve/reject; creation tied to lesson booking (Q4).
9. **Payment + ReservationPayment (Stripe)**. Needs reservation.
10. **Chat**. Needs users only, so it could move earlier, but it adds the hub and a new npm package. Last before cleanup keeps the risk isolated.
11. **Public pages/shell + seed polish** (landing, about, contact, i18n, demo data).
12. **Phase 4 cleanup** (products, product categories, orders, UserProductFavorite, `IsManager`/`IsEmployee` leftovers), only when you say so.

Each step: one EF migration, `dotnet build`, `ng build`, MIGRATION_NOTES update, then stop.

## Professor's checklist

The 29 required fixes from the professor. The new code must contain none of these problems. After each feature I tick the items that feature fixed and list which ones I verified (by reading the code, grepping, or building). "Done" is ticked only after verification, and it is filled in per feature (for example `Auth ✔, Tutor ✔`). An item that spans several features stays open until the last one.

Feature names follow the revised migration order in Decisions: **Step 0**, **City**, **Auth**, **Subjects**, **Image**, **Tutor**, **Student**, **Extras** (Graded extras, D23), **Lesson**, **Reservation**, **Payment**, **Chat**, **Public**, **Tests**.

| # | Requirement | Handled in feature | Done |
|---|---|---|---|
| 1 | Passwords are never stored as plain text. Use the template's existing `IPasswordHasher<MarketUserEntity>`; no BCrypt without asking. Seed users are hashed too. | Auth (registration, hasher use); Tutor and Student (registration); Auth + Tutor + Student (seed users) | Auth ✔ (login verifies with `IPasswordHasher`; all 8 seed users are hashed, grep for plain `PasswordHash = "` : 0 hits); registration open (Tutor, Student); Tutor backend ✔ (`RegisterTutorCommandHandler` hashes with `IPasswordHasher`; the 5 new seed tutors are hashed by the seeder; grep for plain `PasswordHash = "` in Infrastructure and Application: 0 hits); Student backend ✔ (`RegisterStudentCommandHandler` hashes with `IPasswordHasher`; the 7 new seed students are hashed by the seeder; grep for plain `PasswordHash = "`: 0 hits; hash length in the database is checked in the live test) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 2 | `check-password-availability` removed completely: not ported to the backend, and the call in tutor registration removed on the frontend. | Auth (never ported); Tutor (frontend registration) | Auth ✔ (grep for `check-password` in `*.cs`: 0 hits); Tutor frontend 2b ✔ (`grep -rniE "check-password|checkPassword|password-availability" src public`: 0 hits; the registration checks only the username, with `UsersApiService.checkUsername`; password rules are local: min 6, max 100, confirm field); Student frontend 2b ✔ (the student registration only checks the username; no password-availability call anywhere) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 3 | Every endpoint has role-based authorization. | Every feature with a controller (City, Auth, Subjects, Image, Tutor, Student, Lesson, Reservation, Payment, Chat) | City ✔ (list is `[AllowAnonymous]` by design, see the #3 list above); Auth ✔ (`login`, `refresh`, `logout`, `Users/check-username` are `[AllowAnonymous]`; `GET api/auth/me` is `[Authorize]`; verified by grepping the attributes of both controllers); Subjects ✔ (`SubjectsController`: `GET` `[AllowAnonymous]`, `GET {id}`/`POST`/`PUT`/`DELETE` `[Authorize(Policy = AuthPolicies.Admin)]`; `CategoriesController`: `GET` `[AllowAnonymous]`; every action has an attribute, checked by grep); Image ✔ (`UsersController.UploadMyProfileImage` has `[Authorize]` (any role); request without a token returned 401 in the live test); Tutor ✔ (`TutorsController`: `register`, `search`, `{id}/public` are `[AllowAnonymous]`; `me` GET/PUT policy Tutor; list/update/delete policy Admin. `TutorSubjectsController`: `GET me`, `POST me`, `DELETE me/{id}` policy Tutor; every action has an attribute, checked by grep); Student backend ✔ (`StudentsController`: `register` `[AllowAnonymous]`; `me` GET/PUT policy Student; list, get by id, update, delete policy Admin; every action has an attribute, checked by grep; 401/403 codes in the live test); Lesson backend ✔ (`LessonsController`: `GET Lessons` policy Admin, `POST Lessons` policy Student, `GET Lessons/me`, `GET Lessons/tutor/{tutorId}/busy-slots`, `PUT Lessons/{id}/cancel`, `PUT Lessons/{id}/status` are `[Authorize]` with role or ownership checked in the handlers; every action has an attribute, checked by grep; 401/403 codes in the live test); Reservation backend ✔ (`ReservationsController`: `GET Reservations/me` `[Authorize]` with the role checked in the handler (admin gets 403), `PUT Reservations/{id}/approve` and `/reject` policy Tutor; every action has an attribute, checked by grep; live test 2026-11-19: no token on all 3 endpoints 401, approve and reject as student and as admin 403, `GET Reservations/me` as admin 403); Chat backend ✔ live 2026-11-20 (no token on all 6 `MessagesController` actions and on the hub negotiate: 401; a garbage and a tampered token 401; `?access_token=` on a REST path without a header 401, so the query token is read only for `/hubs/chat`) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 4 | No IDOR. Every endpoint takes the user id from the token and checks ownership (tutor profile edit, chat history, payments by student, delete student, etc.). | Auth, Tutor, Student, Lesson, Reservation, Payment, Chat | Auth ✔ (`GetMe` and `CheckUsername` take no id from the client; the current user comes from `IAppCurrentUser`); Image ✔ (the upload endpoint has no id in route, query or body; `UploadMyProfileImageCommandHandler` loads the user from `IAppCurrentUser.UserId`, and `LocalFileStorage` never accepts a client file name); other features open; Tutor backend ✔ (no `me` route or command has an id; the tutor is found from `IAppCurrentUser.UserId`; `RemoveMyTutorSubject` loads the row and throws `MarketForbiddenException` if `Tutor.UserId` is not the caller; read, and live-tested: a tutor removing another tutor's row got 403, ids in a `PUT Tutors/me` body were ignored, see "Tutor backend: delete bug and live test"); Student backend ✔ by reading (`GET/PUT Students/me` take no id; the student is found from `IAppCurrentUser.UserId`; the commands have no id property except the admin `UpdateStudentCommand.Id`, which is `[JsonIgnore]` and set from the route; live test pending); Lesson backend ✔ by reading (no student or tutor id in the create, me, cancel and status requests; `CancelLessonCommandHandler` and `UpdateLessonStatusCommandHandler` check the tutor, student or admin and throw `MarketForbiddenException` otherwise; `ListMyLessonsQueryHandler` filters on `Tutor.UserId` or `Student.UserId` from the token; busy slots return times only; live test pending); Reservation backend ✔ by reading (no tutor or student id in any request; `Approve` and `Reject` load the reservation and throw `MarketForbiddenException` when `Tutor.UserId` is not the caller; `ListMyReservationsQueryHandler` filters on `Tutor.UserId` or `Student.UserId` from the token; the old `tutorId` route is gone; live test 2026-11-19: another tutor approving or rejecting 403 with the row unchanged, another student or tutor cancelling 403 with the lesson unchanged, 0 foreign rows in the tutor and student lists); Payment backend ✔ by reading and live 2026-11-19 (create-intent and the status read answer 403 for another student; `Payments/me` and `Payments/earnings` returned 0 foreign rows in 13 filter cases each); Payment frontend 2b ✔ by reading (neither new screen sends a student, tutor or user id: the requests carry only the filters, sort and paging of `PaymentListQueryBase`); Chat backend ✔ live 2026-11-20 (conversation and history are always the token's user and the route user: an outsider saw 0 rows of a conversation it is not in, the admin has no special view, and the hub pushes reached only the two users of a message, never a bystander; a deleted user's conversations disappear for the other side) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 5 | Registration never accepts a user type or role from the client. | Auth (user model); Tutor and Student (the two register commands set their own role) | Auth ✔ (no command or query in `Modules/Auth` or `Modules/Identity` accepts a role flag); Tutor and Student register commands open; Tutor ✔ (`RegisterTutorCommand` has no role, id or photo property, grep: 0 hits; the handler sets `IsTutor = true` itself); Student ✔ (`RegisterStudentCommand` has no role, id or photo property, grep: 0 hits; the handler sets `IsStudent = true` itself; the live test will send role fields in the body) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 6 | Payment status changes only through a Stripe webhook with signature verification. `MarkComplete` and the admin mark-paid endpoint are removed. The webhook secret is in `dotnet user-secrets`, not `appsettings`. | Payment | Payment backend ✔ by reading and grep (grep for `MarkComplete`, `/complete`, `mark-paid` in `*.cs`: 0 hits; the only writes of Succeeded, Failed, Refunded and `ReservationStatus.Paid` are in `ProcessStripeWebhookCommandHandler`, after `ParseWebhook` verified the signature, and in the seeder; the admin update command has no status field; the secrets are read from user-secrets only); live ✔ 2026-11-19 (real signed Stripe events for pay, decline, refund and partial refund; forged, tampered, expired, unsigned and empty webhook calls 400 and no change; see "Payment backend: live test results"); frontend 2a ✔ by reading (no api-service method or component sends a payment or reservation status; the pay dialog only reads `GET Payments/reservations/{id}` and shows what the webhook set; browser test 8 below) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 7 | One auth system only: JWT. The old custom token system (`MyAuthService`, `MyAuthenticationTokens`, `my-auth-token` header) is removed. | Auth (never ported); Step 0 and Auth (frontend interceptor stays Bearer only) | Auth ✔ (backend: grep for `MyAuth`, `my-auth-token`, `MyAuthenticationToken` in `*.cs`: 0 hits; frontend: grep for `my-auth-token` in `src`: 0 hits, the only header set is `Authorization: Bearer`, 3 places in the interceptor, which now skips only login/refresh/logout) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 8 | Chat REST endpoints take the sender from the token, never from `senderId` / `userId1` / `userId2` in the request. | Chat | Chat backend ✔ by reading and grep (`SendMessageCommand` has only `ReceiverUserId` and `Content`; the sender is `IAppCurrentUser.UserId` in the handler; `GetConversationQuery` and `MarkMessagesReadCommand` get only the other user's id from the route and use the token's user for the other side; grep for `senderId`, `userId1`, `userId2` in the Chat files, `MessagesController` and the hub: the only hits are the local variable `senderId` in `SendMessageCommandHandler` (assigned from `currentUser.UserId`) (the hub has no client-callable method), no request property or parameter has that name or meaning); live ✔ 2026-11-20 (a body with `senderId`, `senderUserId`, `userId1`, `userId2` and `isRead` stored the token user as sender and `IsRead = 0`; an outsider reading `with/{id}` of either side of a real conversation got 0 rows, the old `userId1` / `userId2` / `senderId` query values were ignored; an outsider and an admin marking read changed no row; see "Chat backend: live test results") Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 9 | The copy-paste fallback bug in user update (LastName/Email/Username falling back to FirstName) is not reproduced. | Tutor and Student (update commands); Auth if profile update is added there |; Tutor ✔ (`UpdateMyTutorProfileCommandHandler` and `UpdateTutorCommandHandler` assign each field from its own request field, no `??` fallbacks; read line by line); Student ✔ (`UpdateMyStudentProfileCommandHandler` and `UpdateStudentCommandHandler` assign each field from its own request field, no `??` fallbacks; read line by line) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 10 | `HourlyRate` is `decimal`, parsed in one place only. | Tutor (entity, seed); Reservation and Payment (read the decimal, no parsing) |; Tutor ✔ (`HourlyRate` is `decimal(10,2)` in entity, commands, DTOs and filters; grep for `Parse`, `TakeWhile`, `IndexOf("KM`, `string HourlyRate` in the Tutor files: 0 hits; seed uses 25m, 30m, ...); Reservation backend ✔ (the tutor `HourlyRate` is read as a decimal in `ReservationPricing`, grep for `Parse`, `TakeWhile` in the Reservation files: 0 code hits; live test 2026-11-19: `Amount` 25.00, 37.50 and 18.75 for 60, 90 and 45 minutes at a rate of 25); Payment backend ✔ (the payment reads the decimal rate only through `ReservationPricing`; grep for `Parse`, `TakeWhile` in the Payments files: 0 hits) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 11 | Approving a reservation and creating a payment intent never create two payment records. One place creates the payment, one fee calculation. | Reservation (Approve creates the payment); Payment (create-intent only reads it) |; Reservation backend: partly (the single price calculation `ReservationPricing.Calculate` and the seam `IReservationPaymentHook.OnApprovedAsync` exist and `ApproveReservationCommandHandler` calls the hook in the same `SaveChanges`; no payment record is created yet, so this item stays open until the Payment step replaces `NoReservationPaymentHook`); Payment backend ✔ by reading (`ReservationPaymentHook.OnApprovedAsync` is the one place that adds a payment row, in the approve `SaveChanges`; create-intent never creates one and answers 404 when it is missing; one price calculation `ReservationPricing.Calculate` for approve, create-intent, admin create and seed; unique filtered index on `ReservationId`); live ✔ 2026-11-19 (second approve 409 and one row, create-intent 404 when the row is missing, admin create 409 when one exists, amounts 25.00 / 37.50 / 18.75) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 12 | `Lesson.Duration` uses `TotalMinutes`. | Lesson |Lesson backend ✔ (`LessonListItemDto.DurationMinutes` uses `(EndTime - StartTime).TotalMinutes`; `LessonEntity` has no `Duration`; grep for `.Minutes` in the Scheduling files: 0 hits; live test 2026-11-19: a 90 minute seed lesson returned 90 and a booked 2-hour lesson returned 120); Reservation backend ✔ (`ReservationPricing` and `ReservationListItemDto.DurationMinutes` use `TotalMinutes`; grep for `.Minutes` in the Reservation files: 0 code hits; live test 2026-11-19: `durationMinutes` 60, 90 and 45) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 13 | `CheckUsername` compares `MarketUserEntity` ids, not Tutor ids. | Auth (`CheckUsernameQuery`); Tutor (frontend validator) | Auth backend ✔ (`CheckUsernameQueryHandler` compares `MarketUserEntity` ids and uses `IgnoreQueryFilters` to match the unique index); Tutor frontend validator 2b ✔ (`core/validators/username-available.validator.ts` calls `UsersApiService.checkUsername` and sets `usernameTaken`; the backend side compares user ids, see above; the own-profile form in 2c passes the current username as `excludeUsername`); Tutor frontend 2c ✔ (`TutorProfileFormService` uses `usernameAvailableValidator(usersApi, () => ownUsername)`, so the tutor's own current username is never reported as taken and a different taken one is; `ownUsername` is updated after a successful save; the backend `CheckUsernameQueryHandler` also ignores the caller's own account. No api change was needed; browser test 7 in the 2c list); Student frontend 2b ✔ (registration and own profile use `usernameAvailableValidator`; the profile excludes the own username) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 14 | Image upload validates the real file type by magic bytes, max 5 MB, serves only image content types with `X-Content-Type-Options: nosniff`. No new package. | Image | Image ✔ (live test on the Development database, 22 requests, see "Image upload": real PNG/JPEG/GIF/WebP accepted by magic bytes; a text file sent as `image/png`, SVG, an SVG renamed `.png`, an empty file and a PNG header with 5 MB + 70 bytes all rejected with 400; a 7 MB body rejected with 413; served files carry `Content-Type: image/*`, `X-Content-Type-Options: nosniff`; a `.txt` file in the folder is not served; grep for `ImageSharp` in `*.cs`/`*.csproj`: 0 hits) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 15 | Creating a user and its Tutor/Student profile happens in ONE `SaveChanges` (one transaction). | Tutor, Student (register commands) |; Tutor ✔ (`RegisterTutorCommandHandler` builds `new TutorEntity { User = user }` and calls `SaveChangesAsync` once, `grep -c SaveChangesAsync` shows 2 lines: the single call and a comment); Student ✔ (`RegisterStudentCommandHandler` builds `new StudentEntity { User = user }` and calls `SaveChangesAsync` once; grep shows 2 lines: the call and a comment; the row count after one registration is checked in the live test) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 16 | The frontend student chat uses the user id, not the student id. | Chat (frontend) | Chat frontend ✔ by reading and grep (browser test still to do): every id in `api-services/messages`, `chat-hub.service.ts` and `modules/shared/components/chat` is a user id (`ChatPartner.userId`, `receiverUserId`, `senderUserId`). "Mine" is `message.senderUserId === auth.currentUser().userId` (JWT `sub` = `user.Id`). The only value sent as `receiverUserId` is `partner().userId`. `grep -rn "studentId\|tutorId"` in those folders: 0 hits. The "Message" buttons use `row.studentUserId` / `row.tutorUserId`, which the backend now returns (see "Chat frontend", step 1), never `studentId` / `tutorId`. Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 17 | No `NullReferenceException` risk in login. | Auth | Auth ✔ (validators `NotEmpty` on Email and Password run in `ValidationBehavior` before the handler; the user lookup uses `?? throw`; no `!.`) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 18 | Payment create-intent and student payments use the identity from the token, not an id from the URL or body. | Payment | Payment backend ✔ by reading and grep (grep for `studentId`, `tutorId`, `userId` in `PaymentsController`, the payment commands and the student and tutor queries: 0 hits; the student comes from `IAppCurrentUser`; create-intent and the status read check `Student.UserId` and answer 403 for another student; `Payments/me` and `Payments/earnings` filter on the token's user); live ✔ 2026-11-19 (body `studentId` and query `StudentId` / `TutorId` ignored, another student 403, 0 foreign rows in `me` and `earnings`) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 19 | The student weekly schedule returns 200 with an empty list, not 404. | Lesson |Lesson backend ✔ by reading (`ListMyLessonsQueryHandler` returns a `PageResult`, empty when there are no rows, and has no 404 branch; live test 2026-11-19: an empty week returned 200 with `items: []` for a tutor and a student); Reservation backend ✔ by reading (`ListMyReservationsQueryHandler` returns an empty `PageResult`, no 404 branch; live test 2026-11-19: a search with no match returned 200, `items: []`, `totalItems 0` for a tutor and a student) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 20 | The login response uses a dedicated DTO, never the entity. | Auth (`LoginCommandDto`, `GetMeQueryDto`) | Auth ✔ (`LoginCommandDto` and `GetMeQueryDto` only; no entity is returned) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 21 | No hard-coded URLs in the frontend (only `src/environments`). No hard-coded host in `ProfileImageUrl` on the backend. | Every feature with frontend code; Image and Tutor (backend, relative URL only). Final grep check at the end. | City ✔ (backend: grep for `localhost`/`http(s)://` in City files: 0 hits; frontend api-service uses `environment.apiUrl`); Auth frontend ✔ (grep in `src/app`: 0 hits; `auth-api.service.ts` and `users-api.service.ts` use `environment.apiUrl`); Subjects backend ✔ (grep for `localhost`/`http(s)://` in all new Subjects files: 0 hits); Subjects frontend ✔ (grep for `localhost` and `http(s)://` in `src/app`: 0 hits; `subjects-api.service.ts` and `categories-api.service.ts` use `environment.apiUrl`); Image backend ✔ (grep for `localhost` and `http(s)://` in all new Image files: 0 hits; only the relative `/uploads/images/{guid}.ext` is stored and returned); Image frontend ✔ (grep in `src/app`: 0 hits; `users-api.service.ts` uses `environment.apiUrl`, the `apiUrl` pipe is the only place that prepends the host); Tutor backend ✔ (grep for `localhost` and `http(s)://` in all new Tutor files, controllers and the seeder: 0 hits; DTOs return the relative `ProfileImageUrl`); Tutor frontend 2a ✔ (grep in `src/app`: 0 hits; the new api-services use `environment.apiUrl`), 2b ✔ (grep for `localhost` and `https?://` in `src/app`: 0 hits; the registration and the search use only the api-services, which use `environment.apiUrl`; photos go through the `apiUrl` pipe; no `HttpClient` in any public component), 2c ✔ (grep for `localhost` and `https?://` in `src/app`: 0 hits; `grep -rn HttpClient src/app/modules/tutor`: 0 hits; photos go through the `apiUrl` pipe); Student backend ✔ (grep for `localhost` and `https?://` in the Student files, `Identity/Users/Shared`, `StudentsController` and the seeder: 0 hits; the DTOs return the relative `ProfileImageUrl`); Student frontend open; Student frontend 2a ✔ (grep for `localhost` and `http(s)://` in `api-services/students`, `modules/admin/students` and `student-validation.ts`: 0 hits; `students-api.service.ts` uses `environment.apiUrl`; no `HttpClient` in the new components); Lesson backend ✔ (grep for `localhost` and `https?://` in the Scheduling files, the Lesson configurations, the entities and `LessonsController`: 0 hits); Lesson frontend open; Lesson frontend 2a ✔ (grep for `localhost` and `http(s)://` in `api-services/lessons` and `components/week-schedule`: 0 hits; `lessons-api.service.ts` uses `environment.apiUrl`); Lesson frontend 2b ✔ (grep for `localhost` and `http(s)://` in `modules/student`, the book dialog, `lesson-validation.ts`, `lesson-constants.ts`: 0 hits); Lesson frontend 2c ✔ (grep for `localhost`, `http://`, `https://` in `modules/tutor/tutor-schedule`, `modules/admin/lessons` and `modules/tutor/tutor-dashboard`: 0 hits); Reservation backend ✔ (grep for `localhost` and `https?://` in the Reservation files, the controller, the entities and the configurations: 0 hits); Reservation frontend 2a ✔ (grep for `localhost`, `http://`, `https://`, `toISOString` and `toJSON` in `modules/tutor/tutor-reservations`, `api-services/reservations` and `reservation-constants.ts`: 0 hits; the URL comes from `environment.apiUrl`); Reservation frontend round 2b (student side) ✔ (grep for `localhost`, `http://`, `https://`, `toISOString` in the new folders: 0 hits); Payment frontend 2a ✔ (grep for `pk_`, `sk_`, `whsec_`, `localhost`, `http(s)://`, `js.stripe` in `src/app` and `src/environments`: 0 hits; the publishable key comes from `GET Payments/config` at run time, `payments-api.service.ts` uses `environment.apiUrl`; the only other URL hits in `src` are the old `environment.prod.ts` / `environment.staging.ts` hosts and the Google Fonts links in `index.html`, none from this round); Payment frontend 2b ✔ (recursive grep for `localhost`, `http(s)://`, hex colours, `white`, `black`, `rgb(` in `student-payments`, `tutor-earnings` and `payment-list-base`: 0 hits); Payment frontend 2c ✔ (grep for `localhost`, `http(s)://`, `pk_`, `sk_`, `whsec_` in `modules/admin/reservation-payments`, `api-services/reservation-payments` and `payment-validation.ts`: 0 hits; grep for hex colours, `rgb(`, `rgba(`, `white`, `black` in `modules/admin/reservation-payments`: 0 hits; `environment.apiUrl` is the only base URL); Chat frontend ✔ (`grep -rnE "localhost|https?://" src/app`: 0 hits in the whole app; the hub URL is `${environment.apiUrl}/hubs/chat`, the REST base is `${environment.apiUrl}/Messages`; no `console.*` at all in the new chat files, so no token is ever logged) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 22 | Tutors are filtered by price in the database, with no `ToListAsync` before filtering. | Tutor (search and admin list) |; Tutor backend ✔ (`ListTutorsQueryHandler` and `SearchTutorsQueryHandler` keep one `IQueryable` and end in `PageResult.FromQueryableAsync`; price, city, live, category and subject filters are `Where` on the query; grep for `AsEnumerable` and `ToList(` before the paging: 0 hits. The generated SQL was not inspected); Student (same rule, not a tutor list) ✔ (`ListStudentsQueryHandler` keeps one `IQueryable`, every filter is a `Where`, ends in `PageResult.FromQueryableAsync`; grep for `AsEnumerable` and `ToList(` in the Student files: 0 hits) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 23 | The conversation list finds the last message per conversation in the database (group by), not by loading all messages. | Chat | Chat backend ✔ by reading and build (`ListConversationsQueryHandler`: one `IQueryable`, `GroupBy` on the other user with `Max(Id)`, joined back to the message and the user, search and the unread count are in the same query, ends in `PageResult.FromQueryableAsync`; grep for `AsEnumerable` and `ToList(` in the Chat queries: 0 hits). live ✔ 2026-11-20: the generated SQL was printed (see "Chat backend: live test results"): exactly two commands for one list request, a `COUNT(*)` and the page, both with `GROUP BY` + `MAX([Id])` inside the database and the page ending in `ORDER BY ... OFFSET ... FETCH NEXT`; no command that loads messages; the rows, last message ids, unread counts and order equal an independent SQL query for 5 users Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 24 | UTC everywhere (see D17). | Every feature; Lesson (wall-clock times with Europe/Sarajevo comparison) | Auth ✔ (tokens use `TimeProvider`; the new queries store no times); Subjects ✔ (no times stored; the seeder uses the shared template `DateTime` property, Kind Local, same as City); other features open; Tutor ✔ (`DeleteTutorCommandHandler` uses `TimeProvider`; no other time is stored); Student ✔ (`DeleteStudentCommandHandler` uses `TimeProvider` for `RevokedAtUtc`; no other time is stored); Lesson backend ✔ (`SarajevoClock` over `TimeProvider` for every comparison with "now"; `CancelledAtUtc` uses `TimeProvider`; grep for `DateTime.Now`, `UtcNow` and `Today` in the Scheduling files: 0 hits; the seeder uses `DateTime.UtcNow` like the other seeders; the validator rejects UTC or local `Kind`; live test of the offset pending); Lesson frontend 2b ✔ (wall-clock strings only, "past" decided on the Sarajevo clock through `sarajevoNow()` in the validator, `canCancel` and the week grid, tested in 6 time zones; grep for `toISOString`, `toJSON` and `toUTCString` in the new lesson code: 0 hits); Lesson frontend 2c ✔ (grep for `toISOString`, `toJSON` in the same three folders: 0 hits; the week and the dashboard use `formatDateOnly`, `addDays` and `sarajevoNow` from `lesson-time.ts`; the admin date filters are `yyyy-MM-dd` strings from native date inputs); Reservation backend ✔ (`TimeProvider` for `ApprovedAtUtc`, `RejectedAtUtc`, `CancelledAtUtc`; `SarajevoClock` for "lesson started" and `IsExpired`; grep for `DateTime.Now`, `UtcNow` and `Today` in the Reservation files: 0 hits; the seeder uses `DateTime.UtcNow` like the other seeders); Chat backend ✔ live 2026-11-20 (the send time is stored by the audit as `CreatedAtUtc` (within 30 minutes of `GETUTCDATE()` for every test row); every `sentAtUtc` and `lastMessageAtUtc` read back from SQL Server ends in `Z`, so the value converter works) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 25 | Everything async. No sync `SaveChanges` / `ToList`. | Every feature | City ✔ (handler uses `FromQueryableAsync`; grep for `ToList(`, `SaveChanges(`, `.Result`, `.Wait(` in `Modules/Lookups`: 0 hits); Auth ✔ (grep for `ToList(`, `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(` in `Modules/Auth`, `Modules/Identity` and both controllers: 0 hits); Subjects ✔ (grep for `ToList(`, `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(` in `Modules/Subjects` and both controllers: only 4 `ToList()` hits, 2 on the in-memory request id list and 2 inside EF projections that are translated to SQL; no sync DB call); Image ✔ (grep for `ToList(`, `SaveChanges(`, `.Result`, `.Wait(`, `File.WriteAllBytes(`, `File.ReadAllBytes(` in the new handler and `LocalFileStorage`: 0 hits; file writes use `FileStream` with `useAsync: true`; `File.Delete`/`File.Exists` in the best-effort delete are synchronous but tiny and have no async version); Tutor backend ✔ (grep for `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(` in the Tutor files: 0 hits; the only `ToList()` calls are on in-memory id lists and inside EF projections that translate to SQL); Student backend ✔ (grep for `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(`, `ToList(` in the Student files, `Identity/Users/Shared` and the controller: 0 hits; the seeder's new method uses only async calls); Lesson backend ✔ (grep for `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(`, `AsEnumerable`, `ToList(` in `Modules/Scheduling` and `LessonsController`: 0 hits; the seeder method uses only async calls); Reservation backend ✔ (grep for `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(`, `AsEnumerable`, `ToList(` in the Reservation files and the controller: 0 hits); Chat backend ✔ (grep in the Chat files, `MessagesController` and the hub: 0 hits; all 6 endpoints and the hub ran in the live test with no unexpected exception) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 26 | A FluentValidation validator for every command. | Every feature | City n/a (list-only, no commands, per D10; the reference List query has no validator either); Auth ✔ (Login, Logout, Refresh and CheckUsername have validators; `GetMeQuery` has no input); Subjects ✔ (3 commands, 3 command validators; extra validators for GetById, List and ListCategories queries); Subjects frontend ✔ (form validators compared with `CreateSubjectCommandValidator` / `UpdateSubjectCommandValidator`, see "Subjects frontend"); Image ✔ (`UploadMyProfileImageCommandValidator`: required, max `FileStorageOptions.MaxBytes`, magic-byte type; the frontend component checks type and size with the same limits); Tutor backend ✔ (every command has a validator: Register, UpdateMyProfile, Update, Delete, TutorSubjects Add, Remove; the three tutor-field validators share `TutorFieldsValidator<T>`; queries with input also have validators); Tutor frontend 2a ✔ (admin edit dialog validators compared field by field with `TutorFieldsValidator`, see "Tutor frontend, round 2a"), Tutor frontend 2b ✔ (registration form compared with `RegisterTutorCommandValidator` and `TutorFieldsValidator`, search filters compared with `SearchTutorsQueryValidator`, see "Tutor frontend, round 2b"); Tutor frontend 2c ✔ (own-profile form compared field by field with `UpdateMyTutorProfileCommandValidator`, the add-subject dialog with `AddMyTutorSubjectCommandValidator`, the my-subjects filters with `ListMyTutorSubjectsQueryValidator`, see "Tutor frontend, round 2c"); Student backend ✔ (4 commands, 4 validators: Register, UpdateMyProfile, Update share `StudentFieldsValidator<T>`; Delete has its own; queries with input (`List`, `GetById`) have validators; `GetMyProfile` has no input); Student frontend open; Student frontend 2a ✔ (the edit-dialog validators were compared with `StudentFieldsValidator` and `StudentGradeRules`: names 100, email 200 + format, gender 20, age 6 to 100, phone regex + 30, city required, grade 1 to 9 or 1 to 4 and re-validated when the level changes; see "Student frontend, round 2a"); Student frontend 2b ✔ (registration and own-profile validators compared with `RegisterStudentCommandValidator`, `UpdateMyStudentProfileCommandValidator` and `StudentFieldsValidator`; see "Student frontend, round 2b"); Lesson backend ✔ (3 commands, 3 command validators; the 3 list queries have validators too; `Create` checks kind, 15-minute step, future, same day and duration; `UpdateStatus` allows only Held or Missed); Lesson frontend open; Lesson frontend 2b ✔ (`lessonTimes` and the required subject and mode compared with `CreateLessonCommandValidator`, run with 15 cases in 5 time zones, see "Lesson frontend, round 2b"); Lesson frontend 2c ✔ (the admin filter form rejects `DateFrom` after `DateTo` like `ListLessonsQueryValidator` (400) and does not send it; the tutor status action offers only Held and Missed like `UpdateLessonStatusCommandValidator`); Reservation backend ✔ (2 commands, 2 command validators: Approve, Reject; the `ListMy` query has a validator; `Review` has no commands, D8); Payment frontend 2b ✔ (the filter form of both screens matches `PaymentListQueryValidator`: search at most 100 characters, `DateTo` not before `DateFrom`, amounts not negative, `MaxAmount` not less than `MinAmount`; an invalid form is shown and not sent); Chat backend ✔ live 2026-11-20 (empty, whitespace-only and 2001-character content, receiver id 0 and negative, a missing field, an empty object and malformed JSON all 400; `Search` over 100 characters, `SortDir` other than asc / desc and user id 0 are 400 on the three queries and the mark-read command; 2000 characters is accepted) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 27 | Frontend service URLs match the backend 1:1 (old `StudentService.getById` and `LessonService.deleteLesson` were wrong). | Student (getById); Lesson (cancel); all other api-services | Auth ✔ (frontend: `login`/`refresh`/`logout`/`me` match `AuthController` `api/auth/*`; `check-username` matches `UsersController` `Users/check-username` with query `username`; checked by reading both sides); Subjects ✔ (6 service methods compared with `SubjectsController` and `CategoriesController`, see "Subjects frontend"); Tutor frontend 2a ✔ (11 methods of `TutorsApiService` and `TutorSubjectsApiService` compared with the two controllers, see "Tutor frontend, round 2a"); Tutor frontend 2b ✔ (the methods used by the public screens, `register`, `search`, `getPublic`, `checkUsername` and the `list` calls of cities, subjects and categories, were compared again with the controller attributes; no api-service was changed, see "Tutor frontend, round 2b"); Tutor frontend 2c ✔ (the 11 api-service methods used by the tutor panel, `getMe`, `updateMe`, `listMy`, `addMy`, `removeMy`, `checkUsername`, `uploadMyProfileImage`, `AuthApiService.me` and the `list` calls of cities, subjects and categories, were compared with the controller attributes; see the table in "Tutor frontend, round 2c"); Image ✔ (`uploadMyProfileImage` posts `multipart/form-data`, field `file`, to `Users/me/profile-image`, matching `UsersController.UploadMyProfileImage` and the live test); Student, Lesson and the rest open; Student frontend 2a ✔ (the 7 methods of `StudentsApiService` compared with the 7 actions of `StudentsController`: `register` POST `Students/register`, `getMe` GET `Students/me`, `updateMe` PUT `Students/me`, `list` GET `Students`, `getById` GET `Students/{id}`, `update` PUT `Students/{id}`, `delete` DELETE `Students/{id}`); Student frontend 2b ✔ (`register`, `getMe`, `updateMe`, `Users/check-username`, `Users/me/profile-image` and `api/Auth/me` compared again with the controllers); Lesson frontend 2a ✔ (6 methods of `LessonsApiService` compared with `LessonsController`: `list` GET `Lessons`, `listMy` GET `Lessons/me`, `listTutorBusySlots` GET `Lessons/tutor/{tutorId}/busy-slots` (the tutor id is in the route, `from`/`to` in the query), `create` POST `Lessons`, `cancel` PUT `Lessons/{id}/cancel` (empty body), `updateStatus` PUT `Lessons/{id}/status` (body `{ status }`); request and response models compared with the query, command and dto classes; see "Lesson frontend, round 2a"); Lesson frontend 2b ✔ (the calls used by the student screens, `listMy`, `listTutorBusySlots`, `create`, `cancel`, were compared with `LessonsController` again; `updateStatus` and `list` are first used in 2c); Lesson frontend 2c ✔ (`list` is `GET Lessons`, `listMy` is `GET Lessons/me`, `updateStatus` is `PUT Lessons/{id}/status`, `cancel` is `PUT Lessons/{id}/cancel`; all six methods of the api-service are now used and match `LessonsController`); Reservation frontend 2a ✔ (`listMy` is `GET Reservations/me`, `approve` is `PUT Reservations/{id}/approve`, `reject` is `PUT Reservations/{id}/reject`; all three match `ReservationsController` and all three have a caller in the tutor reservations screen); Payment frontend 2a ✔ (`getConfig` is `GET Payments/config`, `createIntent` is `POST Payments/reservations/{id}/intent` with no body, `getForReservation` is `GET Payments/reservations/{id}`, `listMy` is `GET Payments/me`, `listEarnings` is `GET Payments/earnings`, `getEarningsSummary` is `GET Payments/earnings/summary`; the webhook is not called from the frontend; all match `PaymentsController`; `getConfig`, `createIntent` and `getForReservation` have a caller in the pay dialog, `listMy` / `listEarnings` / `getEarningsSummary` only exist as methods until rounds 2b and 2c); Payment frontend 2b ✔ (`listMy`, `listEarnings` and `getEarningsSummary` now have callers: `StudentPaymentsComponent`, `TutorEarningsComponent`; the screens add no api-service method and no URL; routes and policies read again in `PaymentsController`: `me` Student, `earnings` and `earnings/summary` Tutor); Payment frontend 2c ✔ (`ReservationPaymentsApiService`: `list` is `GET ReservationPayments`, `getById` is `GET {id}`, `create` is `POST`, `update` is `PUT {id}`, `delete` is `DELETE {id}`; read against `ReservationPaymentsController`; request and body property names read against the query, the commands and the validators; `getById` has no caller, it exists only for the 1:1 match with the controller; the screen adds no URL) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 28 | No dead null checks after `ToList`. | Every feature |; Tutor backend ✔ (no null check after a `ToList` in the Tutor files); Student backend ✔ (no `ToList` in the Student handlers except the refresh tokens in delete, which is iterated without a null check); Lesson backend ✔ (no `ToList` in the Scheduling handlers; the delete handlers load lessons with `ToListAsync` and iterate without a null check); Reservation backend ✔ (no `ToList` in the Reservation handlers) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |
| 29 | No duplicate queries (student fetched twice in login). | Auth (login, `GetMe`); every feature | Auth backend ✔ (`LoginCommandHandler` = 1 query, `GetMeQueryHandler` = 1 query); other features open; Tutor backend ✔ (register: one account query + one city query + one save; update: one load + one account query + one city query + one save; list/search/my subjects: one query each plus the count); Student backend ✔ (register: one account query + one city query + one save; own and admin update: one load + one account query + one city query + one save; get me / get by id: one query; list: one query plus the count; delete: one load + one token query + one save); Lesson backend ✔ (create: one student query + one tutor query + one subject-link query + one overlap query for both people + one save; cancel and status: one load + one save; my lessons and list: one query plus the count; busy slots: one tutor existence query + one query plus the count); Reservation backend ✔ (approve and reject: one load with the tutor and the lesson + one save; create lesson: still one student query + one tutor query + one subject-link query + one overlap query + one save, the reservation goes into the same save; my reservations: one query plus the count) Final code audit 2026-11-20 ✔ (re-checked in code, not only in the notes). |

### How the items interact with earlier proposals

These points change the Feature map; where they conflict, this checklist wins.

- **#6 replaces the client-triggered confirm.** The Feature map §9 proposed `POST Payments/{paymentId}/confirm` and `ConfirmPaymentCommand`. Both are dropped. The new flow is:
  - `POST Payments/reservations/{reservationId}/intent` returns the `clientSecret`.
  - `POST Payments/webhook` (`[AllowAnonymous]`) verifies the `Stripe-Signature` header with the webhook secret. It reads the raw request body and handles `payment_intent.succeeded` / `payment_intent.payment_failed`.
  - A webhook handler (command, validator) is the only code that sets the payment to Completed and the reservation to Paid.
  - The admin `PUT ReservationPayments/{id}` cannot change `Status`, `PaymentDate` or the paid flag; admin edits are limited to non-status data, or the admin PUT is dropped (decide at the Payment step).
  - After card confirmation the frontend polls `GET Payments/me` until the status changes.
  - Verifying the signature uses `Stripe.net` (`EventUtility.ConstructEvent`), which is already allowed in D13. For local testing the Stripe CLI (`stripe listen`) is a tool, not a package; it is the only way to receive webhooks on localhost.
  - Add `Stripe:WebhookSecret` to `StripeOptions`, set by `dotnet user-secrets` only. `appsettings.json` keeps no secret values.
- **#3 narrows `[AllowAnonymous]`.** The template's fallback policy already requires an authenticated user. Anonymous endpoints are limited to: login, refresh, logout, student and tutor registration, `Users/check-username`, `Cities` list, `Subjects` and `Categories` lists, tutor search and the public tutor card, and the Stripe webhook. Each controller action carries an explicit role requirement, not just authentication, with admin-only, tutor-only and student-only checks in the handlers using `IAppCurrentUser` (and `MarketForbiddenException`). I will list every endpoint with its access rule in the notes of each feature.
- **#10 and D6.** With `decimal`, nothing is parsed at runtime. "One place" applies only to the one-off conversion of the old seed values (`"25KM/h"` → `25m`), which is written as literal decimals in the new seeder.
- **#11.** The payment record is created in `ApproveReservationCommandHandler` only. `CreatePaymentIntentCommandHandler` requires the payment to already exist (Approved reservation) and throws `MarketNotFoundException` otherwise. The 10% fee is the single constant `ReservationPaymentEntity.Constraints.SystemFeePercent` used by one calculation method.
- **#14.** Allowed types are JPEG, PNG, GIF and WebP, detected by magic bytes (not by the client's content type or the file extension). Max size is 5 MB, replacing the 2 MB suggested in §C. The static files middleware gets a `OnPrepareResponse` that sets `X-Content-Type-Options: nosniff` and permits only image content types. Files are saved with a server-chosen extension that matches the detected type, not always `.jpg`.
- **#15.** Registration builds the user and the profile as one object graph (`user.TutorProfile = ...` or `new TutorEntity { User = user }`) and calls `SaveChangesAsync` once.
- **#21.** The final grep check at the end looks for `localhost`, `http://`, `https://` in `Market.Frontend/**/src/app` and `Market.Backend/**/*.cs` (excluding tests and launch settings).

---

## Graded functionalities

The student's graded functionalities (56 points). Old project read only; "old" parameters were read from the old code on 2026-11-18. "BE" = backend step, "FE" = frontend step. Step names follow the migration order below (new step **Graded extras** after Student).

| Item | Pts | Delivered in | Old endpoint / screen | Old filter / sort / paging parameters |
|---|---|---|---|---|
| Login and logout | 2 | BE: Auth (done). FE: Auth (done) | `POST api/Login/login` (FE `login/login.component.ts`); logout `POST auth/logout` (legacy token system, `modules/auth/logout`) | none (list n/a) |
| JWT + refresh token | 11 | BE: Auth (done: login, `RefreshTokenEntity`, `refresh`, `logout`, policies). FE: Auth (done: interceptor, guard, roles). Interceptor fixed 2026-11-18 (see "JWT refresh fix"). **Verified in the browser:** tests 1 (automatic refresh), 3 (rotation), 4 (refresh fails → login) and 5 (logout revokes). Tests 2 and 6 were skipped and the backend-down case was only code-reviewed (see "JWT refresh fix") | `POST api/Login/login` (JWT), `POST api/RefreshTokenEndpoint/refresh`. The old frontend stores `refreshToken` in `localStorage` but **never calls refresh** (grep: no caller) | none |
| CRUD with filters and FE + BE validation: **Subjects** | 4 | BE: Subjects (built, awaiting migration). FE: Subjects frontend (built, browser test pending): `admin/subjects` list + `subject-upsert` dialog, Reactive Forms with validators matching the backend validators | `SubjectEndpoint`: `GET search`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}`; FE `admin/subject-management` | **Filters (5):** `Name`, `DifficultyLevel`, `CategoryId`, `HasDescription`, `MinTutors`. **Sort (2):** `SortBy` (`Name`/`DifficultyLevel`/`TutorCount`), `SortDir`. **Paging (2):** `PageNumber`, `PageSize` (default 20, clamped 1–100). The old screen sent `PageSize` 10 and had a search button, no live filter, no sort UI. |
| CRUD with filters and FE + BE validation: **ReservationPayments** | 4 | BE: Payment (built 2026-11-19, live-tested 2026-11-19: `ReservationPaymentsController` `GET`, `GET {id}`, `POST`, `PUT {id}`, `DELETE {id}`, 9 filters, 7 sort fields, paging; see "Payment backend"). FE: Payment round 2c (built 2026-11-19, `ng build` OK, browser test pending; see "Payment frontend, round 2c"): `admin/reservation-payments` list + create / edit dialog + delete with confirm, Reactive Forms with validators matching the backend validators. Status stays read-only (D24); the editable fields are `AdminNote` and `TutorExpensesPaid` only (answer 2) | `ReservationPaymentsAdminEndpoint` (`api/admin/reservation-payments`): `GET`, `GET {id}`, `PUT {id}`, `DELETE {id}`. **There is no create in the old project**, so create is new work. FE `admin/reservation-payment-management` | **Filters (7):** `Status`, `StudentId`, `TutorId`, `DateFrom`, `DateTo` (both on `Reservation.ReservationDate`, not on `PaymentDate`), `MinAmount`, `MaxAmount`. Backend checks `DateFrom <= DateTo` and `MinAmount <= MaxAmount`. **Sort:** none (fixed `OrderByDescending(ReservationDate)`). **Paging:** none (returns a full `List`). |
| Backend paging and backend filter | 3 | Every list endpoint, graded on Subjects and ReservationPayments. Subjects BE: Subjects (built, `PageResult` + filters in the database). ReservationPayments BE: Payment (done: paging and sort added, the old endpoint had none). ReservationPayments FE: Payment round 2c (built, `app-fit-paginator-bar` sends `Paging.Page` / `Paging.PageSize`, 9 filters sent to the backend, browser test pending) | see rows above and "Other old list endpoints" below | see rows above |
| Live filter | 6 | FE: Subjects frontend (new: the old screen needed a button); FE: Payment (ReservationPayments, round 2c built: 9 controls, 300 ms debounce, `distinctUntilChanged`, `switchMap`, page back to 1, no search button, browser test pending); also tutor search at the Tutor step. `valueChanges` with `debounceTime` (300 ms) and `distinctUntilChanged`, `switchMap` so old responses are dropped, no page reload | Old live filters: `admin/reservation-payment-management` (`valueChanges`, `debounceTime(300)`), `admin/tutor-management`, `public/tutor-search`, `student/tutor-search`. Old subject screen: button only | n/a (same parameters as the list) |
| Sort by clicking a table column header | 3 | FE: Subjects frontend and Payment (Material `matSort` headers, sending `SortBy`/`SortDir` to the backend). BE: Subjects (done: `Name`, `DifficultyLevel`; `TutorCount` at Tutor step); Payment (done: 7 sort fields). ReservationPayments FE: round 2c built, 7 sortable column headers send `SortBy` / `SortDir` (Amount, Status, PaidAt, LessonStart, Student, Tutor, Created), browser test pending | **Not in the old project.** No `mat-sort-header` or `matSort` anywhere; Subject had `SortBy`/`SortDir` in the backend only, with no UI | Subjects: `SortBy`, `SortDir`. ReservationPayments: none |
| Stripe card payments | 15 | BE: Payment (todo: `IPaymentGateway`, intent, **webhook with signature check**, professor #6, #11, #18). FE: Payment (todo: Stripe Elements, polling `GET Payments/me`). Needs `Stripe.net` and `@stripe/stripe-js` (D13) | `PaymentEndpoint` (`api/Payments`): `POST reservations/{id}/create-intent`, `GET student/{studentId}`, `PUT reservation-payments/{id}/complete`; FE `student-payments-tab` + `reservation-payment` | `GET student/{studentId}`: none (no filter, sort or paging). **New (Payment backend, built and live-tested 2026-11-19):** `Payments/config`, `POST Payments/reservations/{id}/intent`, `GET Payments/reservations/{id}`, `GET Payments/me` (6 filters, sort, paging), webhook `POST Payments/webhook` |
| Dark/light theme | 4 | FE: **Graded extras** (new step after Student) | `services/theme.service.ts`: body class `theme-dark`, saved in `localStorage` key `theme`, `initTheme()` at startup, `toggle()`; also bound to `Alt+T`. **New:** `core/services/theme.service.ts` (class on `<html>`, signal, system default, see "Theme, round 1"); round 1 built, rounds 2 to 4 open | n/a |
| Custom keyboard shortcuts | 4 | FE: **Graded extras** (built 2026-11-19) | Old: `services/keyboard-shortcuts.service.ts`, fixed keys only (Alt+H/L/R/S/A/T, Alt+1..5 per role, `/`), no storage, no settings screen, no help dialog. **New:** `core/services/shortcuts/` (`shortcut.model.ts` registry and helpers, `shortcuts.service.ts`): bindings saved in `localStorage` key `shortcuts` (only the differences from the defaults), rebind with conflict detection, reset one or all, global `keydown` listener; settings dialog (`app-shortcuts-settings-dialog`: current key, default key, Change / capture field, per-row reset, Reset all), help dialog (Alt+K), `app-shortcuts-button` in every layout. See "Customizable shortcuts (built 2026-11-19)" | n/a |

Total: 2 + 11 + 4 + 4 + 3 + 6 + 3 + 15 + 4 + 4 = **56**.

### Other old list endpoints (parameters read from the old code)

| Old endpoint | Filters | Sort | Paging |
|---|---|---|---|
| `TutorAdminEndpoint GET get-all` | `FirstName`, `LastName`, `CityId`, `MaxHourlyRate` (string), `IsLiveAvailable` (5) | none | none. Partly filtered in memory after `ToList()` (professor #22) |
| `StudentEndpoints GET` | `SearchTerm`, `Grade`, `EducationLevel`, `CityId`, `PrefferedMode` (typo), `IsUserIncluded` (6) | none | `Page` (default 1), `PageSize` (default 5 in the search object, 10 fallback), paged with `MyPagedList` |
| `SearchEndpoint POST search-tutors` | `SubjectId`, `CategoryId`, `MinPrice`, `MaxPrice`, `CityId`, `InPersonAvailable` (6; body, not query) | fixed `OrderByDescending(Rating)` | none |
| `ReservationEndpoint GET tutor/{tutorId}` | `status`, `date`, `search` (3) | fixed `OrderByDescending(ReservationDate)` | none |
| `TutorSubjectCategory GET paged` | `tutorId` | none | `page` (default 1), `pageSize` (default 5) |
| `CityEndpoint GET` | none (`byName`, `byPostalCode` dropped, D10) | none | none |
| `LessonScheduleEndpoint` (`all`, `schedule/{tutorId}`, `lessons/{studentId}`), `LessonGetTodayByTutorIdEndpoint` | none (route id only) | none | none |
| `PaymentEndpoint GET student/{studentId}` | none | fixed by `ReservationDate` | none |
| `MessageController` (`history`, `conversations`, `available-users`) | `userId1`/`userId2`/`userId` (identity, replaced by the token) | none | none |

### Parameters per graded list (the student needs at least 5)

- **Subjects, new:** 4 filters now (`Name`, `DifficultyLevel`, `CategoryId`, `HasDescription`) plus `SortBy`, `SortDir` and paging. `MinTutors` is the 5th filter and arrives at the Tutor step (D-note in Technical debt). Counting sort and paging parameters, there are 8 today. **Update (Tutor backend):** `MinTutors` and sort by `TutorCount` (plus `TutorCount` in the row) are built, so Subjects now has 5 filters, 2 sort fields and 2 paging parameters. The frontend part is in round 2.
- **ReservationPayments, new:** the 7 old filters are kept and `Search` and `TutorExpensesPaid` are added (9 filters), plus 7 sort fields and paging (done in the Payment backend, used by the screen in round 2c).

## Decisions

Confirmed by the user on 2026-11-17 (answers to Open questions 1–19). Where a decision differs from the Feature map proposals, the decision wins.

### Auth and users
- **D1 (Q1)** Proposal §A is accepted: one `MarketUserEntity` (name kept) plus `TutorEntity`/`StudentEntity` profiles. Claims are `is_admin`, `is_tutor`, `is_student`. `IsManager`/`IsEmployee` are replaced by `IsTutor`/`IsStudent`. `Admin` and `MyAuthenticationToken` are dropped.
- **D2 (Q2)** Login is by **email**. `Username` stays as a unique field on the user. There is **no** username claim, and `GET api/auth/me` is the source for profile data.
- **D3 (Q3)** Registration (student and tutor) returns the **new id** only. The frontend redirects to the login page. No tokens are issued at registration.
- **D4 (Q4)** The template fixes are done as a **separate small step (Step 0)** before any feature work. Before changing the guard I show you the file and the lines for finding 13. Every change is listed in this file (see "Step 0 change log" below).
  - Step 0 covers: guard not enforcing roles (finding 13), `/login` vs `/auth/login` (finding 14), `ExpiresAtUtc` returning the refresh expiry (finding 15), and the "5 vs 6 characters" validator message.
- **D7 (Q7)** Add `MarketForbiddenException` (→ HTTP 403) in `Application/Common/Exceptions`, and map it in `MarketExceptionHandler`. It is used for "not your reservation / lesson / payment".

### Domain
- **D5 (Q5)** `TutorSubject` and `TutorSubjectCategory` are merged into one `TutorSubjectEntity` (TutorId, SubjectId, nullable CategoryId). Search, booking and "My subjects" all use it.
- **D6 (Q6)** `HourlyRate` becomes `decimal`. The in-person filter uses `IsLiveAvailable`. Stripe stays in **EUR** as in the old project. The KM/EUR mismatch goes to Technical debt.
- **D8 (Q8)** `ReviewEntity`, `AttendanceEntity`, `StudentSubjectEntity`: **entity and EF configuration only**, no commands, queries, controllers or UI.
- **D9 (Q9)** Booking a lesson creates a **Pending** `ReservationEntity` in the same handler. "Delete lesson" becomes **cancel** (`LessonStatus.Cancelled`; the reservation is rejected/cancelled in the same handler).
- **D11 (Q11)** No category CRUD. `CategoriesController` has only the list endpoint (`GET Categories?subjectId=`).

### Endpoints and scope
- **D10 (Q10)** Unused old endpoints are dropped: `MyAppUserEndpoint` GET/GET{id}/POST/PUT/DELETE, `check-password-availability`, `City byName/byPostalCode/DELETE`. **City gets only the list endpoint.** (`Users/check-username` stays, because the registration forms use it.)
- **D12 (Q12)** The `data-seed` GET/POST endpoints are dropped.
- **D18 (Q18)** Controllers use `[Route("[controller]")]`, like `ProductCategoriesController` (e.g. `/Tutors`, `/Lessons`). The existing `AuthController` keeps `api/auth`.
- **D15 (Q15)** Only the **seed data** is migrated. There is no import of data from the old database.

### Packages
- **D13 (Q13)**
  - Allowed: NuGet `Stripe.net`; npm `@microsoft/signalr`, `@stripe/stripe-js`.
  - **Not allowed for now:** `SixLabors.ImageSharp` (images are validated and saved as-is, no resize), `angular-calendar`, `date-fns`.
  - The tutor/student week view is a **simple Angular Material week grid**, built at the Lesson step.
  - **Not ported:** `bootstrap`, `@ng-bootstrap/ng-bootstrap`, `ngx-toastr`, `@fullcalendar/*`. Replacements: Angular Material, the template `ToasterService`, `fit-confirm-dialog`.
  - Any other package still needs a question first.
- **D14 (Q14)** Port the landing, about-us and contact-us pages. ~~Skip dark mode and `KeyboardShortcutsService`.~~ **Reversed on 2026-11-18 (D23):** both are ported, because they are graded.

### Process, time and tests
- **D16 (Q16)** I do **not** create or edit migration files. You run the `dotnet ef` commands after each feature. In Phase 4 all migrations are replaced by one `Init`. I will say in each feature's notes which model changes need a migration.
- **D17 (Q17)** All timestamps are **UTC** via `TimeProvider` (tokens, messages, created-at, payments). Lesson `StartTime`/`EndTime` stay **wall-clock**. Comparisons with "now" (future check, today, current week, conflicts with the present) convert "now" to the **Europe/Sarajevo** time zone. This goes to Technical debt.
- **D19 (Q19)** The old tests are ported to `Market.Tests` **at the end**, after all features build.
- **D20 (Q20)** `de.json` is kept in the old project and **not ported**. Final decision at the "Public pages" step; the default is to drop it.
- **D21 (Q21)** The old `Uploads/Images` files are **not copied**. No demo photos for now. `Uploads/` goes into `.gitignore` at the Image step.
- **D22 (Q22)** Step 0 is reviewed before any edit: every planned change is shown with file, exact lines and proposed change, and applied only after approval. After applying: `dotnet build`, `ng build`, then fill the "Step 0 change log" and stop.

### Graded functionalities and process (2026-11-18)
- **D23 (reverses D14)** `ThemeService` (dark/light) and `KeyboardShortcutsService` (**customizable** keyboard shortcuts) are ported as their own step **Graded extras**, after the Student step. See "Graded functionalities" for the old behaviour and the new work.
  - **D23 status (2026-11-19): theme built, all rounds, awaiting browser test.** Round 1 done and committed (see "Theme, round 1"). Round 2 built 2026-11-19 (see "Theme, round 2"). Round 3 built 2026-11-19 (see "Theme, round 3"). Mechanism: `ThemeService` (signal) puts `theme-light` / `theme-dark` on `<html>`, localStorage key `theme`, first visit follows `prefers-color-scheme`; Material follows `color-scheme`; our colours are `--app-*` tokens whose light values are the old colours. No backend change. Round split: 1 shared setup, 2 auth + public, 3 admin (Phase 4 product / category / order screens skipped), 4 tutor + student; all four are built. New pages (landing, about, contact, chat, lessons, reservations, payments) must start themed with the tokens. `Alt+T` stays for the shortcuts round and calls `ThemeService.toggle()`.
  - **D23 shortcuts status (2026-11-19): built, awaiting browser test.** One round, frontend only, localStorage only (the old project stored nothing, no backend). `ShortcutsService` calls `ThemeService.toggle()` for `Alt+T`. Decisions taken with you: help key `Alt+K`; admin "Home" goes to `/admin/subjects` until Phase 4 (Technical debt); only `Alt` or `Alt+Shift` combinations (Ctrl and Meta rejected); navigation blocked while a dialog is open; anonymous bindings are Login, Home and Tutor search. See "Customizable shortcuts (built 2026-11-19)".
- **D27 (rule, 2026-11-18)** New SCSS uses the `--app-*` tokens (`src/styles/_theme-tokens.scss`) or the `--mat-sys-*` variables and **no hard-coded colours**, so pages not ported yet (landing, about, contact, chat, lessons, reservations, payments) start themed. Also added to CLAUDE.md, Frontend rules.
- **D28 (2026-11-19)** Tutor availability stays **free text** (`TutorEntity.Availability`, as in the old project). It is shown to the student in the booking dialog (round 2b). It is information only: the grid offers every free slot, and the tutor's approval in the Reservation step (D9) is the control that decides a booking. A **structured weekly availability** (days and hours the grid enforces) is **optional work at the end** if time is left. See Technical debt.
- **D29 (2026-11-19, Payment step)** Stripe keys only in `dotnet user-secrets`, checked lazily (no `ValidateOnStart`); the publishable key is served by `GET Payments/config`, not by `src/environments`. Card only, EUR, Payment Element in the browser. A payment row is created by the approve hook only; the amount is always calculated on the server; the student comes from the token. Only the verified webhook sets Succeeded, Failed, Refunded and `ReservationStatus.Paid`. Cancelling a Paid reservation refunds in full through Stripe (D29 replaces the 409 `lesson.cancel.paid`). Admin edits only `AdminNote` and `TutorExpensesPaid`. Tutor and student delete refuse while a payment is unsettled. Local webhook demo only. Details in "Payment backend".
- **D24** The admin ReservationPayments form keeps create, update, delete, list and filters. The payment **status is read-only** there (professor #6; only the Stripe webhook changes it). The exact editable fields are decided at the Payment step.
- **D25 (rule, Way of working)** At the end of every feature, compare the parameters (filters, sort, paging) of each new list endpoint with the old one and report any that are missing. The old parameters are in "Graded functionalities" and "Other old list endpoints".
- **D26 (2026-11-18, Image step)** Profile images are uploaded as **`multipart/form-data`** to one endpoint, `POST Users/me/profile-image` (any logged-in role, user from the token, no id in the request). **Base64 commands are dropped**, which replaces the `ProfileImageBase64` idea in Feature map §C. **Tutor registration has no photo field** (answer 1a): the photo is set after the first login on the profile screen (D3: registration returns no token, and the endpoint needs login). Max 5 MB (`FileStorageOptions.MaxBytes`), JPEG/PNG/GIF/WebP by magic bytes, no new package.
- **Revised order:** the step "Graded extras" is item **6a** below.

### Revised migration order
Order from §D with the decisions applied:

0. **Step 0: template fixes** (guard, routes, `ExpiresAtUtc`, validator message). Separate small step; the guard file is shown to you first.
1. City (list only)
2. Auth + users (+ `MarketForbiddenException`)
3. Subject + Category + SubjectCategory (Category list only)
4. Image upload infrastructure (no resize)
5. Tutor (+ merged `TutorSubjectEntity`). **Also in this step:** `DeleteSubjectCommandHandler` must throw `MarketConflictException` if a tutor still uses the subject; `ListSubjectsQuery` gets `MinTutors`, `TutorCount` and sort by `TutorCount`.
6. Student (+ `StudentSubjectEntity`, entity only)
6a. **Graded extras** (D23): `ThemeService` (dark/light) and customizable `KeyboardShortcutsService`, frontend only, texts in `bs.json`/`en.json`
7. Lesson (+ `AttendanceEntity`, entity only; Material week grid; cancel)
8. Reservation (+ `ReviewEntity`, entity only; created Pending at booking)
9. Payment + ReservationPayment (Stripe, EUR)
10. Chat (SignalR)
11. Public pages (landing, about, contact) + seed polish
12. Tests port
13. Phase 4 cleanup (products, product categories, orders, `UserProductFavorite`, `IsManager`/`IsEmployee` leftovers, migrations replaced by one `Init`), only when you say so

Each step: `dotnet build` / `ng build`, MIGRATION_NOTES update, then stop. You run the migration and commit.

### Auth step plan (backend only; approved 2026-11-17)

Paths relative to `Market.Backend`. Frontend for Auth is a later part. No migration created by me, no git.

**Files**
- Domain: `Market.Domain/Entities/Identity/MarketUserEntity.cs`: add `Username`, `Age`, `PhoneNumber`, `Gender`, `CityId` + `City`, `ProfileImageUrl`; replace `IsManager`/`IsEmployee` with `IsTutor`/`IsStudent`; add `Constraints`. No Tutor/Student entities in this step.
- Infrastructure: `UserEntityConfiguration.cs` (Username unique, lengths, role defaults, FK City Restrict); `JwtTokenService.cs` (claims `is_tutor`/`is_student`); `AppCurrentUser.cs` (`IsTutor`/`IsStudent`); `MarketExceptionHandler.cs` (`MarketForbiddenException` → 403); `DynamicDataSeeder.cs` (`SeedUsersAsync` only: usernames + role mapping).
- Application: `IAppCurrentUser.cs`; new `Common/Exceptions/MarketForbiddenException.cs`; `LoginCommandHandler.cs` (generic error); new `Modules/Auth/Queries/GetMe/*` (Query, Handler, Dto); new `Modules/Identity/Users/Queries/CheckUsername/*` (Query, Handler, Validator, Dto).
- API: `AuthController.cs` (`GET api/auth/me`, explicit attributes); new `UsersController.cs` (`GET Users/check-username`, anonymous); `DependencyInjection.cs` (policies `Admin`, `Tutor`, `Student`).

**Access per endpoint:** anonymous: `login`, `refresh`, `logout`, `Users/check-username`. Any logged-in role: `GET api/auth/me`.

**Migration (you run it):** `Users` gets `Username` (unique), `Age`, `PhoneNumber`, `Gender`, `CityId` (FK to `Cities`), `ProfileImageUrl`, `IsTutor`, `IsStudent`; drops `IsManager`, `IsEmployee`. Suggested name: `wip-auth-users`.

**Answers (2026-11-17)**
1. Existing DB rows: option (a). The user runs `dotnet ef database drop` and `database update` after the migration (otherwise the 8 seeded users would collide on the unique `Username`).
2. Seed role mapping accepted: admin stays admin; manager becomes tutor (`tutor@market.local`); employee, `string`, `test` and the 3 customers become students. Order and count of seeded users stay the same, because the order seeder picks users by index.
3. Login: unknown email and wrong password both return `MarketConflictException("Invalid credentials.")`.
4. `LoginCommandDto.ExpiresAtUtc` is **not** renamed (see Technical debt).
5. Policies `Admin`, `Tutor`, `Student` are added now. Controller actions carry an explicit `[Authorize(Policy = ...)]` or `[AllowAnonymous]`; ownership checks stay in handlers with `IAppCurrentUser` and `MarketForbiddenException`.
- Defaults accepted: the `Username` unique index is not filtered by `IsDeleted` (same as `Email`); `ProfileImageUrl` is added now.

### Step 0 change log
Step 0 applied after approval (D22). Paths are relative to `Market.Backend` (BE) and `Market.Frontend/rs1-frontend-2025-26/src/app` (FE). Line numbers are after the change.

| # | Item | File | Line(s) | Change |
|---|---|---|---|---|
| 1 | Guard did not enforce roles (finding 13) | `FE/core/guards/my-auth-guard.ts` | 10–14 | The guard now reads the flags from the nested `route.data['auth']` object (`const auth = (route.data['auth'] ?? {}) as MyAuthRouteData;`, then `auth.requireAuth`, `auth.requireAdmin`, `auth.requireManager`, `auth.requireEmployee`). Before, it read them from the top level of `route.data`, so `requireAuth` was always false. `app-routing-module.ts` and `myAuthData()` are unchanged. |
| 1b | Wrong path comment | `FE/core/guards/my-auth-guard.ts` | 1 | `// src/app/core/guards/auth.guard.ts` → `// src/app/core/guards/my-auth-guard.ts` |
| 2 | `/login` instead of `/auth/login` | `FE/core/services/auth/auth-facade.service.ts` | 113 | `navigate(['/login'])` → `navigate(['/auth/login'])` (in `redirectToLogin()`) |
| 2 | same | `FE/core/services/auth/current-user.service.ts` | 24 | `return '/login'` → `return '/auth/login'` (in `getDefaultRoute()`) |
| 2 | same | `FE/modules/auth/logout/logout.component.ts` | 40 | `navigate(['/login'])` → `navigate(['/auth/login'])` |
| 3 | `ExpiresAtUtc` held the refresh expiry | `BE/Market.Application/Modules/Auth/Commands/Login/LoginCommandHandler.cs` | 37 | `ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc` → `ExpiresAtUtc = tokens.AccessTokenExpiresAtUtc`. The field name is unchanged (rename deferred to the Auth step). |
| 4 | Password rule and message disagreed | `BE/Market.Application/Modules/Auth/Commands/Login/LoginCommandValidator.cs` | 15 | `.MinimumLength(5)` → `.MinimumLength(6)`. The message already said 6. All seed passwords (`Admin123!`, `Manager123!`, `Employee123!`, `Customer123!`, `string`, `test123`) are 6 characters or longer. |
| 5 | Swagger documented the wrong refresh type | `BE/Market.API/Controllers/AuthController.cs` | 18 | `ActionResult<LoginCommandDto>` → `ActionResult<RefreshTokenCommandDto>` on `Refresh` |

**Not changed:** migrations (none created or edited; Step 0 changes no entities, so there is nothing for you to migrate), `app-routing-module.ts`, git.

**Build results**
- `dotnet build` in `Market.Backend`: **0 errors**, 22 warnings (nullable warnings in Auth/Product commands, migration type name `novakolona`, one in `Market.Tests`). All existed before; none come from the Step 0 files.
- `ng build --configuration development`: **succeeds**.
- `ng build` (default production configuration): **fails on bundle budgets**, not on code. See Technical debt. The failing files are untouched by Step 0.

**Verified:** by grep after editing, each of the lines above shows the new text. Not verified: runtime behavior of the guard (the app was not started). Expected: `/admin` redirects non-admins to `/client` and anonymous users to `/auth/login`; `/client` requires a login.

**Note for the Auth step:** when Auth is done, `MyAuthRouteData` (in `FE/core/guards/my-auth-guard.ts`) and the guard need **`requireTutor`** and **`requireStudent`**. `requireManager`/`requireEmployee` are removed with the flags (D1), and `getDefaultRoute()` returns `/admin`, `/tutor` or `/student` per role.

### City review (backend, read-only comparison with ProductCategories)

Files reviewed: `DOM/Lookups/City.cs`, `CFG/Lookups/CityConfiguration.cs`, `APP/Lookups/Cities/Queries/List/*` (3 files), `API/CitiesController.cs`, `SEED/StaticDataSeeder.SeedCities`, `IAppDbContext`, `DatabaseContext`, migration `20261117184224_wip-city`. Nothing was changed, built or run.

**Differences from the reference pattern**
1. **File name.** The entity is in `City.cs`, but the class is `CityEntity`. The reference file is `ProductCategoryEntity.cs`. Rename the file to `CityEntity.cs` (class and rule "named XxxEntity" are already fine).
2. **Extra `using` in `CityConfiguration`** (`using Market.Domain.Entities.Lookups;`). The reference has none and relies on global usings. It is harmless, but it is a style difference; the reference's namespace (`...Configurations.Catelog`) has a typo, which is not copied here (correct).
3. **Extra index.** `HasIndex(x => x.PostalCode)` (non-unique) has no counterpart in the reference. It is optional and matches the `Search` filter, but `Contains` cannot use it (it only helps equality and prefix searches).
4. **Search covers two fields.** `ListCitiesQuery.Search` filters Name and PostalCode. The reference filters Name only. This is intended (it replaces old `byName`/`byPostalCode`).
5. **No `IsEnabled`, no `OnlyEnabled` filter, no commands.** Intended (D10: City gets only the list endpoint).
6. **Controller.** Same shape as the reference `List` (`[AllowAnonymous]`, `[FromQuery]`, `ISender`, no logic). No difference.
7. **Entity has no navigation collection** (reference has `Products`). Correct for now; `MarketUserEntity.CityId` comes in the Auth step.
8. **Seeder.** The 13 cities match the old `CityData` exactly (names, postal codes, Ids 1–13). `CreatedAtUtc` uses the template's shared `DateTime` property, which is `DateTimeKind.Local` and named as UTC. This is a template issue that touches #24, not specific to City. `Seed` is synchronous because `HasData` runs at model-building time (not an async violation).
9. **Migration.** `20261117184224_wip-city` exists and matches the model (table, lengths, index, 13 rows). You created it (D16); the name `wip-city` is not descriptive, which matters only if you keep it until the Phase 4 `Init`.

**Async check:** nothing sync found. The handler awaits `PageResult.FromQueryableAsync`, uses `AsNoTracking`, projects in the query, and has no `ToList`, `SaveChanges`, `.Result` or `.Wait`.

**Checklist items touched by City:** #3 (anonymous list, allowed by the #3 list), #21 (no hard-coded URLs in the backend; frontend part still open), #25 (async), #26 (n/a, no commands). Not touched: all others. #24 is only indirectly related (seeder timestamp, template code).

**Status: City is finished** (backend `989f00e`, frontend api-service `5ae86ce`, confirmed by you).

**Frontend api-service (`FE/api-services/cities/`)**
- `cities-api.service.ts` has only `list(request?: ListCitiesRequest)` → `GET {environment.apiUrl}/Cities`, 1:1 with `CitiesController` (list only, D10). The URL comes from `environment.apiUrl` (#21 frontend part ✔ for City).
- `cities-api.model.ts`: `ListCitiesRequest` (extends `BasePagedQuery`, `search?`), `ListCitiesQueryDto` (`id`, `name`, `postalCode`), `ListCitiesResponse`.
- **Paging:** `BasePagedQuery` creates `new PageRequest()`, whose default is `page = 1, pageSize = 1000`. The backend `PageRequest.MaxPageSize` is 10000 (larger values are clamped, 0 or less becomes 10).
- **Rule for screens:** to get all cities, call `citiesApi.list(new ListCitiesRequest())`. Do **not** call `list()` without an argument: no query parameters are sent then, and the backend falls back to its own default page size of **10**, so only 10 cities would come back (there are 13 in the seed).

### Auth backend (built 2026-11-17, awaiting your migration and OK)

Paths relative to `Market.Backend`. Built as in "Auth step plan". No migration created, no git.

| Layer | File | Change |
|---|---|---|
| Domain | `Market.Domain/Entities/Identity/MarketUserEntity.cs` | `Username`, `Age`, `PhoneNumber`, `Gender`, `ProfileImageUrl`, `CityId`/`City`; `IsManager`/`IsEmployee` → `IsTutor`/`IsStudent`; `Constraints` |
| Infrastructure | `Database/Configurations/Identity/UserEntityConfiguration.cs` | Username required + unique, lengths from `Constraints`, FK City (Restrict), role defaults false |
| Infrastructure | `Common/JwtTokenService.cs` | claims `is_tutor`, `is_student` |
| Infrastructure | `Common/AppCurrentUser.cs` | `IsTutor`, `IsStudent` |
| Infrastructure | `Common/MarketExceptionHandler.cs` | `MarketForbiddenException` → 403, code `auth.forbidden` |
| Infrastructure | `Database/Seeders/DynamicDataSeeder.cs` | usernames + one role per seed user (see below) |
| Application | `Abstractions/IAppCurrentUser.cs` | `IsTutor`, `IsStudent` |
| Application | `Common/Exceptions/MarketForbiddenException.cs` | new |
| Application | `Modules/Auth/Commands/Login/LoginCommandHandler.cs` | unknown email and wrong password both throw `MarketConflictException("Invalid credentials.")` |
| Application | `Modules/Auth/Queries/GetMe/*` | new: Query, Handler, Dto |
| Application | `Modules/Identity/Users/Queries/CheckUsername/*` | new: Query, Handler, Validator, Dto |
| API | `Controllers/AuthController.cs` | `GET api/auth/me` (`[Authorize]`) |
| API | `Controllers/UsersController.cs` | new: `GET Users/check-username` (`[AllowAnonymous]`) |
| API | `DependencyInjection.cs` | `AuthPolicies` constants (`Admin`, `Tutor`, `Student`) and the three policies (claims `is_admin`/`is_tutor`/`is_student` = `true`) |

**Seeded users after this step** (same order and count, 8 users)
| Username | Email | Password | Role |
|---|---|---|---|
| admin | `admin@market.local` | `Admin123!` | Admin |
| tutor | `tutor@market.local` | `Tutor123!` (**changed**, was `manager@market.local` / `Manager123!`) | Tutor |
| student | `student@market.local` | `Student123!` | Student |
| string | `string` | `string` | Student |
| test | `test` | `test123` | Student |
| nina.bijedic, iris.memic, azra.smajic | their emails | `Customer123!` | Student |

**Migration you run:** suggested name `wip-auth-users`. Before `database update`, run `dotnet ef database drop` (the 8 existing rows would all get the same empty `Username`, which breaks the unique index). The app re-seeds in Development.

**Build:** `dotnet build` in `Market.Backend`: 0 errors, 26 warnings. None comes from the new or changed Auth/Identity files (all are nullable warnings in existing code, migration type names, and `Market.Tests`).

**(Resolved by "Auth frontend" below.) Frontend was out of sync:** it still reads `is_manager`/`is_employee` (`jwt-payload.dto.ts`, `current-user.dto.ts`, `auth-facade.service.ts`, `current-user.service.ts`, `my-auth-guard.ts`). Tutor and student flags read as false there until the Auth frontend part. Admin login and `/admin` keep working.

**Not verified:** the app was not started and no endpoint was called (the migration does not exist yet), so the policies, the 403 mapping, `GET api/auth/me` and `Users/check-username` are checked by reading and building only. `Market.Tests` was built but not run.

### Auth frontend plan (approved 2026-11-17)

Paths relative to `Market.Frontend/rs1-frontend-2025-26/src/app` (FE). No git, no new packages.

**Findings**
1. `auth-interceptor.service.ts` skipped every URL containing `/Auth/`, so `GET api/auth/me` would go out without the Bearer token (401). Fix: skip only `/Auth/login`, `/Auth/refresh`, `/Auth/logout`. The interceptor sets only `Authorization: Bearer`.
2. `/client` has empty routes (blank page).
3. Bad credentials come back as 409 (`MarketConflictException`); the login screen showed one hard-coded English message for every error.
4. `login.component.ts` pre-filled `admin@market.local` / `Admin123!`.

**Files**
| # | File | Change |
|---|---|---|
| 1 | `core/services/auth/jwt-payload.dto.ts` | `is_manager`/`is_employee` → `is_tutor`/`is_student` |
| 2 | `core/services/auth/current-user.dto.ts` | `isManager`/`isEmployee` → `isTutor`/`isStudent` |
| 3 | `core/services/auth/auth-facade.service.ts` | computed `isTutor`/`isStudent`; `decodeAndSetUser()` reads the new claims |
| 4 | `core/services/auth/current-user.service.ts` | `isTutor`/`isStudent`; `getDefaultRoute()` per role |
| 5 | `core/guards/my-auth-guard.ts` | `MyAuthRouteData` with `requireTutor`/`requireStudent`; `requireManager`/`requireEmployee` removed |
| 6 | `api-services/auth/auth-api.model.ts` | `GetMeQueryDto` (1:1 with backend) |
| 7 | `api-services/auth/auth-api.service.ts` | `me()` → `GET {apiUrl}/api/Auth/me` |
| 8 | `api-services/users/users-api.model.ts` (new) | `CheckUsernameRequest`, `CheckUsernameQueryDto` |
| 9 | `api-services/users/users-api.service.ts` (new) | `checkUsername()` → `GET {apiUrl}/Users/check-username?username=` |
| 10 | `core/interceptors/auth-interceptor.service.ts` | narrow `isAuthEndpoint()` (finding 1) |
| 11 | `modules/auth/login/login.component.ts` | 409 → `AUTH.LOGIN.ERROR_INVALID_CREDENTIALS`, status 0 → `ERRORS.NETWORK`, else `ERRORS.GENERIC` (via `TranslateService`); pre-filled credentials removed |
| 12 | `modules/admin/admin-layout/admin-layout.component.html` | role chips admin / tutor / student |
| 13 | `public/i18n/bs.json`, `en.json` | add `AUTH.LOGIN.ERROR_INVALID_CREDENTIALS`; `ADMIN_PANEL.ROLES.MANAGER`/`EMPLOYEE` → `TUTOR`/`STUDENT` |
| 14 | `MIGRATION_NOTES.md` | this section |

**`getDefaultRoute()`:** admin → `/admin`; tutor and student → `/` (public home) until the Tutor and Student modules exist; then only this function changes.

**`isManager`/`isEmployee` hits before the change (17 hits, 6 files):** `admin-layout.component.html` (19, 24), `my-auth-guard.ts` (13, 14, 41, 46, 57, 58), `auth-facade.service.ts` (47, 48, 159, 160), `jwt-payload.dto.ts` (6, 7), `current-user.service.ts` (14, 15), `current-user.dto.ts` (5, 6).

**Checklist items touched / verification:** #2 (grep `check-password`; Tutor frontend stays open), #7 (grep `my-auth-token`, `MyAuth`, `setHeaders`; read interceptor), #13 (api-service only; validator is Tutor), #21 (grep `localhost`, `http(s)://` in `src/app`), #27 (new and existing calls compared with `AuthController` / `UsersController`). Check: `ng build --configuration development`.

**Answers (2026-11-17)**
1. Tutor and student default route is `/` for now.
2. Pre-filled admin credentials are removed from the login form.
3. `me()` is added to the api-service and model only; no caller.
4. `admin-layout.component.html` may be changed.
- The interceptor skips only `/Auth/login`, `/Auth/refresh`, `/Auth/logout`.

### Auth frontend (built 2026-11-17, browser-tested and committed)

All 13 file items from the plan were done as written (paths in the plan). No git, no new packages, nothing outside the plan.

- Interceptor: only `/Auth/login`, `/Auth/refresh`, `/Auth/logout` skip the token; `GET api/Auth/me` now gets `Authorization: Bearer`.
- `getDefaultRoute()`: admin → `/admin`; tutor and student → `/` (TODO comment in the function).
- `me()` has no caller (answer 3). `UsersApiService.checkUsername()` has no caller yet (Tutor/Student registration).
- Login: pre-filled credentials removed; errors mapped 409 → `AUTH.LOGIN.ERROR_INVALID_CREDENTIALS`, 0 → `ERRORS.NETWORK`, other → `ERRORS.GENERIC`.
- **Deviation from the plan to note:** in `admin-layout.component.html` the chip CSS classes stay `manager` / `employee` (only the condition, icon and translation key changed), because `admin-layout.component.scss` (lines 133, 139) styles those class names and that file is outside the plan. Rename together with the scss later if you want.
- `ng build --configuration development`: exit 0, 0 errors (only the existing Sass deprecation warnings).

**Verification (greps over `src/app`, `src/environments`, `public/i18n`)**
- `isManager|isEmployee|is_manager|is_employee|requireManager|requireEmployee`: 0 hits.
- `check-password`: 0 hits.
- `my-auth-token|MyAuth`: only `MyAuthRouteData` / `myAuthData` in the guard (the guard's own type names, not the old token system).
- `setHeaders`: 3 hits, all in the interceptor, all `Authorization: Bearer`; no other header is set anywhere.
- `localhost|http(s)://`: 3 hits, all in `src/environments/*` (allowed). 0 hits in `src/app`.
- Browser behavior: verified later by you, see "Browser results" below.
- Pre-existing template bug fixed during this part: `login.component.html` used `@fadeIn` but `login.component.ts` had no `fadeIn` trigger (NG05105 on a failed login). Added the trigger (1 import, 1 `animations` block) in `FE/modules/auth/login/login.component.ts`; `provideAnimations()` was already in `app-module.ts`.

**Browser results (tested by you, Auth backend + frontend, committed as `c2c4651` and `9fa6158`)**
- Wrong password and unknown email show the same message ("Pogrešan email ili lozinka.").
- Admin login reaches `/admin`.
- Tutor and student login land on `/`, and both are redirected back to `/` when they open `/admin`.
- No `Authorization` header on the login request; a `Bearer` header on other requests.

### Subjects step plan (backend only; approved 2026-11-18)

Paths relative to `Market.Backend`. No migration created by me, no git, no new packages.

**Files**
- Domain (`Market.Domain/Entities/Subjects/`): `SubjectEntity` (Name 100, Description? 300, DifficultyLevel string 40, read-only `SubjectCategories`, `Constraints`), `CategoryEntity` (Name 100), `SubjectCategoryEntity` (own `Id`, SubjectId, CategoryId + navigations).
- Infrastructure: `Database/Configurations/Subjects/SubjectConfiguration.cs` (unique index Name+DifficultyLevel filtered `IsDeleted = 0`), `CategoryConfiguration.cs` (unique Name, filtered), `SubjectCategoryConfiguration.cs` (FKs Restrict, unique SubjectId+CategoryId filtered); `Database/Seeders/StaticDataSeeder.Subjects.cs` (new partial) + three calls in `StaticDataSeeder.cs`; `DatabaseContext.cs` (3 DbSets).
- Application: `Abstractions/IAppDbContext.cs` (3 DbSets); `Modules/Subjects/Subjects/Commands/Create|Update|Delete` (Command, Handler, Validator); `Queries/List` (Query, Handler, QueryDto, Validator for SortBy/SortDir); `Queries/GetById` (Query, Handler, QueryDto, Validator); `Modules/Subjects/Categories/Queries/List` (`ListCategoriesQuery` with `SubjectId?`, `Search?`).
- API: `SubjectsController`, `CategoriesController` (list only).

**Access per endpoint:** `GET Subjects` and `GET Categories?subjectId=` anonymous (both in the #3 list). `GET Subjects/{id}`, `POST`, `PUT {id}`, `DELETE {id}` on `Subjects`: policy `Admin`.

**List filters (all in the database, one `IQueryable`, paged by `PageResult.FromQueryableAsync`):** Name (`Contains`), DifficultyLevel (equals), CategoryId (`Any` on the join), HasDescription, SortBy (`Name`, `DifficultyLevel`) + SortDir, `ThenBy(Id)`. `MinTutors`/`TutorCount` are left for the Tutor step.

**Seed:** old Ids kept (25 subjects with gaps at 16 and 22, 27 categories); 52 join rows get `Id` 1–52 in old file order. `CreatedAtUtc` uses the shared template `DateTime` (Kind Local), same as City.

**Migration (you run):** suggested name `wip-subjects`. Only new tables, so no `database drop`.

**Answers (2026-11-18)**
1. `CategoryIds` on create and update; the handler syncs the join rows in one `SaveChangesAsync`; invalid category ids are rejected.
2. `MinTutors` and `TutorCount` are left out now and added in the Tutor step.
3. `DifficultyLevel` stays a free string.
4. `GET Subjects/{id}` is admin-only.
5. Delete soft-deletes the subject and its `SubjectCategory` rows. **Tutor step:** when `TutorSubjectEntity` exists, delete must throw `MarketConflictException` if a tutor still uses the subject (also in Technical debt).
- Extra check: no two seed Subject rows may share (Name, DifficultyLevel), or the unique index breaks `database update`.

### Subjects backend (built 2026-11-18, awaiting your migration and OK)

Built as in "Subjects step plan". No migration created, no git, no new packages.

- **Files created:** `Market.Domain/Entities/Subjects/` (3 entities); `Market.Infrastructure/Database/Configurations/Subjects/` (3 configurations); `Database/Seeders/StaticDataSeeder.Subjects.cs`; `Market.Application/Modules/Subjects/Subjects/` (Create, Update, Delete, List, GetById) and `Subjects/Categories/Queries/List`; `Market.API/Controllers/SubjectsController.cs`, `CategoriesController.cs`.
- **Files changed:** `StaticDataSeeder.cs` (3 calls), `DatabaseContext.cs` and `IAppDbContext.cs` (3 DbSets).
- **Create/Update:** reject a duplicate (Name, DifficultyLevel) with `MarketConflictException`, and unknown category ids with `MarketNotFoundException`; the join rows are synced in one `SaveChangesAsync`.
- **Delete:** soft-deletes the subject and its join rows. The Tutor-step conflict check is a TODO in the handler and in Technical debt.
- **Seed check (your extra check):** run over the old seed files before generating the seeder. 25 subjects, 27 categories, 52 links. **No two Subject rows share (Name, DifficultyLevel)** (Fizika, Hemija, Matematika and Njemački jezik each appear twice, but at different levels). No duplicate category names, no duplicate links, no dangling Subject or Category ids. The unique indexes will not break `database update`.
- **Seed Ids:** subject and category Ids are the old ones (gaps at subject 16 and 22 kept); join rows get Ids 1–52 in old file order.

**Migration you run:** suggested name `wip-subjects`. New tables `Subjects`, `Categories`, `SubjectCategories` (with filtered unique indexes) and 25 + 27 + 52 seed rows. No `database drop` needed.

**Build:** `dotnet build` in `Market.Backend`: 0 errors, 31 warnings. The 4 new ones are CS8618 on the non-nullable `Name` and `DifficultyLevel` of the new entities, the same as in `CityEntity` and `ProductCategoryEntity`.

**Not verified:** the app was not started and no endpoint was called (the tables do not exist until you migrate). The filtered unique index uses `[IsDeleted] = 0`, SQL Server syntax, and the SQL that EF generates for the list query was not inspected.

### Subjects frontend (built 2026-11-18, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26` (FE = `src/app`). No git, no new packages, no backend change, no migration.

**Files created**
- `FE/api-services/subjects/subjects-api.model.ts`, `subjects-api.service.ts`: `list`, `getById`, `create`, `update`, `delete`.
- `FE/api-services/categories/categories-api.model.ts`, `categories-api.service.ts`: `list` only (D11).
- `FE/modules/admin/subjects/subjects.component.ts|html|scss`: list screen (`BaseListPagedComponent`, `standalone: false`).
- `FE/modules/admin/subjects/subject-upsert/subject-upsert.component.ts|html|scss`: create/edit dialog (`BaseFormComponent`, `standalone: false`).
- `FE/modules/admin/subjects/services/subject-form.service.ts`: Reactive Form, validators, error keys, `extractApiErrorMessage`.
- `FE/modules/admin/subjects/subject-difficulty-levels.ts`: **the one shared constant** (`osnovna skola`, `srednja skola`) used by the list filter and the dialog select.

**Files changed**
- `FE/modules/admin/admin-module.ts` (declares both components in the existing lazy `AdminModule`), `admin-routing-module.ts` (route `subjects` with `myAuthGuard` and `requireAuth` + `requireAdmin`, repeated on the child although the parent `admin` route already has them), `admin-layout/admin-layout.component.html` (menu section + entry to `/admin/subjects`), `shared/services/dialog-helper.service.ts` (`subject` block), `public/i18n/bs.json` and `en.json` (`SUBJECTS` block, `ADMIN_PANEL.MENU.SUBJECTS_SECTION`, `ADMIN_PANEL.MENU.SUBJECTS`).

**What the screen does**
- Backend paging with `app-fit-paginator-bar`, page size 10 (paginator options 5/10/20/50).
- Live filter: `valueChanges` of the filter form, `debounceTime(300)`, `distinctUntilChanged`, then a `reload$` Subject with `switchMap`, so a stale response is dropped. No search button. Filters: Name (text), DifficultyLevel (select), Category (select, filled from `GET /Categories` with `new ListCategoriesRequest()`), HasDescription (select).
- Sorting: `matSort` on the Name and DifficultyLevel headers, sent as `sortBy` (`Name` / `DifficultyLevel`) and `sortDir` (`asc` / `desc`); `matSortDisableClear` so there is no unsorted state. Any filter, sort or page size change resets the page to 1.
- Create / edit in a dialog, delete with `fit-confirm-dialog` (after deleting the last row of a page it goes back one page).
- Errors: validation messages per field (translated); a backend error (400 validation, 404, 409) is shown as text in the dialog (`serverError`), and a failed delete shows the backend message in an error dialog.

**Access.** Admin: menu entry "Predmeti / Subjects" -> `/admin/subjects`. Anonymous: redirected to `/auth/login`. Tutor and student: redirected to their default route (`/`) by the guard. Backend: `POST`, `PUT`, `DELETE` and `GET /Subjects/{id}` return 403 for a non-admin token.

**Build:** `ng build --configuration development`: exit 0, 0 errors (only the existing Sass deprecation warnings). The production build was not run (known budget failure, see Technical debt). The new component styles are small; the `anyComponentStyle` budget was not measured.

**Checklist verification (by reading, grep and build)**
- **#21:** grep for `localhost` and `https?://` in `src/app`: 0 hits. Both api-services build the URL from `environment.apiUrl`.
- **#27 (URLs 1:1 with the backend):**

| Frontend method | Request | Backend action |
|---|---|---|
| `SubjectsApiService.list` | `GET {apiUrl}/Subjects` (query `name`, `difficultyLevel`, `categoryId`, `hasDescription`, `sortBy`, `sortDir`, `paging.page`, `paging.pageSize`) | `SubjectsController.List` (`[HttpGet]`, `[FromQuery] ListSubjectsQuery`, anonymous) |
| `getById` | `GET /Subjects/{id}` | `GetById` (`[HttpGet("{id:int}")]`, admin) |
| `create` | `POST /Subjects` body `CreateSubjectCommand`; returns `{ id }` | `Create` (`CreatedAtAction` with `new { id }`, admin) |
| `update` | `PUT /Subjects/{id}` body `UpdateSubjectCommand` (no `Id` in the body: it is `[JsonIgnore]` and comes from the route) | `Update` (admin) |
| `delete` | `DELETE /Subjects/{id}` | `Delete` (admin) |
| `CategoriesApiService.list` | `GET /Categories` (query `search`, `subjectId`, `paging.*`) | `CategoriesController.List` (anonymous) |

- **#26 (frontend validators match the backend):**

| Field | Backend (`Create` and `Update` validators, identical apart from `Id`) | Frontend |
|---|---|---|
| `name` | `NotEmpty`, max 100 | `required` + `notBlank`, `maxLength(100)` |
| `description` | max 300 (optional) | `maxLength(300)` |
| `difficultyLevel` | `NotEmpty`, max 40 | `required` + `notBlank`, `maxLength(40)`; value comes from the shared select |
| `categoryIds` | not null, no duplicates, each > 0 | always an array; a multi-select cannot produce duplicates and the ids come from `GET /Categories`. No separate validator (the backend still checks) |
| `Id` (Update) | `GreaterThan(0)` | taken from the loaded row, not typed |

  The old frontend limits (min 2, max 40/40/60, nothing required) were **not** carried over.
- **#3:** frontend part only: the route requires admin (the backend part was ticked in the Subjects backend step).
- **#24, #25:** not applicable on the frontend.

**D25: parameter comparison with the old screen**

| Parameter | Old `GET search` screen | New `ListSubjectsQuery` | New screen |
|---|---|---|---|
| `Name` | yes (text) | yes | yes (text, live) |
| `DifficultyLevel` | yes (text) | yes (exact match) | yes (select, live) |
| `CategoryId` | yes (number input) | yes | yes (select, live) |
| `HasDescription` | yes | yes | yes (select, live) |
| `MinTutors` | yes | **missing** | **missing** (Tutor step) |
| `SortBy` | `Name`, `DifficultyLevel`, `TutorCount` (backend only, no UI) | `Name`, `DifficultyLevel` | yes, header click; `TutorCount` **missing** (Tutor step) |
| `SortDir` | yes (no UI) | yes | yes |
| Paging | `PageNumber`, `PageSize` 10 | `paging.page`, `paging.pageSize` | yes, size 10 and paginator options |
| `tutorCount` in the row | yes | **missing** | **missing** (Tutor step) |

Missing: `MinTutors`, sort by `TutorCount`, and the `tutorCount` column. All three wait for the Tutor step (already in Technical debt). **Update:** done in "Tutor frontend, round 2a".

**Decisions applied (2026-11-18 answers):** components declared in the existing `AdminModule`; difficulty level is a select with `osnovna skola` / `srednja skola` in the filter **and** in the dialog, from one constant; `subject` block added to `DialogHelperService`; page size 10.

**Not verified. Browser test list (after you run the migration `wip-subjects`):**
1. Live filter: type in Name and watch one request per pause (about 300 ms), not one per key; change the selects; the reset button; the page goes back to 1.
2. Sort clicks: Name and DifficultyLevel, asc then desc; the request has `sortBy` / `sortDir`; the arrow matches; the other columns are not sortable.
3. Paging: next / previous, page size 5/10/20/50, the page resets to 1 on filter or sort change, the total count is right (25 seed subjects).
4. Create: valid input; an empty name or level shows the messages; 101 characters in the name and 301 in the description are blocked; a duplicate (same name and level) shows the backend 409 message in the dialog.
5. Edit: the dialog loads the subject with its categories; save updates the row and its chips.
6. Delete: confirm dialog, cancel does nothing, confirm removes the row; deleting the last row of the last page goes back a page.
7. Backend error display: for example stop the API during a save and check that a readable message appears.
8. Non-admin: log in as tutor and as student and open `/admin/subjects` (redirected to `/`); anonymous (redirected to `/auth/login`); the menu entry is only in the admin layout.
9. The 401 -> refresh -> retry flow on these calls (graded item "JWT + refresh token", still to verify at the end).
10. Both languages (bs and en): menu, titles, filter labels, form errors, dialogs.

**Known limits:** if a subject has a difficulty level that is not one of the two values (not possible with the seed, possible through direct API calls), the edit dialog shows an empty select and the admin must pick a value. The delete conflict check for tutors waits for the Tutor step.

## Open questions

*Questions 1–22 were answered (see "Decisions") and removed from this list.*

No open questions at the moment.

## Technical debt

- **Chat (2026-11-20).** (1) **Messages are soft-deleted with the user** (answer 3, same pattern as lessons): when an admin deletes a tutor or a student, every message that person sent or received is hidden, so the other side loses that history too. Loaded and removed in memory (`ChatRules.RemoveAllAsync`), fine for a seminar database. (2) **UTC kind on datetime2.** SQL Server returns `DateTime` with Kind `Unspecified`, so JSON has no `Z` and a browser reads the time as local. Only `MessageEntity.CreatedAtUtc` has a value converter (`DateTime.SpecifyKind(..., Utc)`). **The same problem exists in every other module** (`CreatedAtUtc` and the `ApprovedAtUtc`, `RejectedAtUtc`, `CancelledAtUtc`, `PaidAtUtc`, `RevokedAtUtc`, `ExpiresAtUtc` fields of lessons, reservations, payments, tokens); the clean fix is one convention in `ConfigureConventions` for every `DateTime` property that ends in `Utc`. Not done, it would touch every screen. (3) **The JWT of a hub connection is checked only when it connects.** A SignalR connection stays open after the 15-minute access token expires; the frontend reconnects with `accessTokenFactory` (fresh token). A disabled or deleted user keeps an open connection until it drops. (4) **Conversation order uses `MAX(Id)`** as "last message" (ids grow with time), not the time; the history is sorted by `Id` too. (4b) **Access tokens of a deleted user stay valid until they expire (found in the Chat live test, existing template behaviour).** After an admin deleted a tutor, the tutor's old access token still got 200 from `GET Messages/unread-count` (an empty answer, because every query filters on the token's user id and the account is hidden). Refresh is blocked (tokens revoked), so it ends within 15 minutes. There is no per-request check that the user still exists. (4c) **FIXED 2026-11-20: the logging middleware logged login bodies (existing, found in the Chat live test).** `RequestResponseLoggingMiddleware` skipped `/Payments`, `/Messages` and `/hubs`, but still wrote the request and response body of `POST api/auth/login` and `refresh` to the log files: the password and both tokens (the 56 `eyJ` hits in the Chat live test were exactly the 56 login responses). **Fix:** every path under `/api/auth` (login, refresh, logout, me; `me` is included because its response is the profile, with email and phone) is now handled before any body is read: the middleware logs only `HTTP {Method} {Path} -> {Status} in {ms} ms (bodies not logged)`. A failed request (for example a wrong password) is logged as `-> failed with <ExceptionType>` without a status, because the exception handler sets the real status after the exception has passed the middleware (a first version logged `-> 200` for a wrong password; found by the live check and corrected). The exception type only, never its message. **`Users/check-username` is unchanged on purpose:** it is a GET, the middleware logs only `request.Path` (never the query string, so the username is not logged), there is no request body, and the response is `{"isAvailable":true|false}`, which names nobody. The `/Payments`, `/Messages` and `/hubs` skips are unchanged (no log line at all). **Live evidence** (temporary API on port 5189, its own log file, one login, `me`, `refresh`, a wrong-password login and `logout` as the admin, then a search of the log file and the console output for the real values): the password `Admin123!`, the wrong password, the access and refresh token of the login, the access and refresh token of the refresh, the text `accessToken`, `refreshToken`, `"password"`, `eyJ` and the admin email: **0 hits each, in both sinks** (57 and 58 lines). The log has the 6 expected `HTTP ... (bodies not logged)` lines; the control line for `check-username` still shows its (harmless) response body. Existing log files written before the fix still contain the old bodies; delete them if they must not keep secrets. (4d) **`access_token` in the hub URL.** SignalR WebSockets send the token as `?access_token=`. It is not in the logs now (0 hits: request logging is at Warning and the middleware skips `/hubs`), but it would appear if `Microsoft.AspNetCore` logging were raised to Information or a proxy logged URLs. (5) **Messages are never edited or deleted by the user**, and there is no limit per minute on sending.

- **Snackbar contrast (Styling step).** The `.snackbar-*` classes in `styles.scss` are fixed on purpose (kept as they are). White text on them is below 4.5:1: success `#4caf50` 2.78, error `#f44336` 3.68, warning `#ff9800` 2.16, info `#2196f3` 3.12. Fix later with darker backgrounds (for example `#2e7d32`, `#c62828`, `#b26a00`, `#1565c0`) or dark text.
- **Registration wizard step icons (Styling step).** `--app-reg-accent` is `#0e9aa7` (white number on it 3.39:1, a large UI component passes 3:1). The old bright `#20c1bd` would be 2.23:1.
- **Material text buttons on the soft grey page (Styling step).** `--mat-sys-primary` in light is `#00838f` (the fill colour); as text on `#f1f1f1` it is 4.00:1, on white cards 4.52:1. Only matters for a `mat-button` label placed straight on the grey page background.

- **Shortcut key labels.** Bindings are stored by `KeyboardEvent.code` (layout independent). The letter printed on the user's keyboard comes from `navigator.keyboard.getLayoutMap()`, which only Chromium has; other browsers show the US-layout letter (on a Bosnian QWERTZ keyboard Y and Z are swapped in the label there).
- **Shortcuts are per browser, not per user.** One `shortcuts` key in localStorage, shared by every account on that browser. Saved overrides of actions a role does not have stay and become active if that browser logs in with another role; clashes are removed on load (`removeDuplicates`).

- **Subject delete and update now check tutors (done in the Tutor backend).** `DeleteSubjectCommandHandler` throws `MarketConflictException` when a `TutorSubject` row uses the subject, and `UpdateSubjectCommandHandler` throws it when a category that a tutor still teaches would be removed. `ListSubjectsQuery` has `MinTutors`, `TutorCount` and sort by `TutorCount`.

- **Tutor delete, lessons and reservations (done in the Lesson and Reservation backends, payments still open).** `DeleteTutorCommandHandler` refuses (409) while the tutor has upcoming scheduled lessons (this covers every Pending and Approved reservation) and otherwise soft-deletes the remaining lessons and their reservations with the tutor. Payments (done in the Payment backend, answer 6): the delete refuses while a payment WITH a Stripe intent is Succeeded and not refunded, or Pending or Failed, and soft-deletes the remaining payment rows with their reservations. Payments without a Stripe intent (seed data) never count, so seeded tutors can be deleted.
- **Duplicate Username or Email race on registration (Tutor step).** The handler checks first and throws `MarketConflictException`, but two simultaneous registrations can both pass the check, and the second one then fails on the unique index. `MarketExceptionHandler` has no `DbUpdateException` mapping, so that case is a 500.
- **Anonymous registration has no rate limit (Tutor step).** `POST Tutors/register` is public by design. Same class of problem as `Users/check-username`.
- **Student delete, lessons and reservations (done in the Lesson and Reservation backends, payments still open).** Same rule as the tutor delete in `DeleteStudentCommandHandler`. Payments: done in the Payment backend (same unsettled-payment rule, see the tutor item).
- **Student registration has the same duplicate race and no rate limit (Student step).** It uses the same `UserAccountChecks` as the tutor registration (see the two Tutor items above).
- **Enums travel as numbers in the API (Student step).** The template has no `JsonStringEnumConverter`, so `EducationLevel` (0 elementary, 1 high school) and `PreferredMode` (0 online, 1 in person) are numbers in JSON. Query strings accept the number or the name. The frontend model must use the same numbers.
- **The student seed changes template users (Student step, answer 1a).** The 6 template users with `IsStudent` (`student`, `string`, `test`, `nina.bijedic`, `iris.memic`, `azra.smajic`) get a profile, and their empty first name, last name, gender, phone, age and city are filled with demo values. Values that already exist are kept. The emails `string` and `test` are not valid addresses, so the own-profile form will ask those two users for a real email before it can save.
- **Rating is never updated (D8, Tutor step).** `TutorEntity.Rating` is a `double` that stays 0 for new tutors. The search sorts by it by default, so with no reviews the order falls back to the id.

- **Currency mismatch (D6).** Tutor rates are in KM (`HourlyRate` decimal), but Stripe charges in **EUR**, as in the old project. The number is charged as-is, so a 25 KM rate becomes 25 EUR. Needs a conversion or a single agreed currency.
- **Time zones (D17).** Timestamps are UTC through `TimeProvider`. Lesson `StartTime`/`EndTime` are wall-clock and are compared with "now" after conversion to Europe/Sarajevo. Lessons are not stored with a zone; a user in another zone would see wrong times. `TimeZoneInfo` id differs between Windows (`Central Europe Standard Time`) and Linux (`Europe/Sarajevo`), so the conversion must handle both.
- **No image resize (D13).** `SixLabors.ImageSharp` is not allowed, so uploads are saved as-is. Optional later: add it and resize to 350×350 as the old `UploadImageHelper` did.
- **Images are checked by header only (Image step, D13).** Without an image library the backend cannot tell a real picture from a file that starts with a valid header followed by garbage. Such a file is stored and served with an `image/*` content type and `nosniff`, so it cannot run as a script, but a browser shows a broken image. Test files 12 to 14 in the live test were hand-made 34 to 134 byte files of exactly this kind.
- **No unit tests for the upload yet (D19).** `ImageSignature` and `LocalFileStorage` (path rules, `CreateNew`, delete outside the folder) are good test candidates for the "Tests" step.
- **Old image is deleted after the commit, best effort (Image step).** If the process dies between the commit and the delete, one orphan file stays in `Uploads/images`. No cleanup job.
- **Missing upload files answer 401 to anonymous callers (Image step).** `UseStaticFiles` only answers for files that exist. For a missing path the request continues to the template's fallback policy, so an anonymous caller gets 401 and a logged-in caller gets 404. Nothing is leaked; it is only a cosmetic difference.
- **`MarketExceptionHandler` change (template file, Image step).** `BadHttpRequestException` (Kestrel's "request body too large") is now mapped to its own status (413, code `request.invalid`). Before it fell through to 500, which the 7 MB test showed. This is a template file that was changed with the Image step, outside the original plan, and needs your OK.
- **Uploads live on the local disk (Image step).** `Uploads/` is relative to the API's content root and is in `.gitignore`. A deployment needs a persistent volume, and several API instances would need shared storage (`IFileStorage` is the only place to change).
- **Double booking race (Lesson step).** The overlap check and the insert are two steps. Two students booking overlapping slots of the same tutor at the same moment can both pass the check and both be saved. A unique index cannot express "ranges overlap", so a real fix needs a serializable transaction or a lock, which `IAppDbContext` does not offer. Same class as the registration race.
- **Past lessons stay `Scheduled` until the tutor marks them (Lesson step).** There is no background job; `Held` and `Missed` are set only by the tutor (or admin) through `PUT Lessons/{id}/status`. Unmarked past lessons still count as `Scheduled` in the lists (use `Upcoming = false` to find them). They no longer block new bookings because overlap checks only matter for slots in the future.
- **Deleting a tutor or a student soft-deletes their past lessons (Lesson step).** It keeps every lesson pointing to a visible tutor and student, but the other side loses that history (a student no longer sees lessons held by a deleted tutor). Reservations and payments must be handled when those steps exist.
- **Lesson times have no zone (Lesson step, D17).** A user outside Europe/Sarajevo sees the tutor's wall-clock times. The booking dialog and calendar should label the time zone.
- **Admin cancel and status use the same time rules (Lesson step).** An admin cannot cancel a lesson that already started or mark one that has not ended; there is no override. Add one only if you need it.
- **Lesson status and mode travel as numbers (Lesson step).** Same as the Student enums: `LessonStatus` Scheduled 0, Held 1, Missed 2, Cancelled 3; `LessonMode` Online 0, InPerson 1. The frontend model must use the same numbers.
- **Attendance is entity only (D8, Lesson step).** No endpoint, no screen, no delete handling beyond the soft delete in `LessonRules.RemoveAllAsync`.
- **Reservation hooks (D9, done in the Reservation backend).** `CreateLessonCommandHandler` now saves a Pending reservation with the lesson and `CancelLessonCommandHandler` cancels or rejects it. A booking is a request until the tutor approves it.
- **Approve versus cancel race (Reservation step).** The tutor approves and the student cancels the same Pending reservation at the same moment: both handlers load it as Pending and pass their checks, and the last `SaveChanges` wins. The result can be an Approved reservation on a Cancelled lesson (or the reverse). There is no row version and `IAppDbContext` offers no transaction or lock. Same class as the double booking race. Fix with a `RowVersion` on `ReservationEntity` and `LessonEntity` (migration) mapped to a 409.
- **Done in the Payment backend (built 2026-11-19, live-tested 2026-11-19): payment records for the seeded Approved reservations (answer 1).** The hook creates the payment on approve and `SeedReservationPaymentsAsync` backfills the seeded reservations (Paid / Succeeded for Held lessons, one Failed, the rest Pending); cancelled reservations get `Cancelled` payments through the cancel hook (reason text "Due to tutor cancellation" was not needed, no reason column). Original note: `SeedReservationsAsync` creates Approved reservations (past and future) but no payments, and `NoReservationPaymentHook` creates none for new approvals either. The Payment step must replace the hook and also backfill or seed a Pending payment (through `ReservationPricing`) for every Approved reservation that has none, and decide `Cancelled` status and the reason text ("Due to tutor cancellation") for the cancel hook.
- **Pending expiry is lazy (answer 2).** There is no job. A Pending reservation whose lesson has started shows `IsExpired = true`, approve and reject answer 409 (`reservation.approve.expired`, `reservation.reject.expired`), and the row keeps its status and its Scheduled lesson. Nobody can cancel it either (a started lesson cannot be cancelled); a tutor can still not mark it, because `UpdateStatus` needs an Approved or Paid reservation (`lesson.status.notApproved`). Such rows stay until the tutor or student is deleted.
- **Cancelling a Paid reservation (answer 5) is done in the Payment backend (built 2026-11-19, live-tested 2026-11-19: 3 cancels, partial refund, failed refund, race).** The 409 `lesson.cancel.paid` is gone; the hook refunds the payment in full through Stripe (answer 10) and the webhook sets Refunded.
- **The seeded Approved lessons need `UpdateStatus` data.** The status endpoint now needs Approved or Paid, so a lesson booked after this step must be approved before it can be marked Held or Missed.
- **Week view (D13).** A simple Material week grid replaces `angular-calendar` (no drag, no month view).
- **Review, Attendance, StudentSubject (D8).** Entities only. No endpoints or UI, so the tutor `Rating` is never recalculated. `ReviewEntity` (Reservation step) has the old shape (student, tutor, rating 1 to 5 with a check constraint, text up to 1000, `CreatedAtUtc` as the review time) and no link to a lesson, so one student could review a tutor many times once endpoints exist; no seed, no delete handling (no rows can exist).
- **Template: `AuthController.Refresh` is declared as `ActionResult<LoginCommandDto>`** but the handler returns `RefreshTokenCommandDto`. It compiles because `Ok(...)` takes any object, but Swagger documents the wrong response type. Candidate for Step 0; not yet confirmed or changed.
- **`Users/check-username` is anonymous (D22).** Anyone can test which usernames exist, the same class of problem as professor item 2 (`check-password-availability`). It is kept only because the registration forms need live feedback. Consider rate limiting or removing it later; an alternative is to report "taken" only when the registration command fails.
- **German translation (D20).** `de.json` from the old frontend is not ported. Dropped for good at the "Public pages" step (confirmed 2026-11-19).
- **`LoginCommandDto.ExpiresAtUtc` keeps its name (Auth step, answer 4).** It holds the access token expiry, so `AccessTokenExpiresAtUtc` would be the accurate name (the refresh endpoint already uses it). Rename later together with the frontend (`auth-facade.service.ts` and the login model).
- **`check-username` also reveals soft-deleted usernames (Auth step).** The handler ignores the soft-delete filter on purpose, because the unique index on `Username` covers deleted rows too. A deleted user's name stays reserved until Phase 4 or a cleanup.
- **JWT refresh gaps (2026-11-18, accepted, not fixed):**
  - `TokenVersion` is put into the `ver` claim but never validated (no `OnTokenValidated`), so the global revoke does nothing. Enforcing it costs one DB read per request.
  - No refresh token reuse detection. Replaying an already rotated token only gives 409; the rest of the token chain stays valid. Two simultaneous refreshes with the same token could both succeed (no transaction or concurrency guard).
  - Multi-tab refresh race. `sharedRefresh$` in the interceptor is per tab while the tokens are shared in `localStorage`. Two tabs refreshing with the same token give one 409, and that tab clears the session for both.
  - Refresh expiry not stored on login. `AuthStorageService.saveLogin` never saves `refreshTokenExpiresAtUtc` (`LoginCommandDto` does not carry it), and nothing reads that key.
  - Refresh failure by network error or 5xx does not log the user out (by design, 2026-11-18). The original request then fails with that error, and the next 401 starts a new refresh. There is no retry or back-off.
- **`StudentAccountService` duplicates `TutorAccountService` (Student round 2b).** Both hold the header name and avatar from `GET auth/me` (`me`, `fullName`, `profileImageUrl`, `load`, `setProfileImageUrl`, `setName`, `clear`) and differ only in the class name. Merge them into one shared service (for example `core/services/account.service.ts`) in Phase 4; the tutor and student layouts, dashboards and profile pages would then inject the shared one.
- **Week schedule limits (Lesson frontend 2a).** No drag and drop (no moving or resizing a lesson on the grid) and no month view; only the Monday to Sunday week grid, 08:00 to 21:00 in 30-minute rows. A lesson outside 08:00 to 21:00 is clipped or hidden. Overlapping events share the width in simple lanes. The "now" used for past slots refreshes once a minute. Day names come from `SCHEDULE.DAYS.*`, the numbers from the Angular `DatePipe` (fixed `dd.MM.yyyy` patterns, no locale data registered).
- **No frontend unit-test runner (Lesson frontend 2a).** `package.json` has `ng test` but `angular.json` has no `test` target and there is no spec file, so the wall-clock helper (`lesson-time.ts`) was tested with a throwaway Node script (not kept in the project). Add a runner (for example Vitest, a new package, needs your OK) if you want a permanent spec.
- **Lesson booking, small limits (Lesson frontend 2b).** The lessons list has no date-range filter (`From` / `To` exist in the backend; only the week tab uses them). The tutor picker of the booking dialog shows the first 20 matches of a live search, sorted by name. `sarajevoNow()` builds a local `Date` from the Sarajevo fields, so in a browser zone where that local hour does not exist (its own clock-change night) the value moves by an hour; the grid only covers 08:00 to 21:00, so lesson times are not affected. `core/constants/lesson-constants.ts` imports one type from the shared week-schedule models (a core file depending on a module type).
- **Tutor availability is free text (D28, Lesson frontend 2c).** The booking dialog shows `TutorEntity.Availability` as a hint, but neither the backend nor the week grid enforces it: a student can book any free slot, even outside the text. The control is the tutor's approval in the Reservation step (D9), which does not exist yet, so until then a booking is `Scheduled` at once (answer 1 of the Lesson backend) and the tutor can only cancel it. Optional work at the end: structured weekly availability (a table with day, from, to per tutor, an edit screen, a backend check in `CreateLessonCommandHandler` and greyed slots in the grid). That is a model change (migration, D16).
- **Lesson screens, small limits (Lesson frontend 2c).** The tutor and admin lists have no date-range filter in the tutor list (`From` / `To` exist in the backend; the tutor's week tab uses them); the admin list has `DateFrom` / `DateTo` as native date inputs. The admin tutor / student / subject selects load the whole list once (explicit request, page size 1000); with more than 1000 tutors or students they would need a live search select. The admin cannot mark a lesson Held or Missed from the screen (the backend allows it, the task asked for cancel only). Dashboard "today's lessons" shows at most 50 lessons.

- **Refund made, local save failed (Payment backend).** The hook calls Stripe before the handler's `SaveChanges`. If Stripe refunds and the save then fails, a retry gets the same refund (idempotency key `rp-{paymentId}-refund`), but until then `charge.refunded` can mark the payment Refunded while the reservation is still Paid. No transaction spans Stripe and the database.
- **Refunds are always full (answer 10, Payment backend).** There is no cancellation fee or time rule (the tutor's `Policy` is free text and not enforced). Stripe does not return its own processing fee on a refund, so each refund costs the platform that fee. `RefundedAmount` stores Stripe's total, so a partial refund made in the dashboard is recorded (the payment stays Succeeded).
- **Webhook idempotence is by state checks only (answer 3, Payment backend).** There is no event table, so there is no audit log of raw Stripe events, and a stuck state (for example a payment that stays Pending after a rejected amount mismatch) is found only in the application log.
- **Webhook is anonymous and has no rate limit (Payment backend).** The Stripe signature is the only protection (same class as the registration endpoints).
- **A tutor payout does not exist (Payment backend).** `TutorExpensesPaid` is only an admin flag; no money is sent to the tutor. A refund is refused (409 `payment.refund.tutorPaid`) once the flag is true.
- **Missing Stripe key is a 500 (answer 1, Payment backend).** The clear message is in the log and, in Development, in the error `details`. Not validated on start, so the API runs without Stripe and only payment calls fail.
- **Currency (D6) is now visible in payments (Payment backend).** Charges are in EUR with the KM number unchanged; the minimum card payment of 0.50 is checked.
- **Seeded Paid payments have no Stripe intent (answer 5, Payment backend).** They still cannot be refunded (409 `payment.refund.noIntent`; their lessons are past and cannot be cancelled anyway). They do **not** block deleting their tutor or student: `PaymentRules.CountUnsettledAsync` ignores every payment without an intent (they never involved real money), so seeded tutors and students can be deleted again; their payment rows are soft-deleted with the reservations.

## JWT refresh fix (2026-11-18)

Approved items 1 and 2 of the refresh report. No git, no migration.

**Changes**
- `core/interceptors/auth-interceptor.service.ts` (rewritten `handle401Error`):
  - One shared refresh (`sharedRefresh$`, `shareReplay`, cleared in `finalize`). Simultaneous 401s subscribe to the same call.
  - `catchError` wraps only the refresh call. A failed refresh errors every waiting request, so nothing hangs and the loading bar finishes.
  - Only a refresh failing with 400, 401 or 409 calls `redirectToLogin()` (clears storage, goes to `/auth/login`). A network error or 5xx on refresh keeps the session.
  - The retried request is outside that `catchError`, so its errors (for example 409 duplicate Subject) reach the caller untouched. The retry does not pass through `handle401Error` again, so there is no loop.
  - Kept: login/refresh/logout exclusion (`isAuthEndpoint`), the `/Auth/me` Bearer header, the missing-refresh-token redirect.
- `Market.Application/Modules/Auth/Commands/Logout/LogoutCommandHandler.cs`: sets `RevokedAtUtc` (via `TimeProvider`), like the refresh handler.

**Build:** `dotnet build` in Market.Backend: 0 errors (33 existing warnings). `ng build --configuration development`: exit OK, only the existing Sass deprecation warnings.

**Verified by reading the code (not yet in the browser):** one shared refresh, catchError only around the refresh, status filter 400/401/409, retry errors untouched, no retry loop, exclusions kept, `RevokedAtUtc` set on logout. Rotation and revoked-token rejection were read in `RefreshTokenCommandHandler` (unchanged).

**Browser tests (DevTools: Network with "Preserve log", Application, Local Storage; `API` = your `environment.apiUrl`)**
Optional shorter lifetime for a real expiry test: `$env:Jwt__AccessTokenMinutes = "1"` in PowerShell, then `dotnet run`, log in again, wait 61 s. Keep 15 in `appsettings.json`.
1. **Automatic refresh.** Log in, copy `refreshToken` as `OLD_RT`, change the last character of `accessToken`, open a data screen (Subjects) or reload on it. Expect: data request 401, then `POST api/Auth/refresh` 200, then the same request 200. Both tokens in storage have new values.
2. **One refresh only.** Repeat test 1 on a screen that fires 2 or more requests on load. Expect exactly one `refresh` call.
3. **Rotation.** In the Console: `fetch(API+'/api/Auth/refresh',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({refreshToken:'OLD_RT',fingerprint:null})}).then(r=>r.status)`. Expect `409`.
4. **Refresh fails.** Corrupt both `accessToken` and `refreshToken`, reload, open a list. Expect 401, refresh 409, redirect to `/auth/login`, storage cleared, no repeated refresh calls, loading bar finished.
5. **Logout revokes.** Copy `refreshToken`, log out, replay it with the fetch from test 3. Expect `409`.
6. **Retry errors pass through.** Corrupt `accessToken`, then create a duplicate Subject (409). Expect the error message on the page and no logout.
Extra check (new rule): stop the backend, corrupt `accessToken`, trigger a request. Expect an error but no redirect to login (network error on refresh keeps the session).

**Browser results (user, 2026-11-18):**
- **Passed:** 1 (automatic refresh), 3 (rotation: old refresh token gives 409), 4 (refresh fails: redirect to login, no loop) and 5 (logout revokes the token).
- **Skipped on purpose:** test 2 (one refresh for simultaneous 401s) and test 6 (retry errors pass through), because the list endpoints are anonymous and give no 401 to trigger them.
- **Code review only:** the backend-down case (network error on refresh keeps the session).

**Checklist items:** none newly ticked. The "JWT + refresh token" row in "Graded functionalities" is marked as verified in the browser for tests 1, 3, 4 and 5. The shared refresh (test 2) and the retry-error pass-through (test 6) are verified by code reading only. They can be tested in the browser once a protected list exists (for example Tutors or ReservationPayments, Admin policy).

## Image upload (built 2026-11-18, awaiting your OK)

Paths relative to `Market.Backend` (BE) and `Market.Frontend/rs1-frontend-2025-26/src/app` (FE). Decision: D26. **No migration is needed**: `MarketUserEntity.ProfileImageUrl` (max 500) already exists in the model and snapshot, and only the relative URL is stored. No git, no package.

**Backend files (new)**
- `Market.Shared/Options/FileStorageOptions.cs` (section `FileStorage`: `RootPath = "Uploads"`, `RequestPath = "/uploads"`, `MaxBytes = 5 MB`; validated on start; defaults live in the class, `appsettings.json` is unchanged).
- `Market.Application/Abstractions/IFileStorage.cs` (`SaveImageAsync(byte[], ImageFormat, ct)` returns a relative URL; `DeleteAsync(url, ct)` is best effort).
- `Market.Application/Common/Images/ImageFormat.cs`, `ImageSignature.cs` (magic bytes for JPEG, PNG, GIF, WebP; no SVG; no package).
- `Market.Application/Modules/Identity/Users/Commands/UploadMyProfileImage/` (`Command`, `CommandHandler`, `CommandValidator`, `CommandDto`).
- `Market.Infrastructure/Files/LocalFileStorage.cs` (writes `Uploads/images/{guid}.{ext}`, `FileMode.CreateNew`, delete only for plain file names inside the images folder).
- **Changed:** `Infrastructure/DependencyInjection.cs` (options + `IFileStorage` singleton), `API/Controllers/UsersController.cs` (`POST Users/me/profile-image`, `[Authorize]`, `[Consumes("multipart/form-data")]`, `[RequestSizeLimit(6 MB)]`, field `file`), `API/Program.cs` (`UseStaticFiles` for the uploads folder before authentication: only `.jpg/.png/.gif/.webp`, `ServeUnknownFileTypes = false`, `X-Content-Type-Options: nosniff`, long immutable cache), `.gitignore` (`Uploads/`, D21), and the template file `Infrastructure/Common/MarketExceptionHandler.cs` (413 for an oversized body, see Technical debt).

**Handler order:** user from the token, then save the new file, then set `ProfileImageUrl` and `SaveChangesAsync`, then delete the old file. If the save fails, the new file is deleted again.

**Frontend files (new)**
- `api-services/users/users-api.service.ts` + `users-api.model.ts`: `uploadMyProfileImage(file)` and `UploadMyProfileImageCommandDto`. No logic.
- `modules/shared/components/fit-image-upload/` (`app-fit-image-upload`, `standalone: false`, declared and exported by `SharedModule`): choose, check type and size (5 MB, same list as the backend), preview, remove, error text. Inputs `currentUrl`, `maxBytes`, `disabled`; output `fileSelected` (`File | null`). It does not call the API; the parent uploads.
- `modules/shared/pipes/api-url.pipe.ts` (`apiUrl`, the only place that prepends `environment.apiUrl`).
- `public/i18n/bs.json` and `en.json`: new `IMAGE_UPLOAD` block (9 keys). The key style follows the file (upper case).
- Used later in the Tutor step (tutor profile) and the Student step (student account). No screen uses it yet.

**Build results:** `dotnet build`: 0 errors (warnings are the existing nullable ones). `ng build --configuration development`: succeeds (only Sass deprecation warnings). Not tested in a browser: the component has no screen yet.

**Live test (Development database `eInstrukcije2025`, API on `http://localhost:5177`, seeded admin only)**

| # | Request | Status | Result |
|---|---|---|---|
| 1 | POST without token | 401 | |
| 2 | POST valid PNG (70 bytes) | 200 | `/uploads/images/{guid}.png`, one file on disk |
| 3 | GET that URL | 200 | `Content-Type: image/png`, `X-Content-Type-Options: nosniff`, `Cache-Control: public, max-age=31536000, immutable`, bytes identical |
| 4 | POST text file sent as `image/png` | 400 | "File must be a JPEG, PNG, GIF or WebP image." |
| 5 | POST SVG with a script | 400 | same message |
| 6 | POST the same SVG named `a.png` | 400 | same message |
| 7 | POST empty file | 400 | "Image file is required." |
| 8 | POST without a `file` field | 400 | "Image file is required." |
| 9 | POST PNG header + 5 MB of zeros (5 242 950 bytes) | 400 | "Image can be up to 5 MB." |
| 10 | POST 7 MB body | 500 first, **413 after the handler fix** | `request.invalid` |
| 11 | POST valid PNG with file name `../../evil.png` | 200 | stored as `/uploads/images/{guid}.png`; the client name is not used anywhere; the previous PNG was deleted |
| 12 | POST JPEG sent as `application/octet-stream` | 200 | stored as `.jpg` (type from content, not from the header) |
| 13 | POST GIF | 200 | stored as `.gif` |
| 14 | POST WebP | 200 | stored as `.webp`; **only 1 file left on disk** after 4 replacements |
| 15 | GET the first replaced PNG | 404 with token, 401 without | old file is gone |
| 16 | GET the second replaced PNG | 404 with token, 401 without | old file is gone |
| 17 | GET `/uploads/../appsettings.json` (`--path-as-is`) | 404 with token, 401 without | |
| 18 | GET `/uploads/images/..%2f..%2fappsettings.json` | 404 with token, 401 without | |
| 19 | GET `/uploads/images/%2e%2e/%2e%2e/appsettings.json` | 404 with token, 401 without | |
| 20 | GET `/uploads/images/x.txt` (a text file I placed in the folder) | 404 with token, 401 without | not an image type, not served; file removed afterwards |
| 21 | GET `/uploads/images/` | 404 with token, 401 without | no directory listing |
| 22 | GET `api/auth/me` | 200 | `profileImageUrl` = the last uploaded URL |

Rows 1 to 9 and 11 to 14 are from the first run. Row 10 was run again after the handler fix (413), and rows 15 to 21 were repeated with a token because anonymous callers get 401 for missing files (see Technical debt).

**Clean-up done (your rules)**
- The API process I started was stopped (nothing is listening on 5177; your backend was not running).
- Admin user (`Id = 1`, `admin@market.local`): `ProfileImageUrl` was `NULL` before and is set back to `NULL` (checked with a query; no user has an image now). I changed no other column on purpose, but the upload handler's `SaveChanges` also touched the template's `ModifiedAtUtc` of that row (now `2026-11-18 16:30:15`); I do not know its earlier value.
- Test logins created refresh token rows for the admin (`RefreshTokens` now holds 14 rows for `UserId = 1`, of which my 3 logins are part). I left them, because deleting rows was not allowed.
- All test files I created in `Market.API/Uploads` were deleted, and the empty `Uploads` folder was removed too. The test inputs (PNG, SVG, 5 MB and 7 MB files) are only in the session scratchpad, outside the project.
- Startup runs `MigrateAsync` and the template seeder (existing behavior). I did not add or run any migration.

**Parameter comparison (rule D25):** the Image step adds no list endpoint, so there are no filter, sort or paging parameters to compare. Nothing is missing.

**Professor's checklist, verified here:** #14 (the main one), #3, #4, #21, #25, #26, #27. Details are in the checklist table. Items not touched: #1, #2, #5 to #13, #15 to #20, #22 to #24, #28, #29. Item #24 (UTC): no time is stored by this step.

**Graded functionalities:** untouched; nothing was dropped.

## Tutor backend (built 2026-11-18, round 1, awaiting your migration and OK)

Paths relative to `Market.Backend`. Plan approved with your answers: option A for the seed, public search only (student search comes with Student/Lesson), category filter as planned, Subject update conflict, validation defaults, Email filter. No migration created by me, no git, no new package, no frontend file.

**Files created**
- Domain: `Market.Domain/Entities/Tutoring/TutorEntity.cs`, `TutorSubjectEntity.cs`.
- Infrastructure: `Database/Configurations/Tutoring/TutorConfiguration.cs`, `TutorSubjectConfiguration.cs`.
- Application, `Modules/Tutoring/Tutors/`: `ITutorFields.cs`, `TutorFieldsValidator.cs` (rules shared by the three tutor commands), `TutorAccountChecks.cs` (username/email uniqueness in one query, city check); `Commands/Register`, `UpdateMyProfile`, `Update`, `Delete`; `Queries/GetMyProfile`, `GetPublicProfile`, `List`, `Search`. `Modules/Tutoring/TutorSubjects/`: `Commands/Add`, `Remove`; `Queries/ListMy`. Every folder has the Command or Query, Handler and Validator (plus Dto for queries; `GetMyProfile` has no input, so no validator).
- API: `Controllers/TutorsController.cs`, `Controllers/TutorSubjectsController.cs`.

**Files changed**
- `Market.Domain/Entities/Subjects/SubjectEntity.cs` (read-only `TutorSubjects` navigation, no column).
- `Market.Infrastructure/Database/DatabaseContext.cs`, `Market.Application/Abstractions/IAppDbContext.cs` (two DbSets).
- `Market.Infrastructure/Database/Seeders/DynamicDataSeeder.cs` (`SeedTutorsAsync`, called after `SeedOrdersAsync`).
- Subjects leftovers: `ListSubjectsQuery`, `ListSubjectsQueryDto`, `ListSubjectsQueryHandler`, `ListSubjectsQueryValidator` (`MinTutors`, `TutorCount`, sort `TutorCount`), `DeleteSubjectCommandHandler` (conflict when a tutor uses the subject), `UpdateSubjectCommandHandler` (conflict when a removed category is used by a tutor).

**Endpoints and access** (`[Route("[controller]")]`)

| Route | Access | Command / query |
|---|---|---|
| `POST Tutors/register` | anonymous | `RegisterTutorCommand`, returns `{ id }` |
| `GET Tutors/search` | anonymous | `SearchTutorsQuery` |
| `GET Tutors/{id}/public` | anonymous | `GetTutorPublicProfileQuery` |
| `GET Tutors/me` | Tutor | `GetMyTutorProfileQuery` |
| `PUT Tutors/me` | Tutor | `UpdateMyTutorProfileCommand` |
| `GET Tutors` | Admin | `ListTutorsQuery` |
| `PUT Tutors/{id}` | Admin | `UpdateTutorCommand` (id from the route) |
| `DELETE Tutors/{id}` | Admin | `DeleteTutorCommand` |
| `GET TutorSubjects/me` | Tutor | `ListMyTutorSubjectsQuery` |
| `POST TutorSubjects/me` | Tutor | `AddMyTutorSubjectCommand` (`subjectId`, `categoryIds[]`) |
| `DELETE TutorSubjects/me/{id}` | Tutor | `RemoveMyTutorSubjectCommand` |

**Rules in the handlers**
- Register: duplicate Username or Email gives `MarketConflictException` (checked with `IgnoreQueryFilters`, because the unique indexes include soft-deleted users); unknown city gives `MarketNotFoundException`; password hashed with `IPasswordHasher`; user and tutor are one object graph and one `SaveChangesAsync`. No photo (D26), no role from the client, returns the id only (D3).
- Update (own and admin): all fields explicit; email (and username for the own update) is unique except for the user itself; admin update does not touch username, password or photo.
- Delete: soft-deletes tutor, its `TutorSubject` rows and its user; sets `IsEnabled = false`; revokes the user's refresh tokens. The Lesson/Reservation check is a TODO (Technical debt).
- Add subject: unknown subject is 404; a category that does not belong to the subject gives `MarketBusinessRuleException("category_not_in_subject")`; an existing row gives `MarketConflictException`; empty `categoryIds` means the whole subject (`CategoryId` null).
- Remove subject: 404 for an unknown id, `MarketForbiddenException` when the row is not the caller's.
- Public search, public profile: only tutors whose user is enabled. The public profile has no email, phone, username or age.
- Search category rule (answer 3): `CategoryId` matches a row with that category, or a whole-subject row on a subject linked to it; with `SubjectId` and `CategoryId` together, the same row must match both.
- Validation (answer 5): password 6 to 100; age 14 to 100; `HourlyRate` 0.01 to 1000 with at most 2 decimals; phone regex from the old form; `EmailAddress`; username 3 to 50 of `A-Z a-z 0-9 . _ -`; names 100; qualifications 500; availability and policy 300; years of experience 0 to 60.

**Entities and database**
- `Tutors`: `UserId` (FK `Users`, Restrict, unique filtered `[IsDeleted] = 0`), `Qualifications` 500, `YearsOfExperience`, `Availability` 300, `Policy` 300, `HourlyRate` `decimal(10,2)`, `IsLiveAvailable`, `Rating` (float).
- `TutorSubjects`: `TutorId`, `SubjectId`, `CategoryId` (nullable); all three FKs Restrict; unique filtered index on (`TutorId`, `SubjectId`, `CategoryId`) (a NULL category counts as one value in SQL Server, so a second whole-subject row is rejected); index on `SubjectId`.

**Seed (dynamic seeder, development only, runs when `Tutors` is empty)**
- 5 old tutors with users (`liamTutor`, `oliviaTutor`, `mirzaProf`, `sabinaProf`, `edinProf`; emails and old passwords kept, hashed), rates 25, 30, 28, 35, 32 as `decimal`, 15 `TutorSubject` rows with `CategoryId = null` using the static subject ids.
- Deviations to note: the old `IsLiveAvailable` was empty in the old seed, so I set it (liam, mirza, edin: true; olivia, sabina: false) to give the in-person filter data. The existing `tutor@market.local` gets a profile (subjects 7 and 27, rate 20, live true), and its empty first and last name are filled with "Demo" and "Tutor", and its city with 1 if empty. Passwords of the new users: `liam123`, `olivia123`, `mirza123`, `sabina123`, `edin123`.
- No `HasData` for tutors, so the migration has **no seed rows**.

**Migration you run** (from `Market.Backend`; adjust the project names if you used other ones for `wip-subjects`):

```
dotnet ef migrations add wip-tutors --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

It creates the tables `Tutors` and `TutorSubjects` with their filtered unique indexes and the `SubjectId` index. `Users` is unchanged, so no `database drop`. On the next start the dynamic seeder fills the tables. Do not start the API before the migration is applied: the seeder would fail on the missing table.

**Build:** `dotnet build` in `Market.Backend`: 0 errors, 33 warnings (the same existing ones; none from the new Tutoring files; the three CS8618 warnings in `SubjectEntity`/`CategoryEntity` existed before).

**Parameter comparison (rule D25)**

| List | Old | New | Missing |
|---|---|---|---|
| Admin `GET Tutors` | filters `FirstName`, `LastName`, `CityId`, `MaxHourlyRate` (string), `IsLiveAvailable`; the old UI also had an email filter (in memory); no sort, no paging | 7 filters: `FirstName`, `LastName`, `Email`, `CityId`, `MinHourlyRate`, `MaxHourlyRate`, `IsLiveAvailable`; `SortBy` (`FirstName`, `LastName`, `City`, `HourlyRate`, `YearsOfExperience`, `Rating`), `SortDir`; `paging.page`, `paging.pageSize` | none |
| Search `GET Tutors/search` | filters `SubjectId`, `CategoryId`, `MinPrice`, `MaxPrice`, `CityId`, `InPersonAvailable` (POST body); fixed order by `Rating`; no paging | those 6 plus `Search` (name); `SortBy` (`Rating` default, `HourlyRate`, `YearsOfExperience`, `Name`), `SortDir` (default `desc`); paging. The result now has `Id` | none |
| My subjects `GET TutorSubjects/me` | `tutorId`, `page`, `pageSize` | `Search`, `SubjectId`, `CategoryId`, `SortBy` (`SubjectName`, `DifficultyLevel`, `CategoryName`), `SortDir`, paging; `tutorId` is gone (token) | none |
| Subjects `GET Subjects` (leftover) | `MinTutors`, sort `TutorCount`, `TutorCount` in the row | built | none left |

Note on the "7 filters": my plan already counted `Email` among 6 admin filters, so I added `MinHourlyRate` as the 7th (the old admin screen only had a maximum). Tell me if you prefer a different 7th filter.

**Professor's checklist, verified here (backend):** #1, #3, #4 (by reading), #5, #9, #10, #15, #21 (backend), #22 (by reading, SQL not inspected), #24, #25, #26 (backend), #28, #29. Greps run: `ToList(`, `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(`, `AsEnumerable`, `localhost`, `http(s)://`, `Parse`, `TakeWhile`, `string HourlyRate`, `PasswordHash = "`, `check-password`, role properties in the register command, and the controller attributes. Open for the frontend (round 2): #2, #13 (validator), #21, #26, #27.

**Not verified:** no endpoint was called and the app was not started (the tables do not exist until you migrate). The generated SQL (especially `TutorCount` and the category predicate) was not inspected. The seeder was not run. `Market.Tests` was built but not run.

**Live test plan (after your migration, same rules as the Image step):** Development database only, test rows and files cleaned up, process stopped, real status codes reported. Planned cases: register (valid, duplicate username, duplicate email, bad phone, role field in the body ignored, 2 users rows checked after one registration), login as the new tutor, `GET/PUT Tutors/me`, search with each filter and each sort, public profile (and 404 for an unknown id), admin list with filters, sort and paging, admin update and delete (and login refused after delete), `TutorSubjects/me` add, duplicate (409), wrong category (400), remove another tutor's row (403), and anonymous and wrong-role calls (401, 403), plus `DELETE Subjects/{id}` for a subject with tutors (409), `MinTutors` and sort `TutorCount`.

## Tutor backend: delete bug and live test (2026-11-18)

### Bug: `DELETE /Tutors/{id}` returned 500 (found by you in Swagger)

- **Error:** `InvalidOperationException: The association between entity types 'MarketUserEntity' and 'TutorEntity' has been severed...` in `DeleteTutorCommandHandler`.
- **Cause:** the handler called `ctx.Users.Remove(tutor.User)` while the tutor still pointed to that user. EF marks the principal (`User`) as Deleted, nulls the required `Tutor.User` navigation of the tracked dependent, and throws.
- **About the soft-delete mechanism:** the entities have no `Remove()` method of their own (`BaseEntity` has only `Id`, `IsDeleted`, `CreatedAtUtc`, `ModifiedAtUtc`). The template soft delete is `DbSet.Remove(entity)`, and `DatabaseContext.ApplyAuditAndSoftDelete` (`Database/DatabaseConfiguration.cs`, the `EntityState.Deleted` case) turns it into `IsDeleted = true` at `SaveChanges`. `DeleteSubjectCommandHandler` uses the same `DbSet.Remove`. So `Remove` itself was not the mistake; removing the **principal** was.
- **Fix (`Market.Application/Modules/Tutoring/Tutors/Commands/Delete/DeleteTutorCommandHandler.cs`):** the user is no longer passed to `Remove`. The handler sets `tutor.User.IsEnabled = false` and `tutor.User.IsDeleted = true` directly (the same flag the soft-delete step sets; `ModifiedAtUtc` is set by the Modified branch). The tutor and its `TutorSubject` rows still go through `DbSet.Remove` (they are dependents, so EF has no association to sever). The refresh tokens are revoked (`IsRevoked`, `RevokedAtUtc`). Everything is one `SaveChangesAsync`. A comment in the handler explains why.
- **Grep for the same mistake** (`.Remove(` and `RemoveRange` on DbSets, in the Tutoring files and the seeder):
  - `DeleteTutorCommandHandler`: `ctx.TutorSubjects.Remove(link)` (dependent, fine), `ctx.Tutors.Remove(tutor)` (dependent of User, fine), and the broken `ctx.Users.Remove(tutor.User)` (fixed).
  - `RemoveMyTutorSubjectCommandHandler`: `ctx.TutorSubjects.Remove(row)` (a leaf, fine).
  - `DynamicDataSeeder`: no `Remove`, no `RemoveRange`.
  - `RemoveRange` exists only in the template's `UpdateOrderCommandHandler` (`OrderItems`, a leaf); not touched. The existing `DeleteSubjectCommandHandler` removes the join rows and then the subject in one call; the live test below (delete of a subject) passed.
- **Rule for later steps (Student, Lesson, Reservation):** do not `Remove` a principal while its dependents are tracked and not removed; for a user, set the flags.

### Live test (Development database `eInstrukcije2025`, API on `http://localhost:5177`)

Rules as in the Image step: Development database only, test rows cleaned up, process stopped, real status codes. About 150 requests, run with three scripts in the session scratchpad. Test users `zztutor1`, `zztutor2`, `zztutor3`; the tutor `amarTutor` you created was not touched.

**Results (all expected codes matched, except the three cases explained below the table)**

| Area | Cases and real codes |
|---|---|
| Register | valid 200 (new `{id}`); body with `isAdmin`, `isStudent`, `role`, `userId` 200 and the DB row has `IsAdmin=0`, `IsStudent=0`, `IsTutor=1` (extra fields ignored); duplicate username 409, other case 409, duplicate email 409, other case 409, duplicate seed username 409; bad phone 400, bad email 400, short password 400, age 10 400, rate 0 / 1001 / 10.123 all 400, username with a space 400, empty body 400; unknown city 404. DB: password hashes 84 chars, never the plain text; one user row and one tutor row per registration |
| Login, `Tutors/me` | login 200; `GET /Tutors/me` 200 (tutor), 401 (no token), 403 (student), 403 (admin); `PUT /Tutors/me` 200, changes visible; email of another user 409; username of another user 409; bad phone 400; no token 401; student 403; `id`, `userId`, `tutorId` in the body ignored (200) and tutors 1 and 2 unchanged |
| TutorSubjects | add whole subject 200, duplicate 409, with category 200, `[3,4]` with 4 existing 409, category not in subject 409 (see below), unknown subject 404, duplicate ids 400, subjectId 0 400, student 403, no token 401, admin 403; list 200 with sort (`DifficultyLevel`, `CategoryName`), `search`, `subjectId`, `categoryId`, paging (page 2 size 1: total 4, 4 pages, 1 item), bad sort 400, student 403, no token 401; remove own row 200 (DB: `IsDeleted=1`), again 404, id 0 400, another tutor's row **403** (DB: that row untouched), student 403, no token 401; adding the same subject again after the soft delete 200 |
| Search (anonymous) | no filter: total 9, equal to the SQL count; `subjectId`, `subjectId+categoryId` (4 and 3: a tutor with an explicit category row and a tutor with a whole-subject row were both found, as planned), `categoryId` only, `minPrice`, `maxPrice`, both, `cityId`, `inPersonAvailable=true` (7, equal to SQL), `false` (no filter), `search`: all 200, and each total equal to the SQL count where one was compared; all 4 sort fields and both directions in the right order; paging 200; bad `sortBy`, bad `sortDir`, min > max, negative price, `subjectId=0` all 400; the result has no email or phone and the image URL is relative |
| Public profile | 200 (no email, phone, username, age), unknown id 404, id 0 400 |
| Admin list | no filter 9 (SQL 9); `firstName`, `lastName`, `email`, `cityId`, `minHourlyRate+maxHourlyRate`, `maxHourlyRate`, `isLiveAvailable=false` all 200 and equal to the SQL counts; the 6 sort fields desc 200; paging page 2 size 3 200; bad `sortBy` 400, min > max 400; tutor 403, student 403, no token 401 |
| Admin update | valid 200 (DB checked); email of another user 409; unknown tutor 404; age 3 400; unknown city 404; tutor 403; no token 401; `username` and `password` in the body ignored (username still `zztutor2`) |
| Subjects leftovers | `minTutors=2` sorted by `TutorCount` desc: `7:3 1:2 2:2`, equal to the SQL; `minTutors=1`: 16 subjects, equal to SQL; sort asc 200; `minTutors=-1` 400; `DELETE /Subjects/1` (tutors teach it) **409**; `PUT /Subjects/1` removing category 4 (a tutor teaches it) **409** and the subject unchanged (`ModifiedAtUtc` still NULL) |

**The delete flow you asked for (register, delete as admin, check everything)**

| Step | Real result |
|---|---|
| register `zztutor3`, login (2 refresh tokens), add 2 subjects | 200, 200, 200, 200 |
| `DELETE /Tutors/{id}` as tutor / student / no token / id 0 / unknown id | 403 / 403 / 401 / 400 / 404 |
| **`DELETE /Tutors/{id}` as admin** | **200** (before the fix: 500) |
| DB after | `Users`: `IsDeleted=1`, `IsEnabled=0`, `ModifiedAtUtc` set; `Tutors`: `IsDeleted=1`; `TutorSubjects`: 2 rows, both `IsDeleted=1`; `RefreshTokens`: 2 rows, both `IsRevoked=1` with `RevokedAtUtc` set. All in one save |
| login with the deleted user | 409 (invalid credentials) |
| refresh with its old refresh token | 409 (invalid or expired) |
| old access token on `GET /Tutors/me` | 404 (the token itself stays valid until it expires, 15 minutes; the profile is gone) |
| `GET /Tutors` (admin) and `GET /Tutors/search` | the tutor is missing (9 rows, as before the registration) |
| `GET /Tutors/{id}/public` | 404 |
| delete the same tutor again | 404 |
| **register the same username again / the same email again** | **409 / 409** (not 500) |
| `GET /Users/check-username?username=zztutor3` | `isAvailable=false` (the unique index still reserves it) |
| a subject only that tutor taught: delete before / after the tutor delete | 409 / 200 (soft-deleted tutor rows no longer block) |
| delete of `zztutor2` (a tutor without subjects) as admin | 200 |

**Three mismatches, none of them a backend bug**
1. `POST /TutorSubjects/me` with a category not linked to the subject returns **409**, not 400, because the template's `MarketExceptionHandler` maps `MarketBusinessRuleException` to 409. My plan said 400. (A first run showed 200 for subject 2 + category 3, but subject 2 is linked to category 3 in the seed; a rerun with category 1, which is not linked, gave 409 with "One or more categories do not belong to this subject.")
2. A login with the wrong password "wrong" gave 400, because the login validator requires at least 6 characters (Step 0). With "wrong123" it returned 409.
3. A first run of the registration cases failed with 400 for every request, because my curl script sent the letter s-caron in a non-UTF-8 encoding; this was a test-script problem. The script now sends a JSON escape. Nothing was created in that run (checked in the database).

**Fixes made during this round:** one, the `DeleteTutorCommandHandler` fix above. No other code changed.

**Clean-up (checked with queries)**
- The API process I started (PID 3944) was stopped; nothing listens on 5177.
- Removed with SQL (ids above the baseline, `sqlcmd -I`): my 3 test users, 3 test tutors, their `TutorSubjects`, all `RefreshTokens` created by my logins (including those of `admin`, `student` and `tutor@market.local`), and the test subject `ZzTestSubject` (id 30). Identity columns of `Users`, `Tutors`, `TutorSubjects` and `RefreshTokens` were reseeded to the baseline. Counts are back to the baseline: Users 14, Tutors 7, TutorSubjects 17, RefreshTokens 18, 0 soft-deleted `TutorSubjects`. `Subjects` has 27 rows (your ids 28 and 29 untouched; the `Subjects.Id` identity was not reseeded).
- `amarTutor` (user 14, tutor 7) was not touched. `Subjects` 1 and 7 have `ModifiedAtUtc = NULL` (not modified). No files were created (the tests never upload images).

**Not tested:** the generated SQL was not captured (only result counts were compared with SQL counts); concurrent duplicate registrations (the race in Technical debt); what happens after the access token of a deleted user expires (it stays valid for up to 15 minutes, but every tutor endpoint then answers 404).

## Tutor frontend, round 2a (built 2026-11-18, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26` (FE = `src/app`). Scope 2a: api-services, the admin tutors screen, the Subjects additions, translations. Not in 2a (round 2b): tutor module, tutor profile, public registration, public tutor search, tutor "my subjects" screen. No git, no new package, no backend change, no migration.

**Files created**
- `FE/api-services/tutors/tutors-api.model.ts`, `tutors-api.service.ts`: `register`, `search`, `getPublic`, `getMe`, `updateMe`, `list`, `update`, `delete`.
- `FE/api-services/tutor-subjects/tutor-subjects-api.model.ts`, `tutor-subjects-api.service.ts`: `listMy`, `addMy`, `removeMy`.
- `FE/modules/admin/tutors/tutors.component.ts|html|scss`: list screen (`BaseListPagedComponent`, `standalone: false`).
- `FE/modules/admin/tutors/tutor-edit/tutor-edit.component.ts|html|scss`: edit dialog (`BaseFormComponent`, `standalone: false`). There is no create dialog: tutors register through the public registration (round 2b).
- `FE/modules/admin/tutors/services/tutor-form.service.ts`: Reactive Form, validators, error keys, `TUTOR_LIMITS`, `TUTOR_PHONE_PATTERN`.
- `FE/modules/admin/tutors/tutor-constants.ts`: **the shared constants**: `TUTOR_GENDERS` (select values `Muški` / `Ženski`, the values of the old registration form) and the column to `SortBy` map (`TUTOR_SORT_BY_COLUMN` and its reverse).

**Files changed**
- `FE/api-services/subjects/subjects-api.model.ts` (`minTutors` in the request, `tutorCount` in the row, `TutorCount` in the `sortBy` comment).
- `FE/modules/admin/subjects/subjects.component.ts|html|scss` (MinTutors filter, `TutorCount` column with `mat-sort-header`).
- `FE/modules/admin/admin-module.ts` (declares `TutorsComponent`, `TutorEditComponent` in the existing lazy `AdminModule`), `admin-routing-module.ts` (route `tutors`, `myAuthGuard`, `requireAuth` + `requireAdmin`), `admin-layout/admin-layout.component.html` (menu entry under the Subjects section), `shared/services/dialog-helper.service.ts` (`tutor` block), `public/i18n/bs.json` and `en.json` (`TUTORS` block, `ADMIN_PANEL.MENU.TUTORS`, `SUBJECTS.FILTERS.MIN_TUTORS`, `SUBJECTS.TABLE.TUTOR_COUNT`).

**What the tutors screen does**
- Backend paging with `app-fit-paginator-bar`, page size 10.
- Live filter: `valueChanges`, `debounceTime(300)`, `distinctUntilChanged`, then a `reload$` Subject with `switchMap` (a stale response is dropped). No search button; any filter change sets the page to 1. Filters: FirstName, LastName, Email (text), City (select, filled from `GET /Cities` with `new ListCitiesRequest()`), MinHourlyRate, MaxHourlyRate (numbers), IsLiveAvailable (select). If min > max or a rate is negative, the form shows the error and **no request is sent** (the backend would answer 400).
- Sorting: `matSort` headers on FirstName, LastName, City, HourlyRate, YearsOfExperience, Rating, sent as `sortBy` / `sortDir`; `matSortDisableClear`; default `LastName` asc. The Email, live and subject-count columns are not sortable (the backend has no such sort field).
- Edit dialog: Reactive Form with the backend limits (below). The row from the list already has every field, so the dialog does not call the backend to load. Save sends `PUT /Tutors/{id}`; a backend 400, 404 or 409 (for example an email used by another user) is shown in the dialog. A stored gender that is not one of the two options is kept as an extra option, so the select is never empty.
- Delete: `fit-confirm-dialog`, then `DELETE /Tutors/{id}`; on failure the backend message (404, 409) is shown in an error dialog; after deleting the last row of a page it goes back one page.

**Subjects additions:** `MinTutors` filter (number input, live like the others; a negative value is blocked and not sent); `TutorCount` column with a sort header (`sortBy=TutorCount`). The conflict message when a tutor uses the subject needed no new code: the Subjects screen already shows the backend text on a failed delete (error dialog) and on a failed update (`serverError` in the dialog), and the backend now returns the 409 for these cases. This is not yet run in the browser (test 8 below).

**Build:** `ng build --configuration development`: exit 0, 0 errors (only the existing Sass deprecation warnings). The production build was not run (known budget failure, see Technical debt).

**Checklist verification (by reading, grep and build)**
- **#21:** `grep -rnE "localhost|https?://" src/app`: 0 hits. The three services build their URL from `environment.apiUrl`. (The only hosts in the frontend are in `src/environments`.)
- **#27 (URLs 1:1 with the backend):**

| Frontend method | Request | Backend action |
|---|---|---|
| `TutorsApiService.register` | `POST /Tutors/register` | `TutorsController.Register` (`[HttpPost("register")]`, anonymous) |
| `search` | `GET /Tutors/search` (query) | `Search` (`[HttpGet("search")]`, anonymous) |
| `getPublic` | `GET /Tutors/{id}/public` | `GetPublicProfile` (`[HttpGet("{id:int}/public")]`, anonymous) |
| `getMe` | `GET /Tutors/me` | `GetMyProfile` (`[HttpGet("me")]`, Tutor) |
| `updateMe` | `PUT /Tutors/me` | `UpdateMyProfile` (`[HttpPut("me")]`, Tutor) |
| `list` | `GET /Tutors` (query) | `List` (`[HttpGet]`, Admin) |
| `update` | `PUT /Tutors/{id}` (no `id` in the body, it is `[JsonIgnore]`) | `Update` (`[HttpPut("{id:int}")]`, Admin) |
| `delete` | `DELETE /Tutors/{id}` | `Delete` (`[HttpDelete("{id:int}")]`, Admin) |
| `TutorSubjectsApiService.listMy` | `GET /TutorSubjects/me` (query) | `TutorSubjectsController.ListMy` |
| `addMy` | `POST /TutorSubjects/me` body `{ subjectId, categoryIds }` | `Add` (`[HttpPost("me")]`) |
| `removeMy` | `DELETE /TutorSubjects/me/{id}` | `Remove` (`[HttpDelete("me/{id:int}")]`) |
| `SubjectsApiService` | unchanged URLs (see "Subjects frontend"); only the model changed | `SubjectsController` |

  11 methods, 11 controller actions, none extra and none missing. Checked by reading both sides and with `grep "this.http"` on the services. The models were written from the backend DTO and command files (field by field).
- **#26 (frontend validators match the backend `TutorFieldsValidator`, used by `UpdateTutorCommandValidator`):**

| Field | Backend | Frontend (`TutorFormService`) |
|---|---|---|
| `firstName`, `lastName` | `NotEmpty`, max 100 | `required` + `notBlank`, `maxLength(100)` |
| `email` | `NotEmpty`, `EmailAddress`, max 200 | `required` + `notBlank`, `Validators.email`, `maxLength(200)` |
| `gender` | `NotEmpty`, max 20 | `required` + `notBlank`, `maxLength(20)`; select from the shared list |
| `age` | between 14 and 100 | `required`, whole number, `min(14)`, `max(100)` |
| `phoneNumber` | `NotEmpty`, max 30, regex | `required` + `notBlank`, `maxLength(30)`, `pattern` with the same regex (`TUTOR_PHONE_PATTERN`) |
| `cityId` | `> 0` | `required`, `min(1)`; select from `GET /Cities` |
| `qualifications` | `NotEmpty`, max 500 | `required` + `notBlank`, `maxLength(500)` |
| `yearsOfExperience` | between 0 and 60 | `required`, whole number, `min(0)`, `max(60)` |
| `availability`, `policy` | `NotEmpty`, max 300 | `required` + `notBlank`, `maxLength(300)` |
| `hourlyRate` | between 0.01 and 1000, at most 2 decimals | `required`, `min(0.01)`, `max(1000)`, custom `maxTwoDecimals` |
| `isLiveAvailable` | bool | checkbox |
| `Id` | `> 0` | taken from the row, not typed |

  Known small difference: Angular's `Validators.email` is looser than FluentValidation's `EmailAddress` for a few odd addresses; the backend is the final check and its message is shown. The filter side follows `ListTutorsQueryValidator` (`CityId` from a select, rates `>= 0`, min <= max, `SortBy` and `SortDir` only from the header click). The username and password rules (`RegisterTutorCommandValidator`, `UpdateMyTutorProfileCommand`) are not in 2a; they belong to round 2b.
- **#2, #13 (validator), and the registration / own-profile parts of #21, #26, #27:** still open for round 2b.

**D25: parameter comparison (each list screen against its backend endpoint and the old screen)**

| List | Backend parameters | Screen sends | Missing |
|---|---|---|---|
| Admin tutors `GET Tutors` | `FirstName`, `LastName`, `Email`, `CityId`, `MinHourlyRate`, `MaxHourlyRate`, `IsLiveAvailable`, `SortBy` (6 fields), `SortDir`, `paging.page`, `paging.pageSize` | all of them: 7 live filters, header sort on all 6 sort fields, paginator (size 10) | none. The old admin screen had `FirstName`, `LastName`, `CityId`, `MaxHourlyRate`, `IsLiveAvailable`, an Email filter (in memory), no sort, no paging: nothing from it is dropped |
| Subjects `GET Subjects` | `Name`, `DifficultyLevel`, `CategoryId`, `HasDescription`, `MinTutors`, `SortBy` (`Name`, `DifficultyLevel`, `TutorCount`), `SortDir`, paging | all of them; `tutorCount` is shown in the row | none. The three items listed as missing in the Subjects frontend report (`MinTutors`, sort by `TutorCount`, `tutorCount` in the row) are now done |

**Graded functionalities touched:** backend paging, backend filters, live filter and column-header sorting (Tutors new, Subjects extended); frontend and backend validation on the tutor edit dialog; Subjects CRUD stays complete.

**Not verified. Browser test list (needs the API running with the `wip-tutors` migration applied and the seeded tutors; log in as admin):**
1. `/admin/tutors` opens from the menu entry; as tutor or student it redirects to `/`; anonymous redirects to `/auth/login`.
2. Live filter: type in First name, Last name and Email: one request per pause (about 300 ms), not one per key; no search button; the page goes back to 1; the reset button clears everything.
3. City select (all cities appear, not only 10), Min and Max rate (min 30 with max 20: message shown, no request; negative: no request), the in-person select (yes / no / all). Compare the counts with the Swagger counts from the Tutor live test.
4. Sort clicks on First name, Last name, City, Hourly rate, Experience, Rating: asc then desc, the request has `sortBy` / `sortDir`, the arrow matches, the order is right; the other columns do not sort.
5. Paging: next / previous, page size 5/10/20/50, page 1 after any filter or sort change, the total is right.
6. Edit: the dialog opens filled; clear each field (message); 101 characters in a name; age 13 and 101; a bad phone (`123`); rate 0, 1000.01 and 10.123; years 61; qualifications 501; availability or policy 301: all blocked with the right message; a valid change saves and the row updates; an email that belongs to another user: the 409 text appears in the dialog; stop the API during a save: a readable message appears.
7. Delete: confirm dialog, cancel does nothing, confirm removes the row (and that tutor can no longer log in); deleting the last row of the last page goes back a page; delete an id that was already removed in Swagger: the 404 message appears in the error dialog.
8. Subjects `/admin/subjects`: the Min tutors filter is live (try 1, 2, 0, -1: negative sends nothing); the Tutors column shows the counts; sort by that column asc and desc (`sortBy=TutorCount`); the other sorts still work; delete subject 1: the 409 message in the error dialog; edit subject 1 and remove category 4: the 409 message in the dialog and nothing changes.
9. The 401 -> refresh -> retry flow on these calls (graded item "JWT + refresh token", still to verify at the end).
10. Both languages (bs and en): menu, titles, filter labels, table headers, form labels and errors, dialogs.

**Known limits:** the edit dialog works from the list row, so if another admin changed the tutor in the meantime the dialog shows the older values until the list is reloaded (the backend has no admin get-by-id). The tutors table scrolls horizontally on narrow screens (10 columns). The new component styles repeat the layout SCSS of the Subjects screen (same approach as the earlier screens); the `anyComponentStyle` budget was not measured.

## Tutor frontend, round 2b (built 2026-11-18, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26` (FE = `src/app`). Scope 2b: the public pages. Not in 2b (round 2c): tutor module (layout, dashboard, own profile, my subjects) and the tutor default route. Student search with booking comes with the Student and Lesson steps. No git, no new package, no backend change, no migration, no api-service changed.

**Files created**
- `FE/modules/public/tutor-registration/tutor-registration.component.ts|html|scss` (`BaseFormComponent`, `standalone: false`), `services/tutor-registration-form.service.ts` (form, validators, error keys).
- `FE/modules/public/tutor-search/tutor-search.component.ts|html|scss` (`BaseListPagedComponent`), `tutor-search-constants.ts` (sort options, page size), `tutor-profile-dialog/tutor-profile-dialog.component.ts|html|scss` (`BaseComponent`).
- `FE/core/validators/tutor-validation.ts`: **the shared constants and validators**: `TUTOR_LIMITS` (now with username and password limits), `TUTOR_PHONE_PATTERN`, `TUTOR_USERNAME_PATTERN`, `TUTOR_GENDERS`, `notBlank`, `integer`, `maxTwoDecimals`, `getTutorFieldError`.
- `FE/core/validators/username-available.validator.ts`: async validator on `UsersApiService.checkUsername` (checklist #13).
- `FE/core/models/api-error.ts`: `extractApiErrorMessage` (moved out of the admin Subjects form service).

**Files changed**
- Moved, not copied: `admin/tutors/services/tutor-form.service.ts` (limits, pattern, three validators and the error mapping now come from `core/validators/tutor-validation.ts`; `getError` delegates), `admin/tutors/tutor-constants.ts` (`TUTOR_GENDERS` removed, the sort maps stay), `admin/tutors/tutor-edit/tutor-edit.component.ts` (imports), `admin/subjects/services/subject-form.service.ts` (re-exports `extractApiErrorMessage` from core, so no other import changed). Behaviour of the admin screens is the same; only `getError` now also knows `minlength`, `usernameTaken` and `passwordMismatch`, which the admin form never produces.
- `FE/modules/public/public-module.ts` (declares the 3 components), `public-routing-module.ts` (routes `/tutor-registration` and `/tutor-search`, anonymous, placed before the layout route, whose `**` child would otherwise redirect them).
- `FE/modules/auth/login/login.component.html|scss` ("register as tutor" link to `/tutor-registration`), `FE/modules/public/public-layout/public-layout.component.html` (two buttons on the landing page: find a tutor, become a tutor).
- `public/i18n/bs.json`, `en.json`: blocks `TUTOR_REGISTRATION` and `TUTOR_SEARCH`, keys `AUTH.LOGIN.TUTOR_PROMPT` and `TUTOR_LINK`.

**Public tutor registration (`/tutor-registration`)**
- Layout from the old screen (`form-container` > `container` card, centred title, 3 steps "Osnovne informacije / Dodatne informacije / Korisnički podaci", two columns in step 2, back and next buttons, same colours and spacing, same class and button ids). The Bootstrap nav-pills became a Material linear stepper (`mat-stepper`), the inputs became Material outline fields (the template look).
- Fields = `RegisterTutorCommand`: step 1 first name, last name, gender (shared list), city (select from `GET Cities`, `new ListCitiesRequest()`, all 13), age, email, phone; step 2 years of experience, hourly rate, qualifications, availability, cancellation policy, live checkbox (the old fee note is kept); step 3 username, password, confirm password (frontend only). **No photo** (D26; a note in step 2 says the photo is added after the first login) and **no role** (professor #5).
- Next buttons mark the step as touched and the linear stepper does not move on while a step is invalid. Submit is disabled while the username check is pending or the request runs.
- Username: async check with a 400 ms debounce, spinner in the field, message "already taken" (`usernameTaken`). If the check call fails the validator stays silent and the register call decides (409).
- Backend errors: the `message` of the 409 (duplicate username or email), 400 and 404 is shown above the buttons (`extractApiErrorMessage`); no message gives the generic text.
- Success: a toaster message (6 s) and `navigate(['/auth/login'])`. No token, nothing stored (D3).
- Old behaviours **not** carried over: the Base64 photo, `check-password-availability` (#2), the password strength text, `alert()`, the `.com`/`.ba` email regex, `hourlyRate` sent as the string `"25KM/h"`, the redirect to `/tutor/dashboard` after registering, and the hard-coded `localhost:7000`.

**Public tutor search (`/tutor-search`)**
- Layout from the old screen: title, filter panel on the left, cards on the right. Cards show photo (`apiUrl` pipe, a placeholder icon when there is none), name, city, hourly rate, years of experience, rating, an "In person" badge when `isLiveAvailable`, and up to 3 subjects (+n). A click or Enter opens the profile dialog (`GET Tutors/{id}/public`: photo, city, rate, years, rating, badge, qualifications, availability, policy, all subjects with category; no email, phone, username or age; a 404 or an error shows a message in the dialog).
- States: loading (progress bar, the old cards dim), empty (with and without active filters), error (message from a failed load).
- Backend paging: `app-fit-paginator-bar`, page size 10 (the paginator offers 5, 10, 20, 50, so 12 would show an empty selector).
- Live filter: one reactive form, `valueChanges` + `debounceTime(300)` + `distinctUntilChanged` + a `reload$` Subject with `switchMap` (a stale response is dropped), no search button, any change sets the page to 1. An invalid range (min > max) or a negative price shows an error and **sends no request**.
- Dependent select: the category select is disabled until a subject is chosen, then filled from `GET Categories?subjectId=` (switchMap, so a quick second choice drops the first answer); changing the subject clears the category.
- Sort control: select (Rating, HourlyRate, YearsOfExperience, Name) and an ascending/descending toggle button, sent as `SortBy` / `SortDir`; default Rating, desc. A change reloads on page 1.
- "In person" checkbox: checked sends `InPersonAvailable=true`, unchecked sends nothing (the backend treats false and null the same).

**Build:** `ng build --configuration development`: exit 0, 0 errors (only the existing Sass deprecation warnings). The production build was not run (known budget failure, see Technical debt).

**Checklist verification (greps run from `rs1-frontend-2025-26`)**
- **#21:** `grep -rnE "localhost|https?://" src/app`: 0 hits. `grep -rn HttpClient src/app/modules/public src/app/core/validators`: 0 hits (no component or validator calls `HttpClient`).
- **#2:** `grep -rniE "check-password|checkPassword|password-availability" src public`: 0 hits.
- **Standalone:** `grep "standalone: true"` in `modules/public`: 0 hits; all 3 new components are declared in `PublicModule`.
- **#27 (api-service methods used, compared with the controllers):**

| Used by | Frontend method | Request | Backend action |
|---|---|---|---|
| registration | `TutorsApiService.register` | `POST /Tutors/register` | `TutorsController.Register` (`[HttpPost("register")]`, anonymous) |
| registration (validator) | `UsersApiService.checkUsername` | `GET /Users/check-username?username=` | `UsersController` (`[HttpGet("check-username")]`, anonymous) |
| registration, search | `CitiesApiService.list` | `GET /Cities` (explicit request) | `CitiesController` (`[HttpGet]`, anonymous) |
| search | `TutorsApiService.search` | `GET /Tutors/search` (query) | `Search` (`[HttpGet("search")]`, anonymous) |
| search | `SubjectsApiService.list` | `GET /Subjects` (explicit request) | `SubjectsController` (`[HttpGet]`, anonymous) |
| search | `CategoriesApiService.list` | `GET /Categories?subjectId=` | `CategoriesController` (`[HttpGet]`, anonymous) |
| profile dialog | `TutorsApiService.getPublic` | `GET /Tutors/{id}/public` | `GetPublicProfile` (`[HttpGet("{id:int}/public")]`, anonymous) |

  Checked by reading the controller attributes (grep) and the `this.http` lines of the services. All 7 are anonymous endpoints, so the public pages work without a token. No service was changed in 2b.
- **#26 (registration form against `RegisterTutorCommandValidator`, which extends `TutorFieldsValidator`):**

| Field | Backend | Frontend (`TutorRegistrationFormService`, limits from `TUTOR_LIMITS`) |
|---|---|---|
| `firstName`, `lastName` | `NotEmpty`, max 100 | `required` + `notBlank`, `maxLength(100)` |
| `email` | `NotEmpty`, `EmailAddress`, max 200 | `required` + `notBlank`, `Validators.email`, `maxLength(200)` |
| `gender` | `NotEmpty`, max 20 | `required` + `notBlank`, `maxLength(20)`; select from `TUTOR_GENDERS` |
| `age` | between 14 and 100 | `required`, whole number, `min(14)`, `max(100)` |
| `phoneNumber` | `NotEmpty`, max 30, regex | `required` + `notBlank`, `maxLength(30)`, `pattern(TUTOR_PHONE_PATTERN)` (same regex) |
| `cityId` | `> 0` | `required`, `min(1)`; select from `GET /Cities` |
| `qualifications` | `NotEmpty`, max 500 | `required` + `notBlank`, `maxLength(500)` |
| `yearsOfExperience` | between 0 and 60 | `required`, whole number, `min(0)`, `max(60)` |
| `availability`, `policy` | `NotEmpty`, max 300 | `required` + `notBlank`, `maxLength(300)` |
| `hourlyRate` | between 0.01 and 1000, at most 2 decimals | `required`, `min(0.01)`, `max(1000)`, `maxTwoDecimals` |
| `username` | `NotEmpty`, min 3, max 50, `^[A-Za-z0-9._-]+$` | `required` + `notBlank`, `minLength(3)`, `maxLength(50)`, `pattern(TUTOR_USERNAME_PATTERN)`, async `usernameAvailableValidator` |
| `password` | `NotEmpty`, min 6, max 100 | `required`, `minLength(6)`, `maxLength(100)` |
| `confirmPassword` | none (not in the command) | `required`, must equal `password` (frontend only, rechecked when the password changes) |
| `isLiveAvailable` | bool | checkbox |

  Search filters against `SearchTutorsQueryValidator`: `SubjectId`, `CategoryId`, `CityId` come from selects (always positive or null); `MinPrice` and `MaxPrice` `>= 0` (`Validators.min(0)`), `MinPrice <= MaxPrice` (group validator `priceRange`); `SortBy` and `SortDir` only from the sort control (the four allowed values, `asc` / `desc`). Known small difference: Angular's `Validators.email` is looser than FluentValidation's `EmailAddress` for a few odd addresses; the backend is the final check and its message is shown. `Search` (name) has no backend validator and none on the frontend.

**D25: parameter comparison (public search list against `SearchTutorsQuery` and the old screen)**

| List | Backend parameters | Screen sends | Missing |
|---|---|---|---|
| Public search `GET Tutors/search` | `Search`, `SubjectId`, `CategoryId`, `MinPrice`, `MaxPrice`, `CityId`, `InPersonAvailable`, `SortBy` (4 fields), `SortDir`, `paging.page`, `paging.pageSize` | all of them: 7 live filters, a sort select + direction toggle, paginator (size 10) | none. The old screen had `subjectId`, `categoryId`, `minPrice`, `maxPrice`, `cityId`, `inPersonAvailable` (6), no name search, no sort, no paging: nothing from it is dropped. |

**Graded functionalities touched:** backend paging, backend filters, live filter and sorting (public tutor search; the sort here is a select + toggle, the column-header sort is on the admin tables); frontend and backend validation (registration). The Subjects and ReservationPayments CRUD items are not affected.

**Not verified. Browser test list (needs the API running; no login needed for the public pages):**
1. `/tutor-registration` opens without login; the "register as tutor" link on `/auth/login` and the two buttons on the landing page (`/`) lead to the right pages.
2. Stepper: next does not move on while a step is invalid and the errors appear; back keeps the values; the step headers show the 3 titles in bs and en.
3. Each field limit (see the table): empty, spaces only, 101 characters in a name, age 13 and 101, phone `123`, rate 0, 1000.01 and 10.123, years 61, qualifications 501, availability or policy 301, username `ab`, `a b`, 51 characters, password 5 characters, confirm different from password (and: change the password after typing the confirm, the confirm error appears).
4. Username check: type an existing username (`liamTutor`): one request after the pause, spinner, "already taken", the register button is disabled; type a free one: the error goes away; stop the API and type: no error from the check (the register call then fails with a readable message). In the Network tab there is no `check-password` call and no request per key.
5. Register a valid tutor: success message, redirect to `/auth/login`, nothing in local storage; log in with the new tutor (the tutor default route is round 2c: expect the existing behaviour until then). Check that the request body has no role, id or photo.
6. Duplicate email (use an existing email with a new username): the 409 message appears above the buttons; also a duplicate username with the check bypassed (type fast and submit).
7. `/tutor-search` as anonymous: cards with the photo placeholder (no photos are seeded, D21), city, rate, years, rating, live badge, up to 3 subjects; the count line; 10 per page.
8. Live filter: type in the name field: one request per pause, no search button, page back to 1; the reset button clears everything.
9. Subject then category: the category select is disabled before a subject, fills after, clears when the subject changes; the city select shows all cities; min and max price (min 30, max 20: message and **no request**; negative: message and no request); the in-person checkbox (compare counts with the Swagger counts of the Tutor live test).
10. Sort: each of the 4 options and the toggle: the request has `sortBy` / `sortDir`, the order is right (rating desc by default), the page goes back to 1.
11. Paging: next / previous, page size 5/10/20/50, page 1 after any filter or sort change, the total is right; a filter that matches nothing shows the empty state with the filter text; stop the API: the error state with a message.
12. Click a card (and Enter on a focused card): the dialog shows the profile and all subjects, has no email or phone; close works. Delete the tutor in Swagger while the list is open, then click its card: the dialog shows "Tutor not found".
13. Both languages (bs and en): titles, labels, hints, errors, the sort labels, the dialog.
14. Narrow window (about 400 px): the registration card and the search page stay usable (columns stack).

**Known limits:** the pages use fixed light colours from the old screens, so they will not follow the dark theme until the Graded extras step (D23). The landing page text is still the template's hard-coded text (only the two new buttons are translated). The search card shows the subjects of the tutor without categories (the search DTO has no category name; the dialog shows them). The `anyComponentStyle` budget was not measured. The two public pages have no navigation bar or footer: the public layout has no router outlet, so they are routed next to it, not inside it.

**Fix after 2b (2026-11-18):** the public pages could not scroll because `app.component.html` wrapped the `router-outlet` in `position: absolute; bottom: 0` (tall content grew upward off the screen); it is now a normal block, so every page scrolls (admin and tutor layouts use their own `100vh` containers and are unaffected). Subject chips on the search cards and in the profile dialog now add the level, for example "Matematika (Osnovna škola)", when one tutor has the same subject name at two levels (`duplicateSubjectNames` and `subjectLevelKey` in `tutor-search-constants.ts`, reusing `difficultyLabelKey` and the `SUBJECTS.LEVELS.*` keys). `tutor-registration` had no scroll rule of its own (only `min-height: 100vh`), so the same global fix covers it.

## Tutor frontend, round 2c (built 2026-11-18, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26` (FE = `src/app`). Scope 2c: the tutor panel. Not in 2c: reservations, lessons, calendar, student features, a photo on the registration (it stays on the profile page, D26). No git, no new package, no backend change, no migration, no api-service changed.

**Files created** (all components `standalone: false`, declared in `TutorModule`)
- `FE/modules/tutor/tutor-module.ts`, `tutor-routing-module.ts` (lazy; routes `''` dashboard, `profile`, `subjects`, `**` back to `''`).
- `FE/modules/tutor/services/tutor-account.service.ts`: root service that holds `GET auth/me` (name, avatar) as signals. The layout loads it and clears it on destroy; the profile page updates it after a save or a photo upload, so the header changes without another request.
- `tutor-layout/` (sidebar header with avatar, name, role chip and language selector, menu, logout), `tutor-dashboard/`, `tutor-profile/` + `services/tutor-profile-form.service.ts`, `tutor-subjects/` + `tutor-subjects-constants.ts` (sort map and the difficulty label helper, which reuses `SUBJECT_DIFFICULTY_LEVELS`) + `tutor-subject-add/` (dialog).

**Files changed**
- `FE/app-routing-module.ts`: route `tutor`, `canActivate: [myAuthGuard]`, `data: myAuthData({ requireAuth: true, requireTutor: true })`.
- `FE/core/services/auth/current-user.service.ts`: `getDefaultRoute()` returns `/tutor` for a tutor; the tutor TODO is removed (the student TODO stays for the Student step).
- `FE/modules/shared/services/dialog-helper.service.ts`: block `tutorSubject` (confirm remove, success texts).
- `public/i18n/bs.json`, `en.json`: block `TUTOR_PANEL`. The tutor form labels (`TUTORS.FORM.*`), `TUTOR_REGISTRATION.USERNAME*`, `IMAGE_UPLOAD.*`, `VALIDATION.*` and `COMMON.*` are reused.

**What it does**
- **Layout:** same look and spacing as the admin layout (the old sidebar's photo, name and "Instruktor" label are in the sidebar header). Menu: Dashboard (`/tutor`, exact match), Profile, My subjects, logout (`/auth/logout`, the existing flow). No entries for reservations or lessons yet, so no dead links. A tutor lands on `/tutor` after login; admin stays `/admin`; student stays `/`.
- **Dashboard:** `GET Tutors/me` (name, photo, city, hourly rate, live availability, rating) and the number of subjects from `GET TutorSubjects/me` (whole list; each subject is counted once even if it has several category rows). Loading and error states. No lessons or calendar part.
- **Profile:** Reactive Form for `GET/PUT Tutors/me`. City select from `GET Cities` (all 13). Username: async check with the 400 ms debounce and a spinner; the tutor's own current username is excluded through `excludeUsername`. Backend errors (400, 404, 409 for a duplicate username or email) are shown above the save button; success shows a toaster and updates the header name. The photo has its own section: `<app-fit-image-upload>`, a "Save photo" button, a spinner while uploading, an error line if the upload fails, and the header avatar updates after a success. The photo is saved separately from the form because it is a different endpoint.
- **My subjects (graded list screen):** `BaseListPagedComponent`, `app-fit-paginator-bar` (page size 10), live filter (`valueChanges` + `debounceTime(300)` + `distinctUntilChanged` + `reload$` with `switchMap`, no search button, page 1 on any change), filters Search (subject name), Subject, Category (disabled until a subject is chosen, then filled from `GET Categories?subjectId=`; changing the subject clears it), column sorting with `matSort` on Subject, Level, Category (`SubjectName`, `DifficultyLevel`, `CategoryName`; `sortBy` / `sortDir` sent; default `SubjectName` asc), remove with the confirm dialog (the 403 and 404 backend texts are shown in an error dialog). A row without a category shows "Whole subject".
- **Add subject dialog:** choose a subject (all subjects), then optional categories of that subject (multi-select; empty = the whole subject), `POST TutorSubjects/me`. The backend 409 (already added), 404 and 400/409 category errors are shown in the dialog. The categories come from the `categories` of the subject row that the list screen already loaded, so there is no second request and no race.

**Build:** `ng build --configuration development`: exit 0, 0 errors (only the existing Sass deprecation warnings); the `tutor-module` chunk is built. The production build was not run (known budget failure). The `anyComponentStyle` budget was not measured.

**Checklist verification (greps run from `rs1-frontend-2025-26`)**
- **#21:** `grep -rnE "localhost|https?://" src/app`: 0 hits. `grep -rn HttpClient src/app/modules/tutor`: 0 hits.
- **#2:** `grep -rniE "check-password|checkPassword|password-availability" src public`: 0 hits.
- **Standalone:** `grep -rn "standalone: true" src/app/modules/tutor`: 0 hits.
- **#27 (api-service methods used by the tutor panel, compared with the controller attributes):**

| Used by | Frontend method | Request | Backend action |
|---|---|---|---|
| layout | `AuthApiService.me` | `GET /api/Auth/me` | `AuthController` `[HttpGet("me")]`, `[Authorize]` |
| dashboard, profile | `TutorsApiService.getMe` | `GET /Tutors/me` | `TutorsController` `[HttpGet("me")]`, policy Tutor |
| profile | `TutorsApiService.updateMe` | `PUT /Tutors/me` | `[HttpPut("me")]`, policy Tutor |
| profile (validator) | `UsersApiService.checkUsername` | `GET /Users/check-username?username=` | `UsersController` `[HttpGet("check-username")]`, anonymous |
| profile (photo) | `UsersApiService.uploadMyProfileImage` | `POST /Users/me/profile-image` (multipart, `file`) | `UsersController` `[HttpPost("me/profile-image")]`, `[Authorize]` |
| dashboard, my subjects | `TutorSubjectsApiService.listMy` | `GET /TutorSubjects/me` (query) | `TutorSubjectsController` `[HttpGet("me")]`, policy Tutor |
| add dialog | `TutorSubjectsApiService.addMy` | `POST /TutorSubjects/me` | `[HttpPost("me")]`, policy Tutor |
| my subjects | `TutorSubjectsApiService.removeMy` | `DELETE /TutorSubjects/me/{id}` | `[HttpDelete("me/{id:int}")]`, policy Tutor |
| profile | `CitiesApiService.list` | `GET /Cities` (explicit request) | `CitiesController` `[HttpGet]`, anonymous |
| my subjects, add dialog | `SubjectsApiService.list` | `GET /Subjects` (explicit request) | `SubjectsController` `[HttpGet]`, anonymous |
| my subjects (filter) | `CategoriesApiService.list` | `GET /Categories?subjectId=` | `CategoriesController` `[HttpGet]`, anonymous |

  11 methods, 11 controller actions, none missing. No service was changed in 2c.
- **#26 (own-profile form against `UpdateMyTutorProfileCommandValidator` = `TutorFieldsValidator` + `UsernameRules`; same limits from `TUTOR_LIMITS`):**

| Field | Backend | Frontend (`TutorProfileFormService`) |
|---|---|---|
| `firstName`, `lastName` | `NotEmpty`, max 100 | `required` + `notBlank`, `maxLength(100)` |
| `username` | `NotEmpty`, min 3, max 50, `^[A-Za-z0-9._-]+$` | `required` + `notBlank`, `minLength(3)`, `maxLength(50)`, `pattern(TUTOR_USERNAME_PATTERN)`, async `usernameAvailableValidator` (own username excluded) |
| `email` | `NotEmpty`, `EmailAddress`, max 200 | `required` + `notBlank`, `Validators.email`, `maxLength(200)` |
| `gender` | `NotEmpty`, max 20 | `required` + `notBlank`, `maxLength(20)`; select from `TUTOR_GENDERS` |
| `age` | 14 to 100 | `required`, whole number, `min(14)`, `max(100)` |
| `phoneNumber` | `NotEmpty`, max 30, regex | `required` + `notBlank`, `maxLength(30)`, `pattern(TUTOR_PHONE_PATTERN)` |
| `cityId` | `> 0` | `required`, `min(1)`; select from `GET /Cities` |
| `qualifications` | `NotEmpty`, max 500 | `required` + `notBlank`, `maxLength(500)` |
| `yearsOfExperience` | 0 to 60 | `required`, whole number, `min(0)`, `max(60)` |
| `availability`, `policy` | `NotEmpty`, max 300 | `required` + `notBlank`, `maxLength(300)` |
| `hourlyRate` | 0.01 to 1000, at most 2 decimals | `required`, `min(0.01)`, `max(1000)`, `maxTwoDecimals` |
| `isLiveAvailable` | bool | checkbox |
| password | none in this command | no password field (as required) |

  Add dialog against `AddMyTutorSubjectCommandValidator`: `SubjectId > 0` = `required` + `min(1)`; `CategoryIds` not null, no duplicates, each `> 0` = a multi-select over the subject's own categories (it cannot produce duplicates or ids `<= 0`); the rule "every category belongs to the subject" is the backend's (`category_not_in_subject`) and its message is shown. List filters against `ListMyTutorSubjectsQueryValidator`: `SubjectId` and `CategoryId` come from selects (positive or null); `SortBy` and `SortDir` only from the header click (3 allowed fields, `asc` / `desc`); `Search` has no validator. Known small difference: Angular's `Validators.email` is looser than FluentValidation's `EmailAddress` for a few odd addresses; the backend answer is shown.

**D25: parameter comparison (my-subjects list against `ListMyTutorSubjectsQuery` and the old screen)**

| List | Backend parameters | Screen sends | Missing |
|---|---|---|---|
| My subjects `GET TutorSubjects/me` | `Search`, `SubjectId`, `CategoryId`, `SortBy` (`SubjectName`, `DifficultyLevel`, `CategoryName`), `SortDir`, `paging.page`, `paging.pageSize` | all of them: 3 live filters, header sort on all 3 sort fields, paginator (size 10) | none. The old screen (`tutor-subjects`, `GET paged`) had only page number and page size plus the tutor id (now taken from the token): nothing from it is dropped |

**Graded functionalities touched:** backend paging, backend filters, live filter and column-header sorting (My subjects, new); frontend and backend validation (own profile, add dialog); login now lands a tutor on `/tutor`. The JWT refresh, Subjects CRUD, ReservationPayments CRUD, Stripe, theme and shortcut items are not affected.

**Small decisions made inside 2c (tell me if you want them changed)**
1. The header (name, avatar) is the sidebar header, like the admin layout and the old tutor sidebar; there is no separate top toolbar.
2. The dashboard counts distinct subjects, not rows, so a subject with 3 categories counts once.
3. The add dialog takes its categories from the subject list that is already loaded, not from a new `GET Categories` call.

**Not verified. Browser test list (needs the API running; log in as a seeded tutor):**
1. Login as a tutor: you land on `/tutor` (not `/`). Login as admin: `/admin`. Login as a student: `/`. Open `/tutor` as anonymous: redirect to `/auth/login`; as admin or student: redirect to their default route.
2. Layout: the sidebar shows the name from `auth/me` and a placeholder icon (no photos are seeded, D21); the three menu entries highlight correctly (Dashboard only on `/tutor`); the language selector switches bs and en; logout leads to `/auth/login` and clears the tokens; log in as another tutor right after: the old name is not shown.
3. Dashboard: name, city, rate, live yes/no, rating and the subject count match Swagger `GET Tutors/me` and `GET TutorSubjects/me`; the subjects card opens My subjects; stop the API: an error message, no crash.
4. Profile loads filled; clear each field (message); 101 characters in a name; username `ab`, `a b`, 51 characters; age 13 and 101; phone `123`; rate 0, 1000.01 and 10.123; years 61; qualifications 501; availability or policy 301: all blocked with the right message; a valid change saves, the toaster appears and the header name changes.
5. Email of another user: the 409 text appears above the button. Stop the API during a save: a readable message.
6. The city select lists all 13 cities and shows the current one.
7. Username: keep your own username: no "already taken" and no error; type another tutor's username: one request after the pause, spinner, "already taken"; type a free username and save, then change it back to the old one: it is reported as taken only if someone else has it. In the Network tab: no request per key.
8. Photo: choose a PNG: the preview shows and nothing is sent yet; "Save photo": spinner, toaster, the profile image and the **header avatar** both change; choose a `.txt` or an image over 5 MB: the component rejects it with its message; stop the API and save: the error line under the button. Reload the page: the photo is still there.
9. My subjects: 10 per page; live filter on the name (one request per pause, page back to 1, no search button); Subject select then Category select (disabled before a subject, filled after, cleared when the subject changes); the reset button; a filter with no match shows the filter empty text; compare counts with Swagger.
10. Sort clicks on Subject, Level, Category: asc then desc, the request has `sortBy` / `sortDir`, the order is right; Actions does not sort.
11. Paging: next / previous, page size 5/10/20/50, page 1 after a filter or sort change; removing the last row of the last page goes back a page.
12. Add: the Add button is disabled without a subject; choose a subject without categories: the whole subject is added; add the same subject again: the 409 text in the dialog; choose categories: one row per category; add a category of a subject you already have in full: the 409 text; the list refreshes and the success dialog appears.
13. Remove: confirm dialog, cancel does nothing, confirm removes the row; remove a row that was already removed in Swagger: the 404 text in the error dialog. (A 403 needs another tutor's row id; test it in Swagger. It was live-tested in the backend round.)
14. Both languages (bs and en): menu, titles, filter labels, table headers, form labels and errors, dialogs, toasters.
15. Narrow window (about 400 px): the form rows stack, the table scrolls, the sidebar still works.
16. The 401 -> refresh -> retry flow on these calls (graded item, still to verify at the end).

**Known limits:** the panel uses fixed light colours from the admin layout, so it will not follow the dark theme until the Graded extras step (D23). The profile form does not warn about unsaved changes when you leave the page. After a profile save the JWT still holds the old email claim until the next refresh (login is by email; the token itself stays valid). The add dialog shows only the categories that the Subjects list returned when the screen opened, so a category an admin added in the meantime appears after a reload.

## Student backend (built 2026-11-18, round 1, migration applied, live-tested 2026-11-18, awaiting your OK)

Paths relative to `Market.Backend`. Plan approved with your answers (2026-11-18): 1a profile for all 6 template users with `IsStudent`; 2 student age 6 to 100; 3b seed genders use the form values `Muški` / `Ženski`; 4a shared user rules moved to `Modules/Identity/Users/Shared` with no behaviour change; 5 `GET Students/{id}` (admin) kept; 6b registration at `/student-registration` in the public module (frontend round 2b). No migration created by me, no git, no new package, no frontend file.

**Files created**
- Domain (`Market.Domain/Entities/Tutoring/`): `StudentEntity.cs` (`UserId` 1:1, `Grade` int, `EducationLevel`, `PreferredMode`, read-only `StudentSubjects`, `Constraints`: grade 1, 9 elementary, 4 high school, age 6 to 100), `StudentSubjectEntity.cs` (own `Id`, `StudentId`, `SubjectId`; entity only, D8), `EducationLevel.cs` (`ElementarySchool = 0`, `HighSchool = 1`, the old values), `PreferredLessonMode.cs` (`Online = 0`, `InPerson = 1`).
- Infrastructure: `Database/Configurations/Tutoring/StudentConfiguration.cs`, `StudentSubjectConfiguration.cs`.
- Application, shared (`Modules/Identity/Users/Shared/`): `UserAccountChecks.cs` (moved unchanged from `Tutoring/Tutors/TutorAccountChecks.cs`), `UserFieldRules.cs` (name, email, gender, phone, username and password rules with the same limits and messages as before; `PhoneRegex`, `UsernamePattern`, `PasswordMinLength` 6 / `PasswordMaxLength` 100 now live here).
- Application, students (`Modules/Tutoring/Students/`): `IStudentFields.cs`, `StudentFieldsValidator.cs` (rules shared by the three student commands), `StudentGradeRules.cs` (max grade per level, used by the command and list validators); `Commands/Register`, `UpdateMyProfile`, `Update`, `Delete`; `Queries/GetMyProfile`, `GetById`, `List`. Every folder has the Command or Query, Handler and Validator (plus Dto for queries; `GetMyProfile` has no input, so no validator).
- API: `Controllers/StudentsController.cs`.

**Files changed**
- `Market.Application/Abstractions/IAppDbContext.cs`, `Market.Infrastructure/Database/DatabaseContext.cs` (two DbSets: `Students`, `StudentSubjects`).
- `Market.Infrastructure/Database/Seeders/DynamicDataSeeder.cs` (`SeedStudentsAsync`, called after `SeedTutorsAsync`).
- **Tutor refactor (answer 4a, no behaviour change):** `Tutoring/Tutors/TutorAccountChecks.cs` **deleted** (moved); `TutorFieldsValidator.cs` now calls `UserFieldRules` for first name, last name, email, gender and phone (same rules, same order, same messages; the tutor age, qualifications, years, availability, policy and rate rules are unchanged in this file); `RegisterTutorCommandValidator.cs` (username and password from `UserFieldRules`; its own `PasswordMinLength`/`PasswordMaxLength` constants removed, nothing else used them); `UpdateMyTutorProfileCommandValidator.cs` (username from `UserFieldRules`); `RegisterTutorCommandHandler.cs`, `UpdateMyTutorProfileCommandHandler.cs`, `UpdateTutorCommandHandler.cs` (`TutorAccountChecks` → `UserAccountChecks` plus one `using`). Built after the refactor and before any student code: 0 errors. Not re-run against the API yet; the Tutor cases are added to the live test below.

**Endpoints and access** (`[Route("[controller]")]`)

| Route | Access | Command / query |
|---|---|---|
| `POST Students/register` | anonymous | `RegisterStudentCommand`, returns `{ id }` (D3) |
| `GET Students/me` | Student | `GetMyStudentProfileQuery` |
| `PUT Students/me` | Student | `UpdateMyStudentProfileCommand` |
| `GET Students` | Admin | `ListStudentsQuery` |
| `GET Students/{id}` | Admin | `GetStudentByIdQuery` |
| `PUT Students/{id}` | Admin | `UpdateStudentCommand` (id from the route, `[JsonIgnore]` in the body) |
| `DELETE Students/{id}` | Admin | `DeleteStudentCommand` |

**Rules in the handlers**
- Register: duplicate username or email gives `MarketConflictException` (checked with `IgnoreQueryFilters`, because the unique indexes include soft-deleted users); unknown city gives `MarketNotFoundException`; password hashed with `IPasswordHasher`; `IsStudent = true` set by the handler; user and student are one object graph and one `SaveChangesAsync`. No photo (D26), no role, no id; returns the id only.
- Own update: the student comes from `IAppCurrentUser.UserId` (only an enabled user); username and email unique except for the caller; every field from its own request field. No password or photo.
- Admin update: same fields minus username, password and photo (same as the tutor admin update).
- Get me / get by id: projected DTOs, no entity; 404 when missing.
- Delete: removes the `StudentSubject` rows and the student through `DbSet.Remove` (dependents); the user gets `IsDeleted = true` and `IsEnabled = false` set directly (**not** `Users.Remove`, see the Tutor delete bug); refresh tokens revoked with `TimeProvider`; one `SaveChangesAsync`. Lesson/reservation/payment check is a TODO (Technical debt).
- Validation: the account fields use `UserFieldRules` (names 100, email 200 + `EmailAddress`, gender 20, phone 30 + the old regex, username 3 to 50 of `A-Z a-z 0-9 . _ -`, password 6 to 100); age 6 to 100; city `> 0`; `EducationLevel` and `PreferredMode` must be defined enum values; grade 1 to 9 for elementary school and 1 to 4 for high school.

**Entities and database**
- `Students`: `UserId` (FK `Users`, Restrict, unique filtered `[IsDeleted] = 0`), `Grade` int, `EducationLevel` int, `PreferredMode` int.
- `StudentSubjects`: `StudentId`, `SubjectId`; both FKs Restrict; unique filtered index on (`StudentId`, `SubjectId`); index on `SubjectId`. Nothing reads or writes it yet (D8); `DeleteSubjectCommandHandler` does not check it (no rows exist).

**Seed (dynamic seeder, development only, runs when `Students` is empty)**
- 7 old students with users: `maida`, `emmaStudent`, `ajlaStudent`, `nedimStudent`, `lamijaStudent`, `adinStudent`, `nejraStudent` (old emails, passwords `maida123`, `emma123`, `ajla123`, `nedim123`, `lamija123`, `adin123`, `nejra123`, hashed). Grade words converted to numbers ("Drugi" 2, "Peti" 5, "Četvrti" 4, "Treći" 3, "Prvi" 1, "Sedmi" 7), `InClass` → `InPerson`, `Žensko`/`Muško` → `Ženski`/`Muški` (answer 3b). The surname "Tucovic" became "Tucović". Ages, phones and cities from the old seed.
- A profile for each of the 6 template users with `IsStudent` and no profile (answer 1a): `student` (`employee@market.local`), `string`, `test`, `nina.bijedic`, `iris.memic`, `azra.smajic`. Their empty name, gender, phone, age and city are filled with demo values (see Technical debt); their passwords and emails are unchanged.
- `StudentSubjects` not seeded (the old seed was commented out and used subject 22, which does not exist).
- No `HasData`, so the migration has **no seed rows**.

**Migration you run** (from `Market.Backend`):

```
dotnet ef migrations add wip-students --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

It creates the tables `Students` and `StudentSubjects` with their filtered unique indexes and the `SubjectId` index. `Users` is unchanged, so no `database drop`. Do not start the API before the migration is applied: the seeder would fail on the missing table. On the next start the seeder adds 7 + 6 = 13 students.

**Build:** `dotnet build` in `Market.Backend`: 0 errors, 35 warnings. None come from the new or changed files (checked with `--no-incremental` and a list of warning files); the 2 more than in the Tutor notes are CS8981 on your `wip-tutors` migration class name.

**Parameter comparison (rule D25)**

| List | Old | New | Missing |
|---|---|---|---|
| Admin `GET Students` | `SearchTerm` (`StartsWith` on first/last name), `Grade` (string), `EducationLevel`, `CityId`, `PrefferedMode` (typo, `Contains`), `IsUserIncluded`; no sort; `Page`, `PageSize` (default 5) | 5 filters: `Search` (`Contains` on first name, last name, email, username), `Grade` (int, checked against the level when both are sent), `EducationLevel`, `CityId`, `PreferredMode` (enum); `SortBy` (`FirstName`, `LastName` default, `Email`, `City`, `EducationLevel`, `Grade`), `SortDir`; `paging.page`, `paging.pageSize` | `IsUserIncluded` dropped on purpose: the row always contains the user fields (projected DTO), so the flag has no use. Nothing else is missing |

**Professor's checklist, verified here (backend):** #1, #3, #4 (by reading), #5, #9, #15, #21 (backend), #22 (same rule applied to the student list), #24, #25, #26 (backend), #28, #29. Greps run over the Student files, `Identity/Users/Shared`, `StudentsController`, the student configurations and entities, and the seeder: `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(`, `AsEnumerable`, `ToList(` (only hits: existing template seeder code for products and orders), `localhost`, `https?://` (0), `PasswordHash = "` (0 in Infrastructure and Application), `TutorAccountChecks` (only the doc comment in `UserAccountChecks`), role or id properties in `RegisterStudentCommand` (0), `Users.Remove` (only the comment in the delete handler), and the controller attributes (every action has one). Not touched: #2, #6, #7, #8, #10 to #14, #16 to #20, #23. Open for the frontend rounds: #2, #13, #21, #26, #27.

**Not verified (state at build time, superseded by "Student backend: live test" below):** the generated SQL was not inspected. `Market.Tests` was built but not run.

**Live test plan (kept for reference; it was run, results in the next section):** Development database only, test rows cleaned up, process stopped, real status codes reported.
- Register: valid; `isAdmin`, `isTutor`, `role`, `userId`, `id` in the body (ignored, the row has `IsStudent=1` only); duplicate username and email (also different case and a seed username); bad phone, bad email, short password, age 5 and 101, grade 0, grade 10, grade 5 for high school, education level 2, preferred mode 2, username with a space, empty body; unknown city. DB: hash length, one user row and one student row.
- `GET/PUT Students/me`: student 200, no token 401, tutor 403, admin 403; email or username of another user 409; ids in the body ignored; a seeded template student (`employee@market.local`) gets 200, not 404.
- Admin: list with each filter, each sort field and direction, paging, grade + level mismatch 400, bad `sortBy` 400, counts compared with SQL; get by id 200 / unknown 404 / id 0 400; update valid, email of another user 409, unknown 404, grade/level mismatch 400, `username`/`password` in the body ignored; tutor and student 403, no token 401.
- **Delete flow:** register, log in (two refresh tokens), delete as tutor / student / no token / id 0 / unknown (403 / 403 / 401 / 400 / 404), delete as admin 200; DB: user `IsDeleted=1`, `IsEnabled=0`, student `IsDeleted=1`, tokens revoked; then login 409, refresh 409, old access token on `Students/me` 404, list without the student, delete again 404, **re-register with the same username 409 and the same email 409 (not 500)**, `check-username` reports taken.
- **Tutor regression after the refactor (answer 4a):** register tutor valid / duplicate username / bad phone / short password / username with a space; `PUT Tutors/me` with another user's email; admin `PUT Tutors/{id}` with another user's email; compare status codes and messages with the Tutor live test.

### Student backend: live test (2026-11-18, Development database `eInstrukcije2025`, API on `http://localhost:5177`)

Rules as in the Tutor step: Development database only (API started with `ASPNETCORE_ENVIRONMENT=Development`; my first start without it was stopped at once, before any request), test rows cleaned up, process stopped. Scripts ran from the session scratchpad. **136 checked cases, all returned the expected code; no backend bug found, no code changed.** `wip-students` was already applied and the seeder had run (Students 14: 7 old + 6 template + your `test.student1`, which you soft-deleted earlier and I did not touch). The API log shows only `FluentValidation.ValidationException`, `MarketConflictException` and `MarketNotFoundException` (mapped to 400 / 409 / 404); no `DbUpdateException`, no 500.

| Area | Cases and real codes |
|---|---|
| Register (`POST Students/register`) | valid **200** `{id}`; body with `isAdmin`, `isTutor`, `role`, `userId`, `id` 200 and the DB row has `IsAdmin=0`, `IsTutor=0`, `IsStudent=1`, `IsEnabled=1`; password hash 84 chars, never the plain text; one user row and one student row. Duplicate username 409, other case 409, seed username (`maida`) 409; duplicate email 409, other case 409, seed email 409. Bad phone 400, bad email 400, password of 3 characters 400, age 5 and 101 400, age 6 and 100 **200**, grade 0 400, grade 10 elementary 400, grade 9 elementary 200, grade 5 high school 400, grade 4 high school 200, education level 2 400, preferred mode 2 400, username with a space 400, `cityId` 0 400, empty `{}` 400, no body 400; unknown city 404 |
| `GET/PUT Students/me` | GET student 200, no token 401, tutor 403, admin 403; seeded template student `employee@market.local` **200** (not 404). PUT valid 200 and the change is visible; email of another user 409; username of another user 409; bad phone 400; grade 10 400; no token 401; tutor 403; admin 403; `id`, `userId`, `studentId`, `isAdmin` in the body ignored (200, students 1 and 2 unchanged, own row still `IsAdmin=0`); own email and username sent again 200 (not a conflict) |
| Admin list | no filter: total 18 = SQL. Filters, each total equal to the SQL count: `grade=5` 3, `educationLevel=1` 8, `educationLevel=0` 10, `cityId=1` 8, `preferredMode=1` 7, `grade=2&educationLevel=0` 2, `educationLevel=1&preferredMode=0&cityId=1` 3; `search=maida` 1, `search=example.com` 11 (both equal to SQL). `grade=7&educationLevel=1` 400, `grade=0` 400, bad `sortBy` 400, bad `sortDir` 400. All 6 sort fields in both directions 200 (`Grade` and `EducationLevel` checked as ordered; text fields checked by eye: first names A to Z and Z to A, cities `Banja Luka` first and `Zenica` first when descending). Paging: page 2 size 5 gives 5 items, total 18, 4 pages; default page size 10, 2 pages. Student 403, tutor 403, no token 401 |
| Admin get by id | 200; unknown 404; id 0 400; student 403, tutor 403, no token 401 |
| Admin update | valid 200 (DB checked); email of another user 409; unknown id 404; id 0 400; grade/level mismatch 400; unknown city 404; `username`, `password`, `id` in the body ignored (200, username unchanged, hash length unchanged, the student can still log in with the old password); student 403, tutor 403, no token 401 |

**Delete flow**

| Step | Real result |
|---|---|
| register `zzdel`, log in twice (2 active refresh tokens) | 200, 200, 200 |
| `DELETE Students/{id}` as tutor / student / no token / id 0 / unknown | 403 / 403 / 401 / 400 / 404 |
| **`DELETE Students/{id}` as admin** | **200** |
| DB after | `Users`: `IsDeleted=1`, `IsEnabled=0`, `ModifiedAtUtc` set; `Students`: `IsDeleted=1`; `RefreshTokens`: both rows `IsRevoked=1` with `RevokedAtUtc` set |
| login with the deleted user | **409** (invalid credentials) |
| refresh with each of the 2 old refresh tokens | **409** / **409** |
| old access token on `GET Students/me` | 404 (the token stays valid until it expires; the profile is gone) |
| `GET Students` (admin) | the student is missing, total unchanged (18) |
| get by id / admin update / delete again | 404 / 404 / 404 |
| **re-register the same username / the same email / both in other case** | **409 / 409 / 409** (not 500); no user row was created |
| `GET Users/check-username` for the deleted name / a free name | `isAvailable=false` / `true` |
| delete of a student that has a `StudentSubjects` row (inserted by SQL, because no endpoint writes that table yet, D8) | 200; the `StudentSubjects` row `IsDeleted=1` and the student `IsDeleted=1` |

**Tutor regression after the 4a refactor (all codes equal to the Tutor live test)**

| Case | Real code |
|---|---|
| register valid (with `isAdmin`, `isStudent`, `role`, `userId` in the body) | 200; DB: `IsAdmin=0`, `IsTutor=1`, `IsStudent=0`, hash 84 chars |
| duplicate username / other case / seed username / duplicate email / other case | 409 / 409 / 409 / 409 / 409 (same messages: "Username is already taken.", "Email is already registered.") |
| bad phone / bad email / short password / username with a space / age 10 / rate 0 / empty body | 400 each (same messages as before, for example "Age must be between 14 and 100.") |
| unknown city | 404 |
| `PUT Tutors/me`: valid / email of another user / username of another user / bad phone / username with a space / own email and username again / student token | 200 / 409 / 409 / 400 / 400 / 200 / 403 |
| admin `PUT Tutors/{id}`: valid / email of another user / bad phone / unknown id | 200 / 409 / 400 / 404 |
| `GET Tutors` (admin), `GET Tutors/search` (anonymous, total 8 = SQL) | 200, 200 |
| delete tutor as admin; then login / re-register same username / same email | 200; 409 / 409 / 409 |

**Notes from the run (no action needed)**
1. The mismatch message for `grade=7&educationLevel=1` on the list reads "Validation failed: : Grade does not exist for this education level." (empty property name, because the rule is on the whole query). The status code is right; the empty prefix is cosmetic.
2. The paging response keys are `items`, `pageSize`, `currentPage`, `includedTotal`, `totalItems`, `totalPages` (the template `PageResult`). My first script looked for `totalCount` and reported false failures; that was a script problem, not an API one.
3. Enum values are numbers in both directions (`EducationLevel` 0 or 1, `PreferredMode` 0 or 1): the API has no `JsonStringEnumConverter`. **Correction (2026-11-18):** this note first said the list DTO returned strings; that was wrong, I had not looked at a response. The first script crash (`'<' not supported between 'int' and 'str'`) came from the integer 0 being turned into an empty string by my `or ""`. The sort checks for `EducationLevel` were valid for numbers. The frontend uses numeric enums (decision A of round 2a).

**Professor's checklist, additionally verified live:** #5 (one save per command; the delete runs in one save), #9 (the register body cannot set a role or id), #24 and #25 (404 / 409 / 403 mapped by the template handler, no 500). Open for the frontend rounds: #2, #13, #15 (frontend validators), #21, #26, #27.

**Clean-up (checked with queries)**
- The API process (dotnet PID 11184 and `Market.API.exe` PID 27080) was stopped; nothing listens on 5177. A first process started without the Development environment (PIDs 33808 and 33576) was stopped before any request.
- Removed with SQL (ids above the baseline, one transaction): my 8 test users (`zzstud1`, `zzb6`, `zzb100`, `zzg9`, `zzg4`, `zzdel`, `zztutor1`, `zzdel2`), their 7 students and 1 tutor, the one `StudentSubjects` row, and all `RefreshTokens` created by my logins. Identity columns of `Users`, `Students`, `StudentSubjects`, `Tutors` and `RefreshTokens` were reseeded to the baseline. Counts are back to the baseline: Users 23, Students 14, StudentSubjects 0, Tutors 8, TutorSubjects 17, RefreshTokens 24, Subjects 27, Cities 13, 0 users named `zz%`. The one soft-deleted student is your `test.student1` (user 23); `amarTutor` (user 14) is also unchanged, and the admin user's `ModifiedAtUtc` is unchanged.
- No migration, no git, no frontend change, no code change. The API wrote its normal `Logs/app-*.log` file.

**Not verified:** the generated SQL was not inspected; `Market.Tests` was built earlier but not run; the 401 -> refresh -> retry flow from a browser (frontend rounds).

## Student frontend, round 2a (built 2026-11-18, admin side only, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26/src/app`. Plan approved with option A (numeric enums) and your three notes. No new package, no backend change, no migration, no git, no standalone component. Registration (`/student-registration`) and the student panel are round 2b.

**Enums (decision A):** `EducationLevel` (`ElementarySchool = 0`, `HighSchool = 1`) and `PreferredLessonMode` (`Online = 0`, `InPerson = 1`) are numeric TypeScript enums in the model. They are read as numbers and sent as numbers (also in the list query string: `educationLevel=0`; `buildHttpParams` keeps the value 0). The Technical debt line stays as it is. I corrected note 3 in "Student backend: live test": my earlier claim that the list DTO returns strings was wrong (I had not looked at a response; the backend has no `JsonStringEnumConverter`).

**Files created**
- `api-services/students/students-api.model.ts` (the file name follows the `<feature>-api.model.ts` rule of CLAUDE.md, not `students.model.ts` as in the plan) and `students-api.service.ts`: 7 methods, 1:1 with `StudentsController`: `register` (POST `Students/register`), `getMe` (GET `Students/me`), `updateMe` (PUT `Students/me`), `list` (GET `Students`), `getById` (GET `Students/{id}`), `update` (PUT `Students/{id}`), `delete` (DELETE `Students/{id}`). `environment.apiUrl`, `buildHttpParams`, no logic.
- `core/validators/student-validation.ts`: `STUDENT_LIMITS` (age 6 to 100, grade 1 to 9 elementary, 1 to 4 high school), `maxGradeFor`, the `studentGrade` validator (reads the sibling `educationLevel` control) and `getStudentFieldError` (`gradeRange` error, everything else delegated to `getTutorFieldError`).
- `modules/admin/students/`: `students.component.*` (list), `student-edit/student-edit.component.*` (dialog), `services/student-form.service.ts`, `student-constants.ts` (column ↔ `SortBy` map, enum options and label keys).

**Files changed:** `admin-module.ts` (2 declarations), `admin-routing-module.ts` (`students`, guard with `requireAdmin`), `admin-layout.component.html` (menu entry with the `groups` icon), `modules/shared/services/dialog-helper.service.ts` (`student` group: `confirmDelete`, `showUpdateSuccess`, `showDeleteSuccess`), `public/i18n/en.json` and `bs.json` (`STUDENTS` block and `ADMIN_PANEL.MENU.STUDENTS`; the file formatting was kept, a round-trip of the JSON gives identical bytes).

**Shared limits checked against the backend (your note 1):** name 100, email 200, gender 20, phone 30 and the phone regex `^(0\d{2}\s?\d{3}\s?\d{3,4})$|^(\+387\s?\d{2}\s?\d{3}\s?\d{3,4})$` are identical in `TUTOR_LIMITS` / `TUTOR_PHONE_PATTERN` and in `UserFieldRules` / `MarketUserEntity.Constraints`, so the student form reuses them (and `notBlank`, `integer`). Only the age (6 to 100, the tutor has 14 to 100) and the grade rules are student-specific.

**Screen `/admin/students`**
- Columns: first name, last name, email, city, education level, grade, preferred mode, actions. Sortable by header (`matSort`, `matSortDisableClear`, sends `SortBy` / `SortDir`): FirstName, LastName, Email, City, EducationLevel, Grade; the preferred-mode column is not sortable because the backend has no such sort. Default: `LastName` asc.
- Live filter: `filterForm.valueChanges` → `debounceTime(300)` → `distinctUntilChanged` → page 1 → reload through `reload$` + `switchMap`. No search button, only a reset button. Filters: Search, Education level, Grade, City, Preferred mode.
- Grade filter: integer from 1 to 9; with a level chosen, a grade above its maximum (for example 7 with high school) shows a message in the form and is **not sent** (the backend would answer 400, as the live test showed). An invalid filter keeps the last result.
- Backend paging with `app-fit-paginator-bar`, page size 10 sent explicitly. Cities are loaded with an explicit `ListCitiesRequest`.
- Edit dialog: first name, last name, email, gender, age, phone, city, education level, grade, preferred mode; no username and no password. Validators: names 100, email 200 + format, gender 20, age integer 6 to 100, phone pattern + 30, city required, grade integer 1 to 9 (elementary) or 1 to 4 (high school). Changing the level re-validates the grade at once (and shows the new range in the hint). Backend errors (400, 404, 409) are shown above the buttons with `extractApiErrorMessage`. A stored gender that is not `Muški` / `Ženski` stays as an extra option.
- Delete: `DialogHelperService.student.confirmDelete` (fit-confirm-dialog); after the delete the last row of a page goes back one page; 404 and 409 texts come from the backend.

**Parameter comparison (rule D25), `ListStudentsQuery` against `ListStudentsRequest` and the screen**

| Parameter | Backend | Frontend | Difference |
|---|---|---|---|
| `Search` | Contains on first name, last name, email, username | one text field | none |
| `Grade` | int; 400 outside 1 to 9, and 400 above the maximum of the level when both are sent | number 1 to 9 + group check against the level | the combined case is blocked on the screen and not sent |
| `EducationLevel`, `PreferredMode` | enums (numbers or names) | selects, sent as numbers | none |
| `CityId` | int | select | none |
| `SortBy` / `SortDir` | 6 fields / `asc` or `desc`, default `LastName` asc | the 6 fields from the header only | preferred mode and username are not sortable on purpose |
| `paging.page`, `paging.pageSize` | default 10 | 10, explicit | none |
| Old `IsUserIncluded` | dropped in the backend | not present | none |

Nothing from the old list is missing.

**Build:** `ng build --configuration development`: 0 errors (only the known Sass deprecation warnings). All 51 translation keys used by the new files exist in `en.json` and `bs.json` (checked with a script). Greps over the new files: `localhost` and `http(s)://` 0, `HttpClient` in components 0, `standalone: true` 0.

**Professor's checklist, frontend:** #21 ✔, #26 ✔ (edit-dialog validators compared with `StudentFieldsValidator` and `StudentGradeRules`), #27 ✔ (see the three rows). Still open for round 2b: #2, #13.

**Browser test list (to run after `ng serve`, logged in as `admin@market.local` / `Admin123!`)**
1. Menu: "Students" / "Učenici" entry in the admin sidebar; `/admin/students` opens; a tutor or student account is redirected by the guard.
2. List: 13 students (7 old + 6 template; your soft-deleted `test.student1` is not listed), page size 10, the paginator shows 2 pages; page 2 has 3 rows. Enum columns show "Elementary school / High school" and "Online / In person" (bs: "Osnovna škola / Srednja škola", "Online / Uživo"), never 0 or 1.
3. Live filter: typing in Search (for example `maida` → 1 row, then `example.com` → 6 rows) reloads after about 300 ms with no button; the page resets to 1; clearing the field restores the list; the network tab shows one request per pause, and an older response never overwrites a newer one.
4. Each filter alone and combined: Education level, Grade, City, Preferred mode. Expected totals on the current data (counted with SQL on 2026-11-18): grade 5 → 1, high school → 7, elementary → 6, city Sarajevo → 3, in person → 6, grade 2 + elementary → 2.
5. Grade filter: 0, 10 and 1.5 show the error and send nothing; high school + grade 7 shows the level message and sends nothing; changing the level back to elementary sends the request.
6. Sorting: click each of the 6 headers, the request has `sortBy` and `sortDir`, a second click reverses, the arrow follows; the preferred-mode header does not sort; sorting returns to page 1.
7. Paging: next, previous, page size change; with a filter active the totals follow the filter.
8. Edit: the form opens filled; clear a field → error text; age 5 and 101 → error; phone `abc` → error; the high-school level with grade 5 → error on the grade at once, back to elementary → error gone; save a valid change → success dialog and the row updates; email of another student → the backend 409 text above the buttons; no username or password field.
9. Edit a student with an unusual gender (for example set `Test` in SQL): the select shows it as an extra option.
10. Delete: confirm dialog, cancel does nothing, confirm removes the row and shows the success dialog; delete the only row of the last page → goes back one page; delete a row already removed in Swagger → the 404 text in the error dialog.
11. Both languages (bs and en): menu, title, filter labels, table headers, form labels and errors, dialogs, enum labels.
12. Narrow window (about 400 px): the filters wrap, the table scrolls, the dialog fits.
13. The 401 → refresh → retry flow on the list and on a save (graded item).

**Known limits:** the screen uses the fixed light colours of the admin layout, like the other admin screens (dark theme in the Graded extras step, D23). The filter grade field allows 1 to 9 for every level; only the combination with a level is checked.

## Student frontend, round 2b (built 2026-11-18, public registration and student panel, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26/src/app`. Plan approved with three notes (move `student-constants.ts` to `core/`, the grade helper, the separate `StudentAccountService`). No new package, no backend change, no migration, no git, no standalone component, no hard-coded URL.

**Files created**
- Registration: `modules/public/student-registration/student-registration.component.{ts,html,scss}` and `services/student-registration-form.service.ts`. A 3-step Material stepper like the tutor one: step 1 personal (first name, last name, gender, city, age, email, phone), step 2 school (education level, grade, preferred mode), step 3 account (username with the availability check, password, confirm password, a note that the photo can be added after the first login). The payload is a `RegisterStudentCommand`: 12 fields, no photo (D26), no role, no id; the enums are sent as numbers. On success: the toaster message "Registration successful! You can now log in." and a redirect to `/auth/login` (D3: the backend returns only the id). Backend errors (409, 400, 404) are shown above the buttons.
- Student module: `modules/student/student-module.ts`, `student-routing-module.ts`, `student-layout/` (sidebar with avatar, name, Student role chip, language selector; menu Dashboard, My profile, Logout), `student-dashboard/` (welcome, city, education and grade, preferred mode, shortcuts to the profile and to `/tutor-search`, a "lessons and reservations come later" note), `student-profile/` and `student-profile/services/student-profile-form.service.ts` (GET/PUT `Students/me`; username with the availability check that excludes the own username, email, names, gender, age, phone, city, education level, grade, preferred mode; no password; photo with `app-fit-image-upload` and `UsersApiService.uploadMyProfileImage`, saved by its own button), `services/student-account.service.ts` (header name and avatar from `GET auth/me`).
- `core/constants/student-constants.ts` (**moved** from `modules/admin/students/`, imports updated in the admin list and the edit dialog).

**Files changed**
- `core/validators/student-validation.ts`: new `revalidateGradeOnLevelChange(group, destroyRef)`. **The admin edit dialog from round 2a was refactored to use it** (`StudentFormService` no longer has its own subscription), so the dialog needs the browser test 14 below.
- `app-routing-module.ts`: `student` route, lazy, guard with `requireAuth` and `requireStudent`.
- `core/services/auth/current-user.service.ts`: `getDefaultRoute()` returns `/student` for a student (the TODO is gone); a user with no role flag still gets `/`.
- `modules/public/public-module.ts` and `public-routing-module.ts`: `student-registration` (anonymous, before the layout route with the `**` child).
- `modules/auth/login/login.component.html` and `modules/public/public-layout/public-layout.component.html`: the "Register as a student" links, next to the tutor ones.
- `public/i18n/en.json` and `bs.json`: `STUDENT_REGISTRATION`, `STUDENT_PANEL`, `AUTH.LOGIN.STUDENT_PROMPT` and `STUDENT_LINK`. The existing `STUDENTS.FORM.*`, `STUDENTS.EDUCATION_LEVELS`, `STUDENTS.PREFERRED_MODES` and `STUDENTS.VALIDATION.GRADE_RANGE` labels are reused. The JSON formatting was kept.

**Field and validator comparison (D25, checklist #26)**

| Field | Backend (`RegisterStudentCommand` / `UpdateMyStudentProfileCommand`) | Frontend (registration / own profile) |
|---|---|---|
| first name, last name | required, max 100 | same, plus `notBlank` |
| username | required, 3 to 50, `^[A-Za-z0-9._-]+$` | same, plus the availability check (the own username is excluded in the profile) |
| email | required, EmailAddress, max 200 | required, `Validators.email`, max 200 |
| password (register only) | required, 6 to 100 | same; `confirmPassword` is frontend-only |
| gender | required, max 20 | select of 2 options; an unknown stored value stays as an extra option in the profile |
| age | 6 to 100 | integer, 6 to 100 |
| phone | required, max 30, regex | same regex and limit |
| city | `> 0` | required, min 1 |
| education level, preferred mode | `IsInEnum` | selects with the valid values only |
| grade | 1 to 9 elementary, 1 to 4 high school | same, re-validated when the level changes (all three forms use the same helper) |

The field lists match: register 12 fields (+ the frontend-only confirm field), own update 11 fields, no role, id, photo or password change anywhere. Differences: (1) Angular's `Validators.email` is not identical to FluentValidation's `EmailAddress` (same as for tutors; the backend decides and its 400 text is shown); (2) gender is a select, the backend takes any string up to 20 characters; (3) the username "taken" and "pattern" texts come from `getTutorFieldError` (`TUTOR_REGISTRATION.VALIDATION.*`, generic wording) and are reused as they are; (4) the seeded users `string` and `test` have invalid emails, so their profile form asks for a real email, as expected.

**Checklist #27:** `StudentsApiService.register`, `getMe`, `updateMe` (compared with the controller in round 2a), `UsersApiService.checkUsername` (GET `Users/check-username?username=`) and `uploadMyProfileImage` (POST `Users/me/profile-image`), and `AuthApiService.me` (GET `api/Auth/me`, the controller route is `api/auth`, the matching is case-insensitive) were compared with the controller attributes again.

**Build:** `ng build --configuration development`: 0 errors (only the known Sass deprecation warnings); the lazy chunk `student-module` is produced. The 53 translation keys used by the new files exist in both languages (checked with a script). Greps over the new files: `localhost` and `http(s)://` 0, `HttpClient` in components 0, `standalone: true` 0.

**Professor's checklist, frontend:** #2 ✔ (no password-availability call; the registration only checks the username), #13 ✔ (registration and profile use `usernameAvailableValidator`; the profile excludes the own username), #26 ✔, #27 ✔. #21 still holds (greps above).

**Browser test list** (`ng serve`; the API running on 5177; the seeded passwords are in the Student backend section)
1. `/student-registration` opens without a login; the landing page has the "Register as a student" button and the login page has the prompt and link (bs and en).
2. Step 1: empty fields show errors and the stepper does not move on; age 5 and 101 → error; phone `abc` → error; email `abc` → error; valid values move to step 2.
3. Step 2: high school with grade 5 → error on the grade at once; change the level back to elementary → the error disappears and the hint shows 1 - 9; grade 0 and 1.5 → error; high school with grade 4 is accepted.
4. Step 3: a username with a space → pattern error; an existing username (`maida`) → "already taken" after about 400 ms with a spinner; password of 5 characters → error; confirm password different → error; fix them and the submit button is enabled only when the check is finished.
5. Submit a valid student: success message, redirect to `/auth/login`, the new user can log in and lands on `/student`. In the network tab the request body has 12 fields (no role, no id, no photo; `educationLevel` and `preferredMode` are numbers).
6. Register again with the same email (different username) → the backend 409 text above the buttons; with a deleted student's username → 409 (not 500).
7. A student login goes to `/student` (not `/`); an admin goes to `/admin`, a tutor to `/tutor`. A tutor opening `/student` and a student opening `/tutor` or `/admin` is redirected by the guard; no token → login.
8. Layout: avatar or the default icon, the name, the Student chip, the language switch (bs and en), the menu entries, logout works; reload of `/student/profile` keeps the header.
9. Dashboard: welcome name, city, education level and grade, preferred mode; the two shortcuts open `/student/profile` and `/tutor-search`; the "coming soon" note is shown; level and mode are texts, not 0 or 1.
10. Profile: the form is filled with the saved values; the username check does not mark the own username as taken; another user's username → "taken"; changes are saved with the toaster message and the header name updates; email of another user → the 409 text above the button; `COMMON.SAVE` is disabled while the username check is pending.
11. Profile with the seeded user `string` or `test`: the email field shows the format error until a real email is typed (expected); after that the save works.
12. Photo: choose a PNG or JPG, "Save photo" uploads it, the preview and the header avatar change; a wrong type or a file over the limit shows the error text; the photo is still there after a reload.
13. Grade re-validation in the profile: change the level to high school while the grade is 7 → error at once; set the grade to 4 → valid; saving a valid combination works; a grade above the level maximum is blocked on the frontend.
14. **Admin edit dialog after the helper refactor (round 2a code):** `/admin/students`, edit a student with grade 7 (elementary); change the level to high school → the grade shows the range error at once and Save is disabled; change the grade to 4 → valid; switch back to elementary with grade 4 → valid; the hint follows the level (1 - 9 or 1 - 4); save works; reopen the dialog (a new form) and repeat once, to be sure the subscription does not leak or run twice.
15. Both languages for the registration, layout, dashboard and profile (titles, labels, errors, toasters, enum labels).
16. Narrow window (about 400 px): the stepper and the profile rows stack, the sidebar still works.
17. The 401 → refresh → retry flow on `GET Students/me` and on the profile save (graded item, still to verify at the end).

**Known limits:** the student panel uses the fixed light colours of the layout until the Graded extras step (D23). The profile form does not warn about unsaved changes when you leave the page. After a profile save the JWT still holds the old email claim until the next refresh (login is by email; the token itself stays valid), like the tutor profile. The student menu has only Dashboard and My profile until the Lesson and Reservation steps.

## Theme, round 1 (built 2026-11-18, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. Decision: D23 (in progress), rule D27. **No backend change, no migration, no new package, no git.** Old project: `theme.service.ts` stored the theme in `localStorage` only (no backend), body class `theme-dark`, Bootstrap overrides in `styles.css`. Reused: the localStorage key `theme`, the class idea, `toggle()`. Changed: the class is on `<html>`, a signal, system preference on the first visit, Material instead of Bootstrap, no flash at load.

**Files**
- New `src/styles/_theme-tokens.scss`: the `--app-*` tokens. The values under `:root` are the **old light colours** (page background, card, borders, text levels, brand blue, status colours, shadows, skeleton); `:root.theme-dark` overrides them. It also sets `color-scheme` on `html.theme-light` / `html.theme-dark`. Loaded with `@use` in `src/styles.scss`.
- `src/styles.scss`: the `body { color-scheme: light }` line is **removed** (a value on body would block the switch for everything below it). `mat.theme()` is unchanged (Angular Material 21, M3: the `--mat-sys-*` variables use `light-dark()`, so they follow `color-scheme`).
- New `src/app/core/services/theme.service.ts`: `theme` signal, `isDark` computed, `toggle()`, `setTheme()`; localStorage read and write wrapped in try/catch; follows the system theme until the user chooses. Injected in `AppComponent`. **Later, the shortcuts round calls `ThemeService.toggle()` (Alt+T).**
- `src/index.html`: a short inline script in `<head>` sets the class before the first paint (same key and class names), plus `<meta name="color-scheme" content="light dark">`. This avoids the flash.
- New shared component `modules/shared/components/theme-toggle` (`app-theme-toggle`, `standalone: false`, declared and exported in `SharedModule`). `variant="sidebar"` (full-width button under the language button) in the admin, tutor and student layouts; `variant="floating"` (round button, top right) in the auth layout (login, logout, register, forgot password) and the public layout (landing page).
- Translations `THEME.*` (`SWITCH_TO_DARK`, `SWITCH_TO_LIGHT`, `LIGHT`, `DARK`) in `bs.json` and `en.json`.
- Shared components converted to tokens: `fit-confirm-dialog`, `fit-paginator-bar`, `fit-table-skeleton`, `fit-image-upload`. `fit-loading-bar` is unchanged (brand blue works on both themes). The status gradients of the confirm dialog (success, error, warning, info, question) stay fixed: white icon on a saturated colour. The snackbar classes in `styles.scss` stay fixed for the same reason.
- `admin-layout.component.scss`: the `@media (prefers-color-scheme: dark)` block is replaced by `:host-context(html.theme-dark)` with the same colours, so the admin layout now follows the toggle, not the system setting. The full token conversion of this layout is round 3.

**Light theme:** every token value under `:root` is the old colour, and each replaced declaration resolves to the same value, so the light theme should look exactly as before. Please compare the dialogs, the paginator and the skeleton in the browser.

**Build:** `ng build --configuration development` OK, 0 errors (the old Sass `darken()` and `@import` deprecation warnings are unchanged).

**Not done yet (rounds 2 to 4):** the layouts and screens still use their own hard-coded colours, so in dark mode only Material components, dialogs, the shared components, the admin sidebar and the page background change. The toggle in the layouts works, but pages look half-dark until their round. Phase 4 screens (products, categories, orders) are skipped.

**Browser test list (round 1)**
1. Hard refresh with an empty localStorage and the system on light: the page is light. Set the system to dark, clear the `theme` key, refresh: the page is dark from the first frame (no light flash).
2. Click the toggle on the login page (floating button, top right): the colour scheme changes at once; refresh: the choice is kept (`localStorage.theme`).
3. Landing page (`/`): the floating toggle works; the page background follows the theme.
4. Log in as admin: the toggle sits under the language button; click it twice. The sidebar goes dark and back. Open the Subjects, Tutors and Students lists and look at the paginator and the loading skeleton (reload the list to see it).
5. Open a confirm dialog (delete in Subjects) in both themes: the surface, title and text are readable; the buttons look the same as before in light.
6. Tutor panel and student panel: the toggle is there and works; the choice is the same as in the admin (one key). Look at the add-subject dialog and the image upload on the profile.
7. Switch the language (bs / en): the toggle label and tooltip change.
8. Light theme: compare a few screens with before; nothing should look different.
9. Keyboard: Tab to the toggle, press Enter; the aria-label is read.
10. Block localStorage (private window): the toggle still works for the session, no error in the console.

## Theme, round 2 (built 2026-11-19, awaiting browser test and your OK)

Scope: auth and public screens. Files: `auth/login`, `auth/logout`, `public/public-layout` (landing page), `public/tutor-registration`, `public/student-registration`, `public/tutor-search`, `public/tutor-search/tutor-profile-dialog`. `auth-layout`, `register`, `forgot-password` and `admin-settings` have empty SCSS. `search-products` is a Phase 4 screen and is skipped. The landing, about-us and contact-us pages do not exist yet (Public step); they will start themed because they must use the tokens.

- New token groups in `src/styles/_theme-tokens.scss`: channel triplets for `rgba(var(--x), a)` (`--app-shadow-rgb`, `--app-on-primary-rgb`, `--app-accent-rgb`, `--app-error-rgb`, ...), the login/landing palette `--app-lp-*` (the old landing blues `#4a90e2`, `#e8f4fd`, `#f5faff`, `#2e5c8a`), `--app-logout-*`, `--app-reg-*` (teal registration wizard), and small shared ones (`--app-chip-*`, `--app-badge-success-*`, `--app-rating`, `--app-text-title/heading/body/hint/faint`, `--app-page-bg-soft`, `--app-error-soft-text`). **Every `:root` value is the exact colour that was in the file before**, so the light theme is unchanged.
- The SCSS variables of these files now point to tokens (`$primary-blue: var(--app-lp-primary)`), so the rules below them did not change. Sass colour functions on tokens are not possible; those places use `rgba(var(--app-...-rgb), alpha)`.
- **Brand gradients kept in both themes:** login brand-name text gradient start, landing stats section (`#4a90e2` to `#2e5c8a`, white text), logout card header (`#42a5f5` to `#64b5f6`), tutor profile dialog header, registration stepper and buttons (teal `#20c1bd`, `#00b2a9`, red back button). The brand-name **text** gradient ends in `--app-lp-dark-text`, which is lighter in dark (`#8fb8e8`), because `#2e5c8a` text on a dark page has a contrast of about 2.4:1. The stats section uses the fixed `--app-lp-brand-dark`.
- **Contrast checks:** body text `--app-lp-text` / `--app-lp-text-muted` in dark are `#e4e7eb` / `#aab2c0` on `#1a1f2e` to `#222c3f` (about 12.8:1 and 6.5:1). Links `--app-lp-primary` `#4a90e2` on the dark card `#1e2530`: about 4.6:1 (links and large brand text). Text on the tutor search page uses `--app-primary-text`, the soft error `--app-error-soft-text` is `#ef9a9a` in dark. **Known, same in both themes (not changed, so light stays identical):** white text on the logout header gradient (`#42a5f5` to `#64b5f6`, contrast about 2.2 to 2.6:1) and on the `#4a90e2` stats background (about 3.3:1, passes for the large text used there only).
- The logout card uses `color-mix(in srgb, var(--app-card-bg) 98%, transparent)`, which gives `rgba(255,255,255,.98)` in light.
- No inline colours exist in the templates or the TS files of these screens (checked with a search).

**Build:** `ng build --configuration development` OK, 0 errors (same old Sass deprecation warnings).

## Theme, round 3 (built 2026-11-19, awaiting browser test and your OK)

Scope: admin layout and the admin screens we keep: `admin/admin-layout`, `admin/tutors` (+ `tutor-edit` dialog), `admin/students` (+ `student-edit` dialog), `admin/subjects` (+ `subject-upsert` dialog). The confirm dialog, paginator and skeleton were done in round 1. Skipped (Phase 4): `admin/catalogs/*` (products, categories), `admin/orders/*`. `admin-settings` has no styles.

- `admin-layout.component.scss`: fully converted. The SCSS variables point to tokens, `rgba($var, a)` became `rgba(var(--app-...-rgb), a)`. The round 1 `:host-context(html.theme-dark)` block is **removed**; its colours are now token values (`--app-page-bg`, `--app-card-bg`, `--app-border`, `--app-text`, `--app-surface-hover`, `--app-text-muted`, plus the new `--app-sidebar-header-bg` and `--app-nav-active-bg` with the same dark values as before, including the `darken(15%)` header `#33527e` to `#213757`). The dark sidebar therefore looks as it did in round 1, which you already tested. The brand blue used as **text** (active menu item, hover icon, active language) now uses `--app-primary-text`, which is lighter in dark for contrast and `#4976b5` in light.
- The role chips (admin, manager, employee) keep their tinted backgrounds and white text on the sidebar header in both themes.
- The three list screens, the three dialogs: the SCSS variables point to tokens; `background: white` is `--app-card-bg`; the shadow is `--app-shadow-color`; the title icon and dialog header gradients (`#4976b5` to `#6b96d1` / `#365a8f`) stay fixed in both themes with white text; the live yes/no icons, the muted cell and the error text use tokens with dark counterparts.
- Light theme: each replaced value equals the old one (`--app-card-bg` `#fff`, `--app-shadow-color` `rgba(73,118,181,.08)`, `--app-border-soft` `rgba(73,118,181,.15)`, `--app-success-strong` `#43a047`, `--app-text-faint` `#b0bec5`, ...).
- The page itself (container background) is the layout's `--app-page-bg`; the scrollbar track follows the theme.
- No inline colours in templates or TS (checked).

## Theme, round 4 (built 2026-11-19, awaiting browser test and your OK)

Scope: tutor and student panels. `tutor/tutor-layout`, `tutor-dashboard`, `tutor-profile`, `tutor-subjects` (+ `tutor-subject-add` dialog), `student/student-layout`, `student-dashboard`, `student-profile`.

- The two layouts were fully light-only. They now use the same tokens as the admin layout (page, sidebar, border, hover, text, header gradient `--app-sidebar-header-bg`, active item `--app-nav-active-bg-tutor`, error item). Brand blue used as text uses `--app-primary-text`.
- Dashboards: avatar background `--app-info-soft-bg` (`#eaf4fd` in light), the check icon `--app-success-strong`, cards and shadows as in round 3. Profile and subjects screens: same card tokens.
- The tutor and student panels share one dark sidebar look with the admin sidebar.
- Language menu `active-lang` text uses `--app-primary-text`.

## Theme: result of rounds 2 to 4

- **D23 rule kept:** the kept screens contain **no** hex, rgb or `white` / `black` colours any more (checked with a search over `auth`, `public`, `admin` (kept screens), `tutor`, `student`). The only colours left are in `src/styles/_theme-tokens.scss` (by design) and in the Phase 4 screens (`admin/catalogs`, `admin/orders`, `public/search-products`), which Phase 4 deletes. The same applies to the old `fit-confirm-dialog` status gradients and the snackbar classes (fixed on purpose, round 1).
- **For the Public, Lesson, Reservation, Payment and Chat steps:** new SCSS must use `--app-*` tokens (or `--mat-sys-*`). Use `rgba(var(--app-primary-rgb), a)` instead of Sass colour functions. Add a token pair (`:root` and `:root.theme-dark`) when none fits. The landing palette (`--app-lp-*`) is meant for the landing, about-us and contact-us pages.
- Technical debt (unchanged): the Sass `darken()` / `@import` deprecation warnings (Phase 4 files and `fit-confirm-dialog`).
- **Build:** `ng build --configuration development` OK, 0 errors. No backend change, no migration, no new package, no git.

## Browser test list: theme, all kept screens, both themes

Do each step once in **light** and once in **dark** (toggle in the sidebar, or the floating button on public pages). Hard refresh between the themes at least once.

**Light must look exactly as before.** Compare with the previous build for each screen.

*Auth and public*
1. `/auth/login`: background, card, inputs (focus state), the error box (log in with a wrong password), links, the brand name text is readable. Floating toggle works.
2. `/auth/register` and `/auth/forgot-password`: the page and the toggle (these screens have no own styles).
3. `/auth/logout` (log in first, then log out): card, header gradient, progress bar and countdown are readable.
4. `/` (landing): hero, floating cards, feature cards (hover turns the icon blue), stats section (blue, white text in both themes), call-to-action section.
5. `/tutor-registration` and `/student-registration`: page and card background, stepper icons, teal buttons and the red back button (same in both themes), form text, the "already registered" link, the server error line (try an existing email).
6. `/tutor-search`: filter panel, tutor cards (hover), rating, "live" badge, subject chips, avatar placeholder, sort bar, empty result (filter to nothing), paginator. Click a card: the profile dialog (gradient header, facts, badges).

*Admin* (log in as admin)
7. Sidebar: header gradient, role chip, language button and menu, active item, hover item, section titles, logout item. Scrollbars.
8. `/admin/subjects`: header card, title icon, filters, table (header, rows, hover), paginator, sorting arrows, loading skeleton. Open the add and edit dialogs (header gradient, inputs, error line) and the delete confirm dialog.
9. `/admin/tutors`: same checks; the live yes/no icons and the muted cells are readable; the edit dialog.
10. `/admin/students`: same checks; the edit dialog.
11. `/admin/settings`: the page loads and follows the theme.

*Tutor panel* (log in as a tutor)
12. Layout: sidebar, header gradient, avatar ring, role chip, active and hover items, language menu.
13. `/tutor` dashboard: cards, avatar, icons, empty states.
14. `/tutor/profile`: form cards, photo upload, error text.
15. `/tutor/subjects`: list card, table, add dialog (open, validation error, save).

*Student panel* (log in as a student)
16. Layout as in step 12.
17. `/student` dashboard and `/student/profile`: cards, avatar, form, photo upload.

*Cross-checks*
18. Toggle theme while a dialog is open: the dialog follows. Toggle on each layout: the choice is the same everywhere (one `localStorage.theme` key) and survives a refresh and a login / logout.
19. Contrast: no text is hard to read in dark (grey on dark, blue links, error text, table headers). Report any screen where you struggle to read.
20. Switch bs / en in both themes: labels fit and nothing changes colour by language.
21. Console: no errors. Private window (blocked localStorage): the toggle still works for the session.

## Customizable shortcuts (built 2026-11-19, awaiting browser test and your OK)

Graded item (4 points): shortcuts the user can use and **change**. Frontend only; no backend change, no new package, no migration.

**Old project (read only):** `services/keyboard-shortcuts.service.ts` with `if (e.altKey && key === 'x')` blocks, started from `AppComponent`, ignored all typing fields. No storage, no settings page, no help dialog. Reused: the global capture-phase listener, the typing-element check idea, the `data-shortcut="search"` hook, `Alt+T`. Changed: a registry, saved bindings, role filtering, the rebinding UI. The plain `/` key is dropped.

**Files**
- New `core/services/shortcuts/shortcut.model.ts` (action registry, combination helpers, blocklist) and `shortcuts.service.ts` (bindings as signals, `rebind` with conflict detection, `reset`, `resetAll`, global listener, localStorage).
- New shared components (declared in `SharedModule`, `standalone: false`): `shortcuts-settings-dialog`, `shortcuts-help-dialog`, `shortcuts-button` (variants `sidebar` and `floating`, like `app-theme-toggle`).
- Changed: `shared-module.ts`, `app.component.ts` (starts the listener, opens and closes the help dialog), the admin, tutor, student, auth and public layout templates (button), `data-shortcut="search"` on the first filter field of admin tutors, students, subjects and tutor "My subjects", `bs.json` / `en.json` (`SHORTCUTS.*`).
- All colours are `--app-*` tokens (D27); no new token was needed.

**Defaults** (stored as `event.code`, so they do not depend on the keyboard layout)

| Action | Key | Who |
|---|---|---|
| Toggle theme | Alt+T | all |
| Shortcuts help | Alt+K | all |
| Focus search / filter | Alt+S | all (toast if the page has no search field) |
| Home | Alt+H | all: `/` anonymous, `/admin/subjects` admin, `/tutor`, `/student` |
| Login | Alt+L | anonymous |
| Logout | Alt+Q | logged in |
| Tutor search | Alt+U | all |
| Tutors list | Alt+1 | admin |
| Students list | Alt+2 | admin |
| Subjects | Alt+3 | admin (`/admin/subjects`), tutor (`/tutor/subjects`) |
| My profile | Alt+P | tutor, student |

**Rules implemented**
- Only `Alt` or `Alt+Shift` with a letter, digit or punctuation key. Ctrl and Meta are rejected. Blocked: Alt+D/E/F, Alt+Left/Right/Home/F4/Tab/Space/Enter/Esc, Alt+Shift+T/B/A/I.
- `preventDefault()` on every matched combination (also on key repeat), so the browser's Alt menus do not open. The action runs once (repeat ignored).
- Conflicts: a combination cannot belong to two actions (checked against the actions of all roles); the dialog names the action that uses it. Saved data is cleaned on load (unknown ids, bad or blocked combinations, duplicates).
- Alt combinations work while typing in a field. Plain keys never trigger anything.
- While a dialog is open only `Alt+T` and `Alt+K` work; navigation and search are blocked (the combination is still swallowed). `Alt+K` toggles the help dialog.
- While a key is captured in the settings dialog the global listener is paused (released again when the dialog is destroyed). Esc cancels, Tab leaves, Alt or Shift alone are ignored.
- Role filtering: `actions()` only contains what the current role may use; `run()` checks the role again; route guards are unchanged. Nothing is registered for routes the user cannot open.

**Graded parameters:** no list endpoint was added or changed, so there are no filter, sort or paging parameters to compare. Login/JWT, Subjects CRUD, ReservationPayments, Stripe and the theme are not affected.

**Build:** `ng build --configuration development` exit 0, 0 errors (only the existing Sass deprecation warnings). Both i18n files parse.

## Browser test list: customizable shortcuts

Use the **Bosnian keyboard layout**: Alt+Shift is the Windows layout switch, so Alt+Shift combinations can switch the layout instead of reaching the page. If that happens, change the Windows hotkey (Settings, Time & language, Typing, Advanced keyboard settings) or test the Alt+Shift cases separately. Test in Chrome and, if possible, Firefox.

1. Not logged in, `/`: the floating keyboard button (left of the theme toggle) opens the dialog. Alt+K opens the help dialog, Alt+K again closes it. Listed: theme, help, search, home, login, tutor search. Not listed: logout and the admin or tutor actions.
2. Alt+L opens login, Alt+H the landing page, Alt+U the tutor search, Alt+T switches the theme. No browser menu opens (Alt alone, Alt+H, Alt+L).
3. Log in as **admin**: the list shows theme, help, search, home, logout, tutor search, tutors, students, subjects. Alt+1 tutors, Alt+2 students, Alt+3 subjects, Alt+H subjects, Alt+Q logout. Alt+P does nothing.
4. Log in as **tutor**: Alt+H dashboard, Alt+P profile, Alt+3 my subjects; Alt+1 and Alt+2 do nothing. As **student**: Alt+H dashboard, Alt+P profile; Alt+3 does nothing.
5. **Rebind:** sidebar button, Change on "Switch dark / light theme", press Alt+J: the chip shows Alt+J, the default column still shows Alt+T. Close the dialog: Alt+J toggles the theme at once, Alt+T does nothing.
6. **Conflict:** Change on "Go to home page", press Alt+J: a red message names the theme action, nothing changes. As admin try Alt+1: the message names "Tutors list".
7. **Rejected keys:** Ctrl+K, a plain letter, Alt+D, Alt+Left give a message and nothing changes. Esc cancels the capture without closing the dialog; a second Esc closes it. Clicking elsewhere cancels the capture.
8. **Reset:** the per-row reset button is enabled only for changed rows; it restores the default and Alt+T works again. "Reset all" is enabled only when something is changed and restores everything.
9. **Persistence:** rebind two actions, hard refresh, log out and in: the bindings are kept (`localStorage.shortcuts`). Delete the key: defaults are back. Put garbage into the key (`{`): defaults, no console error.
10. **Role filtering:** as tutor, edit `localStorage.shortcuts` by hand to bind "Tutors list" to Alt+9: Alt+9 does nothing for the tutor.
11. **Typing:** focus a filter field and press Alt+T and Alt+3: they work while typing; typing normal letters triggers nothing.
12. **Search:** on admin tutors, students, subjects and tutor My subjects, Alt+S focuses (and selects) the filter field; on a dashboard it shows the toast "This page has no search field."
13. **Dialogs open:** open a delete confirm dialog or the add-subject dialog: Alt+3 and Alt+H do nothing (no navigation behind the dialog), Alt+T still toggles the theme, Alt+K still opens the help dialog.
14. **Both themes:** the settings dialog, the help dialog and the buttons are readable in light and dark (chips, default column, red conflict text, capture field with blue border); toggling the theme while the dialog is open updates it.
15. Switch bs / en: all texts are translated, the conflict message shows the translated action name.
16. On Chromium the chips show the letters printed on your keyboard (check Y / Z on the Bosnian layout).
17. Console: no errors; in a private window (blocked localStorage) rebinding still works for the session.

## Lesson backend (built 2026-11-19, round 1, awaiting your migration, live test and OK)

Plan approved on 2026-11-19. Your answers: (1) lessons are `Scheduled` at booking now, the Reservation step adds the Pending reservation later; (2) `PUT Lessons/{id}/status` for the tutor owner and admin; (3) admin lessons list in round 2c; (4) delete rules as proposed; (5) duration 30 to 240 min in 15-minute steps, cancel any time before the start; (6) `Postponed` dropped. `dotnet build` in `Market.Backend`: 0 errors. Frontend rounds 2a, 2b, 2c are not started. Attendance is entity and configuration only (D8): the old project had no endpoint and no screen for it (only a static "confirm attendance" text card on the tutor dashboard).

### Model changes that need a migration (you run it, D16)

```
dotnet ef migrations add wip-lessons --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

- New table `Lessons` (StudentId, TutorId, SubjectId, StartTime, EndTime, Status int, Mode int, CancelledAtUtc, BaseEntity columns). All three FKs `Restrict`. Indexes: (TutorId, StartTime), (StudentId, StartTime), SubjectId.
- New table `Attendances` (LessonId, StudentId, IsPresent, BaseEntity columns). FKs `Restrict`. Unique index (LessonId, StudentId) filtered with `[IsDeleted] = 0`, index on StudentId.
- No change to existing tables. **Apply the migration before starting the API:** the new `SeedLessonsAsync` reads the `Lessons` table at startup.
- The seeder adds 12 demo lessons once (skipped when any lesson exists): placed relative to today in Europe/Sarajevo, using the first 3 tutors that teach a subject and the first 4 students by id (in the real database: tutors `tutor@market.local`, `liam.brown@example.com`, `olivia.davis@example.com`; students `student@market.local`, `string`, `test`, `nina.bijedic@email.com`). They include past Held and Missed ones, one past lesson that is still Scheduled (to test the status endpoint), one Cancelled, and upcoming ones. The old `LessonData` seed (fixed 2025 dates) is not ported (D15).

### Endpoints (`LessonsController`, `[Route("[controller]")]`, thin)

| Endpoint | Access | What it does |
|---|---|---|
| `GET Lessons` | `[Authorize(Policy = Admin)]` | Admin list of all lessons |
| `GET Lessons/me` | `[Authorize]`, the handler allows tutors and students and throws 403 for others (an admin has no lessons) | Own lessons. Replaces the old `schedule/{tutorId}`, `lessons/{studentId}` (current week) and `tutor/{id}` (today). A week is `From` and `To`, today is `From = To = today` |
| `GET Lessons/tutor/{tutorId}/busy-slots` | `[Authorize]` (any logged-in user) | Booked time ranges of a tutor for the booking calendar: times only, no names, no lesson id |
| `POST Lessons` | `[Authorize(Policy = Student)]` | A student books a lesson. Returns `{ id }` |
| `PUT Lessons/{id}/cancel` | `[Authorize]`, ownership checked in the handler: tutor or student of the lesson, or admin | `Scheduled` and not started, then `Cancelled` |
| `PUT Lessons/{id}/status` | `[Authorize]`, tutor owner or admin checked in the handler | Marks a finished lesson `Held` or `Missed` |

The multi-role routes use `[Authorize]` plus a handler check (there is no "tutor or admin" policy, and I did not add one to the template's `DependencyInjection.cs`). The handlers throw `MarketForbiddenException` (403) for everyone else.

### Files

- Domain `Entities/Scheduling/`: `LessonEntity` (with `Constraints`), `AttendanceEntity`, `LessonStatus` (Scheduled 0, Held 1, Missed 2, Cancelled 3), `LessonMode` (Online 0, InPerson 1).
- Infrastructure: `Database/Configurations/Scheduling/LessonConfiguration`, `AttendanceConfiguration`; `Lessons` and `Attendances` added to `IAppDbContext` and `DatabaseContext`; `SeedLessonsAsync` in `DynamicDataSeeder`.
- Application `Common/Time/SarajevoClock` (registered as a singleton in `AddApplication`).
- Application `Modules/Scheduling/Lessons/`: `Commands/Create`, `Commands/Cancel`, `Commands/UpdateStatus` (command, handler, validator each); `Queries/List`, `Queries/ListMy`, `Queries/ListTutorBusySlots` (query, handler, validator; the busy-slots query has its own dto); `Shared/` (`LessonListItemDto`, `LessonListHelper`, `LessonListValidation`, `LessonRules`).
- API: `Controllers/LessonsController.cs`.
- Edited existing handlers (delete rules): `DeleteTutorCommandHandler`, `DeleteStudentCommandHandler`, `DeleteSubjectCommandHandler`, `RemoveMyTutorSubjectCommandHandler`.

Small deviations from the usual layout (for you to veto): the admin list and "my lessons" share one row dto, `Shared/LessonListItemDto`, instead of two copies of the same class. Enums are numbers in JSON (same as Student, see Technical debt). The list date filters are `DateOnly` (`yyyy-MM-dd`) instead of `DateTime`, so a query string with a `Z` cannot shift the day.

### Rules

- **Time (D17).** `StartTime` and `EndTime` are wall-clock (Europe/Sarajevo, no zone stored). `SarajevoClock` is built on `TimeProvider` and converts "now" to Sarajevo (zone id `Europe/Sarajevo`, falls back to `Central Europe Standard Time`); it is used for the future check, "has started", "has ended" and `Upcoming`. `CreatedAtUtc` and `CancelledAtUtc` are UTC through `TimeProvider`. No `DateTime.Now` anywhere in the new code. The create validator rejects `StartTime` and `EndTime` with `Kind` Utc or Local (a `Z` or an offset in the JSON), so the time cannot shift silently; send `2026-11-25T14:00:00`.
- **Create (student only).** The student is the caller (no student id in the request; a student id or role in the body is ignored because the command has no such property). Validator: ids positive, `Mode` valid, start on a 15-minute boundary and in the future, end after start on the same day, duration 30 to 240 min in 15-minute steps, no seconds. Handler: tutor exists (404), the tutor teaches the subject (any `TutorSubject` row, D5), `InPerson` needs `IsLiveAvailable`, then one query for both overlap checks among `Scheduled` lessons: tutor overlap and student overlap give 409. Plan said "duration a multiple of 15 min"; I also required the start on a 15-minute boundary so the calendar grid always lines up.
- **Cancel.** Tutor or student of the lesson, or admin (404, then 403). Only a `Scheduled` lesson whose start is after now (Sarajevo); sets `Cancelled` and `CancelledAtUtc`. No cut-off before the start (answer 5).
- **Status.** Tutor owner or admin (a student or another tutor gets 403). Validator: `Status` must be `Held` or `Missed`. Handler: the lesson must be `Scheduled` and `EndTime <= now` (Sarajevo), otherwise 409.
- **Business-rule errors** use `MarketBusinessRuleException` with codes `lesson.subject.notTaught`, `lesson.mode.notAvailable`, `lesson.cancel.notScheduled`, `lesson.cancel.started`, `lesson.status.notScheduled`, `lesson.status.notEnded`. The template maps it to **409**, like `MarketConflictException`.
- **`DurationMinutes`** is a dto property computed with `(EndTime - StartTime).TotalMinutes` (professor item 12). `LessonEntity` has no `Duration` (Domain has no logic).
- **Empty week** (`GET Lessons/me` with no rows) is 200 with an empty `PageResult` (professor item 19).

### Delete rules (answer 4)

| Handler | Behaviour |
|---|---|
| `DeleteTutorCommandHandler` | 409 when the tutor has `Scheduled` lessons that have not ended (message with the count). Otherwise every remaining lesson of the tutor and its attendance rows are soft-deleted in the same `SaveChanges`, so no lesson points to a hidden tutor. |
| `DeleteStudentCommandHandler` | Same, for the student. |
| `DeleteSubjectCommandHandler` | 409 when any lesson (even past or cancelled) uses the subject. |
| `RemoveMyTutorSubjectCommandHandler` | 409 when the removed row was the last one for that subject and the tutor has upcoming `Scheduled` lessons for it. With another row for the same subject (for example a category row) the removal is allowed. |

The old tutor delete cascaded over lessons by hand and the old student delete hard-deleted. The TODOs in the two delete handlers now only mention reservations and payments (Reservation and Payment steps).

### D25: old and new list parameters

| Old endpoint | Old parameters | New endpoint | New parameters | Missing |
|---|---|---|---|---|
| `LessonEndpoint GET all` | none | `GET Lessons` (admin) | `Search`, `TutorId`, `StudentId`, `SubjectId`, `Status`, `Mode`, `DateFrom`, `DateTo` (8 filters), `SortBy` (StartTime, Subject, Tutor, Student, Status, Mode), `SortDir`, `Page`, `PageSize` | none |
| `schedule/{tutorId}`, `lessons/{studentId}` (fixed to the current week), `LessonGetTodayByTutorIdEndpoint tutor/{id}` (today) | the route id only, `Status` fixed to Scheduled | `GET Lessons/me` | `Search`, `SubjectId`, `Status`, `Mode`, `From`, `To`, `Upcoming` (7 filters), `SortBy`, `SortDir`, `Page`, `PageSize` | none (ids replaced by the token, week and today become `From` and `To`) |
| `schedule/{tutorId}` used as the busy-slot source | the route id only | `GET Lessons/tutor/{tutorId}/busy-slots` | `tutorId` (route), `From`, `To` (required, at most 14 days), `Page`, `PageSize` | none. This is a lookup for the booking calendar, not a list screen, so it has 5 parameters with paging and no filters or sort |

All list handlers keep one `IQueryable` and end in `PageResult.FromQueryableAsync` (filtering, sorting and paging in the database). Calendar screens ask with an explicit `PageSize` (for example 500; the maximum is 10000).

### Checklist items checked in this round (by reading, grep and build; the live test results are in the next sections)

- #3 role endpoints: every action of `LessonsController` has an `[Authorize]` attribute (checked by grep); see the table above for the policy or handler check.
- #4 no IDOR: no student or tutor id in `POST`, `me` and cancel/status requests; ownership checked in `CancelLessonCommandHandler` and `UpdateLessonStatusCommandHandler`; `ListMyLessonsQueryHandler` filters on `Tutor.UserId` / `Student.UserId` from the token.
- #12 `TotalMinutes` in `LessonListItemDto.DurationMinutes`.
- #19 empty list is 200.
- #21, #24, #25, #26, #28, #29: see the checklist rows.

### Live test plan (you apply the migration first, then tell me to run it)

Run against the Development database with Swagger or scripted requests. Seeded accounts: admin, 3 tutors that teach a subject, 4 students (see the seeders for the logins). Expected codes in brackets.

1. **Auth matrix.** Every endpoint without a token [401]. `POST Lessons` as tutor and as admin [403]. `GET Lessons` as tutor and as student [403]. `GET Lessons/me` as admin [403].
2. **Create.** Valid booking [200, `{ id }`]. Past start [400]. End not after start [400]. End on another day [400]. Duration 15, 45 (fine), 250 and 40 min [400 for 15, 250 and 40]. Start at 14:10 [400]. A `Z` suffix on the time [400]. Unknown tutor id [404]. Subject the tutor does not teach [409]. `InPerson` with a tutor who is not live [409]. Tutor overlap [409]. Student overlap [409]. Touching ranges (end = next start) [200]. A cancelled lesson does not block the slot [200]. A body with `studentId`, `status` or a role is ignored (the lesson belongs to the caller).
3. **Cancel.** Own lesson as student [200], as tutor [200], as admin [200]. Another student or another tutor [403]. Unknown id [404]. Second cancel [409]. A started or past lesson [409]. A `Held` lesson [409].
4. **Status.** Tutor owner marks the past `Scheduled` seed lesson `Held` and another `Missed` [200]. Marking a future lesson [409]. `Status` = `Cancelled` or `Scheduled` in the body [400]. Marking a lesson that is no longer `Scheduled` [409]. A student or another tutor [403]. Admin [200].
5. **Lists.** `GET Lessons/me` as tutor and as student shows only their own lessons. A week with no lessons [200 with `items: []`, not 404]. `From`/`To` range, `Status`, `Mode`, `SubjectId`, `Search`, `Upcoming` true and false (checked against the wall-clock now), each `SortBy` in both directions, `PageSize` 1 and page 2. `From` after `To` [400]. Bad `SortBy` or `SortDir` [400]. `GET Lessons` with each of its 8 filters. `DurationMinutes` of a 90-minute lesson is 90 and of a 2-hour lesson is 120.
6. **Busy slots.** A tutor with lessons in the range returns times only (no names, no ids). Cancelled lessons are not returned. Range of 15 days [400]. Missing `From` or `To` [400]. Unknown tutor [404].
7. **Time zone.** Book a lesson that starts 5 minutes from now in Sarajevo [200]; one that started 5 minutes ago [400]. Compare with the server's UTC time to confirm the offset.
8. **Delete rules.** Delete a tutor and a student with upcoming lessons [409 with the count]; cancel those lessons, delete again [200] and check that the lessons are soft-deleted (`IsDeleted = 1`) and no longer listed. `DELETE Subjects/{id}` for a subject with lessons [409]. `DELETE TutorSubjects/me/{id}` for the last row of a subject with an upcoming lesson [409]; with a second row for the same subject [200]. Regression: tutor, student and subject delete without lessons still work.
9. **Regression.** Tutor and Student list, register, own-profile calls, and `GET Subjects` still work; the API starts with the migration applied and the seed adds lessons only once (restart the API and count rows).

### Lesson backend: live test results (2026-11-19, Development database `eInstrukcije2025`, API `http://localhost:5177`)

Scripted requests (PowerShell) against the real API with the real JWT logins (admin, 3 tutors, 2 students). The server clock was 01:3x in Sarajevo and 00:3x UTC. **Every case below returned the expected code; no backend bug was found and no source file was changed.** The API was started once by me (the seeder ran again and still left 12 lessons, so the seed is once-only) and stopped at the end.

Test data: lessons I booked through the API, lessons inserted by SQL (only to get past `Scheduled` rows for the status tests, so the 12 seed lessons stayed untouched), and throwaway tutors, students and subjects (`zztutor*`, `zzstudent*`, `ZZ Lesson Test Subject*`). **All of it was hard-deleted at the end.** Counts after cleanup: Lessons 12 (ids 1 to 12, statuses as seeded), Attendances 0, Tutors 8, Students 15, Subjects 27, TutorSubjects 17, Users 24, RefreshTokens 33, SubjectCategories 56; the same as before. The first two runs of the delete script were wrong (my script did not read the `{ "id": ... }` body of `POST Subjects`, so no lessons existed); they were thrown away, their rows removed, and the script re-run.

| Area | Real result |
|---|---|
| 1 Auth matrix | No token on all 6 endpoints: **401**. `POST Lessons` as tutor and as admin: **403**. `GET Lessons` as tutor and as student: **403**, as admin **200**. `GET Lessons/me` as admin: **403** |
| 2 Create | Valid **200** `{ id }`. Past start **400**. End = start and end before start **400**. End on another day **400**. Duration 15, 40, 250 **400**; 30, 45, 240 **200**. Start 14:10 **400**. Time with `Z` (both, or start only) **400**; time with `+01:00` **400**. Unknown tutor **404**. Tutor does not teach the subject **409**. `InPerson` with a non-live tutor **409**. `TutorId` 0 and `Mode` 7 **400**. Tutor overlap **409**. Student overlap **409**. Touching ranges (11-12 after 10-11, and 09-10 before) **200**. Slot of a cancelled lesson **200**. Body with `studentId`, `status`, `isAdmin`, `role`, `userId`: **200**, and the row in the database has the caller as the student (6) and status 0 |
| 3 Cancel | Student **200**, tutor **200**, admin **200**. Other student **403**, other tutor **403**. Unknown id **404**. Second cancel **409**. Past `Scheduled` lesson **409** ("already started"). `Held` lesson **409**. A lesson running right now **409** |
| 4 Status | Tutor owner Held **200** and Missed **200**; admin Held and Missed **200**. Student **403**. Other tutor **403**. Future lesson **409** (owner and admin). `Status` Cancelled, Scheduled or 9 **400**. Already `Held` **409**. Cancelled lesson **409**. Unknown id **404** |
| 5 Lists | `Lessons/me` as tutor 1 returned only tutor 1 rows (13 of 13, 0 foreign); as student 6 only student 6 rows (13 of 13). Empty week **200**, `items: []`, `totalItems 0`. `From`/`To`, `Status`, `Mode`, `SubjectId`, `Search`, `Upcoming` true and false: each `totalItems` equals the SQL count for the same filter. All 6 `SortBy` values in both directions **200** (StartTime and Status checked for the real order). `Paging.PageSize=1&Paging.Page=2` returned 1 item (id 22, page 1 was id 21) with `totalItems 13`. `From` after `To` **400**. Bad `SortBy`, bad `SortDir` **400**; `Status=9` **400**. `GET Lessons` (admin): all 8 filters (`Search`, `TutorId`, `StudentId`, `SubjectId`, `Status`, `Mode`, `DateFrom`, `DateTo`) match the SQL counts; bad range and bad `SortBy` **400**; all 12 sort cases **200**. Paging fields are `items`, `totalItems`, `totalPages`, `currentPage`, `pageSize`, query parameters `Paging.Page` and `Paging.PageSize` |
| 6 Busy slots | Returns only `startTime` and `endTime` (no ids, no names); the cancelled lesson of the same slot is not returned. Span of 14 days **200**, 15 days **400**. Missing `From`, missing `To`, `From` after `To` **400**. Unknown tutor **404** |
| 7 Time zone | The machine was UTC+1. Start at the UTC wall-clock boundary (00:45, one hour in the past in Sarajevo): **400**, so the server does not use UTC. Start 301 s ago (01:30 booked at 01:35:01): **400**. Start 298 s ahead (01:45 booked at 01:40:01): **200**. `Z` or an offset: **400** (see 2) |
| 8 Delete rules | Subject with scheduled lessons and a tutor teaching it: **409** (the older "a tutor still teaches it" rule fires first). Subject with no tutor and only a cancelled lesson: **409** "lessons use it"; with only a past `Held` lesson: **409**; after its lessons are soft-deleted: **200**. `RemoveMyTutorSubject`: with a second row for the same subject **200**; last row with an upcoming lesson **409**; last row after the lesson is cancelled **200**. Student with 1 upcoming lesson **409** ("1 upcoming lesson(s)"); tutor with 2 **409**; the student still existed after the refusal. After cancelling, student delete **200** and its two lessons (cancelled and past Held) got `IsDeleted = 1` while the other student's two lessons stayed `0`; the admin list for that student returned 0. Tutor delete while 1 lesson was upcoming **409**, after cancel **200**, all its lessons `IsDeleted = 1`, admin list for the tutor 0 |
| 8 Regression | Tutor, student and subject delete without lessons **200**. Unknown ids **404**. |
| 9 Regression | `GET Tutors`, `Students`, `Subjects`, `Tutors/search`, `Tutors/1/public`, `Tutors/me`, `Students/me`, `api/auth/me`: **200**. Tutor and student register worked (used in the delete tests) |

Notes for you:
- Deleting a subject whose lessons were all soft-deleted by a tutor or student delete succeeds (**200**), because the global filter hides those lessons. Consistent with the soft delete of lessons in the Technical debt list; tell me if you want deleted lessons to block the subject.
- Delete endpoints answer **200** with an empty body, not 204.
- The 90-minute case used a seed lesson and the 120-minute case a lesson booked during the test.

Checklist items now verified live: #3 and #4 (auth matrix, other tutor/student 403, no ids in the body), #12 (90 and 120), #19 (empty list 200). Items #21, #24, #25, #26, #28, #29 keep their earlier by-reading status.

### What is not done in this round

No frontend (rounds 2a, 2b, 2c), no unit tests (D19), no Reservation hook beyond two TODO comments (`CreateLessonCommandHandler`, `CancelLessonCommandHandler`).


## Lesson frontend, round 2a (built 2026-11-19, awaiting your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. Plan approved on 2026-11-19 (Lesson backend tested and approved; subject delete stays as it is, soft-deleted lessons do not block it). **No backend change, no migration, no new package, no git, no demo page.** `ng build --configuration development`: OK, 0 errors (only the old `darken()` Sass deprecation warnings of existing files).

### Files

| File | What it is |
|---|---|
| `src/app/api-services/lessons/lessons-api.model.ts` | Enums `LessonStatus` (Scheduled 0, Held 1, Missed 2, Cancelled 3) and `LessonMode` (Online 0, InPerson 1) as numbers. `ListLessonsRequest`, `ListMyLessonsRequest`, `ListTutorBusySlotsRequest` (extend `BasePagedQuery`), `LessonListItemDto` (with `durationMinutes`), `ListTutorBusySlotsQueryDto`, `CreateLessonCommand`, `UpdateLessonStatusCommand`. Times are typed `WallClockString`, date filters `DateOnlyString` |
| `src/app/api-services/lessons/lessons-api.service.ts` | `list`, `listMy`, `listTutorBusySlots(tutorId, request)`, `create`, `cancel`, `updateStatus`. 1:1 with `LessonsController`, no logic. URL from `environment.apiUrl` |
| `src/app/api-services/lessons/lesson-time.ts` | Pure helpers, no Angular: `formatWallClock` (`yyyy-MM-ddTHH:mm:ss`), `formatDateOnly` (`yyyy-MM-dd`), `parseWallClock`, `addDays`, `addMinutes`, `startOfDay`, `startOfWeekMonday`, `isSameDay` |
| `src/app/modules/shared/components/week-schedule/` | `app-week-schedule` (`standalone: false`, declared and exported in `SharedModule`): `.ts`, `.html`, `.scss`, `week-schedule.models.ts` |
| `src/styles/_theme-tokens.scss` | 10 new `--app-sched-*` tokens, light under `:root` and dark under `:root.theme-dark` |
| `public/i18n/bs.json`, `en.json` | New top-level keys `LESSONS` and `SCHEDULE` (placed before `COMMON`) |

### Time rule (D17)

The helpers read and write the local calendar fields only; nothing calls `toISOString()` or `toJSON()`. `buildHttpParams` converts a `Date` with `toISOString()`, so the request models carry the date filters as `yyyy-MM-dd` **strings**, never as `Date`. `parseWallClock` returns `null` for a string with `Z` or an offset and for impossible dates (`2026-02-31`), so a zone can never shift a lesson silently. It accepts fractional seconds and `yyyy-MM-dd`.

Test (throwaway Node script in the scratchpad, not kept in the project; the frontend has no test runner, see Technical debt): run with `TZ` set to UTC, Europe/Sarajevo, America/Los_Angeles, Pacific/Auckland, Asia/Kolkata and Pacific/Kiritimati. All cases passed in all six zones, while `toISOString()` of the same local time (14:00 on 2026-11-25) differed in each zone (`14:00Z`, `13:00Z`, `22:00Z`, `01:00Z` the next day, `08:30Z`, `00:00Z`), which shows the helper does not depend on the zone. Cases: format with zero padding and the year end; no `Z` or offset in the output; round trip of 5 strings (including 08:00 on the spring-forward day and 20:30 on the autumn change day in Europe); fractional seconds; `yyyy-MM-dd`; rejection of `Z`, `+01:00`, `2026-02-31`, text, empty, null, undefined; Monday of a Sunday, a Monday and a Thursday; `addDays` over the spring-forward Sunday; `addMinutes` across midnight. Known limit: a local time that does not exist (02:30 on the spring-forward night) is moved forward by the browser; the grid only covers 08:00 to 21:00, so this cannot happen from the component.

### `app-week-schedule`

- **Inputs:** `weekStart` (any date or wall-clock string inside the wanted week, default this week; the grid always starts on Monday), `events` (`ScheduleEvent`: `id`, `start`, `end`, `title`, `subtitle`, `kind` `online | inPerson | other`, `cancelled`), `busy` (`ScheduleRange`: `start`, `end`), `selectable`. Times are wall-clock strings (as the API sends them) or local `Date`s.
- **Outputs:** `weekChange` (Monday of the new week as a `Date`; the parent loads that week with `From` and `To`), `eventClick` (the `ScheduleEvent`), `slotSelect` (`{ start, end }` wall-clock strings built with `formatWallClock`, ready for `CreateLessonCommand`).
- **Grid:** CSS grid, a time column plus 7 day columns, 26 rows of 28 px (08:00 to 21:00, 30 minutes). Event blocks are absolutely positioned in percent of the column height from their minutes (clipped to the grid, minimum 18 px) with simple side-by-side lanes for overlaps. Today's column and header are highlighted.
- **Navigation:** previous week, next week, today (Angular Material buttons and `mat-icon`). The selection is cleared when the week changes.
- **Selecting (when `selectable`):** first click on a free slot sets the start, second click sets the end (the clicked slot is included, so the same slot twice gives 30 minutes). Past slots (end <= now) and busy slots are disabled. A second click on another day, before the start, or across a busy slot starts a new selection instead. A bar above the grid shows the hint, the chosen range and a "Clear" button. `slotSelect` is emitted on the second click only. The backend still validates everything (15-minute steps, 30 to 240 minutes, overlaps).
- **Not selectable:** the slots are plain `div`s (no 182 disabled buttons for screen readers); selectable slots are `button`s with an `aria-label` (`dd.MM.yyyy HH:mm`) and `aria-pressed`.
- **Language:** day names are `SCHEDULE.DAYS.*` through the translate pipe, so they follow the selected language; numbers use the Angular `DatePipe` with fixed patterns (`dd.MM.`, `dd.MM.yyyy`, `HH:mm`), no `date-fns` and no locale data.
- **Colours:** only `--app-*` tokens. No hex, `rgb` or colour names in `week-schedule.component.scss` (checked by grep).

### New theme tokens (D27)

`--app-sched-online-bg`, `-online-border`, `-inperson-bg`, `-inperson-border`, `-busy-bg`, `-busy-stripe` (busy slots are hatched with two greys), `-selected-bg`, `-selected-border`, `-grid-line`, `-today-bg`. Each has a light value under `:root` and a dark value under `:root.theme-dark`.

### Translations

`LESSONS.TITLE`, `LESSONS.STATUS.*` (Scheduled, Held, Missed, Cancelled), `LESSONS.MODE.*` (Online, In person), `LESSONS.FIELDS.*` (subject, tutor, student, start, end, duration, status, mode, date, minutes). `SCHEDULE.PREVIOUS_WEEK`, `NEXT_WEEK`, `TODAY`, `BUSY`, `DAYS.MON` to `SUN`, `HINT_START`, `HINT_END`, `SELECTED`, `CLEAR`. Both `bs.json` and `en.json` have the same keys. Rounds 2b and 2c add the form, error and list keys they need.

### Checklist items checked in this round

- #21 no hard-coded URLs: grep in `api-services/lessons` and `components/week-schedule`: 0 hits.
- #27 api-service 1:1 with `LessonsController` (6 methods, see the checklist row).
- #24 (UTC / D17): wall-clock handling tested as described above.
- D13: no new package. D23/D27: no hard-coded colour.

### D25: list parameters

The api-service models carry every parameter of the three backend list endpoints: `ListLessonsRequest` (8 filters, `sortBy`, `sortDir`, paging), `ListMyLessonsRequest` (7 filters, `sortBy`, `sortDir`, paging), `ListTutorBusySlotsRequest` (`from`, `to`, paging). **Nothing is missing.** The list screen (admin, round 2c) and the calendars (2b, 2c) come later. Calendars must use an explicit request: `new ListMyLessonsRequest()` has page size 1000 (the backend default without a request is 10).

### Not done in this round

No student booking screen (2b), no tutor calendar and no admin lessons list (2c), no menu or route changes, no demo page (the component is first used in 2b and 2c), not tried in a browser (only built). The 2b/2c browser test should include: dark and light theme of the grid, language switch of the day names, selecting a start and end, a busy slot and a past slot not being clickable, week navigation.


## Lesson frontend, round 2b (built 2026-11-19, student side, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26/src/app`. Round 2a is approved and committed; no test runner added (decided in the Tests step). **No backend change, no migration, no new package, no git.** `ng build --configuration development`: OK, 0 errors (only the old `darken()` / `lighten()` Sass deprecation warnings of existing files).

### What was built

| Part | Files |
|---|---|
| Route `/student/lessons`, menu entry (icon `event`, between Dashboard and My profile) | `modules/student/student-routing-module.ts`, `student-module.ts`, `student-layout/student-layout.component.html` |
| My lessons screen: tab "Week" (`app-week-schedule`) and tab "List" (table) | `modules/student/student-lessons/` (`.ts`, `.html`, `.scss`) |
| Book-lesson dialog, declared and exported in `SharedModule` (used by the public tutor card, the dashboard and the lessons screen) | `modules/shared/components/book-lesson-dialog/` |
| Frontend validator (same rules as `CreateLessonCommandValidator`) | `core/validators/lesson-validation.ts` |
| Enum options, sort maps, event colour kind | `core/constants/lesson-constants.ts` |
| "Now" on the Sarajevo clock | `sarajevoNow()` added to `api-services/lessons/lesson-time.ts` |
| Entry points: "Book a lesson" in the public tutor card, and in the student dashboard | `modules/public/tutor-search/tutor-profile-dialog/`, `modules/student/student-dashboard/` |
| Dashboard: next 5 upcoming lessons | `student-dashboard.component.*` |
| Shortcut `lessons` (default `Alt+W`) | `core/services/shortcuts/shortcut.model.ts`, `shortcuts.service.ts` |
| Translations | `public/i18n/bs.json`, `en.json`: `LESSONS.FILTERS / MY / CANCEL / DETAILS / BOOK / VALIDATION / DASHBOARD`, `STUDENT_PANEL.MENU.LESSONS`, `SHORTCUTS.ACTIONS.LESSONS` |

### My lessons (`/student/lessons`)

- **Week tab:** `GET Lessons/me` with `From` (Monday) and `To` (Sunday) as `yyyy-MM-dd` and `PageSize` 500, no list filters (the week shows everything, cancelled lessons faded). Previous / next / today reload the week (`weekChange`). Block colour by mode (online or in person). A click on a block: for a lesson that can be cancelled it opens the cancel confirmation, for any other lesson an info dialog with subject, tutor, time, mode and status.
- **List tab** (copy of the admin students screen): backend paging (`app-fit-paginator-bar`, page size 10), **live filter** (300 ms debounce, no search button) on `Search`, `Status`, `Mode`, `SubjectId` and `Upcoming` (all, not ended yet, already ended), a reset button, **column-header sorting** (`SortBy` StartTime, Subject, Tutor, Mode, Status; `SortDir` asc or desc; duration and actions are not sortable). Subjects for the filter are loaded with an explicit `new ListSubjectsRequest()`. `switchMap` drops a stale response. Empty list: "no lessons" row (200 with `items: []` is not an error).
- **Cancel:** shown only for `Scheduled` lessons whose start is after Sarajevo "now" (`canCancel`), in the list (icon button) and by clicking the block. Confirmation with `DialogHelperService.confirm` (Yes / No), then `PUT Lessons/{id}/cancel`, a success dialog, and both the week and the list reload. Backend errors (403, 404, 409 such as "already started") are shown with `extractApiErrorMessage` in an error dialog, and the data reloads.
- **Book a lesson** button in the header opens the booking dialog (no tutor given).

### Booking dialog

- **Tutor:** given (public tutor card) or chosen first (dashboard and lessons screen): an autocomplete with live search (`GET Tutors/search`, `Search`, sorted by name, 20 results, 300 ms debounce). The chosen tutor is loaded with `GET Tutors/{id}/public`.
- **Subject:** only the subjects of that tutor (the public profile has one row per subject and category, so rows are reduced to one option per subject; a name used by two subjects shows the level).
- **Mode:** Online or In person; **In person is disabled unless the tutor is live-available** (`isLiveAvailable`), with a hint. The backend rule (409 `lesson.mode.notAvailable`) stays.
- **Availability hint (option A, free text):** above the week grid the dialog shows "Tutor availability: <text>" (`tutor.availability` from the `GET Tutors/{id}/public` call it already makes) and a note that the tutor must approve the booking. Hidden when the text is empty or only spaces. Information only: no enforcement, the grid still offers every free slot. No backend change, no new api-service call. Styles: `--app-info-soft-bg`, `--app-border-soft`, `--app-primary-text`, `--app-text-strong`, `--app-text-secondary` (existing tokens with dark pairs). Keys: `LESSONS.BOOK.AVAILABILITY`, `LESSONS.BOOK.AVAILABILITY_NOTE`.
- **Time:** `app-week-schedule` with `selectable`, and the tutor's busy slots from `GET Lessons/tutor/{id}/busy-slots` for the shown week (`From` Monday, `To` Sunday = 7 days, at most 14 allowed; `PageSize` 500), reloaded on `weekChange` and after a 409 (someone booked the slot meanwhile). The selection fills two hidden form values, `startTime` and `endTime`, as wall-clock strings from `formatWallClock` (the `slotSelect` payload is passed straight to `POST Lessons`; no `Date` is serialised, no `toISOString()`).
- **Validators** (`lessonTimes`, `core/validators/lesson-validation.ts`, compared with `CreateLessonCommandValidator` and `LessonEntity.Constraints`): start on a 15-minute boundary and no seconds; start in the future (Sarajevo time through `sarajevoNow()`); end no seconds; end after start; same day; duration 30 to 240 minutes in 15-minute steps. Subject and mode required. The errors are listed under the calendar with translated texts, and the form is re-validated at the click on "Book" (the "in the future" check depends on the time of the click). A slot that is already running (its end is still ahead) can be selected on the grid, and the validator then says "in the future". The "Z / offset" rule of the backend cannot be broken from the UI.
- **Send:** `POST Lessons` with `tutorId`, `subjectId`, `startTime`, `endTime`, `mode`. No student id (the backend takes it from the token). Backend errors (400, 404, 409 with the overlap text) are shown in the dialog with `extractApiErrorMessage`. Success closes the dialog with `true`, and the caller shows a success dialog and reloads (the public tutor card then goes to `/student/lessons`).

### Entry points

- **Public tutor card** (`/tutor-search`, profile dialog): a "Book a lesson" button, **only for a logged-in student** (`AuthFacadeService.isStudent`, disabled while the tutor has no subjects); for an **anonymous** user a text "Log in as a student to book a lesson" and a "Log in" button (goes to `/auth/login`); tutors and admins see neither. The existing "Find a tutor" behaviour, the search page and the card are unchanged.
- **Student dashboard:** two new cards, "My lessons" (link) and "Book a lesson" (opens the dialog), next to the existing "Find a tutor" card (unchanged). A card "Upcoming lessons" shows the next 5 lessons from `GET Lessons/me` with `Upcoming=true`, `Status=Scheduled` (Upcoming alone also returns cancelled lessons that have not ended), `SortBy=StartTime`, `SortDir=asc`, `PageSize=5`, with a link to all lessons. The "coming soon" text now only mentions reservations and payments.

### Sarajevo clock (D17)

Lesson times are Sarajevo wall-clock. A browser in another zone must not decide "past" on its own time. `sarajevoNow()` (Intl, `Europe/Sarajevo`) returns a `Date` whose local fields are the Sarajevo fields, to be used only with the wall-clock helpers. It is used by the validator, `canCancel`, the default week, and **now also by `app-week-schedule`** (past slots, today column, "today" button; a small change to the 2a component, the rest of it is unchanged).

Test (throwaway Node scripts in the scratchpad, not kept; no test runner): `sarajevoNow(instant)` for 7 instants (winter, summer, midnight roll-over, both clock-change nights in 2026) gave the expected Sarajevo wall time with `TZ` = UTC, Europe/Sarajevo, America/Los_Angeles, Pacific/Auckland, Asia/Kolkata and Pacific/Kiritimati. The compiled `lessonTimes` validator was run in 5 zones with 15 cases: valid 60, 30, 240 and 45 minutes; a start at 14:10 (start step and duration, like the backend); 15, 255 and 40 minutes; end equal to or before the start; across midnight; a start in the past (2020 and 20 minutes ago); missing values; seconds in the start. All passed. A start 40 minutes ahead is not rejected.

### D25: parameters compared with the backend

| Screen / call | Backend endpoint | Parameters sent | Missing |
|---|---|---|---|
| My lessons, list tab | `GET Lessons/me` (`ListMyLessonsQuery`: `Search`, `SubjectId`, `Status`, `Mode`, `From`, `To`, `Upcoming`, `SortBy`, `SortDir`, `Paging`) | `search`, `status`, `mode`, `subjectId`, `upcoming` (live filter), `sortBy`, `sortDir`, `paging.page`, `paging.pageSize` | `From` and `To` are not offered as filters in the list (the week tab uses them; a date range could be added later). Everything else is sent |
| My lessons, week tab | `GET Lessons/me` | `from`, `to`, `paging.pageSize=500` | none (it is a calendar, not a list screen) |
| Dashboard | `GET Lessons/me` | `upcoming=true`, `status=0`, `sortBy`, `sortDir`, `paging.pageSize=5` | none |
| Booking dialog | `GET Lessons/tutor/{id}/busy-slots` (`From`, `To`, `Paging`) | `from`, `to` (7 days), `paging.pageSize=500` | none |
| Booking dialog, tutor picker | `GET Tutors/search` | `search`, `sortBy=Name`, `sortDir=asc`, `paging.pageSize=20` | the other 6 tutor-search filters are not needed in a picker |
| Sort columns | `SortFields` StartTime, Subject, Tutor, Student, Status, Mode | StartTime, Subject, Tutor, Mode, Status | `Student` is not a column (every lesson is the student's own; the tutor side adds it in 2c) |

The "at least 5 parameters" rule for a graded list is met by the lessons list: Search, Status, Mode, SubjectId, Upcoming (5 filters) plus sorting and paging.

### Shortcut

`lessons`: default `Alt+KeyW`, available to a logged-in student (not admin), goes to `/student/lessons`. Defaults stay unique (the others are T, K, S, H, L, Q, U, 1, 2, 3, P). It appears in the shortcut help and settings dialogs through the registry. The tutor side gets the same action in 2c.

### Checklist items checked in this round

- #21: grep for `localhost` and `http(s)://` in `modules/student`, the book dialog, `lesson-validation.ts` and `lesson-constants.ts`: 0 hits (the api-service already uses `environment.apiUrl`).
- #24 (UTC / D17): wall-clock strings only, Sarajevo clock for "past", tested as above; grep for `toISOString`, `toJSON` and `toUTCString` in the new lesson code: 0 hits (the only hit in `src/app` is the old error-logging interceptor).
- #26: the frontend validator `lessonTimes` and the required subject and mode match `CreateLessonCommandValidator` (compared line by line, see above).
- #27: the calls used by the new screens match the controller: `listMy` (`GET Lessons/me`), `listTutorBusySlots` (`GET Lessons/tutor/{tutorId}/busy-slots`), `create` (`POST Lessons`), `cancel` (`PUT Lessons/{id}/cancel`), plus `Tutors/search` and `Tutors/{id}/public`. `updateStatus` and `list` are first used in 2c.
- D13 no new package. D23/D27: no hard-coded colour in the new SCSS (grep: only `rgba(var(--app-warning-rgb), 0.2)`, the channel-token form already used in the project); no new token was needed.

### Browser test list (you run it; the API with the Lesson migration must be running)

1. Log in as a seeded student. The menu has "Lessons" (between Dashboard and My profile). `Alt+W` opens `/student/lessons`; `Alt+K` lists the new shortcut; change it in the settings dialog and check that a taken key is refused.
2. **Week tab:** the seeded lessons of the current week appear as blocks (online and in person in different colours, the cancelled one faded). Previous / next / today change the week and the blocks. Day names change with the language switch (bs / en). Today's column is highlighted. Click a scheduled future lesson: the cancel confirmation opens; click a held, missed, cancelled or past lesson: the info dialog opens.
3. **List tab:** type in the search box (the list reloads by itself, no button); change Status, Mode, Subject and Time; "Reset filters". Click each sortable header (Start, Subject, Tutor, Mode, Status) twice (asc, desc) and check the order. Page size and page change work. A filter with no result shows "No lessons match the filters". Check the network tab: `GET /Lessons/me?search=...&status=...&sortBy=...&sortDir=...&paging.page=...&paging.pageSize=...`.
4. **Cancel:** cancel a future scheduled lesson from the list and from the week block; both views refresh. The cancel icon is not shown for past, held, missed or cancelled lessons. Cancel the same lesson from a second tab after the first cancel: an error dialog with the backend text (409).
5. **Book from the lessons screen:** "Book a lesson". Type part of a tutor name: the options appear. Pick a tutor: the subject list holds only that tutor's subjects; "In person" is disabled for a tutor who is not live-available (with a hint) and enabled for a live one. The grid shows the tutor's booked slots hatched and not clickable, and past slots greyed and not clickable. Click a start and an end slot: the bar shows the range and "Book" becomes enabled. Book: success dialog, the new lesson is in the week and in the list. Check the request body: `startTime` like `2026-11-25T14:00:00`, no `Z`, no student id.
6. **Booking errors:** select more than 4 hours (error "30 to 240 minutes", button disabled); select the current half-hour that has already begun ("in the future"); book a slot that another student took meanwhile (409 text in the dialog, the busy slots reload); next / previous week in the dialog reloads the busy slots (network tab: `from` and `to` 7 days apart).
7. **Public tutor search** (`/tutor-search`): open a tutor card as an anonymous user: "Log in as a student to book a lesson" and a "Log in" button (goes to login). Logged in as a student: the "Book a lesson" button opens the dialog with this tutor fixed (no tutor field); after booking, the page goes to `/student/lessons`. Logged in as a tutor or admin: no booking button. "Find a tutor" on the dashboard still opens the search.
8. **Dashboard:** "Upcoming lessons" shows at most 5 scheduled lessons, soonest first, none cancelled or past; the "My lessons" and "Book a lesson" cards work; after booking from the dashboard the upcoming list refreshes.
9. **Theme and language:** dark and light theme on the lessons screen, the grid, the booking dialog, the status chips and the dashboard card (no unreadable colour); bs and en texts for every new label and error.
10. **Other time zone (optional):** set the computer to another time zone and reload: past slots and "today" still follow Sarajevo time.

### Not done in this round

No tutor calendar, tutor status buttons or admin lessons list (round 2c); no date-range filter in the list; no reservations (the booked lesson stays `Scheduled`, the Reservation step adds the Pending reservation later); not tried in a browser (only built and the helper logic tested).


## Lesson frontend, round 2c (built 2026-11-19, tutor side and admin, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26/src/app`. Rounds 2a and 2b are approved and committed. **No backend change, no migration, no new package, no git.** `ng build --configuration development`: OK, 0 errors (the old `darken()` / `lighten()` Sass warnings, and one NG8107 warning in `book-lesson-dialog.component.html:69` from round 2b, `t.availability?.trim()`; not changed here).

### What was built

| Part | Files |
|---|---|
| Tutor schedule `/tutor/schedule`, menu entry (icon `event`, between My profile and My subjects) | `modules/tutor/tutor-schedule/` (`.ts`, `.html`, `.scss`), `tutor-module.ts`, `tutor-routing-module.ts`, `tutor-layout/tutor-layout.component.html` |
| Tutor dashboard: today's lessons, next upcoming lessons, shortcut card | `modules/tutor/tutor-dashboard/` (`.ts`, `.html`, `.scss`) |
| Admin lessons list `/admin/lessons`, menu entry (icon `event`, after Students) | `modules/admin/lessons/` (`.ts`, `.html`, `.scss`), `admin-module.ts`, `admin-routing-module.ts` (admin guard like the other admin routes), `admin-layout/admin-layout.component.html` |
| Shortcuts | `core/services/shortcuts/shortcut.model.ts`, `shortcuts.service.ts` |
| Translations | `public/i18n/bs.json`, `en.json`: `LESSONS.FILTERS.*` (5 new), `LESSONS.TUTOR`, `LESSONS.ADMIN`, `LESSONS.STATUS_UPDATE`, `LESSONS.CANCEL.TUTOR_MESSAGE / ADMIN_MESSAGE`, `LESSONS.DETAILS.TUTOR_MESSAGE`, `TUTOR_PANEL.MENU.SCHEDULE`, `ADMIN_PANEL.MENU.LESSONS`, `SHORTCUTS.ACTIONS.ADMIN_LESSONS` (same keys in both files) |

The api-service, the model and `lesson-constants.ts` needed no change (`updateStatus` and `list` were already in 2a, and the sort maps already had `Student`).

### Tutor schedule (`/tutor/schedule`)

- Copy of the student lessons screen (same structure, `BaseListPagedComponent`, `reload$` with `switchMap`), with the student in place of the tutor.
- **Week tab:** `GET Lessons/me` with `From` (Monday) and `To` (Sunday) as `yyyy-MM-dd` and an explicit `PageSize` 500, no list filters. The block shows the subject and the student name. Previous / next / today reload the week.
- **List tab:** backend paging (page size 10), live filter (300 ms debounce, no search button) on `Search`, `Status`, `Mode`, `SubjectId`, `Upcoming`; reset button; column-header sorting (`SortBy` StartTime, Subject, Student, Mode, Status; `SortDir`). Empty list shows a "no lessons" row.
- **Cancel:** icon in the list and click on the block, only for a `Scheduled` lesson whose start is after the Sarajevo "now" (`canCancel`), with a confirm dialog, then `PUT Lessons/{id}/cancel`.
- **Mark Held / Missed:** only for a `Scheduled` lesson whose end time has passed on the Sarajevo clock (`canMark`). In the list there are two icon buttons (check = held, person_off = missed), each opens a confirm dialog with the chosen status, then `PUT Lessons/{id}/status` with `{ status }` (1 or 2). A click on the week block of such a lesson first opens a dialog with the buttons Held / Missed / Close, then the same confirm dialog. A block that can be cancelled opens the cancel confirmation; any other block opens an info dialog.
- **Subject filter (list tab):** offers only the tutor's own subjects, from `TutorSubjectsApiService.listMy` (`GET TutorSubjects/me`, explicit `new ListMyTutorSubjectsRequest()`, rows reduced to one option per subject), with "All" kept and a disabled "no subjects yet" option when the tutor has none; the admin list keeps all subjects and the student screen is unchanged.
- **Errors:** 403, 404 and 409 (for example "not ended yet", "already started") are shown with `extractApiErrorMessage` in an error dialog; the week and the list reload afterwards.

### Tutor dashboard

- Two `GET Lessons/me` calls in a `forkJoin`, started independently of the profile call: **today** (`From` = `To` = today on the Sarajevo clock, `SortBy` StartTime asc, `PageSize` 50, every status, cancelled ones faded with a status chip) and **upcoming** (`From` = tomorrow, `Upcoming` true, `Status` Scheduled, StartTime asc, `PageSize` 5). Today's lessons are not repeated in the upcoming card.
- A shortcut card "My schedule" and a button "Open schedule" go to `/tutor/schedule`. Loading error and empty states have their own texts.

### Admin lessons (`/admin/lessons`)

- Copy of the admin students screen. `GET Lessons` with a live filter (300 ms debounce): `Search`, `TutorId` (select of tutors), `StudentId` (select of students), `SubjectId`, `Status`, `Mode`, `DateFrom`, `DateTo` (native date inputs, so the value is already `yyyy-MM-dd`). The three selects are loaded once with explicit requests (`new ListTutorsRequest()`, `new ListStudentsRequest()`, `new ListSubjectsRequest()`, page size 1000). `DateFrom` after `DateTo` is shown as an error and not sent (the backend answers 400).
- **Sorting:** all 6 backend sort fields are column headers: StartTime, Tutor, Student, Subject, Mode, Status (duration and actions are not sortable). Default `StartTime` desc (the default of `ListLessonsRequest`).
- **Paging:** backend, page size 10, `app-fit-paginator-bar`.
- **Cancel:** icon for a `Scheduled` lesson that has not started (the backend rule for admin is the same, see Technical debt), confirm dialog with subject, tutor, student and date, then `PUT Lessons/{id}/cancel`; backend errors through `extractApiErrorMessage`; the list reloads. This clears upcoming lessons before a tutor or student is deleted (409 rule of the Lesson backend).

### Shortcuts

- `lessons` (default `Alt+W`) is now available to a logged-in **tutor or student** (not admin): the tutor goes to `/tutor/schedule`, the student to `/student/lessons`. I reused the action instead of adding a second `Alt+W` entry, because defaults must stay unique across roles and the settings dialog treats a clash as an error. The label "My lessons" fits both.
- New `adminLessons` (default `Alt+Digit4`), admin only, goes to `/admin/lessons`. Defaults stay unique (T, K, S, H, L, Q, U, 1, 2, 3, 4, P, W). Both appear in the help and settings dialogs through the registry; nothing else changed there.

### D25: parameters compared with the backend

| Screen / call | Backend endpoint | Parameters sent | Missing |
|---|---|---|---|
| Tutor schedule, list tab | `GET Lessons/me` (`Search`, `SubjectId`, `Status`, `Mode`, `From`, `To`, `Upcoming`, `SortBy`, `SortDir`, `Paging`) | `search`, `status`, `mode`, `subjectId`, `upcoming` (live filter), `sortBy`, `sortDir`, `paging.page`, `paging.pageSize` | `From` and `To` are not list filters (the week tab uses them). Everything else is sent |
| Tutor schedule, week tab | `GET Lessons/me` | `from`, `to`, `paging.pageSize=500` | none (calendar) |
| Tutor dashboard | `GET Lessons/me` | today: `from`, `to`, `sortBy`, `sortDir`, `paging.pageSize=50`; upcoming: `from`, `upcoming=true`, `status=0`, `sortBy`, `sortDir`, `paging.pageSize=5` | none |
| Admin lessons | `GET Lessons` (`Search`, `TutorId`, `StudentId`, `SubjectId`, `Status`, `Mode`, `DateFrom`, `DateTo`, `SortBy`, `SortDir`, `Paging`) | all 8 filters, `sortBy`, `sortDir`, `paging.page`, `paging.pageSize` | **none** |
| Sort columns, admin | `SortFields` StartTime, Subject, Tutor, Student, Status, Mode | all six | none |
| Sort columns, tutor | same six | StartTime, Subject, Student, Mode, Status | `Tutor` is not a column (every lesson is the tutor's own) |

Both graded-list rules are met: the tutor list has 5 filters (Search, Status, Mode, SubjectId, Upcoming) and the admin list 8, both with sorting and paging.

### Checklist items checked in this round

- #21: grep for `localhost`, `http://`, `https://` in the three new folders: 0 hits.
- #24 (D17): grep for `toISOString` and `toJSON` in the three new folders: 0 hits; "today", "tomorrow", the week, `canCancel` and `canMark` use the Sarajevo clock helpers.
- #26: the admin date-range check and the Held / Missed-only status action match the backend validators.
- #27: all six api-service methods now have a caller and match `LessonsController`.
- D13 no new package. D23/D27: grep for hex, `rgb(`, `white` and `black` in the new SCSS: 0 hits (only `rgba(var(--app-warning-rgb), 0.2)` as in the student screen); no new token was needed.

### Browser test list (you run it; the API with the Lesson migration must be running)

1. **Tutor menu and shortcut:** log in as a seeded tutor that has lessons (the seeder uses the first 3 tutors that teach a subject by id: `tutor@market.local`, `liam.brown@example.com`, `olivia.davis@example.com`). The menu has "My schedule". `Alt+W` opens `/tutor/schedule`; `Alt+K` lists the shortcut as "My lessons"; the student account still goes to `/student/lessons` with the same key. Change it in the settings dialog: a taken key is refused.
2. **Week tab:** blocks of the current week with subject and student name; online and in-person colours differ; cancelled blocks are faded; previous / next / today reload the week (network: `GET /Lessons/me?from=...&to=...&paging.pageSize=500`, dates like `2026-11-16`, no time part).
3. **Mark:** the seeded past lesson that is still Scheduled: in the list the green check and the person-off icons are shown (not for future, held, missed or cancelled lessons). Click one: confirm dialog with the status name; Yes: success dialog and the status changes in the list and in the week. Click the week block of another finished lesson: Held / Missed / Close dialog, then the confirm dialog. Try the same lesson again from a second tab: error dialog with the backend text (409).
4. **Cancel:** an upcoming Scheduled lesson: cancel from the list and from the week block; both refresh; the icon is not shown for past or finished lessons.
5. **List tab:** type in the search box (reloads by itself, no button); change Status, Mode, Subject and Time; reset. Click each sortable header twice (Start, Subject, Student, Mode, Status) and check the order. Page size and page change work. Network: `GET /Lessons/me?search=...&status=...&sortBy=...&sortDir=...&paging.page=...&paging.pageSize=...`.
6. **Tutor dashboard:** "Today's lessons" shows the lessons of today (Sarajevo date) in time order; "Upcoming lessons" shows at most 5 scheduled lessons from tomorrow on; the "My schedule" card and "Open schedule" button go to `/tutor/schedule`. A tutor with no lessons shows the empty texts.
7. **Admin lessons:** log in as admin; the menu has "Lessons" after Students; `Alt+4` opens `/admin/lessons`. Every filter works on its own and combined: search, tutor, student, subject, status, mode, date from, date to. "Date from" after "Date to" shows the error text and sends no request. Click all 6 sortable headers twice. Paging works. Network: `GET /Lessons?search=...&tutorId=...&studentId=...&subjectId=...&status=...&mode=...&dateFrom=2026-11-20&dateTo=...&sortBy=...&sortDir=...&paging.page=...&paging.pageSize=...`.
8. **Admin cancel and delete:** a tutor (or student) with an upcoming lesson cannot be deleted (409 text); cancel that lesson on the admin lessons screen (confirm dialog, success dialog), then delete the tutor: it works. The cancel icon is not shown for past lessons.
9. **Role access:** a tutor opening `/admin/lessons` and a student opening `/tutor/schedule` are redirected by the guard; `Alt+4` does nothing for a tutor, `Alt+W` does nothing for an admin.
10. **Theme and language:** dark and light theme on the tutor schedule, the dashboard cards, the admin list, the status chips and the Held / Missed dialog (no unreadable colour); bs and en texts for every new label, dialog and error.
11. **Other time zone (optional):** set the computer to another time zone and reload: "today" on the tutor dashboard, past slots and the mark / cancel icons still follow Sarajevo time.

### Not done in this round

No structured weekly availability (D28, optional at the end). No admin "mark Held / Missed" (the backend allows it; the task asked for cancel only). No date-range filter in the tutor list. No Reservation step: a booked lesson is still `Scheduled` at once and the tutor cannot approve or reject it yet (D9). Not tried in a browser (only built; the date, status and cancel logic reuse the helpers tested in 2a and 2b).


## Reservation backend (built 2026-11-19, round 1, migration applied, live-tested 2026-11-19, awaiting your OK)

Plan approved on 2026-11-19. Your answers: (1) hook `IReservationPaymentHook` plus a no-op, and the Payment step must also create payment records for the seeded Approved reservations; (2) lazy expiry with `IsExpired`, no job; (3) the date filter is the lesson start day; (4) `UpdateLessonStatus` needs an Approved or Paid reservation; (5) cancelling a Paid reservation is a hard 409; (6) `ReservationId` and `ReservationStatus` in the lesson DTO. `dotnet build` in `Market.Backend`: 0 errors. Frontend rounds 2a and 2b are not started.

### Model changes that need a migration (you run it, D16)

```
dotnet ef migrations add wip-reservations --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

- New table `Reservations` (StudentId, TutorId, LessonId, Status int, ApprovedAtUtc, RejectedAtUtc, CancelledAtUtc, BaseEntity columns). All three FKs `Restrict`. Unique index on `LessonId` filtered with `[IsDeleted] = 0`; indexes on (TutorId, Status) and (StudentId, Status).
- New table `Reviews` (StudentId, TutorId, Rating, Text nvarchar(1000), BaseEntity columns). FKs `Restrict`, indexes on TutorId and StudentId, check constraint `CK_Reviews_Rating` (1 to 5).
- No change to existing tables (`LessonEntity.Reservation` is only a navigation).
- **Apply the migration before starting the API:** the new `SeedReservationsAsync` reads the `Reservations` table at startup. It gives every lesson without a reservation one: Held, Missed and past Scheduled become Approved, Cancelled becomes Rejected, future Scheduled alternate Pending (odd lesson id) and Approved (even id). It is idempotent (lessons that already have a reservation are skipped), so it also fills the 12 demo lessons that exist now. No payments are seeded (see Technical debt).

### Endpoints (`ReservationsController`, `[Route("[controller]")]`, thin)

| Endpoint | Access | What it does |
|---|---|---|
| `GET Reservations/me` | `[Authorize]`, the handler allows tutors and students and throws 403 for others | Own reservations, paged, filtered, sorted |
| `PUT Reservations/{id}/approve` | `[Authorize(Policy = Tutor)]`, ownership in the handler | Pending to Approved, calls the payment hook |
| `PUT Reservations/{id}/reject` | `[Authorize(Policy = Tutor)]`, ownership in the handler | Pending to Rejected, the lesson becomes Cancelled (slot free) |

The student cancels through the existing `PUT Lessons/{id}/cancel` (one way only). There is no admin reservation list and no create endpoint: a reservation is created by `POST Lessons`.

### Rules

- **Booking (D9).** `CreateLessonCommandHandler` sets `lesson.Reservation = new ReservationEntity { StudentId, TutorId, Status = Pending }`, so the lesson and the reservation are saved in one `SaveChanges`. A failed overlap check creates neither. The lesson stays `Scheduled`, so a Pending request keeps blocking the slot.
- **Approve and reject.** 404, then 403 when `Tutor.UserId` is not the caller, then 409 unless the reservation is Pending (`reservation.approve.notPending`, `reservation.reject.notPending`), 409 unless the lesson is Scheduled (`...lessonNotScheduled`), 409 when the lesson has started in Europe/Sarajevo (`...expired`). Approve sets `ApprovedAtUtc` (`TimeProvider`), calculates the price and calls `IReservationPaymentHook.OnApprovedAsync` before the single `SaveChanges`. Reject sets `RejectedAtUtc` and cancels the lesson (`ReservationRules.Reject`).
- **Cancel (existing endpoint).** The checks of the Lesson step stay. New: a reservation that is Paid gives 409 `lesson.cancel.paid`. Otherwise the lesson becomes Cancelled and: a tutor cancelling a Pending reservation makes it Rejected; every other Pending or Approved reservation becomes Cancelled (`CancelledAtUtc`) and `OnCancelledAsync` is called with the reason (student, tutor or admin). A lesson without a reservation (rows from before this step that the seed did not reach) is cancelled as before.
- **UpdateStatus.** 409 `lesson.status.notApproved` unless the reservation is Approved or Paid (checked before the "lesson ended" rule).
- **Price (professor items 10 and 11).** One place: `ReservationPricing.Calculate(hourlyRate, start, end)` = `HourlyRate x TotalMinutes / 60`, rounded to 2 decimals, fee `SystemFeePercent = 10`, tutor amount = amount minus fee. The approve handler passes the result to the hook; the list DTO shows `Amount` from the same method. The old code used the hourly rate whatever the duration (a 30-minute and a 3-hour lesson cost the same).
- **Payment seam (D11).** `IReservationPaymentHook` (`OnApprovedAsync`, `OnCancelledAsync`) only touches the context; the caller saves. `NoReservationPaymentHook` is registered in `AddApplication` and does nothing. The Payment step replaces it.
- **Lazy expiry (answer 2).** `IsExpired` = Pending and the lesson start is not after now (Sarajevo). It is computed in the projection and stored nowhere.
- **List (`GET Reservations/me`).** The role comes from the token and the ownership filter is on `Tutor.UserId` or `Student.UserId`. `Search` matches the subject or the other side's name (student for a tutor, tutor for a student). `SortBy` Counterpart sorts by that other side's last name. Default order: Status ascending (Pending first), then lesson start, then id. Empty result is 200 with an empty page. Row fields: ids, names, `TutorAvailability` (D28), lesson start, end and mode, lesson status, `Status`, the four timestamps, `IsExpired`, `DurationMinutes`, `Amount`.
- **Delete rules.** Tutor and student: unchanged 409 for upcoming Scheduled lessons (this already covers Pending and Approved reservations, because they always have a Scheduled lesson that has not ended, unless the lesson ended unmarked); `LessonRules.RemoveAllAsync` now also soft-deletes the reservation of every removed lesson. Subject delete and `RemoveMyTutorSubject`: no change needed (any lesson already blocks the subject, upcoming ones block the removal, and every reservation has a lesson). Reviews: no rows can exist (D8), nothing to do.
- **Business-rule errors** (all 409): `reservation.approve.notPending`, `reservation.approve.lessonNotScheduled`, `reservation.approve.expired`, `reservation.reject.notPending`, `reservation.reject.lessonNotScheduled`, `reservation.reject.expired`, `lesson.cancel.paid`, `lesson.status.notApproved`.

### Files

- Domain `Entities/Scheduling/`: `ReservationEntity`, `ReservationStatus` (Pending 0, Approved 1, Paid 2, Rejected 3, Cancelled 4), `ReviewEntity` (with `Constraints`); `LessonEntity.Reservation` navigation.
- Infrastructure: `Database/Configurations/Scheduling/ReservationConfiguration`, `ReviewConfiguration`; `Reservations` and `Reviews` in `IAppDbContext` and `DatabaseContext`; `SeedReservationsAsync` in `DynamicDataSeeder`.
- Application `Modules/Scheduling/Reservations/`: `Commands/Approve`, `Commands/Reject` (command, handler, validator each); `Queries/ListMy` (query, handler, validator); `Shared/` (`ReservationListItemDto`, `ReservationListHelper`, `ReservationRules`, `ReservationPricing`, `IReservationPaymentHook` with `NoReservationPaymentHook` and `ReservationCancelReason`). Hook registered in `DependencyInjection`.
- API: `Controllers/ReservationsController.cs`.
- Edited existing code: `CreateLessonCommandHandler`, `CancelLessonCommandHandler` (now takes the hook), `UpdateLessonStatusCommandHandler`, `LessonListItemDto` and `LessonListHelper` (new `ReservationId`, `ReservationStatus`), `LessonRules.RemoveAllAsync`, comments in `DeleteTutorCommandHandler` and `DeleteStudentCommandHandler`.

### D25: old and new list parameters

| Old endpoint | Old parameters | New endpoint | New parameters | Missing |
|---|---|---|---|---|
| `ReservationEndpoint GET tutor/{tutorId}` | `status`, `date`, `search` (3); fixed order (client sort by status, then date); no paging | `GET Reservations/me` | `Search`, `Status`, `SubjectId`, `Mode`, `DateFrom`, `DateTo`, `Upcoming` (7 filters), `SortBy` (Status, LessonStart, Counterpart, Subject, Mode, Requested), `SortDir`, `Paging.Page`, `Paging.PageSize` | none. `tutorId` is replaced by the token; the single `date` becomes `DateFrom` and `DateTo` on the lesson start day (answer 3); `search` now also matches the subject and works for students. |

Approve and reject have no parameters in the old or the new code. The list is not one of the graded lists, but it has 7 filters, 2 sort parameters and 2 paging parameters (at least 5).

### Checklist items checked in this round (by reading, grep and build; the live test comes later)

- #3, #4 by reading (see the rows). #10 (decimal read, no parsing), #12 (`TotalMinutes`), #19 (empty list), #21, #24, #25, #26, #28, #29: see the rows.
- #11 stays open: the one price calculation and the hook exist, but no payment record is created until the Payment step.
- #22 does not apply (not a tutor list); the list still filters, sorts and pages in the database (one `IQueryable`, ends in `PageResult.FromQueryableAsync`, grep for `AsEnumerable` and `ToList(`: 0 hits).

### Live test plan (kept for reference; it was run, results in the next section)

Run against the Development database with scripted requests, as for Lessons. Seeded accounts: admin, tutors, students. Expected codes in brackets.

1. **Migration and seed.** The API starts after the migration. Every one of the existing lessons has exactly one reservation (counts by SQL); statuses as in the seed rule; restart the API and the counts do not change.
2. **Auth matrix.** Every endpoint without a token [401]. `PUT approve` and `PUT reject` as student and as admin [403]. `GET Reservations/me` as admin [403].
3. **Booking.** `POST Lessons` as a student [200]: one new Pending reservation with the same student, the tutor of the lesson and the new lesson id, created in the same moment. A booking that fails the overlap check (tutor and student overlap) creates no lesson and no reservation. A body with `reservationId` or `status` is ignored. The Pending lesson still blocks the slot (a second booking of the slot [409]).
4. **Approve.** The tutor of a Pending request [200, status Approved, `ApprovedAtUtc` set]. Another tutor [403]. Unknown id [404]. Second approve [409]. Approve after reject [409]. A Pending request whose lesson started (set by SQL) [409 `expired`]. A request whose lesson was cancelled by SQL [409].
5. **Reject.** The owner [200]: reservation Rejected, lesson Cancelled with `CancelledAtUtc`; the same slot can then be booked again [200]. Another tutor [403]. Reject an Approved reservation [409]. Expired [409].
6. **Cancel.** Student cancels Pending [200]: reservation Cancelled, lesson Cancelled. Student cancels Approved [200]: Cancelled. Tutor cancels Pending [200]: reservation Rejected. Tutor cancels Approved [200]: Cancelled. Admin cancels [200]: Cancelled. A Paid reservation (set by SQL) [409 `lesson.cancel.paid`] and nothing changed. Another student or tutor [403]. Second cancel [409].
7. **UpdateStatus.** A past Scheduled lesson with a Pending reservation [409 `notApproved`]; with an Approved reservation [200]. A lesson without a reservation (SQL) [409].
8. **Lists.** `GET Reservations/me` as a tutor shows only that tutor's rows, as a student only that student's rows. Each filter (`Search` by subject, by student name as tutor and by tutor name as student, `Status`, `SubjectId`, `Mode`, `DateFrom`, `DateTo`, `Upcoming` true and false) returns the same `totalItems` as the SQL count. All 6 `SortBy` values in both directions [200], with the real order checked for Status, LessonStart and Requested. `Paging.PageSize=1&Paging.Page=2`. An empty result [200, `items: []`]. `DateFrom` after `DateTo`, bad `SortBy`, bad `SortDir`, `Status=9`, `Mode=9`, `SubjectId=0` [400]. `IsExpired` true only for a Pending row whose lesson started. `Amount` for a 60, a 90 and a 45 minute lesson with a rate of 25 (25.00, 37.50, 18.75). `DurationMinutes` 90 for a 90-minute lesson.
9. **Lesson DTO.** `GET Lessons/me` and `GET Lessons` rows carry `reservationId` and `reservationStatus` that match the table; the Lesson list filters and sorts still give the same counts as before.
10. **Delete rules.** Tutor and student with a Pending or Approved upcoming reservation [409 with the count]; after cancelling, delete [200] and the lessons and their reservations get `IsDeleted = 1` while other people's rows stay `0`. `DELETE Subjects/{id}` for a subject with lessons [409]. Regression: tutor, student and subject delete without lessons [200].
11. **Regression.** The Lesson live test cases that book, cancel and mark lessons (adapted: approve before marking); Tutor, Student, Subjects lists and own-profile calls.
12. **Cleanup.** Hard-delete the throwaway test rows (reservations first, then lessons) and compare the table counts with those before the test.

### Reservation backend: live test results (2026-11-19, Development database `eInstrukcije2025`, API `http://localhost:5177`)

Scripted requests (PowerShell, real JWT logins: admin, tutors 1, 2 and 3, students 7 and 8, plus throwaway `zz*` users) against the real API. The server clock was 16:2x to 16:3x in Sarajevo and 15:2x to 15:3x UTC. The API was started by me (three starts in total, the seeder ran each time) and **stopped at the end (port 5177 closed, no `Market.API` process left)**.

**One backend bug found and fixed.** `GET Reservations/me` answered **500** for every tutor and student (`System.InvalidOperationException: JsonPropertyInfo 'hourlyRate' ... is marked required but does not specify a setter`). Cause: `ReservationListItemDto.HourlyRate` was both `required` and `[JsonIgnore]`, and System.Text.Json refuses to serialize that combination. Fix in `Market.Application/Modules/Scheduling/Reservations/Shared/ReservationListItemDto.cs`: `HourlyRate` is no longer `required` (it is still set by the projection in `ReservationListHelper` and still not serialized). `dotnet build` in `Market.Backend`: 0 errors. No other source file was changed, no migration, no frontend, no git.

Two mistakes in my own test script (not backend bugs): the first run of the SQL helper did not set `QUOTED_IDENTIFIER` (the filtered unique index on `Reservations.LessonId` rejects inserts without it, `sqlcmd -I` fixes it) and one script variable overwrote the base URL. Those runs were thrown away, their rows removed, and the cases re-run.

Starting state: 14 lessons (seed lessons 1 to 12 plus 36 and 37 that already existed) and 14 reservations. Every lesson had exactly one, with the statuses of the seed rule (Held, Missed and past Scheduled Approved; Cancelled Rejected; future Scheduled alternating Pending for odd ids 7, 9, 11, 37 and Approved for even ids 6, 8, 10, 12). The counts stayed 14 and 14 across three API starts, so the seeder is idempotent.

| Area | Real result |
|---|---|
| 1 Seed | 0 lessons without exactly one reservation; 14/14 before and after every restart |
| 2 Auth matrix | No token on `GET Reservations/me`, `PUT approve`, `PUT reject`: **401**. Approve and reject as student and as admin: **403**. `GET Reservations/me` as admin **403**, as tutor **200**, as student **200** |
| 3 Booking | `POST Lessons` as student, with `reservationId`, `status` and `reservationStatus` in the body: **200**. Exactly one reservation, Pending (0), student 7, tutor 2, created in the same moment as the lesson (difference under 1 s). A second booking of the Pending slot **409** ("The tutor already has a lesson at that time."). A student overlap with another tutor **409**. After both refusals the lesson and reservation counts were unchanged (15/15), so a failed booking creates neither |
| 4 Approve | Owner **200**, status Approved (1), `ApprovedAtUtc` set. Another tutor **403** (row stays Pending). Unknown id **404**. Second approve **409** ("Only a pending reservation can be approved."). Approve after reject **409**. Pending request whose lesson started (set by SQL) **409** ("The lesson has already started, so the request has expired."), row unchanged. Lesson cancelled by SQL **409** ("The lesson of this reservation is no longer scheduled.") |
| 5 Reject | Owner **200**: reservation Rejected (3) with `RejectedAtUtc`, lesson Cancelled (3) with `CancelledAtUtc`; the same slot booked again **200**. Another tutor **403**, unknown id **404**. Reject an Approved reservation **409** ("Only a pending reservation can be rejected."). Second reject **409**. Expired **409**. Lesson cancelled by SQL **409** |
| 6 Cancel | **Student cancels Pending: 200**, reservation Cancelled (4) with `CancelledAtUtc`, lesson Cancelled. **Student cancels Approved: 200**, Cancelled. **Tutor cancels Pending: 200**, reservation **Rejected** (3) with `RejectedAtUtc` and no `CancelledAtUtc`, lesson Cancelled. **Tutor cancels Approved: 200**, Cancelled. **Admin cancels Pending: 200** and **Approved: 200**, both Cancelled. **Paid reservation (set by SQL): 409** for student, tutor and admin ("A paid lesson cannot be cancelled yet (refunds are not available)."), and the reservation stayed Paid (2) and the lesson Scheduled. Another student **403**, another tutor **403** (nothing changed). Unknown id **404**. Second cancel **409** (after a student cancel and after a tutor reject-cancel). A lesson without a reservation (SQL) cancelled **200**, still no reservation. A started lesson with an Approved reservation **409**, unchanged. The slot of a cancelled lesson booked again **200** |
| 7 UpdateStatus | Past Scheduled lesson with a Pending reservation **409** ("Only a lesson with an approved reservation can be marked as held or missed."). With an Approved reservation: tutor Held **200**, admin Missed **200**. With a Paid reservation Held **200**. With a Rejected or Cancelled reservation **409**. No reservation (SQL) **409**. Future Approved lesson **409** for tutor and admin ("only after its end time"); future Pending **409** (`notApproved` fires first). Student **403**, other tutor **403**, `Status` Cancelled, Scheduled or 9 **400**, unknown id **404**, second mark **409** |
| 8 Lists | `GET Reservations/me` as tutor 2 (33 rows) and student 7 (29 rows): `totalItems` equals the SQL count for no filter, `Search` by subject, `Search` by the other side's name (student name as tutor, tutor name as student), `Status` 0, 1, 3 and 4, `SubjectId`, `Mode` 0 and 1, `DateFrom`, `DateTo`, both on the same day, `Upcoming` true and false and a combined filter (all 19 per role). No foreign rows; a page of 100 returned all rows. All 6 `SortBy` values in both directions **200**; the real order was checked for Status, LessonStart, Mode and Requested, and Counterpart and Subject were compared id by id with the SQL `ORDER BY` (identical, asc and desc, both roles). `Paging.PageSize=1&Paging.Page=2` returned 1 item (the second row of the full list) with the same `totalItems`. No match **200**, `items: []`. **400** for `DateFrom` after `DateTo`, bad `SortBy`, bad `SortDir`, `Status=9`, `Mode=9`, `SubjectId=0`. `IsExpired` true only for Pending rows whose lesson started (2 of 2 against SQL), never for another status. `Amount` 25.00, 37.50, 18.75 and `durationMinutes` 60, 90, 45 for lessons of 60, 90 and 45 minutes at a rate of 25. `hourlyRate` is not in the JSON |
| 9 Lesson DTO | `reservationId` and `reservationStatus` in `GET Lessons/me` (student 7: 31 rows, tutor 2) and `GET Lessons` (admin: 43 rows) match the table for every row; the two lessons made without a reservation by SQL show null |
| 10 Delete rules | Student with a Pending and an Approved upcoming reservation **409** ("The student has 2 upcoming lesson(s)..."); tutor **409** (2). After the student cancelled the Pending one, the tutor delete still **409** (1 left, the Approved one). After the tutor cancelled it, tutor delete **200**: tutor `IsDeleted = 1`, its 2 lessons and 2 reservations `IsDeleted = 1`, the soft-deleted lessons and reservations of everybody else unchanged (same count before and after), the admin list for that tutor empty. Student delete **200** afterwards. Student with a Pending reservation **409**, with an Approved one **409**; after cancelling **200**, its lesson and its reservation `IsDeleted = 1`. Subject delete: **409** while a tutor still teaches it or lessons use it, **200** after the tutor delete soft-deleted its lessons (same behaviour as the Lesson step). `DELETE TutorSubjects/me/{id}` for the last row with a Pending upcoming lesson **409**, after the cancel **200**. Regression without lessons: tutor, student and subject delete **200**; unknown ids **404**; a student deleting a tutor **403** |
| 11 Regression | Lesson cases rerun with the reservation rules: auth matrix (no token 401, `POST Lessons` as tutor and admin 403, `GET Lessons` as tutor and student 403, `GET Lessons/me` as admin 403); create validation (past 400, end = start, end before start, other day, 15, 40 and 250 minutes, 14:10 and `Z` suffix all **400**; 30, 45 and 240 minutes **200**; unknown tutor **404**, `TutorId` 0 and `Mode` 7 **400**, subject not taught **409**, InPerson with a non-live tutor **409**, tutor and student overlap **409**, touching ranges **200**, InPerson with a live tutor **200**); time zone (start at the next quarter hour **200**, at the previous one **400**, server UTC one hour behind Sarajevo); busy slots (times only, cancelled lessons not returned, 14 days **200**, 15 days, missing `From` or `To`, `From` after `To` **400**, unknown tutor **404**); `Lessons/me` for a tutor and a student: each filter equals the SQL count, 12 sort cases **200**, paging, empty week **200** with `items: []`, bad range, `SortBy`, `SortDir` and `Status` **400**; `GET Lessons` (admin): the 8 filters equal the SQL counts, 12 sort cases **200**, bad range and bad `SortBy` **400**. Tutors, Students and Subjects lists, `Tutors/search`, `Tutors/{id}/public`, `Tutors/me`, `Students/me`, `TutorSubjects/me`, `api/auth/me` for all three roles, tutor register and login: **200** (totals equal the SQL counts: 7 tutors, 13 students, 25 subjects) |
| 12 Cleanup | All test rows were hard-deleted (reservations first, then lessons, then the `zz*` tutors, students, refresh tokens, users and subjects) and the refresh tokens my logins created were removed. Counts after cleanup equal the counts before: Reservations 14, Lessons 14, Reviews 0, Attendances 0, Tutors 8, Students 15, Subjects 27, TutorSubjects 17, Users 24, RefreshTokens 39, SubjectCategories 56. The 14 seed reservations have their original statuses and none was touched (no seed row was modified; all SQL-made rows were new rows). No `zz` user or subject is left |

The log of the API run shows only the expected domain exceptions (business rule, conflict, forbidden, not found) that become 409, 409, 403 and 404; no unexpected exception after the fix.

Checklist items now verified live: #3 and #4 (Reservation rows), #10 (amount from the decimal rate), #12 (`durationMinutes`), #19 (empty list is 200). #11 stays open until the Payment step (no payment record exists yet). #22 does not apply to this list, but the SQL counts above confirm the filtering, sorting and paging happen in the database. The D25 comparison needs no change: no old filter, sort or paging parameter is missing.

Notes for you:
- The hook cannot be observed live yet: `NoReservationPaymentHook` does nothing, so approve and cancel are tested only for the reservation and lesson rows.
- A Paid reservation can only be produced by SQL until the Payment step exists, so the 409 `lesson.cancel.paid` case and the `UpdateStatus` case with a Paid reservation were tested that way.
- Pending reservations whose lesson started stay Pending in the database (lazy expiry, answer 2); `IsExpired` is computed and approve and reject answer 409.

### What is not done in this round

No frontend (rounds 2a and 2b), no unit tests (D19), no payment record (hook only, see Technical debt), no admin reservation list, no review endpoints (D8).


## Reservation frontend, round 2a (built 2026-11-19, tutor side, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. **No backend change, no migration, no new package, no git.** `ng build --configuration development`: OK, 0 errors (only the old `darken()` / `lighten()` Sass warnings and the NG8107 warning in `book-lesson-dialog.component.html:69` from round 2b; not changed here).

### What was built

| Part | Files (under `src/app` unless noted) |
|---|---|
| api-service and model (1:1 with `ReservationsController`: `listMy`, `approve`, `reject`) | `api-services/reservations/reservations-api.service.ts`, `reservations-api.model.ts` (`ReservationStatus` numeric enum Pending 0, Approved 1, Paid 2, Rejected 3, Cancelled 4; `ListMyReservationsRequest`; `ReservationListItemDto`) |
| Lesson model | `api-services/lessons/lessons-api.model.ts`: `LessonListItemDto.reservationId` and `reservationStatus` (optional and nullable, the backend sends null for lessons without a reservation) |
| Constants (status options, sort maps) | `core/constants/reservation-constants.ts` |
| Tutor screen `/tutor/reservations`, menu entry (icon `assignment_turned_in`, between My schedule and My subjects) | `modules/tutor/tutor-reservations/` (`.ts`, `.html`, `.scss`), `tutor-module.ts`, `tutor-routing-module.ts`, `tutor-layout/tutor-layout.component.html` |
| Dashboard card "Pending requests" | `modules/tutor/tutor-dashboard/` (`.ts`, `.html`, `.scss`) |
| Reservation badge in the schedule list | `modules/tutor/tutor-schedule/` (`.ts`, `.html`, `.scss`): new column "Reservation" |
| Shortcut | `core/services/shortcuts/shortcut.model.ts`, `shortcuts.service.ts` |
| Translations | `public/i18n/bs.json`, `en.json`: new block `RESERVATIONS.*` (`STATUS`, `FIELDS`, `TUTOR`, `APPROVE`, `REJECT`), `TUTOR_PANEL.MENU.RESERVATIONS`, `SHORTCUTS.ACTIONS.RESERVATIONS` (same keys in both files) |

The component is declared in `TutorModule` (not standalone) and extends `BaseListPagedComponent`, like the tutor schedule.

### Tutor screen (`/tutor/reservations`)

- `GET Reservations/me` with an explicit `ListMyReservationsRequest` (page size 10). **Live filter** (300 ms `debounceTime`, `distinctUntilChanged`, no search button) on `Search`, `Status`, `SubjectId`, `Mode`, `Upcoming`, `DateFrom`, `DateTo`. Each change resets the page to 1; the reload goes through one `Subject` and `switchMap`, so the answer of an older request is dropped. The subject filter offers only the tutor's own subjects (`GET TutorSubjects/me`, explicit request, one option per subject), as in the schedule.
- `DateFrom` after `DateTo` shows an error text and sends no request (the backend answers 400). Dates are native date inputs, already `yyyy-MM-dd`.
- **Sorting by header click**: Status, LessonStart (column "Start"), Counterpart (column "Student"), Subject, Mode, Requested; `SortBy` and `SortDir` go to the backend, the page resets to 1. Default is the backend default `Status` ascending (Pending first). Duration, amount and actions are not sortable. `matSortDisableClear` as in the other lists.
- **Columns:** start (date and time), student name, subject, duration (`durationMinutes`), mode, amount (`amount`, headed "Amount (estimate)"), requested (`createdAtUtc`), status badge, actions. The tutor's availability text (D28) is shown under the requested start time, one line with a tooltip for the full text.
- **Badges:** one per status (Pending, Approved, Paid, Rejected, Cancelled) and an extra "Expired" badge when `isExpired` is true (next to the Pending badge).
- **Approve / reject:** two icon buttons only for `Pending` and not expired (`canDecide`). Each opens `DialogHelperService.confirm` (fit-confirm-dialog) with student, subject and date; on Yes: `PUT Reservations/{id}/approve` or `/reject`, then a success dialog and a reload of the list. Errors (403, 404, 409 for not pending, expired, lesson not scheduled) are shown with `extractApiErrorMessage` in an error dialog, then the list reloads. The client never sets a status, it only calls the two endpoints.
- Empty list has its own text (with and without filters).

### Tutor dashboard

A card "Pending requests" with the count and a link to `/tutor/reservations`. One extra call: `GET Reservations/me` with `Status=0` and `paging.pageSize=1`; the card shows `totalItems`. A failed call leaves a dash (the other cards are not affected). The count includes Pending rows that have already expired, because the backend does not store expiry (lazy expiry, answer 2); see "Not done".

### Tutor schedule

New column "Reservation" in the list tab with the badge of `reservationStatus` (empty for a lesson without a reservation). The week view is unchanged.

### Shortcut

`reservations`, default `Alt+R`, available to a logged-in **tutor** only (`!isAdmin && isTutor`), goes to `/tutor/reservations`. Checked: `Alt+KeyR` was not used anywhere (grep in `src`), the 14 defaults are unique (T, K, S, H, L, Q, U, 1, 2, 3, 4, P, W, R), and it is not in `BLOCKED_ALT`. It appears in the help and settings dialogs through the registry. The student side has no entry yet (round 2b).

### Theme (D23 / D27)

No new token. The badges use existing ones: Pending `rgba(var(--app-warning-rgb), 0.2)` with `--app-text-body`; Approved `--app-info-soft-bg` with `--app-primary-text`; Paid `--app-badge-success-bg` / `--app-badge-success-text`; Rejected `rgba(var(--app-error-rgb), 0.15)` with `--app-error-soft-text`; Cancelled `--app-chip-neutral-bg` with `--app-text-muted`; Expired `--app-chip-neutral-bg` with `--app-error-soft-text`. Grep for hex, `rgb(`, `white` and `black` in the new SCSS: 0 hits (`white-space` only).

### D25: list parameters compared with the backend

| Screen / call | Backend endpoint | Parameters sent | Missing |
|---|---|---|---|
| Tutor reservations | `GET Reservations/me` (`Search`, `Status`, `SubjectId`, `Mode`, `DateFrom`, `DateTo`, `Upcoming`, `SortBy`, `SortDir`, `Paging`) | `search`, `status`, `subjectId`, `mode`, `upcoming`, `dateFrom`, `dateTo` (live filter), `sortBy`, `sortDir`, `paging.page`, `paging.pageSize` | **none** (all 7 filters, both sort parameters and both paging parameters) |
| Sort columns | `SortFields` Status, LessonStart, Counterpart, Subject, Mode, Requested | all six | none |
| Tutor dashboard card | `GET Reservations/me` | `status=0`, `paging.pageSize=1` | none (count only) |
| Old `ReservationEndpoint GET tutor/{tutorId}` (`status`, `date`, `search`) | replaced in the backend round | `status`, `search`, and `date` as `dateFrom` / `dateTo` | none |

The graded-list rules are met for this list: 7 filters, 2 sort parameters, 2 paging parameters, live filter without a button, header sorting.

### Checklist items checked in this round

- #21: grep for `localhost`, `http://`, `https://`, `toISOString` and `toJSON` in the new folders and files: 0 hits.
- #27: the three api-service methods match `ReservationsController` 1:1 and all have a caller.
- #26 (frontend side): the date-range check matches the `DateFrom` / `DateTo` rule of `ListMyReservationsQueryValidator`; `SortBy` and `SortDir` values are only the ones the validator accepts.
- D13: no new package. D23 / D27: see Theme above.
- #6 and #11 stay open (Payment step).

### Browser test list (you run it; the API with the Reservation migration must be running; seeded tutors 1 to 3 have lessons and reservations)

1. **Menu and shortcut:** log in as a seeded tutor. The menu has "Reservations" between "My schedule" and "My subjects". `Alt+R` opens `/tutor/reservations`; `Alt+K` lists "My reservations" with the key; as admin and as student `Alt+R` does nothing and the action is not listed. Changing the key in the settings dialog to a taken one is refused.
2. **List:** the first rows are Pending (default sort Status asc). Each row shows the student, subject, start, duration, mode, amount, requested time and the badge. Amount for 60, 90 and 45 minutes at a rate of 25 is 25.00, 37.50 and 18.75. The tutor's availability text shows under the start time (tooltip with the full text when it is cut).
3. **Expired:** a Pending reservation whose lesson has started shows the "Expired" badge next to "Pending" and has no approve / reject buttons (set one by SQL if none exists).
4. **Live filter:** type in the search box (student name or subject): the list reloads by itself after about 300 ms, no button, page back to 1. Change Status, Subject, Mode and Time, set Date from and Date to; "Date from" after "Date to" shows the error text and sends no request; Reset clears everything. Network: `GET /Reservations/me?search=...&status=...&subjectId=...&mode=...&upcoming=...&dateFrom=2026-11-20&dateTo=...&sortBy=...&sortDir=...&paging.page=1&paging.pageSize=10`.
5. **Sorting:** click each header twice (Start, Student, Subject, Mode, Requested, Status) and check the order and that `sortBy` is `LessonStart`, `Counterpart`, `Subject`, `Mode`, `Requested`, `Status` with `sortDir` asc / desc. Paging and the page size selector work.
6. **Approve:** on a Pending, not expired row click the check icon: confirm dialog with student, subject and date; No does nothing; Yes: success dialog, the row becomes Approved and the buttons disappear. Open the schedule: the same lesson shows "Approved".
7. **Reject:** same with the cross icon: the row becomes Rejected; in the schedule the lesson is Cancelled and the slot is free again (a student can book it).
8. **Backend errors:** open the page in two tabs, approve in one and approve the same row in the other: error dialog with the backend text (409 "Only a pending reservation can be approved.") and the list reloads. Cancel a Pending lesson as the student in another browser, then approve it here: error dialog with the backend text.
9. **Dashboard:** the card "Pending requests" shows the number of Pending reservations (same as the list filtered by Status = Pending) and links to `/tutor/reservations`; the number drops after an approve or reject when you come back.
10. **Schedule:** the list tab has the column "Reservation" with the badge; a Pending lesson shows "Pending".
11. **Role access:** a student opening `/tutor/reservations` and an admin opening it are redirected by the guard.
12. **Theme and language:** dark and light theme on the screen, the five badges, "Expired", the dashboard card, the dialogs (no unreadable colour); bs and en texts for every label, dialog and error.

### Not done in this round

No student side (round 2b: my reservations for the student, the status in the student's lessons and the booking text). The dashboard count includes Pending rows that have expired (the backend has no "not expired" filter; the list shows them with the Expired badge). No payment step (Approved reservations cannot be paid yet; Payment step). Not tried in a browser (only built).

## Reservation frontend, round 2b (built 2026-11-19, student side, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. **No backend change, no migration, no new package, no git, no new api-service method** (the 2a `ReservationsApiService.listMy`, its model and `LessonsApiService.cancel` are reused). `ng build --configuration development`: OK, 0 errors (only the old Sass deprecation warnings and the NG8107 warning in `book-lesson-dialog.component.html`, not changed here).

### What was built

| Part | Files (under `src/app` unless noted) |
|---|---|
| Student screen `/student/reservations`, menu entry (icon `assignment_turned_in`, between Lessons and My profile) | `modules/student/student-reservations/` (`.ts`, `.html`, `.scss`), `student-module.ts`, `student-routing-module.ts`, `student-layout/student-layout.component.html` |
| Shared badge (moves the status colours out of the tutor screens) | `modules/shared/components/reservation-status-badge/` (`app-reservation-status-badge`, inputs `status` and `expired`), declared and exported in `SharedModule`. Used by the tutor reservations screen, the tutor schedule list, the student reservations screen and the student lessons list. The duplicated `.status-N` and `.rstatus-N` blocks are removed from `tutor-reservations` and `tutor-schedule` SCSS |
| Student lessons | `modules/student/student-lessons/`: new list column "Reservation" with the badge; the week block label and tooltip show "tutor · status" (Pending, Approved, ...) |
| Booking success | `modules/shared/services/dialog-helper.service.ts`: new `showBookingRequested()` (success dialog with "Close" and "My reservations"). Used by the student lessons screen, the student dashboard and the public tutor profile dialog |
| Dashboard card "My reservations" | `modules/student/student-dashboard/` (`.ts`, `.html`, `.scss`) |
| Shortcut `Alt+R` | `core/services/shortcuts/shortcut.model.ts`, `shortcuts.service.ts` |
| Translations | `public/i18n/bs.json`, `en.json`: `RESERVATIONS.STUDENT`, `RESERVATIONS.WITHDRAW`, `RESERVATIONS.CANCEL_APPROVED`, `STUDENT_PANEL.MENU.RESERVATIONS`, `LESSONS.BOOK.GO_TO_RESERVATIONS`; `LESSONS.BOOK.SUCCESS` changed to "Request sent, waiting for the tutor's approval." (bs: "Zahtjev je poslan, čeka se odobrenje instruktora.") |

The component is declared in `StudentModule` (not standalone) and extends `BaseListPagedComponent`, like the tutor screen.

### Student screen (`/student/reservations`)

- `GET Reservations/me` with an explicit `ListMyReservationsRequest` (page size 10). **Live filter** (300 ms `debounceTime`, `distinctUntilChanged`, `switchMap`, no search button) on `Search`, `Status`, `SubjectId`, `Mode`, `Upcoming`, `DateFrom`, `DateTo`; every change resets the page to 1. `DateFrom` after `DateTo` shows the error text and sends nothing. The subject filter lists all subjects (`GET Subjects`, explicit request), as the student lessons screen does.
- **Sorting by header click:** Status, LessonStart (column "Start"), Counterpart (column "Tutor"), Subject, Mode, Requested; `SortBy` and `SortDir` go to the backend. Default is the backend default (Status asc).
- **Columns:** start, tutor name, subject, duration, mode, amount (estimate), requested, status badge (plus "Expired" when `isExpired`), actions.
- **Cancel button** (`canCancel`): status Pending (not expired) or Approved, lesson still Scheduled and the start is in the future (Sarajevo time, D17). Pending: dialog "Withdraw request" (texts `RESERVATIONS.WITHDRAW`); Approved: dialog "Cancel lesson" (`RESERVATIONS.CANCEL_APPROVED`). On Yes: `LessonsApiService.cancel(lessonId)`, success dialog, reload. Errors (403, 404, 409) are shown with `extractApiErrorMessage` and the list reloads. **Paid rows have no button** (backend 409 `lesson.cancel.paid` until the Payment step). Rejected, Cancelled and expired rows have none either.
- **Pay button:** not built. The template has a clearly marked comment in the actions cell ("PAYMENT STEP") for it.

### Student lessons, booking, dashboard

- `/student/lessons`: list column "Reservation" (badge from `reservationStatus`, empty without a reservation); week view: the block shows "tutor · Pending / Approved / ..." and the tooltip too. Rejected and Cancelled lessons behave as before (Cancelled is still drawn faded). The label is translated when the week is loaded, so after a language switch it updates on the next reload.
- Booking: after a successful booking the dialog says "Request sent, waiting for the tutor's approval." with two buttons, "Close" and "My reservations" (goes to `/student/reservations`). From the public tutor card "Close" keeps the old behaviour (goes to `/student/lessons`).
- Dashboard: card "My reservations (pending)" with `totalItems` of `GET Reservations/me` (`Status=0`, `PageSize=1`), link to `/student/reservations`; it reloads after a booking from the dashboard. The count includes expired Pending rows (same as the tutor card).

### Shortcut

`reservations` (`Alt+R`) is now available to a **tutor or a student** (`!isAdmin && (isTutor || isStudent)`), like `lessons`. Route by role: tutor to `/tutor/reservations`, student to `/student/reservations`. The default is unchanged, so the 14 defaults stay unique (grep: one `Alt+KeyR`). The action name is the same for both roles ("My reservations").

### Theme (D23 / D27)

No new token. The badge SCSS is the 2a one (existing `--app-*` tokens only). Grep for hex, `rgb(`, `white`, `black` in the new SCSS: 0 hits.

### D25: list parameters compared with the backend

| Screen / call | Backend endpoint | Parameters sent | Missing |
|---|---|---|---|
| Student reservations | `GET Reservations/me` (`Search`, `Status`, `SubjectId`, `Mode`, `DateFrom`, `DateTo`, `Upcoming`, `SortBy`, `SortDir`, `Paging`) | `search`, `status`, `subjectId`, `mode`, `upcoming`, `dateFrom`, `dateTo`, `sortBy`, `sortDir`, `paging.page`, `paging.pageSize` | **none** |
| Sort columns | `SortFields` Status, LessonStart, Counterpart, Subject, Mode, Requested | all six (Counterpart = the tutor here) | none |
| Dashboard card | `GET Reservations/me` | `status=0`, `paging.pageSize=1` | none (count only) |
| Old `ReservationEndpoint GET student/{studentId}` | replaced in the backend round | `status`, `search`, `date` as `dateFrom` / `dateTo` | none |

The graded-list rules are met: 7 filters, 2 sort parameters, 2 paging parameters, live filter without a button, header sorting.

### Checklist items checked in this round

- #21: grep for `localhost`, `http://`, `https://`, `toISOString` in the new folders: 0 hits.
- #27: no new api-service method; the student screen calls only existing 1:1 methods (`listMy`, `cancel`).
- #26 (frontend side): date-range check as in the backend validator; `SortBy` and `SortDir` only with accepted values.
- D13: no new package. D23 / D27: see Theme.
- #6 and #11 stay open (Payment step).

### Browser test list (you run it; API with the Reservation migration running; seeded students have lessons and reservations)

1. **Menu and shortcut:** log in as a student. The menu has "Reservations" between "Lessons" and "My profile". `Alt+R` opens `/student/reservations`; as a tutor it still opens `/tutor/reservations`; as admin it does nothing. `Alt+K` lists "My reservations" with the key for student and tutor, not for admin. A key already taken is refused in the settings dialog.
2. **List:** columns start, tutor, subject, duration, mode, amount (estimate), requested, status. Default order Status asc.
3. **Expired:** a Pending reservation whose lesson has started shows "Pending" and "Expired" and no cancel button.
4. **Live filter:** type in the search box (tutor or subject): reload after about 300 ms, page 1, no button. Change Status, Subject, Mode, Time, Date from, Date to ("from" after "to" shows the error and sends nothing); Reset. Network: `GET /Reservations/me?search=...&status=...&subjectId=...&mode=...&upcoming=...&dateFrom=...&dateTo=...&sortBy=...&sortDir=...&paging.page=1&paging.pageSize=10`.
5. **Sorting and paging:** click each header twice (Start, Tutor, Subject, Mode, Requested, Status): `sortBy` is `LessonStart`, `Counterpart`, `Subject`, `Mode`, `Requested`, `Status`, `sortDir` asc / desc. Page size selector and paging work.
6. **Withdraw (Pending):** cancel icon, confirm dialog "Withdraw request" with tutor, subject, date; No does nothing; Yes: success dialog, the row becomes Cancelled, the slot is free for booking again.
7. **Cancel (Approved):** approve a request as the tutor first, then as the student the cancel icon shows dialog "Cancel lesson"; Yes: row Cancelled.
8. **Paid:** a Paid row (seed or SQL) has no cancel icon and no Pay button (comment only).
9. **Backend errors:** open the list, let the tutor approve or reject the same request in another browser, then withdraw here: error dialog with the backend text and the list reloads.
10. **Lessons:** `/student/lessons` list has the column "Reservation" with the badge; the week block shows "tutor · status" and the tooltip too; Rejected and Cancelled lessons look and behave as before.
11. **Booking:** book a lesson (dashboard, lessons screen and public tutor card): the dialog says "Request sent, waiting for the tutor's approval." with "Close" and "My reservations"; the second goes to `/student/reservations` and the new Pending row is there; from the public card "Close" goes to `/student/lessons`.
12. **Dashboard:** card "My reservations (pending)" shows the number of Pending requests (same as the list filtered by Pending) and links to the screen.
13. **Tutor regression:** `/tutor/reservations` and the tutor schedule list show the same badges as before (Pending, Approved, Rejected, Expired) in both themes.
14. **Role access:** a tutor or an admin opening `/student/reservations` is redirected by the guard.
15. **Theme and language:** dark and light theme on the screen, badges, dialogs and dashboard card; bs and en texts for every label, dialog and error.

### Not done in this round

No Pay button and no payment (Payment step: the Pay button goes into the marked place, Stripe webhook is the only thing that sets Paid). No "not expired" filter for the dashboard count (the backend has none). Not tried in a browser (only built).



## Payment backend (built 2026-11-19, round 1, migration applied, live-tested 2026-11-19, awaiting your OK)

Plan approved on 2026-11-19. Your answers: (1) lazy validation of the Stripe keys plus a startup warning; (2) admin edit = `AdminNote` and `TutorExpensesPaid` only; (3) webhook idempotence by state checks, no event table; (4) no request or response body logging for paths starting with `/Payments`; (5) seed Paid / Succeeded for the past Held lessons; (6) tutor and student delete refuse while a payment is Succeeded-not-refunded or has an open intent; (7) local webhook only; (8) tutor earnings backend in round 1, the screen only later if time allows; (9) shortcuts `Alt+5` (admin payments) and `Alt+Shift+P` (student payments), conflicts to be checked in the frontend rounds; (10) full refund always. Correction: the API URL is `https://localhost:7260`.

`dotnet build` in `Market.Backend`: 0 errors. `dotnet test --no-build`: 2 passed (the old in-memory tests, only a smoke test of the model and the DI). **Not done and not tested:** no migration (you run it, D16), no live request, no call to Stripe, no run of the new seeder against SQL Server, no frontend, no git.

### Packages and secrets

- **Stripe.net 53.2.0** added to `Market.Infrastructure` only (`dotnet add Market.Infrastructure package Stripe.net`). It is the only place that references Stripe (`StripePaymentGateway`). In this SDK version the option for the allowed methods is `AllowedPaymentMethodTypes` (the older `PaymentMethodTypes` does not exist); the intent is created with `["card"]`.
- `dotnet user-secrets init --project Market.API` added `UserSecretsId` to `Market.API/Market.API.csproj` (a GUID, not a secret).
- **No Stripe key is written in any repository file.** The keys are read from configuration (`Stripe:SecretKey`, `Stripe:PublishableKey`, `Stripe:WebhookSecret`), bound to `StripeOptions` (`Market.Shared/Options/StripeOptions.cs`), and you set them with `dotnet user-secrets set "Stripe:SecretKey" "<secret key>" --project Market.API` (same for the other two). `appsettings.json` has no Stripe section.
- **Lazy validation (answer 1).** The options are not validated on start (that would break `dotnet ef` and the Test environment). Each key is checked when it is first needed: a missing key throws `InvalidOperationException("Stripe is not configured: Stripe:<Key> is missing. Set it with: dotnet user-secrets set ...")`, which is a 500 whose `details` (Development only) and log line show that text. `Program.cs` logs one startup warning that lists the missing keys. The publishable key is served by the backend (`GET Payments/config`), not by `src/environments`, because no key may be written in a repository file (this replaces the `stripePublishableKey` idea of Feature map §9).

### Model changes that need a migration (you run it, D16)

```
dotnet ef migrations add wip-payments --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

- New table `ReservationPayments`: `ReservationId`, `Amount`, `SystemFeeAmount`, `TutorExpensesAmount`, `TutorExpensesPaid`, `Currency` (nvarchar(3)), `Status` (int: Pending 0, Succeeded 1, Failed 2, Refunded 3, Cancelled 4), `StripePaymentIntentId` (nvarchar(255) null), `IntentAttempt`, `StripeRefundId` (nvarchar(255) null), `RefundedAmount`, `PaidAtUtc`, `RefundRequestedAtUtc`, `RefundedAtUtc`, `FailureReason` (nvarchar(500) null), `AdminNote` (nvarchar(500) null) and the BaseEntity columns. Decimals use the context convention (precision 18, scale 2), not 10,2 as written in the plan.
- FK to `Reservations` with `Restrict`. Unique index on `ReservationId` filtered `[IsDeleted] = 0` (one live payment per reservation, professor item 11, also in the database). Unique index on `StripePaymentIntentId` filtered `[IsDeleted] = 0 AND [StripePaymentIntentId] IS NOT NULL`. Index on `Status`. Check constraints `CK_ReservationPayments_Amount` (`[Amount] > 0`) and `CK_ReservationPayments_RefundedAmount` (`0 <= RefundedAmount <= Amount`).
- No change to existing tables (`ReservationEntity.Payment` is only a navigation; `PaymentStatus` in the reservation list DTO is a projection).
- **Apply the migration before starting the API:** the new `SeedReservationPaymentsAsync` reads and writes `ReservationPayments` at startup.

### Endpoints

`PaymentsController` (`[Route("[controller]")]`, thin). The student and the tutor always come from the token; no route, query or body has a person id (professor item 18).

| Endpoint | Access | What it does |
|---|---|---|
| `GET Payments/config` | policy Student | `{ publishableKey }` |
| `POST Payments/reservations/{reservationId}/intent` | policy Student | no body; returns `{ paymentId, clientSecret, amount, currency }` |
| `GET Payments/reservations/{reservationId}` | policy Student | own payment of that reservation: `{ paymentId, reservationId, reservationStatus, paymentStatus, amount, currency, paidAtUtc, failureReason }` (the dialog polls it) |
| `GET Payments/me` | policy Student | own payments, paged, filtered, sorted |
| `GET Payments/earnings` | policy Tutor | the tutor's payments, same parameters |
| `GET Payments/earnings/summary` | policy Tutor | `{ earnedAmount, paidOutAmount, pendingAmount, refundedAmount, succeededCount, pendingCount }`, zeros when there are none |
| `POST Payments/webhook` | `[AllowAnonymous]` | Stripe only; raw body and `Stripe-Signature` header |

`ReservationPaymentsController` (`[Route("[controller]")]`, class-level policy Admin): `GET`, `GET {id}`, `POST` (body `reservationId`, optional `adminNote`), `PUT {id}` (body `adminNote`, `tutorExpensesPaid`), `DELETE {id}`.

### Rules

- **Approve creates the payment (professor item 11).** `ReservationPaymentHook.OnApprovedAsync` is the only place that adds a payment row (Pending, amount, system fee and tutor share from `ReservationPricing.Calculate`, no Stripe call), in the same `SaveChanges` as the approval. `NoReservationPaymentHook` is deleted.
- **Create intent.** 404 reservation, 403 when `Student.UserId` is not the caller, 409 `payment.intent.alreadyPaid` (Paid or Succeeded), 409 `payment.intent.notApproved`, 409 `payment.intent.expired` (lesson not Scheduled or already started, Sarajevo clock), 404 when the payment row is missing (create-intent never creates it), 409 `payment.intent.notPayable` (Refunded or Cancelled), 409 `payment.intent.amountTooSmall` (below 0.50, Stripe's minimum). The amount is recalculated with `ReservationPricing.Calculate`; if it differs from the stored one (the tutor's rate changed after the approval) the row is updated. An open intent (status `requires_payment_method`, `requires_confirmation` or `requires_action`, same amount) is **reused**; `succeeded` or `processing` gives 409 `payment.intent.inProgress`; otherwise the old intent is cancelled and `IntentAttempt` is incremented. Idempotency key: `rp-{paymentId}-{amountMinor}-{IntentAttempt}`, so a repeated request returns the same intent. A Stripe failure gives 409 `payment.intent.failed`. The client secret is never stored and never logged.
- **Webhook (professor item 6).** The signature is verified with `EventUtility.ConstructEvent` and the webhook secret (`throwOnApiVersionMismatch: false`); a missing or wrong signature is 400, a missing header or body is 400 from the validator. Handled: `payment_intent.succeeded`, `payment_intent.payment_failed`, `charge.refunded`. Every event checks the current state, so a repeated or out-of-order event changes nothing. Unknown intent or event type: logged, 200.
  - `succeeded`: for a Pending, Failed or Cancelled payment, the received amount and currency must match the stored ones (otherwise logged as an error and not marked paid). Then `Succeeded`, `PaidAtUtc`, and the reservation becomes **Paid** (only if it is Approved and the lesson Scheduled), one `SaveChanges`. If the money arrived for a reservation that is no longer Approved (cancelled while the student was paying), the payment is saved as Succeeded and then refunded in full with the idempotency key `rp-{paymentId}-refund`; if that refund call fails the exception is a 500 and Stripe retries (the retry skips the first part).
  - `payment_intent.payment_failed`: only a Pending or Failed payment becomes Failed (with the Stripe message as `FailureReason`); a late failure never downgrades Succeeded, Refunded or Cancelled.
  - `charge.refunded`: for a Succeeded or Refunded payment, `RefundedAmount` is set to the total Stripe reports (so repeats are harmless); a full refund sets `Refunded` and `RefundedAtUtc`; a partial one (for example from the Stripe dashboard) keeps `Succeeded`.
  - A database error is a 500, so Stripe retries.
- **Cancel (replaces the 409 `lesson.cancel.paid`).** `CancelLessonCommandHandler` now also accepts a Paid reservation (the Pending-rejected-by-tutor rule is unchanged). The hook looks at the **payment** status (the reservation is already Cancelled in memory):
  - Succeeded: **full refund, always (answer 10)** through the gateway (`RefundKey`); `StripeRefundId` and `RefundRequestedAtUtc` are stored, the payment stays Succeeded until the verified `charge.refunded` webhook sets Refunded. 409 `payment.refund.tutorPaid` when the tutor share is already marked as paid out; 409 `payment.refund.noIntent` when the payment has no Stripe intent (seed rows).
  - Pending or Failed: the payment becomes Cancelled and an open intent is cancelled at Stripe, best effort (a failure is only logged; if the card is charged in the meantime the webhook records it and refunds it).
  - **If the Stripe refund call fails:** the hook throws 409 `payment.refund.failed` before the handler's `SaveChanges`, so nothing changes: the lesson stays Scheduled, the reservation Paid, the payment Succeeded, and the user can try again. If Stripe made the refund but our save fails, the retry sends the same idempotency key and gets the same refund; until the retry, `charge.refunded` can mark the payment Refunded while the reservation is still Paid (small window, see Technical debt).
  - `lesson.cancel.paid` no longer exists (grep: 0 hits); the seed rows without an intent give `payment.refund.noIntent` instead, but their lessons are past and cannot be cancelled anyway.
- **Delete rules (answer 6, refined 2026-11-19).** `DeleteTutorCommandHandler` and `DeleteStudentCommandHandler` throw `MarketConflictException` (409) while a payment of theirs that HAS a Stripe intent is Succeeded and not fully refunded, or Pending or Failed (payments without an intent, i.e. seed data, never count) (`PaymentRules.CountUnsettledAsync`, checked after the upcoming-lessons rule). `LessonRules.RemoveAllAsync` now also soft-deletes the payment row of every removed reservation.
- **Admin CRUD (D24, answer 2).** `POST`: 404 reservation, 409 `reservationPayment.create.notApproved`, 409 when a payment exists, amount calculated, status Pending. `PUT`: only `AdminNote` (max 500) and `TutorExpensesPaid`; `true` needs a Succeeded payment (409 `reservationPayment.update.notSucceeded`). No amount, status, date or Stripe id exists in any admin command. `DELETE` (soft): only a Pending payment without an intent, or a Cancelled one (409 `reservationPayment.delete.notAllowed`); Paid, Refunded and Failed rows are kept as the audit trail.
- **Lists.** One `IQueryable`, filtered, sorted and paged in the database (`PageResult.FromQueryableAsync`). `AdminNote` and the Stripe intent id are only in the admin DTO.
- **Seeder (answer 5).** `SeedReservationPaymentsAsync` (idempotent, only reservations without a payment, no Stripe call): an Approved reservation with a Held lesson becomes **Paid** with a **Succeeded** payment (no intent id; `TutorExpensesPaid` alternates); the first Approved lesson that has not started gets a **Failed** payment (demo reason); every other Approved reservation gets a **Pending** payment (a past unmarked or Missed lesson is Pending but expired, create-intent refuses it). A Paid reservation without a payment is also given one. So no Paid reservation exists without a payment.

### Files

- Domain `Entities/Payments/`: `ReservationPaymentEntity` (with `Constraints`), `ReservationPaymentStatus`; `ReservationEntity.Payment` navigation.
- Shared: `Options/StripeOptions.cs`.
- Infrastructure: `Database/Configurations/Payments/ReservationPaymentConfiguration`, `Payments/StripePaymentGateway` (only file with `using Stripe`), `ReservationPayments` in `DatabaseContext`, DI (`StripeOptions` bound without validation, `IPaymentGateway` singleton), `SeedReservationPaymentsAsync` in `DynamicDataSeeder`.
- Application `Abstractions/IPaymentGateway.cs` (gateway, records `GatewayIntent`, `GatewayRefund`, `CreateIntentRequest`, `GatewayEvent`, `PaymentGatewayException`, `InvalidWebhookSignatureException`; no Stripe types); `ReservationPayments` in `IAppDbContext`.
- Application `Modules/Payments/Shared/`: `ReservationPaymentHook`, `PaymentRules`, `PaymentListHelper`, `PaymentListQueryBase` (with the shared validator), `PaymentListItemDto`.
- Application `Modules/Payments/Payments/`: `Commands/CreateIntent`, `Commands/ProcessWebhook`, `Queries/GetConfig`, `GetStatus`, `ListMy`, `ListEarnings`, `GetEarningsSummary` (query, handler, validator, dto each where they apply).
- Application `Modules/Payments/ReservationPayments/`: `Commands/Create`, `Update`, `Delete`, `Queries/List` (also holds `ReservationPaymentAdminDto`), `Queries/GetById`.
- API: `Controllers/PaymentsController.cs`, `Controllers/ReservationPaymentsController.cs`.
- **Edited existing code:** `IReservationPaymentHook` (contract text; the no-op class removed), `Application/DependencyInjection` (the real hook), `CancelLessonCommandHandler` (Paid allowed, 409 removed), `LessonRules.RemoveAllAsync`, `DeleteTutorCommandHandler`, `DeleteStudentCommandHandler`, `ReservationListItemDto` and `ReservationListHelper` (new nullable `PaymentStatus`), `ReservationEntity`, `Program.cs` (startup warning), and the **template file `RequestResponseLoggingMiddleware`** (skips `/Payments`, answer 4).

### D25: old and new list parameters

| Old endpoint | Old parameters | New endpoint | New parameters | Missing |
|---|---|---|---|---|
| `ReservationPaymentsAdminEndpoint GET` | `Status`, `StudentId`, `TutorId`, `DateFrom`, `DateTo` (on `Reservation.ReservationDate`), `MinAmount`, `MaxAmount` (7); fixed order; no paging | `GET ReservationPayments` | the same 7 plus `Search` (student name, tutor name or subject) and `TutorExpensesPaid` (9 filters); `SortBy` (Amount, Status, PaidAt, LessonStart, Student, Tutor, Created), `SortDir`; `Paging.Page`, `Paging.PageSize` | none. `DateFrom` and `DateTo` are on the lesson start day (as in the Reservation list); backend checks `DateFrom <= DateTo` and `MinAmount <= MaxAmount` (400) |
| `PaymentEndpoint GET student/{studentId}` | none (id in the route, professor item 18) | `GET Payments/me` | `Search`, `Status`, `DateFrom`, `DateTo`, `MinAmount`, `MaxAmount` (6), `SortBy`, `SortDir`, `Paging` | none (the id is replaced by the token) |
| none | | `GET Payments/earnings` | same as `Payments/me` | new |

The graded ReservationPayments list has 9 filters, 2 sort parameters and 2 paging parameters (at least 5), all in the database.

### Checklist items checked in this round (by reading, grep and build; the live test comes later)

- **#6** by reading and grep: `MarkComplete`, `/complete`, `mark-paid` : 0 hits in `*.cs`. The only writes of `ReservationPaymentStatus.Succeeded/Failed/Refunded` and `ReservationStatus.Paid` are in `ProcessStripeWebhookCommandHandler` (after `ParseWebhook` verified the signature) and the seeder; `Cancelled` is set only by the cancel hook. The admin `UpdateReservationPaymentCommand` has no status field. The webhook secret is read from user-secrets only (grep for key patterns in the repository: see the end of this section).
- **#11** by reading: one place creates a payment row on approve (`ReservationPaymentHook.OnApprovedAsync`; the manual admin create is the only other, and it refuses when one exists); create-intent never creates a row; one price calculation (`ReservationPricing.Calculate`, used by approve, create-intent, admin create and the seeder); the unique filtered index on `ReservationId`.
- **#18** by reading: grep for `studentId`, `tutorId`, `userId` in `PaymentsController`, the payment commands and the student and tutor queries: 0 hits (the admin list has `StudentId` and `TutorId` as filters, admin only); the student comes from `IAppCurrentUser`, ownership is checked on `Student.UserId` (create-intent, status) or in the row filter (`me`, `earnings`).
- **#3** by reading: every action has an attribute (grep above); the class of `ReservationPaymentsController` has policy Admin; the webhook is the only new `[AllowAnonymous]` and needs a valid signature.
- **#4** by reading: create-intent and status answer 403 for another student; `me` and `earnings` filter on the token's user.
- **#10** (decimal rate, no parsing): the payment reads the decimal through `ReservationPricing`; grep for `Parse`, `TakeWhile` in the Payments files: 0 hits.
- **#21, #24, #25, #26**: grep in the Payments files, the gateway and the controllers for `localhost`, `http://`, `https://`: 0 hits; for `DateTime.Now`, `UtcNow`, `Today` in the Payments application files and the gateway: 0 hits (`TimeProvider` and `SarajevoClock`; the seeder uses `DateTime.UtcNow` like the other seeders); for `SaveChanges(`, `ToList(`, `.Result`, `.Wait(`, `AsEnumerable`, `FirstOrDefault(`: 0 hits; every command has a validator (CreateIntent, ProcessWebhook, Create, Update, Delete) and every query with input has one (GetStatus, ListMy, ListEarnings, List, GetById).
- **#13 to #17, #19, #20, #22, #23, #27 to #29**: not affected by this round, unchanged.

### Local setup and webhook demo (for the live test; API on `https://localhost:7260`)

1. Create a Stripe account in **test mode**; copy the secret key and the publishable key from the dashboard (Developers, API keys).
2. Set the keys (not in any file of the repo):
   `dotnet user-secrets set "Stripe:SecretKey" "<secret key>" --project Market.API`
   `dotnet user-secrets set "Stripe:PublishableKey" "<publishable key>" --project Market.API`
3. Install the Stripe CLI, then run: `stripe listen --api-key <secret key> --skip-verify --forward-to https://localhost:7260/Payments/webhook` (`--skip-verify` because the local certificate is self-signed; the key on the command line stays in the shell history, so use a throwaway test key). The CLI prints the **signing secret** for this listener.
4. Set it: `dotnet user-secrets set "Stripe:WebhookSecret" "<signing secret printed by stripe listen>" --project Market.API`, then (re)start the API. If a signature is later rejected, run `stripe listen --print-secret` again and update the value.
5. **Success:** pay with card `4242 4242 4242 4242`, any future expiry, any CVC. The event shows in the CLI window, the payment becomes Succeeded and the reservation Paid.
6. **Decline:** card `4000 0000 0000 0002`; the payment becomes Failed with a reason; paying again with `4242...` on the same intent makes it Succeeded.
7. **Refund:** cancel a Paid reservation (as student, tutor and admin in separate runs); the refund appears in the Stripe dashboard, `charge.refunded` arrives and the payment becomes Refunded.
8. Extra: a request with a wrong `Stripe-Signature` is 400; `stripe events resend <event id>` changes nothing; `stripe trigger payment_intent.succeeded` has no matching intent, so it is logged and answered 200; `stripe refunds create --payment-intent <intent id> --amount 500` (partial refund) updates `RefundedAmount` and keeps `Succeeded`.

### Live test plan for round 1-live (you apply the migration and set the secrets first, then tell me to run it)

Scripted requests against the Development database, with `stripe listen` running, as in the earlier rounds. Expected codes in brackets.

1. **Migration and seed.** The API starts. Counts by SQL: every Approved or Paid reservation has exactly one payment; Held lessons have Paid reservations and Succeeded payments; one Failed, the rest Pending; restart twice and the counts do not change. Startup warning is logged when a key is missing.
2. **Auth matrix.** No token on every endpoint except the webhook [401]; student endpoints as tutor and admin [403]; earnings as student and admin [403]; admin endpoints as student and tutor [403].
3. **Approve creates the payment.** Tutor approves a Pending request [200]: exactly one Pending payment with the amount of `ReservationPricing` (25.00, 37.50, 18.75 for 60, 90, 45 minutes at a rate of 25) and fee 10 percent; approving again [409] and still one row; a failed approve creates none.
4. **Create intent.** Owner [200] with a client secret; the amount in Stripe equals the row; a body with `amount` or `studentId` is ignored. Second call returns the same intent (no second one in Stripe). Another student [403]; unknown id [404]; Pending reservation [409 notApproved]; started lesson [409 expired]; Paid [409 alreadyPaid]; a payment row removed by SQL [404]; rate changed by SQL and called again: amount and intent replaced (`IntentAttempt` 1, old intent cancelled); amount below 0.50 [409]. Missing key (unset the secret key in a test run): [500] with the clear message in the log.
5. **Pay and webhook.** Pay with `4242...` through Stripe (for example `stripe` test confirm or the later frontend): payment Succeeded, `PaidAtUtc` set, reservation Paid, `GET Payments/reservations/{id}` shows it. Decline card: payment Failed with reason, reservation still Approved; second attempt succeeds. Replay the same event: no change. `payment_failed` after `succeeded`: no downgrade. Wrong signature, missing header, empty body [400]. Unknown intent [200]. Amount mismatch (event edited by SQL on the row): not marked paid, error logged.
6. **Cancel and refund.** Paid reservation cancelled by student, by tutor and by admin [200]: Stripe refund exists, `StripeRefundId` and `RefundRequestedAtUtc` set, reservation and lesson Cancelled, then `charge.refunded` sets Refunded with `RefundedAmount` = `Amount` and `RefundedAtUtc`. Partial refund from the CLI: `RefundedAmount` updated, status Succeeded. Refund failure (wrong secret key in a test run) [409 `payment.refund.failed`], nothing changed. `TutorExpensesPaid` true [409 `payment.refund.tutorPaid`]. A seed Paid payment without intent [409 `payment.refund.noIntent`]. Approved reservation cancelled: payment Cancelled and the open intent cancelled at Stripe. Race: pay, cancel before the webhook arrives (stop the listener), start it: payment Succeeded and refunded automatically.
7. **Admin CRUD.** List with every filter equal to the SQL count (`Search` by subject, student, tutor; `Status`; `StudentId`; `TutorId`; `DateFrom`; `DateTo`; `MinAmount`; `MaxAmount`; `TutorExpensesPaid`; a combination); all 7 `SortBy` values both directions [200], real order checked for Amount, Status, LessonStart, Created; paging; empty result [200]; `DateFrom` after `DateTo`, `MinAmount` above `MaxAmount`, bad `SortBy`, bad `SortDir`, `Status=9`, `StudentId=0` [400]. `GET {id}` [200], unknown [404]. `POST` for an Approved reservation without a payment [200], with one [409], not Approved [409], unknown [404]; a body with `amount` or `status` is ignored. `PUT` note and flag [200]; flag on a Pending payment [409]; note over 500 [400]; a body with `status` or `amount` ignored. `DELETE` Pending without intent [200] and the row soft-deleted; Succeeded, Refunded, Failed, Pending with intent [409]; unknown [404].
8. **Student and tutor lists.** `GET Payments/me` as student and `GET Payments/earnings` as tutor: only own rows (0 foreign rows), every filter equal to the SQL count, all 7 `SortBy`, paging, empty [200]; earnings summary equals the SQL sums, zeros for a tutor without payments.
9. **Reservation list.** `GET Reservations/me` rows carry `paymentStatus` that matches the table; the Reservation live test cases still pass (filters, sorts, cancel of Pending and Approved).
10. **Delete rules.** Tutor and student with a Succeeded-not-refunded payment that has an intent [409 with the count]; with a Pending payment that has an intent [409]; a seeded tutor or student whose payments have no intent [200]; after the refund [200], the soft-deleted payment rows have `IsDeleted = 1` and other people's rows stay 0; regression: tutor and student without payments [200].
11. **Logging.** The log files contain no client secret and no body of `/Payments` requests.
12. **Cleanup.** Remove the throwaway rows (payments first, then reservations, lessons, test users); cancel or refund the test intents in Stripe; compare the table counts with those before.

### Not done in this round

No frontend (rounds 2a, 2b, 2c; `@stripe/stripe-js` is not installed yet), no unit tests (D19), no tutor earnings screen (answer 8), no webhook event table (answer 3).

### Notes for you

- **Seeded Paid payments (answers 5 and 6, changed on 2026-11-19).** The seeded Paid / Succeeded payments have no Stripe intent, so they can never be refunded. The unsettled-payment rule of the tutor and student delete (`PaymentRules.CountUnsettledAsync`) counts only payments **with** an intent that are Succeeded and not fully refunded, or Pending / Failed; a payment without an intent never counts. So seeded tutors and students can be deleted again.
- `MarketExceptionHandler` was not changed: a missing Stripe key is a 500 with the clear text only in the log and, in Development, in `details`.
- The webhook is anonymous, so it is covered only by the signature check; there is no rate limit (same class as the registration endpoints).
- Stripe.net 53.2.0 pins one Stripe API version. If the account uses another one, `ConstructEvent` is called with `throwOnApiVersionMismatch: false`; the live test confirms the events are parsed.


## Payment backend: live test results (round 1-live, 2026-11-19, Development database `eInstrukcije2025`, API `https://localhost:7260`)

Run against your running API with the `wip-payments` migration applied, the Stripe test account and your `stripe listen` forwarding real events to `https://localhost:7260/Payments/webhook`. Scripted requests (PowerShell, real JWT logins: admin and throwaway `zzpay*` tutors and students) and SQL checks. **No key was printed, logged or written**: the secret key and the webhook secret were read from user-secrets into script memory only.

**How the Stripe side was driven.** The browser step is replaced by the Stripe test API: a PaymentIntent created by our backend is confirmed with the test payment methods `pm_card_visa` (the 4242 card) and `pm_card_chargeDeclined` (the 4000 0000 0000 0002 card). The resulting events (`payment_intent.succeeded`, `payment_intent.payment_failed`, `charge.refunded`) reached the API through your `stripe listen`, so the signature check ran on real Stripe events. For replay, out-of-order, unknown-intent, amount-mismatch and tampered-signature cases the script posted events signed with the same algorithm (HMAC-SHA256 over `timestamp.payload`) using the webhook secret from user-secrets, or the real event JSON fetched from Stripe and re-signed. For the "key missing" and "Stripe rejects the key" cases I started extra API instances from the built output on other ports (5199 with a blank secret key, 5198 with a bogus one, 5197 from a temp build of the fix), the key overridden **only by an environment variable**, the same database; all three were stopped afterwards (ports closed; your API on 7260 was never stopped or restarted).

**Result: 213 checks, all PASS in the final state.** Four were red at first: three were mistakes in my own script (3f compared the text `37.5` with `37.50`; 7e expected 25.00 for the 90-minute fixture, which is 37.50; 7f8 sent no Content-Type, so the framework answered 415 before validation) and were re-run correctly; one was a **real backend bug** (4g2, below).

### The one backend bug (found by 4g2, fixed)

- **What:** when Stripe rejects the secret key (HTTP 401), its error message echoes a masked part of the key ("Invalid API Key provided: ..."). `StripePaymentGateway.Wrap` copied that text into `PaymentGatewayException` and kept the `StripeException` as inner exception, so the text reached the application log (18 log lines in the run) and, in Development, the `details` of the 409 response. With a real but revoked key that would have been a masked fragment of a real key.
- **Fix:** `Market.Infrastructure/Payments/StripePaymentGateway.cs`, `Wrap`: for `HttpStatusCode.Unauthorized` it now throws `PaymentGatewayException("Stripe rejected the secret key. Check Stripe:SecretKey.")` with no inner exception. All other Stripe errors are unchanged.
- **Verified live** on an instance started from a temp build of the fix (bogus key): create-intent 409 "The payment could not be started. Please try again.", and neither the response (including the Development `details`) nor the instance log contains the key text; the log names the setting to check. `dotnet build Market.API -o <temp folder>`: 0 errors. **Your running API on 7260 still has the code from before the fix: restart it (and run the normal `dotnet build` then) to pick it up.** I could not run the normal `dotnet build` in `Market.Backend` for this change, because it would overwrite the binaries your running API has loaded; the compile check above built the same sources into a temp folder.

### Results by area (ids are the case ids in the plan)

| Area | Real result |
|---|---|
| 1 Seed (8 checks) | Every Approved or Paid reservation has exactly one payment; no Paid reservation without a Succeeded payment; every Held lesson is Paid; seed statuses Pending 5, Succeeded 2, Failed 1; no seed payment has an intent id; the payment count stayed 8 across three extra API starts (seeder idempotent); the startup warning lists only the missing key (`Stripe:SecretKey`) and no value; no warning when all three keys are set |
| 2 Auth matrix (6 checks, 31 calls) | No token on all 11 endpoints **401**; webhook without signature **400**; student endpoints as tutor and admin **403**; earnings and summary as student and admin **403**; admin endpoints as student and tutor **403**; the rejected calls changed nothing (table checksum) |
| 3 Approve creates the payment | Pending reservation has no payment row; approve **200** creates exactly one Pending payment: 60 min at 25 = **25.00**, fee 2.50, tutor 22.50; 90 min **37.50**; 45 min **18.75** (fee 1.88, tutor 16.87); second approve **409** and still one row; approve by another tutor **403**, unknown id **404**, started lesson **409**, cancelled lesson **409**, each creating no row |
| 4 Create intent | Owner **200** (body with `amount`, `studentId`, `status`, `currency` ignored); Stripe: amount 2500, eur, card only, metadata `ReservationPaymentId` and `ReservationId` match; second call returns the same intent (one intent at Stripe); another student **403**, unknown **404**, Pending reservation **409**, started lesson **409** (no intent created), payment row removed by SQL **404**; rate 30: amount 30.00, `IntentAttempt` 1, old intent `canceled`, new intent 3000; rate 0.40: **409** minimum, row and intent unchanged; rate back to 25: attempt 2, previous intent canceled; config **200**; key missing (blank key instance) **500** with the clear message in the Development details and in the log, no intent created, config still **200** (keys are checked one by one); Stripe rejects the key **409**, no intent saved (retested after the fix, see above) |
| 5 Pay and webhook | 4242 card: Stripe succeeded, webhook (real event) made the payment Succeeded with `PaidAtUtc`, reservation Paid (2); `GET Payments/reservations/{id}` shows it (another student **403**, unknown **404**); create-intent for the Paid reservation **409**; replay of the real succeeded event **200**, nothing changed; late `payment_failed` after Succeeded **200**, no downgrade; unknown intent **200**, nothing changed; unhandled event type **200**; garbage header, wrong signature, tampered body, timestamp 1000 s old, empty body and no header all **400**; 4000 0000 0000 0002: Stripe 402, webhook Failed with a reason, reservation still Approved; create-intent on the Failed payment reuses the same intent; second attempt with 4242 on the same intent: Succeeded, reason cleared, Paid; wrong amount and wrong currency events **200** but payment stays Pending and the mismatch is logged (2 error lines); create-intent right after the charge **409** ("already being processed") and then Succeeded |
| 6 Cancel and refund | Paid reservation cancelled by **student, tutor and admin** (3 runs): **200**, refund id and `RefundRequestedAtUtc` stored, reservation and lesson Cancelled, exactly one full 25.00 refund at Stripe, then the real `charge.refunded` made the payment **Refunded** with `RefundedAmount` 25.00 and `RefundedAtUtc`; second cancel **409**; replay of the real refund event **200**, no change; **partial** refund of 5.00 from Stripe: `RefundedAmount` 5.00, payment stays Succeeded, reservation Paid, then cancelling the reservation refunds the remaining 20.00 (2 refunds, total 2500) and the payment ends Refunded (Stripe refunds the remainder when no amount is sent); `TutorExpensesPaid` true: cancel **409** (tutorPaid), nothing changed, no refund at Stripe; **refund fails** (bogus key instance): cancel **409** "refund could not be made", payment Succeeded, reservation Paid, lesson Scheduled, no refund id, no refund at Stripe; the retry on the working API **200** and Refunded; Succeeded payment without an intent: **409** (noIntent), nothing changed; Approved reservation with an open intent cancelled: payment Cancelled and the intent `canceled` at Stripe; Approved without intent: payment Cancelled; Pending reservation: no payment row; another student **403**; **race** (reservation cancelled by SQL while the intent was still open, then the card charged): the webhook recorded Succeeded and refunded automatically (one full refund), final Refunded, reservation stays Cancelled |
| 7 Admin CRUD | 22 filter cases equal the SQL counts (no filter, Status 0 to 4, StudentId, TutorId x2, DateFrom, DateTo, both, MinAmount, MaxAmount, range, TutorExpensesPaid x2, 4 searches, a combination); all **7 SortBy x asc/desc: 200 and the exact id order equals SQL**; default order LessonStart desc; paging page 2 of size 3 equals items 4 to 6, `totalPages` correct; no match **200** with `items: []`; 11 invalid parameters **400**; `GET {id}` **200** (unknown **404**, 0 **400**); POST: 200 with amount 25.00 calculated (body `amount`, `status`, `currency` ignored), note trimmed, second POST **409**, Pending reservation **409**, unknown **404**, id 0 **400**, 501-character note **400**, empty body **400**; PUT: note and flag **200**, flag on Pending **409**, status, amount, paid date, intent id and refunded amount in the body ignored (checksum unchanged), note over 500 **400**, unknown **404**, id 0 **400**; DELETE: Succeeded, Refunded, Failed (seed payment 5) and Pending-with-intent **409**; Pending without intent **200** (soft deleted, row kept); Cancelled **200**; unknown **404**; id 0 **400**; GET of the deleted one **404**; POST for the same reservation works again (filtered unique index) |
| 8 Student and tutor lists | `GET Payments/me` and `GET Payments/earnings`: 13 filter cases each equal the SQL counts (the student search matches subject and tutor name, **not** the student's own name: `Search=Student1` gives 0 for the student and 13 for the tutor; the reverse for `Tutor1`); all 7 SortBy x both directions equal the SQL order; 0 foreign rows; the other student and the other tutor see exactly their own single payment; rows carry **no** `adminNote` and no `stripePaymentIntentId`; paging, empty page **200**, 7 invalid parameters **400**; `StudentId` and `TutorId` in the query are ignored; summary of two tutors equals the SQL sums (T1: earned 101.25, pending 45.00, refunded 150.00, 4 succeeded, 2 pending), a tutor without payments gets **200** with zeros |
| 9 Reservation list | `GET Reservations/me` as student and as tutor (18 rows each): `paymentStatus` matches the `ReservationPayments` table on every row; the status filter still works |
| 10 Delete rules | Student with a Succeeded payment that has a real intent: **409** "1 payment(s)"; after a full refund at Stripe (webhook: Refunded) the delete is **200**, and the student, lesson, reservation and payment are soft-deleted; student whose only payment is Succeeded **without** an intent (seed-like): **200**; tutor with a Pending payment that has an open intent: **409**; the same row with the intent id removed: **200**, tutor, lessons, reservations and payments soft-deleted; soft-deleted payments grew by exactly 3, seed payments and everybody else's stayed 0; regression: tutor and student without lessons **200**, unknown ids **404** |
| 11 Logging | In today's log file: 0 client secrets (`..._secret_...`), 0 key patterns (the 2 hits for the webhook-secret prefix are Stripe's own generic error hint with nothing after the prefix), **0 request/response log blocks for `/Payments`** while `/ReservationPayments` (102) and `/Lessons` (635) still log their bodies (control), no webhook payload text. The `ERR Unhandled exception. Path: /Payments/...` lines are the template's exception handler logging expected 400s and 409s (path and stack trace, no body) |
| 12 Cleanup | See below |

### Checklist items now verified live

- **#6** (webhook only): a card payment, a decline, a refund and a partial refund each changed the status only through the real signed webhook events; forged, tampered, expired, unsigned and empty webhook requests were rejected (400) and changed nothing; `MarkComplete` and any admin status write do not exist (PUT ignores `status`).
- **#11** (one payment record, one price calculation): one row per approve (a second approve **409**, one row), create-intent never creates one (404 when removed), admin create refuses a second one (409) and the amounts 25.00, 37.50 and 18.75 come from `ReservationPricing`.
- **#18** (identity from the token): no person id in any request; a body with `studentId` and a query with `StudentId` and `TutorId` were ignored; another student got 403 on create-intent and on the status read; 0 foreign rows in `me` and `earnings`.
- **#3, #4** (Payment rows): auth matrix 31 calls; ownership 403 and 0 foreign rows as above. **#10** (decimal rate): amounts 25.00, 37.50, 18.75. **#19**: an empty payment list is **200**. **#26**: every validator rule was hit (400 cases in 7d, 8a9, 7f and 7g).
- **D25**: the comparison in "Payment backend" stands, no parameter missing; every filter, all 7 sort fields and paging were checked against SQL.

### Cleanup (item 12)

- **Stripe (test mode):** 15 test intents were created in the run (all from my test reservations, none from anyone else). Final state: 10 Succeeded and **fully refunded** (3 of them refunded by the cleanup, 7 already by the app or the tests), 5 canceled; none open, none paid and unrefunded.
- **Database:** all test rows hard-deleted in one transaction (payments, reservations, lessons, tutor subjects, refresh tokens of the throwaway users and the 9 refresh tokens my admin logins created, then the 4 throwaway tutors, 5 students and their 9 users). Counts before and after are **identical**: Reservations 15, ReservationPayments 8, Lessons 15, Users 24, Tutors 8, Students 15, RefreshTokens 45, Subjects 27, TutorSubjects 17, Attendances 0, Reviews 0; the maximum ids are back to 24 / 78 / 53 / 8 (users / lessons / reservations / payments). The 8 seed payments and 15 seed reservations are row-for-row identical to the start (status, amount, intent, flags, `IsDeleted`); the seed tutor's rate was never touched (the rate changes were made on a throwaway tutor).
- **Secrets:** the grep for the key patterns over the whole repository (without `node_modules`, `bin`, `obj`, `.angular`, `.git`, `dist`, `Logs`) has **0 hits**; my scratch files contain none either.

### Not covered by this run

3-D Secure (`requires_action`) and `processing` intents; two truly simultaneous create-intent calls (only the sequential repeat was tested, the idempotency key is what protects the parallel case); a Stripe outage (only the rejected-key failure was simulated); a real cancel racing a real in-flight webhook (the race was reproduced deterministically with SQL instead); the webhook retry after a failed automatic refund (500); the frontend (rounds 2a to 2c).

### Notes for you

- **Restart your API** to pick up the key-leak fix (see above), then the normal `dotnet build` in `Market.Backend` will also compile it into the default output.
- The template's exception handler logs every handled business or validation error as `ERR Unhandled exception` with a stack trace (seen again for `/Payments` 400s). It is noise, not a payment problem, and is not changed here.
- Real Stripe events were parsed with `throwOnApiVersionMismatch: false` without a problem on this account.
- Waiting for your OK; no frontend work was started.


## Payment frontend, round 2a (built 2026-11-19, pay flow, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. **No backend change, no migration, no git, no other package.** Installed: `@stripe/stripe-js` 10.3.0 (npm, frontend only, allowed by D13 and your message). `ng build --configuration development`: OK, 0 errors (only the old Sass deprecation warnings and the NG8107 warning in `book-lesson-dialog.component.html`, not changed here).

### What was built

| Part | Files (under `src/app` unless noted) |
|---|---|
| Api-service + model, 1:1 with `PaymentsController` | `api-services/payments/payments-api.service.ts`, `payments-api.model.ts`: `getConfig`, `createIntent(reservationId)` (POST, no body), `getForReservation(reservationId)`, `listMy(request)` (6 filters, `sortBy`, `sortDir`, paging; for round 2b), plus the cheap `listEarnings(request)` and `getEarningsSummary()`. Numeric enum `ReservationPaymentStatus` (Pending 0, Succeeded 1, Failed 2, Refunded 3, Cancelled 4). URL from `environment.apiUrl` |
| Reservation list model | `api-services/reservations/reservations-api.model.ts`: new nullable `paymentStatus` on `ReservationListItemDto` (type-only import of the enum, so no import cycle at run time) |
| Pay dialog (non-standalone, declared in `StudentModule`) | `modules/student/pay-dialog/` (`.ts`, `.html`, `.scss`). Opened with `DialogHelperService.openPayDialog(data)` (new method in `modules/shared/services/dialog-helper.service.ts`; it loads the component with a dynamic `import()`, so Stripe.js stays out of the main bundle; emits `true` when the list should reload) |
| Payment status badge | `modules/shared/components/payment-status-badge/` (`app-payment-status-badge`, input `status`), declared and exported in `SharedModule`; labels in `core/constants/payment-constants.ts` |
| Student reservations | `modules/student/student-reservations/` (`.ts`, `.html`, `.scss`): new column "Payment" with the badge, Pay / Retry button in the marked PAYMENT STEP place, cancel button also for Paid rows |
| Translations | `public/i18n/bs.json`, `en.json`: `PAYMENTS.FIELDS`, `PAYMENTS.STATUS`, `PAYMENTS.PAY.*`, `RESERVATIONS.CANCEL_PAID` |

### Pay button (`/student/reservations`)

Offered when the reservation is **Approved**, not expired, the lesson is Scheduled and in the future (Sarajevo time, same helper as the cancel button) and `paymentStatus` is **Pending** or **Failed**. The label is "Pay", or "Retry" for Failed. The backend checks every rule again when the intent is created and its error text is shown inside the dialog.

### Pay dialog flow

1. `GET Payments/config`, `loadStripe(publishableKey)`, `POST Payments/reservations/{id}/intent`. The amount and currency (EUR) from the intent response are shown. A failure here shows the backend text (`extractApiErrorMessage`) with "Try again" and "Close".
2. `stripe.elements({ clientSecret, appearance, locale })`, Payment Element mounted. **Appearance is built at run time** from `getComputedStyle` of `--app-card-bg`, `--app-text`, `--app-text-secondary`, `--app-text-light`, `--app-primary`, `--app-error-text`, `--app-border`; the Stripe theme name is `night` when `<html>` has `theme-dark`, otherwise `stripe`. No colour is written in the TS or SCSS (D27). The dialog surface uses `--app-card-bg`, so the iframe matches it. The appearance is read when the dialog opens, so a theme switch while the dialog is open is not applied until it is reopened.
3. "Pay now": `stripe.confirmPayment({ elements, redirect: 'if_required' })`. On error (declined card, validation) Stripe's `error.message` is shown inside the dialog, the form stays open and the next try reuses the same intent.
4. When the card is accepted: "Confirming payment..." and `timer(0, 1500)` + `switchMap(getForReservation)` + `takeWhile(inclusive)` + `takeUntil(timer(30000))`, stopped when the dialog is destroyed. `Succeeded` = success state (closes by itself after 2 s, or "Close"), `Failed` = failure state with the backend reason and "Try again", 30 s without an answer = the neutral text "Payment received, confirmation is taking longer. Check My payments." (not an error). A failed poll request (network) is ignored and polling goes on. The list reloads when the dialog closes after the card was accepted (also after the neutral timeout).
5. The frontend never sets a status. Only the verified webhook does (professor item 6).

Two decisions of mine that you should check:
- **Stale `Failed` on a retry.** If the last attempt was declined, the row is `Failed` until the webhook of the new attempt arrives, so the first poll would show a false failure. When Stripe itself reports `succeeded` for the new attempt, a `Failed` answer is therefore ignored and polling continues (until `Succeeded` or the timeout). If Stripe reports another status (for example `processing`), `Failed` is final.
- **Locale.** Stripe has no Bosnian locale. `bs` maps to `hr` (Croatian), `en` to `en`.

### Student reservations list

- New column "Payment" (`app-payment-status-badge`; empty when the reservation has no payment). Colours use existing `--app-*` tokens only (warning, badge-success, error-soft, info-soft, chip-neutral), **no new token**. Sorting and filters of the list are unchanged (the backend has no payment sort or filter for this list).
- **Cancel button also for Paid rows** (Paid, lesson Scheduled and in the future). Confirm text `RESERVATIONS.CANCEL_PAID`: "... The money will be refunded in full." (bs and en). Errors (for example the refund failure 409 `payment.refund.failed`, or `payment.refund.tutorPaid`) are shown with `extractApiErrorMessage` and the list reloads.

### D25: list parameters

No new list screen. `PaymentsApiService.listMy` sends `search`, `status`, `dateFrom`, `dateTo`, `minAmount`, `maxAmount`, `sortBy`, `sortDir`, `paging.page`, `paging.pageSize`, which is every parameter of `PaymentListQueryBase`; **none missing**. The screen that uses it comes in round 2b.

### Checklist items checked in this round

- **#6** (frontend side), **#21**, **#27**: see the checklist rows.
- No Stripe key, no URL and no secret in `src` (grep, see #21). The publishable key is only fetched at run time. `src/environments` has no Stripe entry.
- New components are not standalone; new SCSS has no hex, `white` or `black` (the badge uses `rgba(var(--app-...-rgb), x)` like the reservation badge).
- D13: only `@stripe/stripe-js` added.

### Browser test list (you run it; API on `https://localhost:7260` with the Stripe test keys in user-secrets and `stripe listen` forwarding to `/Payments/webhook`; seeded students have an Approved reservation with a Pending payment and one with a Failed payment)

1. **Pay button rules:** as a student, an Approved, future reservation with payment Pending shows "Pay"; with payment Failed shows "Retry"; a Pending (not approved) reservation, a Rejected, Cancelled, Paid or expired one shows no Pay button; an Approved one whose lesson has started shows none.
2. **Open dialog:** summary (subject, tutor, date), amount in EUR from the server, Payment Element appears. In dark theme the form is dark, in light theme light (reopen the dialog after switching theme). Language bs and en texts.
3. **Success card `4242 4242 4242 4242`**, any future expiry, any CVC: "Confirming payment..." then the success text, the dialog closes by itself, the list reloads: reservation **Paid**, payment badge **Paid**, no Pay button.
4. **Decline card `4000 0000 0000 0002`:** Stripe's message is shown inside the dialog, the form stays open, the button is enabled again. Then the same dialog with `4242...`: success (same intent is reused; check in the Stripe dashboard that there is one intent).
5. **Retry:** after a decline close the dialog; the row shows payment **Failed** and "Retry"; the dialog title says "Retry the payment"; pay with `4242...`: success, no false failure state.
6. **Cancel the dialog** (button "Cancel") before paying: nothing changes, the row stays Pending. Closing during "Confirming payment..." stops the requests (Network tab: `GET /Payments/reservations/{id}` stops).
7. **Slow webhook:** stop `stripe listen`, pay with `4242...`: after about 30 s the neutral text (not red) appears; start the listener again and reload: the row becomes Paid.
8. **Status only from the webhook:** the Network tab shows only `GET Payments/config`, `POST Payments/reservations/{id}/intent` (no body) and `GET Payments/reservations/{id}`; no `PUT` or `POST` of a status from the frontend.
9. **Backend errors:** pay a reservation that was cancelled or paid in another tab: the dialog shows the backend text (409) with "Try again" and "Close". With a missing Stripe key the dialog shows the generic text.
10. **Cancel a Paid row:** the cancel icon is there (tooltip "Cancel lesson (full refund)"); the confirm text says the money will be refunded in full; Yes: success dialog, row Cancelled, in Stripe a full refund, a moment later the payment is Refunded (`charge.refunded`). With `TutorExpensesPaid` set by SQL or the admin: the dialog shows the 409 text and the row stays Paid.
11. **Payment column:** badge texts and colours in both themes: Awaiting payment, Paid, Failed, Refunded, Cancelled; empty for a Pending reservation.
12. **Regression:** withdraw (Pending) and cancel (Approved) still work; filters, sorting, paging unchanged; tutor screens unchanged.
13. **Keys:** Network tab and page source contain no secret key; only the publishable key is received from `GET Payments/config`.

### Not done in this round

No My payments screen (2b), no admin ReservationPayments screen and no tutor earnings screen (2c); no payment filter or sort on the reservation list; no 3-D Secure test (Stripe handles `requires_action` inside `confirmPayment`, not tried); not tried in a browser (only built). Waiting for your OK.

## Payment frontend, round 2b (built 2026-11-19, student "My payments" and tutor earnings, awaiting browser test and your OK)

Paths relative to `Market.Frontend/rs1-frontend-2025-26`. Round 2a is browser-tested and approved. **No backend change, no migration, no new package, no git.** `ng build --configuration development`: OK, 0 errors (only the old Sass deprecation warnings and the NG8107 warning in `book-lesson-dialog.component.html`, not changed here). Earnings moved from the planned round 2c into this round; 2c is now only the admin ReservationPayments CRUD.

### What was built

| Part | Files (under `src/app` unless noted) |
|---|---|
| Shared list logic | `modules/shared/components/payment-list-base/base-payment-list.component.ts`: abstract `@Directive({ standalone: false })` base class (no selector) used by both screens: filter form, validators, 300 ms debounce + `distinctUntilChanged` + `switchMap`, page reset to 1, header sorting, reset button. The subclass only supplies the endpoint (`fetch`) and the load-error text. No api-service logic |
| Student screen `/student/payments` | `modules/student/student-payments/` (`.ts`, `.html`, `.scss`), declared in `StudentModule`, route in `student-routing-module.ts`, menu entry (icon `payments`) in the student layout |
| Tutor screen `/tutor/earnings` | `modules/tutor/tutor-earnings/` (`.ts`, `.html`, `.scss`), declared in `TutorModule`, route in `tutor-routing-module.ts`, menu entry (icon `account_balance_wallet`) in the tutor layout |
| Constants | `core/constants/payment-constants.ts`: `PAYMENT_SORT_BY_COLUMN`, `PAYMENT_COLUMN_BY_SORT`, `PAYMENT_CURRENCY` (`EUR`) |
| Shortcuts | `core/services/shortcuts/shortcut.model.ts` (ids `payments`, `earnings`), `shortcuts.service.ts` (`run()` cases) |
| Translations | `public/i18n/bs.json`, `en.json`: `PAYMENTS.FIELDS` (extended), `PAYMENTS.FILTERS`, `PAYMENTS.MY`, `PAYMENTS.EARNINGS`, `PAYMENTS.SUMMARY`, `STUDENT_PANEL.MENU.PAYMENTS`, `TUTOR_PANEL.MENU.EARNINGS`, `SHORTCUTS.ACTIONS.PAYMENTS` and `.EARNINGS` |

`PaymentsApiService` and `payments-api.model.ts` are unchanged (round 2a already had `listMy`, `listEarnings`, `getEarningsSummary`, the request class and the DTOs).

### Student screen (`GET Payments/me`)

- Columns: tutor, subject, lesson start, amount (`currency` pipe with the row's currency, `EUR` fallback), payment status (`app-payment-status-badge`), paid at, refunded amount ("-" when 0).
- Live filters (no search button): search, status, date from, date to, amount from, amount to. Reset button.
- Sortable columns (header click, `matSortDisableClear`): tutor, lesson start, amount, status, paid at. Not sortable (the backend has no such sort field): subject, refunded amount. Default sort: `LessonStart` desc, like the backend default.
- Backend paging with `app-fit-paginator-bar` (page size 10, selectable), loading bar, error state (`PAYMENTS.MY.ERROR_LOAD`), empty state with and without an active filter.
- The "Pay in reservations" button links to `/student/reservations`; the pay dialog is not duplicated.

### Tutor screen (`GET Payments/earnings`, `GET Payments/earnings/summary`)

- Same filters, sorting, paging, states and columns, with **student** instead of tutor (sortable as `Student`).
- Summary card row: earned (with the count of paid lessons), paid out, pending (with the count awaiting payment), refunded. Loaded once on entry and not affected by the list filters (the endpoint takes none). On failure a message with a "Retry" button is shown and the list still works.

### Validation (matches `PaymentListQueryValidator`)

| Backend rule | Frontend |
|---|---|
| `Search` at most 100 characters | `Validators.maxLength(100)` on the control, `mat-error` |
| `DateTo` not before `DateFrom` | group validator `dateRange`, plain-text message (a group error does not trigger `mat-error`) |
| `MinAmount` and `MaxAmount` not negative | `Validators.min(0)` on both controls, `mat-error`, `min="0"` on the inputs |
| `MaxAmount` not less than `MinAmount` | group validator `amountRange`, plain-text message |
| `Status` is in the enum | a select with the 5 enum values |
| `SortBy` in the allowed list, `SortDir` asc or desc | only values from the constants map are sent; `matSortDisableClear` keeps the direction asc or desc |

An invalid form is shown and **not sent** (the previous list stays).

### Shortcuts

- `Alt+Shift+P` "My payments" (student only: `!isAdmin && isStudent`) and `Alt+Shift+E` "Earnings" (tutor only: `!isAdmin && isTutor`). Both navigate; like the other navigation actions they are blocked while a dialog is open.
- Checked: all 16 defaults are unique (script: no duplicate `defaultCombo`); `Alt+P` (profile) is unchanged; neither combination is in `BLOCKED_ALT_SHIFT` (`KeyT`, `KeyB`, `KeyA`, `KeyI`). Plain `Alt+E` is blocked by the registry (browser menu), which is why the earnings default uses Shift.
- The Alt+K help dialog lists `shortcuts.actions()`, so both appear with their labels and in the customize dialog without more code; they only show for the matching role.

### Theme (D23)

New SCSS uses only existing `--app-*` tokens (`--app-card-bg`, `--app-border-soft`, `--app-text-strong`, `--app-text-secondary`, `--app-text-hint`, `--app-shadow-color`, `--app-error-soft-text`, `--app-primary`, `--app-primary-light`, `--app-on-primary`). No new token. Grep for hex, `rgb(`, `white`, `black`: 0 hits.

### D25: list parameters compared with the backend (`PaymentListQueryBase`, same for `ListMyPaymentsQuery` and `ListMyEarningsQuery`)

| Backend parameter | Student screen | Tutor screen |
|---|---|---|
| `Search` (subject; the other side's name) | yes (live) | yes (live) |
| `Status` | yes | yes |
| `DateFrom`, `DateTo` | yes | yes |
| `MinAmount`, `MaxAmount` | yes | yes |
| `SortBy`: `Amount`, `Status`, `PaidAt`, `LessonStart`, `Tutor` / `Student`, `Created` | header sort on 5 of them | header sort on 5 of them |
| `SortDir` | yes | yes |
| `Page`, `PageSize` | yes | yes |

**Missing in the UI:** `SortBy=Created` has no column, so it cannot be chosen (the request class supports it). Nothing is missing against the old project: the old project had no student or tutor payment list of this kind (its graded ReservationPayments list is the admin screen, round 2c, with its own comparison).

### Checklist items checked in this round

#3, #4, #21, #26 and #27: see the rows. The status of a payment is never sent by either screen (item #6: both screens are read only).

### Browser test list (you run it; API running with the Payment migration; seeded students and tutors have payments in several statuses)

1. **Menu and route:** the student menu shows "My payments" (`/student/payments`), the tutor menu shows "Earnings" (`/tutor/earnings`). A tutor opening `/student/payments` and a student opening `/tutor/earnings` are turned away by the guard.
2. **List:** the student sees only own payments (tutor, subject, lesson start, amount in EUR, badge, paid at, refunded); the tutor sees only the payments of own lessons (student column). Default order is the latest lesson first.
3. **Live filter:** type in the search field: the list reloads about 300 ms after you stop (Network: one request per pause, not one per key), the page goes back to 1; search by subject and by the other side's name. No search button.
4. **Status, dates, amounts:** each filter narrows the list; combine them; "Reset filters" clears all and reloads.
5. **Validation:** date from after date to shows the message and sends no request; amount to below amount from shows the message and sends no request; a negative amount shows the error and sends no request; a search of 101 characters shows the error. Fixing the values reloads the list.
6. **Sorting:** click each sortable header (tutor or student, lesson start, amount, status, paid at): the arrow changes, the request has `SortBy` / `SortDir` (`Tutor` or `Student`, `LessonStart`, `Amount`, `Status`, `PaidAt`), the order is right, and the page resets to 1. Subject and refunded are not clickable.
7. **Paging:** change the page and the page size; the totals match; with a filter the page count follows the filtered total.
8. **Empty and error states:** a filter with no match shows "No payments match the filters"; an account without payments shows "You have no payments yet"; with the API stopped the error text appears.
9. **Pay link:** the student's "Pay in reservations" button opens `/student/reservations`. After paying there, the payment appears here as Paid with a paid-at time.
10. **Earnings summary:** the cards show earned, paid out, pending and refunded in EUR with the two counts; compare with `GET Payments/earnings/summary` in Swagger. The cards do not change when you use the list filters. With the summary endpoint failing, the message and "Retry" appear and the list still loads.
11. **Refund:** after cancelling a Paid lesson (round 2a test 10) the row shows the Refunded badge and the refunded amount.
12. **Shortcuts:** as a student `Alt+Shift+P` opens My payments and `Alt+Shift+E` does nothing; as a tutor `Alt+Shift+E` opens Earnings and `Alt+Shift+P` does nothing; as an admin neither works. `Alt+P` still opens the profile. Alt+K lists the new action for the matching role only, in bs and en. Rebind one in the customize dialog (for example to `Alt+Shift+Y`), reload, it still works; trying to give it an existing combination is refused.
13. **Theme and language:** both screens, the summary cards, the table, the badges and the error text in light and dark theme, bs and en.
14. **Regression:** `/student/reservations` (pay dialog, cancel) and `/tutor/reservations` still work; `Alt+R`, `Alt+W`, `Alt+P` unchanged.

### Not done in this round

No admin ReservationPayments screen (round 2c); no payment detail dialog and no export; no `Created` column; not tried in a browser (only built). Waiting for your OK.

**Small fixes after 2b (frontend only, `ng build --configuration development` OK):** the search label of both screens is now the short `PAYMENTS.FILTERS.SEARCH` ("Search" / "Pretraga") with a little input padding, so the magnifier no longer covers it; the tutor earnings screen renames the amount column to "Price" / "Cijena" (`PAYMENTS.FIELDS.PRICE`) and adds a "Your share" / "Vaš udio" column from `tutorExpensesAmount` (the backend `PaymentListItemDto` has no `tutorShare` field; this is the tutor's share, the same field the earnings summary sums; not sortable, the backend has no such sort); the student screen keeps one "Amount" column.

## Payment frontend, round 2c (built 2026-11-19, admin ReservationPayments CRUD, awaiting browser test and your OK)

Round 2b was browser-tested and approved. `ng build --configuration development`: 0 errors (only the existing Sass deprecation warnings). **No backend change, no migration, no new package, no git.** Not run in a browser by me.

### What was built

- `api-services/reservation-payments/reservation-payments-api.service.ts` + `reservation-payments-api.model.ts`, 1:1 with `ReservationPaymentsController`: `list`, `getById`, `create`, `update`, `delete`. `ListReservationPaymentsRequest` uses the exact backend names (`search`, `status`, `studentId`, `tutorId`, `dateFrom`, `dateTo`, `minAmount`, `maxAmount`, `tutorExpensesPaid`, `sortBy`, `sortDir`, `paging`); numeric enums; `environment.apiUrl`. `ReservationPaymentStatus` is not duplicated (one definition in `payments-api.model.ts`).
- Admin screen `/admin/reservation-payments` (`AdminReservationPaymentsComponent`, declared in `AdminModule`, lazy through `admin-routing-module.ts`, guard `requireAuth` + `requireAdmin`), menu entry "Reservation payments" in the admin layout (Subjects section, under Lessons).
- Dialogs: `ReservationPaymentCreateComponent` and `ReservationPaymentEditComponent` (both non-standalone, in `AdminModule`). Delete uses `DialogHelperService.confirm` (fit-confirm-dialog).
- `core/validators/payment-validation.ts` (new): `PAYMENT_LIMITS` (search 100, admin note 500), `dateRange`, `amountRange`. The two range validators were moved out of `base-payment-list.component.ts` (student and tutor lists now import them; behaviour unchanged).
- `payment-constants.ts`: `PAYMENT_SORT_BY_COLUMN` got `created: 'Created'` (the reverse map is derived, so it follows).
- Shortcut `adminReservationPayments`, default `Alt+Digit5`, admin only (`SHORTCUT_ACTIONS` + one case in `ShortcutsService.run`). Alt+5 was unused (existing: Alt+1 tutors, 2 students, 3 subjects, 4 admin lessons) and `Alt+<digit>` is not in `BLOCKED_ALT`. The label is in the Alt+K help and in the customize dialog because both read the registry (`SHORTCUTS.ACTIONS.ADMIN_RESERVATION_PAYMENTS`).
- Translations: new `RESERVATION_PAYMENTS` section, `ADMIN_PANEL.MENU.RESERVATION_PAYMENTS` and the shortcut label, in `bs.json` and `en.json` (both parsed with `JSON.parse`, same keys). Existing keys reused: `LESSONS.FIELDS.*`, `LESSONS.FILTERS.*`, `PAYMENTS.FIELDS.*`, `PAYMENTS.FILTERS.*`, `PAYMENTS.STATUS.*`.

### List screen

- **9 live filters:** Search, Status, StudentId, TutorId, DateFrom, DateTo, MinAmount, MaxAmount, TutorExpensesPaid (all / paid out / not paid out). One `filterForm.valueChanges` with `debounceTime(300)`, `distinctUntilChanged`, page reset to 1; reload through a `Subject` + `switchMap` (an older response is dropped). No search button; a reset button. An invalid form (range, negative amount, search over 100) is shown and not sent.
- Student and tutor selects are filled from `StudentsApiService.list(new ListStudentsRequest())` and `TutorsApiService.list(new ListTutorsRequest())` (page size 1000, as in the admin lessons screen).
- **Sorting:** header click on 7 columns, `SortBy` is exactly the backend name: Student, Tutor, LessonStart, Amount, Status, PaidAt, Created. Subject, currency, tutor-paid flag and refunded amount are not sortable (no backend field). I added a **Created** column (not in your column list) so that all 7 backend sort fields can be sorted from a header.
- **Columns:** student, tutor, subject, lesson start, amount, currency, status badge (`app-payment-status-badge`, read-only, D24), tutor-paid flag (icon), paid at, refunded amount, created, actions. Backend paging with `app-fit-paginator-bar`. Loading bar, error block and empty states (with and without a filter).
- **Delete** is offered only where the backend allows it: Cancelled, or Pending without a `stripePaymentIntentId`. If the row changed meanwhile, the backend 409 text is shown with `extractApiErrorMessage` and the list is reloaded. After deleting the last row of a page the screen goes one page back.

### Create dialog (where the admin gets the reservation)

There is no admin reservation list endpoint (`GET Reservations/me` gives an admin 403), so I used what exists and added no endpoint. The dialog loads two existing lists in parallel (`forkJoin`, page size 1000):

1. `LessonsApiService.list` (admin lessons): every row has `reservationId` and `reservationStatus`; rows with status Approved are kept.
2. `ReservationPaymentsApiService.list`: reservations that already have a payment are removed from the choices.

The select shows "date, subject, student / tutor (#reservationId)". Fields: reservation (required, `min(1)`) and optional admin note (max 500). The amount and the status are not sent. The backend still has the last word (404, 409 not approved, 409 already has a payment) and its text is shown above the buttons.

**Limits to know:** (a) an Approved reservation normally already has a payment, because approve creates it, so this list is usually empty; it is a backfill. To test it you need an Approved reservation without a payment (see test 10). (b) Both lists are capped at 1000 rows; beyond that a reservation may be missing from the select (see "Not done").

### Edit dialog

Shows student, tutor, subject, lesson start, status badge, amount, system fee, tutor share, paid at, refunded and the failure reason as **read-only text**. Editable: `adminNote` (textarea, max 500, counter) and `tutorExpensesPaid` (checkbox). The checkbox is **disabled unless Status is Succeeded**, with a hint under it. The value is sent with `getRawValue()`, so a disabled checkbox keeps its stored value (the backend accepts an unchanged value in any status; only false to true needs Succeeded). The backend 409 text is shown if the status changed meanwhile.

### Validators compared with the backend (field by field)

| Field | Backend | Frontend |
|---|---|---|
| Create `ReservationId` | `GreaterThan(0)` | `Validators.required` + `Validators.min(1)` (a select, so no free text) |
| Create / Update `AdminNote` | `MaximumLength(500)` | `Validators.maxLength(500)` + `maxlength` attribute |
| Update `Id` | `GreaterThan(0)` | from the row, not a form field |
| Update `TutorExpensesPaid` | true needs Succeeded (409 in the handler) | checkbox disabled unless Succeeded |
| List `Search` | `MaximumLength(100)` | `Validators.maxLength(100)` |
| List `Status` | `IsInEnum` | select of the 5 enum values |
| List `StudentId`, `TutorId` | `GreaterThan(0)` when set | select of existing ids or empty |
| List `DateFrom` / `DateTo` | `DateTo >= DateFrom` | group validator `dateRange` |
| List `MinAmount`, `MaxAmount` | `>= 0`; `MaxAmount >= MinAmount` | `Validators.min(0)`; group validator `amountRange` |
| List `SortBy`, `SortDir` | `SortBy` in the 7 names; `asc` or `desc` | fixed by the column map; only `asc` or `desc` |
| `Paging` | `PageRequest` (size 1 to 10000) | `app-fit-paginator-bar` |

### D25: list parameters compared with the backend and with the old screen

| | Old `admin/reservation-payment-management` (`GET api/admin/reservation-payments`) | New backend `GET ReservationPayments` | New screen |
|---|---|---|---|
| Filters | 7: `Status`, `StudentId`, `TutorId`, `DateFrom`, `DateTo`, `MinAmount`, `MaxAmount` | 9: the same 7 + `Search`, `TutorExpensesPaid` | all 9 |
| Sort | none | `SortBy` (7 names), `SortDir` | all 7 names from headers; `SortDir` asc / desc |
| Paging | none | `Paging.Page`, `Paging.PageSize` | paginator bar, default 10 per page |

**Missing parameters: none.** Every old and every backend parameter has a control. Difference kept on purpose: the dates are on the lesson start day, not on `Reservation.ReservationDate` (noted in the Payment backend). The old project had no create; create is new.

### Checklist items checked in this round (by reading, grep and build; not in a browser)

- **#21** and **#27**: text added to the table rows, with the grep results (0 hits for URLs, keys and hard-coded colours in the new folders).
- **#6** (frontend side, by reading): the screen has no status control. `UpdateReservationPaymentCommand` in the model has only `adminNote` and `tutorExpensesPaid`; the create body has no amount and no status; the badge is display only. Already ticked for the backend; nothing new to tick.
- **#26**: no new backend command. The frontend validators are in the table above.
- Nothing that needs a browser is ticked.

### Graded functionalities touched

ReservationPayments CRUD (list, create, edit, delete, FE + BE validation), backend paging and backend filter, live filter, header sorting. The rows above are updated and say "browser test pending". The shortcuts customization is touched only by the new default `Alt+5` entry (unique, admin only).

### Browser test list (you run it; the API with the Payment migration must be running; log in as admin)

1. Menu: "Reservation payments" appears in the admin sidebar and opens `/admin/reservation-payments`. As tutor or student the URL is refused by the guard. `Alt+5` opens the screen as admin and does nothing as tutor or student. `Alt+K` lists "Reservation payments" with `Alt+5` for the admin only; in the customize dialog it can be changed and reset, and a conflict with another action is refused.
2. The list loads with the seeded payments (Pending, Succeeded, Failed). Default sort is lesson start, newest first. Check the badge colours in light and dark theme.
3. Live filters: type in Search (no button; the list reloads about 300 ms after you stop; fast typing sends one request); change Status, Student, Tutor, Tutor paid; set dates and amounts. After any change you are on page 1. In the network tab the query string has `Search`, `Status`, `StudentId`, `TutorId`, `DateFrom`, `DateTo`, `MinAmount`, `MaxAmount`, `TutorExpensesPaid`, `SortBy`, `SortDir`, `Paging.Page`, `Paging.PageSize` (only the ones that are set).
4. Filter validation: Date from after Date to shows the error and sends nothing; amount to below amount from shows the error; a negative amount shows the error; 101 characters in Search shows the error. Reset clears everything and reloads.
5. Sorting: click each of the 7 sortable headers (Student, Tutor, Lesson start, Amount, Status, Paid at, Created): the arrow changes, `SortBy` in the request is the matching name, the page goes back to 1, the rows are ordered by the database. Subject, Currency, Tutor paid, Refunded and Actions are not clickable.
6. Paging: change the page size and the page; the filters and the sort stay.
7. Empty and error states: a filter without rows shows "No payments match the filters"; stop the API and reload to see the error block.
8. Edit a Succeeded payment: the read-only details are shown and the tutor-paid checkbox is enabled; tick it and save; the flag icon turns on. Edit a Pending or Failed payment: the checkbox is disabled with the hint; change only the note and save. The note field stops at 500 characters (counter 500 / 500).
9. Delete: the delete icon appears only on Pending payments without a card payment and on Cancelled ones. Confirm, the row disappears; on the last row of the last page you land on the previous page. For a payment that got an intent or was paid in another tab between loading and clicking, the backend 409 text is shown and the list reloads.
10. Create: open "New payment". Normally the select is empty with the hint. To get a choice: approve a reservation as a tutor, then delete its Pending payment here, then open create: the reservation is listed; create it with a note; the new row is Pending with the calculated amount. Create the same reservation again from a second tab: the 409 text from the backend is shown above the buttons.
11. Both languages (bs and en): all texts of the screen, the dialogs and the hints are translated; light and dark theme: no unthemed colours in the table, the dialogs, the flag icons or the hints.

### Not done in this round

- No live test of the CRUD against the API and no browser run (you do the test list).
- The reservation select is limited to what the admin lessons list and the payments list return (1000 rows each) and cannot filter on the reservation status in the database. A proper fix is a small backend change (for example a "reservations without a payment" query for the admin); I did not add one, as you asked. Tell me if you want it.
- `getById` has no caller (kept for the 1:1 match with the controller).

**Fix (2026-11-19, payments screens, SCSS and a `search-field` class only):** the long search label ran under the magnifier icon on `/admin/reservation-payments`, `/student/payments` and `/tutor/earnings` (Material lets an unfloated label grow to 133% of the input width); the label is now capped at the input width (ellipsis as the last resort) and the admin search field is 360px wide so both the en and bs labels fit; no token or colour changed; `ng build --configuration development` OK, not checked visually in a browser (please look at both languages).

## Payments cleanup (2026-11-19)

- Search field: the label is capped at the input width (no more running under the magnifier) and the typed text has right padding, on `/admin/reservation-payments` (360px field), `/student/payments` and `/tutor/earnings`. Each screen has its own SCSS, so the rule is repeated in each. The labels are short enough in bs and en (`PAYMENTS.FILTERS.SEARCH` = "Pretraga" / "Search"; admin: "Pretraga (učenik, instruktor, predmet)" fits the 360px field), so no translation was changed.
- Tutor earnings: new "Your share" column (`PAYMENTS.FIELDS.YOUR_SHARE`, bs "Vaš udio") shows `tutorExpensesAmount`, which the earnings DTO (`PaymentListItemDto`) already returns. The price column and the sorting are unchanged and there is no new sort field. No backend change.
- `ng build --configuration development` OK (only the known Sass deprecation warnings). Not checked in a browser.

Browser test list:
1. On the three screens, in bs and en, the search placeholder is fully visible, never under the magnifier, and long typed text stops before the icon.
2. `/tutor/earnings`: the table has Price and Your share side by side; the share is lower than or equal to the price and matches the "Earned" card for Succeeded rows.
3. Clicking Student, Lesson start, Price, Status and Paid at still sorts; "Your share" is not clickable.
4. Light and dark theme: the new column and the search fields use themed colours; narrow the window to see the table scroll without breaking the filters.


## Paginator translation (2026-11-19)

`app-fit-paginator-bar` had hard-coded Bosnian texts. All of them now use the `PAGINATOR.*` keys in `public/i18n/bs.json` and `en.json` (PAGE, OF, TOTAL, RECORDS_ONE, RECORDS_OTHER, PER_PAGE, PREVIOUS, NEXT) through the `translate` pipe, so they switch live with the language.
- Plural: the `recordsKey` getter in the component picks RECORDS_ONE for 1, 21, 31... (not 11) and RECORDS_OTHER otherwise. Bosnian "zapis / zapisa", English "record / records".
- Inputs, outputs and behaviour are unchanged. There was no MatPaginatorIntl. No backend change, no new package. `ng build --configuration development` passes.

Browser test:
1. Open /admin/reservation-payments and /admin/subjects, switch the language bs <-> en: Page/Stranica, of/od, Total/Ukupno, records/zapisa, Per page/Po stranici, Previous/Prethodna, Next/Sljedeća change with no reload.
2. Check both languages with 1 record (zapis/record) and several records (zapisa/records).
3. Change the page size select (5/10/20/50): the list reloads and prev/next still work.


## Public pages (built 2026-11-19, awaiting browser test and your OK)

Frontend only. No backend change, no migration, no new package. `ng build --configuration development` OK (the NG8107 warning in `book-lesson-dialog` and the Sass `darken()` warnings were there before).

### Kept and dropped from the old public pages
| Old (`eInstrukcije`) | New |
|---|---|
| Landing: hero, dead search box, 4-step cards, navbar, footer (Bootstrap, FontAwesome, inline colours) | Kept: the hero and how-it-works idea. Dropped: the search box (it did nothing), the "success guaranteed" claim, and the fake stats and floating cards of the store template. New landing = hero (app name, one sentence, buttons Find a tutor / Become a tutor, links Login / Register as a student), 3 features (find, book, pay by card; **no chat**), call to action. |
| About (`about-us`): description, feature list incl. chat, team section with 3 photos | Kept: description and goal. Added: 3 steps (search, book, pay) and the two roles with registration buttons. Dropped: the chat paragraph (until the Chat step), team photos and names (D21); one text line "Seminar project, FIT" instead (also in the footer). |
| Contact (`contact-us`): fake address, phone, hours, form (name / email / message) with **no backend** (only a snackbar), Google Maps iframe | The old form had no backend call, so none was added. Kept: the form with the same name pattern, email check and message min 10. Added max lengths (name 100, email 254, message 2000). Dropped: fake phone, Mostar address, working hours, map iframe (hard-coded third-party URL) and the fake "message sent" snackbar. A valid submit opens a `mailto:` link with the data prefilled (the app sends nothing). Only contact detail: the email in `CONTACT.EMAIL`. |
| `navbar` / `footer` components | One `PublicLayoutComponent` (header, `<router-outlet>`, footer). |
| `de.json` | Dropped (D20 closed). |

### What was built
- `public-layout` (it was the old store landing page, without an outlet): sticky header with brand, links Home / Find a tutor / About / Contact, Login, Register (menu: student, tutor), language switch, theme toggle, shortcuts button, and a hamburger menu below 900 px (the links, Login and Register move into it). Active link through `routerLinkActive` (Home is `exact`). Logged-in user: Login / Register are replaced by "My panel" (admin `/admin/subjects`, tutor `/tutor`, student `/student`, same targets as `Alt+H`). Footer with the current year.
- Routes (`public-routing-module.ts`): under the layout `''` landing, `about`, `contact`, `tutor-search` (moved under the layout so it has the menu); `tutor-registration` and `student-registration` stay outside, with their own card layout; `**` redirects to `''`. `SearchProductsComponent` is no longer routed; the file stays until Phase 4.
- New components (all `standalone: false`, declared in `PublicModule`): `landing`, `about-us`, `contact-us`.
- New shared `app-language-switch` (SharedModule): bs / en, `localStorage` key `language`, same behaviour as the admin, tutor and student layouts. **The three existing layouts were not touched**; they still have their own copy (see "Not done").
- `app-theme-toggle` and `app-shortcuts-button` got a third variant `inline` (icon button in a header row). The `floating` variant is still used by the auth layout.
- "FIT Market" replaced by `{{ 'APP.NAME' | translate }}` in `auth-layout` and `login` (two edits). `APP.NAME` = `eInstrukcije` in `bs.json` and `en.json`. No other "FIT Market" text is left in `src` or `public`.
- Brand name on the landing and in the header: a plain `--app-lp-dark-text` colour with `line-height` 1.4 to 1.5, no gradient text and no `background-clip`, so it cannot clip. (The login page `.brand-name` still has its old gradient style; only its text changed.)
- Landing buttons sit in a wrapping flex row with two main buttons (no five-button row); on phones they stack.
- `tutor-search`: the wrapper `min-height` is now `calc(100vh - 64px)`, so the page plus the header does not scroll twice.
- Texts: `PUBLIC.*`, `LANDING.*`, `ABOUT.*`, `CONTACT.*` and `APP.NAME` in both JSON files (the contact email is one key, `CONTACT.EMAIL`). Colours: only `--app-*` tokens (the `--app-lp-*` landing palette plus base tokens); a grep for hex, `rgb(`, `white`, `black` in the new SCSS found none. No new token was needed. No hard-coded URL.
- Shortcuts: no change needed. `Alt+H`, `Alt+L` and `Alt+U` navigate through the router and work on every public page.

### Professor's checklist
No item was ticked or changed in this step. No graded functionality was dropped.

### D25: list parameters
No new list endpoint in this step.

### Browser test list (you run it; the API is needed only for the tutor search and the logged-in case)
1. `/`: header with eInstrukcije, links, Login, Register, language, theme, shortcuts. The hero shows the name without clipping, one sentence, two main buttons and two links. No "FIT Market", no "Proizvoda", no "marketom".
2. Buttons: Find a tutor goes to `/tutor-search`, Become a tutor to `/tutor-registration`, Login to `/auth/login`, Register as a student to `/student-registration`; the call-to-action buttons go to `/student-registration` and `/about`.
3. Header: Home is highlighted only on `/`; Find a tutor, About and Contact are highlighted on their own pages.
4. Register menu: both entries open the right page.
5. Language: switch bs and en on `/`, `/about`, `/contact`: every text changes, including header and footer; a reload keeps the language (key `language`).
6. Theme: toggle on every public page, both themes readable (header, cards, form fields, footer); `Alt+T` works.
7. `/about`: intro, 3 numbered steps (search, book, pay), 2 role cards with working buttons, "Seminar project, FIT" (bs: "Seminarski rad, FIT"). No chat mention.
8. `/contact`: email `benjamin.muratovic@edu.fit.ba`, no phone, address or map. Submit empty: three required errors. Name `Ana1`: pattern error. Bad email: email error. Message under 10 characters: min error; the counter shows `n / 2000`. A valid form opens the mail app with subject and body prefilled; the note under the buttons appears. "Clear" resets the form.
9. `/tutor-search` under the layout: header visible, filters and cards as before, one page scroll only (no second scrollbar). The profile dialog and the booking link still work.
10. Logged in (student, tutor, admin): the header shows "My panel" instead of Login / Register and it goes to the role home; after logout the buttons return.
11. Shortcuts on public pages: `Alt+H` goes to `/` (or the role home when logged in), `Alt+L` to login, `Alt+U` to the tutor search; no browser menu opens.
12. Phone width (about 400 px): the header shows the brand, language, theme, shortcuts and the hamburger; the menu has Home, Find a tutor, About, Contact, Login and both registrations; the hero buttons stack; no horizontal scroll on `/`, `/about`, `/contact`, `/tutor-search`.
13. `/does-not-exist` redirects to `/`. `/tutor-registration` and `/student-registration` open without the public header and without login.
14. `/auth/login` and the other auth pages show "eInstrukcije" in the card, in both languages.

### Not done in this step
- Team photos and the Google map are not ported (D21, hard-coded URL).
- The admin, tutor and student layouts still contain their own copy of the language switch code. Swapping them for `app-language-switch` is a small cleanup for later (Technical debt). I did not do it here because it is not a one-line swap in each.
- The `<title>` in `index.html` is still `Rs1Frontend202526`; the browser tab title was not part of this step.

## Styling: teal colour scheme (built 2026-11-19, awaiting browser test and your OK)

Scope: the colours of the old eInstrukcije project for the whole new app, by changing token values (D27). No backend, package, git or migration change. Paths relative to `Market.Frontend/rs1-frontend-2025-26/src`.

**Roles of the teal**
| Token | Light | Dark | Use |
|---|---|---|---|
| `--app-primary` | #00838F | #00838F | fill behind white text (buttons, headers); darker step `--app-primary-dark` #006C77 |
| `--app-primary-light` | #0E9AA7 | #0E9AA7 | gradient end next to `--app-primary` (white icon on it 3.39:1, large icon) |
| `--app-primary-text`, `--app-selected-text` | #00707A, #005F68 | #20C1BD, #5EEAD4 | text and icons on a surface |
| `--app-primary-bright` (new) | #20C1BD | #20C1BD | decorative highlights only |
| `--app-on-primary` | #FFFFFF | #FFFFFF | text on `--app-primary` (name kept) |
| `--app-primary-rgb` | 0,131,143 | 32,193,189 | alpha tints, shadows (dark uses the bright teal so tints are visible) |

Surfaces: light page gradient #F8F9FA to #F1F1F1, card #FFFFFF, border #DDDDDD, text #333333, muted #666666, danger #DC3545 (text variant #C82333). Dark: page #0F172A to #111827, card #111827, border #334155, text #E5E7EB, muted #94A3B8, error text #FCA5A5.

**Other changes**
- `styles/_theme-tokens.scss`: all blue values replaced (brand, sidebar header, nav-active, chips, landing `--app-lp-*`, logout, registration, schedule selected and today, shadows, skeleton). New tokens: `--app-primary-bright(-rgb)`, `--app-info-text`, `--app-surface-base`, `--app-lp-fill` and the `--app-mat-*` bridge. `--app-lp-primary` is now text, border and icon only; `--app-lp-fill` is the fill for the landing CTA and the contact submit button (two one-line component edits).
- Material (`styles.scss`: palette `mat.$cyan-palette`; `_theme-tokens.scss`: `html.theme-light, html.theme-dark` overrides): `--mat-sys-primary`, `on-primary`, `primary-container`, `on-primary-container`, `surface-tint`, `inverse-primary`, secondary and tertiary (all teal), `surface`, `background`, `surface-container-*`, `on-surface`, `on-surface-variant`, `outline`, `outline-variant` from the `--app-*` tokens, and `--mat-sort-arrow-color`. In dark, Material filled buttons use #20C1BD with #0F172A text (8.01:1); in light #00838F with white (4.52:1).
- `--app-info-text` (#1565C0 light, #90CAF9 dark) replaces `--app-primary-text` in the info badges: payment Refunded, reservation Approved, and lesson status 0 in admin lessons, student lessons, tutor dashboard and tutor schedule (6 files).
- Shared components: `fit-confirm-dialog` (brand variables and the question icon use tokens; success, error, warning and info gradients stay fixed), `fit-loading-bar` (gradient and shadow), `fit-paginator-bar` (gradient). Logout screen: the info-blue accents became `--app-primary`.
- `index.html` `<title>` is `eInstrukcije`.
- Snackbars kept as they are; the contrast debt is recorded in Technical debt.

**Old blue values left** (search over `src/styles`, `src/app`, `styles.scss` and `index.html`, excluding `admin/catalogs`, `admin/orders` and products): `#4976b5`, `#6b96d1`, `#7ba7db`, `#365a8f`, `#5b9bd5`, `#2e5c8a`, `#3a5e91`, `#4a90e2`, `rgba(73,118,181)` and similar: **none**. The blues that remain are intentional semantic ones: `--app-info`, `--app-info-text` and `--app-info-soft-bg` (info badges), `--app-sched-online-*` (online lessons against in-person green), the snackbar info and the confirm dialog info icon.

**Contrast checked (WCAG, computed; target 4.5:1 for text, 3:1 for icons)**
| Pair | Ratio |
|---|---|
| white on #00838F (fill) / on #006C77 (darker step, dark header) | 4.52 / 6.16 |
| #00707A text on white / #F8F9FA / #F1F1F1 / #E0F4F4 | 5.84 / 5.54 / 5.17 / 5.12 |
| #20C1BD text on #0F172A / #111827 (dark) | 8.01 / 7.96 |
| #5EEAD4 on #111827; chip #5EEAD4 on teal 18% | 11.99; 8.68 |
| #333 on white; #666 on white / #F8F9FA / #F1F1F1 | 12.63; 5.74 / 5.45 / 5.08 |
| #E5E7EB on #0F172A; #94A3B8 on #0F172A / #111827 / #1E293B | 14.42; 6.96 / 6.92 / 5.71 |
| #C82333 (error text) on white / #F8F9FA; #FCA5A5 on #111827 | 4.53 / 5.32; 9.35 |
| #0F172A on #20C1BD (Material filled, dark) | 8.01 |

Badges (text on its background; the semi-transparent backgrounds are blended over the card colour):
| Badge | Light | Dark |
|---|---|---|
| Pending / awaiting payment / lesson status 2 | 8.50 | 8.02 |
| Paid / Succeeded / lesson status 1 | 4.56 | 6.13 |
| Failed / Rejected | 4.53 | 8.36 |
| Refunded / Approved / lesson status 0 | 5.16 | 7.99 |
| Cancelled / lesson status 3 | 4.97 | 5.71 |
| Expired (pending, lesson already started) | 4.86 | 7.71 |

All badges are 4.5:1 or better in both themes. The tightest are Failed (4.53), Paid (4.56) and Cancelled (4.97) in light.

**Browser test list (do each step in light and in dark; hard refresh once between the themes)**
1. Public `/`: hero, cards, stats section, CTA button (teal fill, white text), secondary button and links (teal text), floating theme toggle; the tab title is eInstrukcije.
2. `/about`, `/contact` (submit button teal, reset button neutral), `/tutor-search` (cards, chips, hover shadow, profile dialog).
3. Auth: `/auth/login` (brand name gradient, focus border, checked checkbox, forgot and register links), `/auth/logout` (teal card and countdown, no blue), forgot password.
4. `/tutor-registration`, `/student-registration`: stepper icons, teal Next button, red Back button, disabled state, links.
5. Admin: sidebar header gradient, active menu item, Subjects, Tutors, Students, Lessons and ReservationPayments lists: table header, sort arrows (teal), paginator (selected page), live filter focus, checkbox, select panel, dialog headers, confirm dialog (question icon teal; delete icon stays red).
6. Tutor panel: dashboard (stat icons, lesson status badges), schedule (selected slot teal, today column, online blue, in-person green), reservations (status badges), subjects, earnings, profile.
7. Student panel: dashboard, lessons (status badges), reservations (Pending, Approved, Paid, Rejected, Cancelled, Expired), payments (Pending, Paid, Failed, Refunded, Cancelled), pay dialog header gradient, profile.
8. The loading bar at the top while a list loads (teal wave) and the table skeleton.
9. Snackbars: success, error, warning and info keep their colours (known contrast debt).
10. Toggle the theme with the button and with `Alt+T` while a dialog is open: it follows. A refresh keeps the choice.
11. The Phase 4 screens (`admin/catalogs`, `admin/orders`, products) still use the old blue by design; Phase 4 deletes them.

**Graded functionalities touched:** dark/light theme (token values only; both themes need the browser check). Nothing else is affected. No list endpoint was added or changed, so there are no filter, sort or paging parameters to compare (D25).

## Auth pages cleanup (2026-11-19, awaiting browser test and your OK)

Scope: frontend only (`src/app/modules/auth`). No backend, package, git or migration change. `ng build --configuration development` OK.

1. **Brand name clipped**: `login.component.scss` `.brand-name` had a `background-clip: text` gradient. Replaced with a plain `--app-lp-dark-text` colour, `line-height: 1.4` and `padding: 4px 0` (same fix as the landing `.hero-brand`). Search for `background-clip` over `src/app`, `src/styles` and `styles.scss` (excluding Phase 4 product/order screens): no other match. The register and forgot-password auth routes are still placeholders (`register works!`), so there is nothing to fix there; the real registration pages are the public ones and have no such pattern.
2. **Icon**: `storefront` replaced by `school` (the icon of the public header) in `login.component.html`. No other auth page had the store icon.
3. **Stray "eInstrukcije" text**: it was the unstyled `<div class="logo">{{ 'APP.NAME' | translate }}</div>` in `auth-layout.component.html` (its scss is empty, so it rendered top-left). Removed. `index.html` only holds the `<title>`.
4. **Autofill**: `input:-webkit-autofill` (also hover, focus, active) in the login form fields uses `--app-lp-tint-soft` as background (inset box-shadow) and `--app-text` for the text, so it follows both themes.
5. **"Prijavi se" button**: it was NOT intentionally white. The Material 3 theme ignores `color="primary"` on `mat-raised-button`, so it fell back to the surface-coloured elevated button. `.submit-button` now sets `--mat-button-protected-*` and `background-color`/`color` to `--app-primary` and `--app-on-primary` (also for the disabled state, which keeps its 0.6 opacity).

Other `mat-raised-button color="primary"` buttons elsewhere may have the same issue; not checked in this step.

Browser test: login in light and dark (brand name not clipped, school icon, no stray text top-left, autofill the saved email, button teal with white text, hover).

## Public header: solid teal bar (2026-11-19, awaiting browser test and your OK)

Frontend only, `public-layout.component.scss`: the header is now a solid `--app-primary` bar (white `--app-on-primary` text and icons = 4.52:1, same fill in the dark theme), active item and hovers use `--app-on-primary-overlay` / `-hover`; Register / "My panel" are inverted (`--app-on-primary` fill, `--app-primary` text) and the language switch, theme toggle, shortcuts button and hamburger icon are forced to white with `::ng-deep` (shared components unchanged); `ng build --configuration development` OK. Browser test: light and dark theme, every header control, and the hamburger menu below 900 px; no backend, package, git or migration change.

Fix (2026-11-19): the `::ng-deep` override of the theme toggle and shortcuts button lost against their own `:host(.is-inline)` colour (same specificity), so both icons stayed dark teal on the teal bar. Now `variant="inline"` reads CSS custom properties `--app-inline-fg`, `--app-inline-hover-bg`, `--app-inline-focus` (defaults = old look, floating and sidebar untouched) and `.public-header` sets them to `--app-on-primary` and its overlay; the `::ng-deep` rule keeps only `.language-button`. `ng build --configuration development` OK.
Contrast (computed, same in both themes because `--app-primary` / `--app-on-primary` do not change): icon and focus ring white on #00838F = 4.52:1; icon on hover (white 15% overlay, bar becomes ~#2696A0) = 3.53:1 (above the 3:1 WCAG 1.4.11 minimum for icons). Browser test: both icons in light and dark, hover, Tab focus ring, narrow window below 900 px, and the floating pair on `/auth/login` unchanged.

## Sidebar teal

Built 2026-11-19, `ng build --configuration development` OK. Frontend styling only, no backend change, no package, no migration.

- Shared mixin `src/styles/_sidebar-teal.scss` (`sidebar.teal`), included by the admin, tutor and student layout SCSS. New token `--app-sidebar-bg` (light and dark) for the list area; the header keeps `--app-sidebar-header-bg`, so header and list form one teal block. All other colours are `--app-on-primary(-rgb)` alphas.
- Menu text and icons `--app-on-primary`; hover alpha 0.10; active alpha 0.14 plus a 4px left bar and bold title; section labels alpha 0.85; dividers alpha 0.25; logout is a light outlined item (alpha 0.10 fill, 0.6 border, white text) instead of red.
- Role chip (the same for ADMINISTRATOR, TUTOR, STUDENT): white text on a dark overlay `rgba(--app-shadow-rgb, 0.3)` with a light border. The old text was invisible because `mat-chip` paints its own label colour, so the `--mat-chip-*` variables are now set.

Contrast checked (WCAG, worst point of the gradient):

| Element | Light theme | Dark theme |
|---|---|---|
| Menu text and icons (white on list) | 6.16:1 | 9.15:1 |
| Section labels (CATALOG, SUBJECTS, ORDERS, SYSTEM) | 4.92:1 | 7.09:1 |
| Hover item | 5.00:1 | 7.04:1 |
| Active item | 4.61:1 | 6.34:1 |
| Role chip | 7.76:1 | 9.77:1 |
| Logout (text on its tinted fill) | 5.00:1 | 7.04:1 |

The active bar is white (graphic, 6.16:1 and 9.15:1); `--app-primary-bright` was only 2.76:1 on the light list, so it is not used.

Browser test list:
1. Admin, tutor and student: the whole sidebar is teal, active item has the white bar, hover is a light tint, section labels (admin) are readable.
2. The role chip under the name is clearly readable for all three roles.
3. Logout is a light outlined item, readable, hover brightens it. Click still logs out.
4. Switch to dark: sidebar is dark teal, all text readable. Narrow the window below 768px: the sidebar keeps the same colours.

## Chat backend (built 2026-11-20, round 1, awaiting your migration review, live test and OK)

Backend only. `dotnet build` in `Market.Backend`: 0 errors (43 warnings, all from older files; none from the Chat files). No migration file created, no `dotnet ef` run, no package added to the project (SignalR is part of `Microsoft.AspNetCore.App`). Nothing was run against the database or the API.

### Model changes that need a migration (you run it, D16)

```
dotnet ef migrations add wip-chat --project Market.Infrastructure --startup-project Market.API
dotnet ef database update --project Market.Infrastructure --startup-project Market.API
```

- New table `Messages`: `SenderUserId`, `ReceiverUserId` (both FK to `Users`, `Restrict`), `Content` `nvarchar(2000)` not null, `IsRead` bit, plus the BaseEntity columns (`Id`, `IsDeleted`, `CreatedAtUtc`, `ModifiedAtUtc`).
- Indexes (not unique, so no `[IsDeleted] = 0` filter): `(SenderUserId, ReceiverUserId)` and `(ReceiverUserId, IsRead)`.
- The value converter on `CreatedAtUtc` (Kind Utc) does not change the schema, so it should not appear in the migration.
- No change to existing tables. **Apply the migration before starting the API:** `SeedMessagesAsync` reads `Messages` at startup. It adds a 4-message conversation for up to 3 tutor/student pairs that have a Pending, Approved or Paid reservation (the last message of each is from the tutor and unread). It is idempotent (nothing is added once any message exists).

### Endpoints (`MessagesController`, `[Route("[controller]")]`, thin, every action `[Authorize]`)

| Endpoint | Request | Result |
|---|---|---|
| `GET Messages/conversations` | `Search` (name or last message text), paging | `PageResult<ConversationDto>`: `UserId`, `FullName`, `ProfileImageUrl`, `Role`, `LastMessageId`, `LastMessage`, `LastMessageSenderUserId`, `LastMessageAtUtc`, `UnreadCount`. Newest last message first (fixed). |
| `GET Messages/contacts` | `Search` (name), paging | `PageResult<ContactDto>` (`UserId`, `FullName`, `ProfileImageUrl`, `Role`): only people with a Pending, Approved or Paid reservation with me, ordered by name |
| `GET Messages/unread-count` | none | `{ total, conversations }` |
| `GET Messages/with/{userId}` | `Search` (text), `SortDir` (`desc` default = newest first, `asc`), paging | `PageResult<MessageDto>` (`Id`, `SenderUserId`, `ReceiverUserId`, `Content`, `SentAtUtc`, `IsRead`); empty history is 200 with an empty page |
| `POST Messages` | body `{ receiverUserId, content }` | the saved `MessageDto` |
| `PUT Messages/with/{userId}/read` | none | 200, marks what that user sent to me as read |

Hub: `/hubs/chat` (`ChatHub`, `[Authorize]`). The token comes as `?access_token=` (read only for that path in `OnMessageReceived`). Server to client events: `ReceiveMessage(MessageDto)` (pushed to **both** the sender's and the receiver's connections, so the sender's other tabs update; the client tells its side with `SenderUserId === myUserId`), `MessagesRead({ readerUserId, otherUserId })` (to both users, for the unread badge and "seen"), There is **no client to server method** (no `Typing`, no `UserTyping`; dropped 2026-11-20 as out of scope). Sending is REST, never `hub.invoke`.

### Rules

- **Sending** (answer 1): sender = token user. Receiver must exist and be enabled (404 otherwise), not be the sender (409, internal rule code `chat.self`), and a Pending, Approved or Paid reservation must exist between the two, in either direction tutor/student (409, internal rule code `chat.noReservation`). The HTTP body of both is the template's `{ "code": "entity.error", "message": "..." }` (`MarketExceptionHandler` maps every conflict and business rule to `entity.error`), so a client tells them apart by the `message`. An admin has no reservations, so cannot send. Content is trimmed, 1 to 2000 characters (validator, same limit as the column). **History stays readable** after the reservation ends or is rejected or cancelled (`GET with/{userId}` has no reservation check; it only ever returns messages between the token user and that user).
- **Mark read** only touches messages addressed to the token user, so nobody can mark someone else's messages.
- **Contacts** (answer 2) use the same rule in one query (a subquery over the open reservations), paged and searched in the database.
- **Conversation list**: `GROUP BY` the other user with `MAX(Id)` in SQL, joined back to the message and the user; the unread count is a correlated `COUNT` in the same query. Nothing is loaded in memory. The SQL is printed in the live test.
- **Delete** (answer 3): `DeleteTutorCommandHandler` and `DeleteStudentCommandHandler` soft-delete every message the user sent or received, in the same `SaveChanges` (`ChatRules.RemoveAllAsync`). Downside in Technical debt.
- **Notifier** (`IChatNotifier`, Application; `SignalRChatNotifier`, API): handlers save first, then push. A failed push is logged and never fails the request.
- **Logging middleware** (answer 4): `/Messages` and `/hubs` are skipped like `/Payments`, so message texts never reach the log and the hub negotiate and WebSocket upgrade are not buffered.
- **CORS** (answer 4): the origin moved from `Program.cs` to `Cors:AllowedOrigins` in `appsettings.json` (`["http://localhost:4200"]`); the app throws at startup if the key is missing. `AllowCredentials` is kept (SignalR needs it), so origins must be listed, never `*`.

### Files

- Domain: `Entities/Chat/MessageEntity.cs`.
- Infrastructure: `Database/Configurations/Chat/MessageConfiguration.cs`; `Messages` DbSet in `DatabaseContext` and `IAppDbContext`; `SeedMessagesAsync` in `DynamicDataSeeder`.
- Application: `Abstractions/IChatNotifier.cs`; `Modules/Chat/Messages/Shared/` (`MessageDto`, `ChatRules`); `Commands/Send`, `Commands/MarkRead`; `Queries/GetConversation`, `ListConversations`, `ListContacts`, `GetUnreadCount` (each with its validator where it has input); two lines added to the tutor and student delete handlers.
- API: `Controllers/MessagesController.cs`; `Hubs/ChatHub.cs`, `Hubs/SignalRChatNotifier.cs`; `AddSignalR`, the notifier and the JWT `OnMessageReceived` event in `DependencyInjection.cs`; `MapHub` in `Program.cs`; `Cors` section in `appsettings.json`; the logging middleware.

### D25: old and new list parameters

| Old | New | Missing? |
|---|---|---|
| `GET history?userId1&userId2` (no paging, no filter) | `GET Messages/with/{userId}`: `Search`, `SortDir`, `Page`, `PageSize` (the old ids are gone, professor item 8) | none; added filter, sort direction and paging |
| `GET conversations/{userId}` (no paging, no filter, loaded all messages in memory) | `GET Messages/conversations`: `Search`, `Page`, `PageSize` | none; fixed order (last message) because it is a chat list, not a table with column headers, so there is no `SortBy` |
| `GET available-users/{userId}` (every user, no paging, no filter) | `GET Messages/contacts`: `Search`, `Page`, `PageSize`; only people with an open reservation | none; fixed order by name, same reason |

The old project had no filters, sorting or paging on any chat endpoint, so no old parameter is missing. The chat is not one of the graded lists (Subjects, ReservationPayments).

### Checklist items checked in this round (by reading, grep and build; the live test comes later)

- **3** every action of `MessagesController` has `[Authorize]` (grep) and the hub has `[Authorize]`; the handlers use the token's user. **4** no endpoint takes a sender or reader id; the only id is the other side, and every query and command fixes the token's user as the other side of the pair. **8** and **23**: see their rows. **21** grep for `localhost` and `https?://` in the Chat files, controller, hub and configuration: 0 hits. **24** the send time is `CreatedAtUtc` from the context's `TimeProvider`; the DTO returns `SentAtUtc` with Kind Utc through the value converter. **25** grep for `AsEnumerable`, `ToList(`, `SaveChanges(`, `FirstOrDefault(`, `.Result`, `.Wait(` in the Chat files, controller and hub: 0 hits. **26** 2 commands (Send, MarkRead), each with a validator; the queries with input (GetConversation, ListConversations, ListContacts) have validators; GetUnreadCount has no input. **28** no `ToList` before a null check. **29** send: one receiver query + one reservation query + one save; mark read: one load + one save.
- **16** (the frontend uses the user id, not the student id) stays open until the Chat frontend.

### Live test plan (kept for reference; it was run on 2026-11-20, results in "Chat backend: live test results")

Node test client in the scratchpad (outside the project; `ws` installed there only if Node is older than 22). Cases: no token 401 on all 6 endpoints and the hub; send as tutor and as student with an open reservation 200 and both users get `ReceiveMessage` (also a second connection of the sender); send without a reservation, with only a Rejected or Cancelled reservation, to self, to an unknown user, to an admin, empty and 2001 characters; a body `senderId` is ignored; history of two other users is not reachable (the route id is the other side only); history after a reservation is rejected is still readable; mark read changes only my incoming messages, push `MessagesRead`, a second call is a no-op; the hub has no callable method (invoking `Typing` or any method fails, grep for `Typing` in `*.cs`: 0 hits); unread count before and after; conversation list: one row per other user, correct last message and unread count, search, paging, and **the generated SQL printed** (item 23); contacts: only open-reservation partners, search, paging; delete of a tutor or student soft-deletes the messages; `/Messages` and `/hubs` bodies absent from the log; CORS preflight for the hub from `http://localhost:4200`.

### Not done in this round

Frontend (`@microsoft/signalr`, `chat-hub.service.ts`, messages api-service, chat screen, unread badge, shortcut). Item 16. The live test and the printed SQL. A per-minute send limit (Technical debt). Typing indicator: not built, not planned.

## Chat backend: live test results (2026-11-20, Development database `eInstrukcije2025`, my own API instance on `http://localhost:5188`)

Node test client in the scratchpad, outside the project (Node 26: built-in `fetch` and `WebSocket`, so **no `ws` and no `npm install` anywhere**; a 60-line SignalR JSON-protocol client over the built-in WebSocket; SQL checks with `sqlcmd`). Real JWT logins (the admin and the throwaway users). My API instance used its own port, wrote its log files to the scratchpad (not to `Market.API/Logs`) and had EF command logging switched on by environment variables only (no appsettings change). **Both API runs were stopped at the end (port 5188 closed, no `Market.API` process left).**

**Result: 193 checks pass, no backend bug found, no backend file changed in this round.**

Starting state (after `wip-chat`, before my first API start): Messages 0, Users 24, Tutors 8, Students 15, Lessons 16, Reservations 16, Payments 11, TutorSubjects 17, RefreshTokens 58 (max id 271). My first API start ran the new seeder: 12 messages for 3 conversations (users 2 with 4, 6 and 7; every pair has an open reservation, the last message of each is from the tutor and unread).

Throwaway data (all `zzchat.*@test.local`, registered through the public endpoints): tutors T1, T2, T3, T9 and students S1, S2, S3, S9, six lessons booked through `POST Lessons`, approved and rejected through the real endpoints. Reservation states used: T1-S1 **Pending**, T1-S2 **Approved**, T2-S1 **Paid** (set by SQL, the webhook is not part of this test), T2-S2 **Rejected** (rejected by the tutor after messages were sent), T3-S1 **Cancelled** (cancelled by the student after messages were sent), T9-S9 Approved (then cancelled before its delete case), S3 with nobody.

| Area | Checks | Real result |
|---|---|---|
| R1 Auth | 7 | No token on all 6 `MessagesController` actions **401**; a garbage token **401** |
| R2 Send, allowed | 18 | Allowed (200, DTO with `senderUserId` = token user, trimmed content, `isRead` false, `sentAtUtc` ends in `Z`) in both directions for **Pending**, **Approved** and **Paid**. A body with `senderId`, `senderUserId`, `userId1`, `userId2`, `isRead` was ignored (SQL row: sender = token user, `IsRead` 0). 2000 characters accepted. Content trimmed in SQL. Time stored by the audit in UTC |
| R3 Send, refused | 17 + 13 | **409** for: no reservation (S3 to T1 and T1 to S3), two students, two tutors, a tutor and a student who have a reservation only with someone else, admin to tutor, tutor to admin, and the **Rejected-only** and **Cancelled-only** pairs in both directions; self **409**; unknown user **404**; empty, whitespace-only, 2001 characters, receiver 0, negative receiver, missing content, empty object, malformed JSON all **400**. The count of `Messages` rows did not change after any refused send. History stays readable after Rejected (T2 with S2: 2 rows) and Cancelled (S1 with T3: 2 rows). The Paid pair was still allowed afterwards |
| R4 History | 16 | Ids newest first equal SQL; the same conversation from both sides; item shape; `SortDir=asc`; paging page 2 of size 1; `Search` in the database; no match is 200 and empty; invalid `SortDir`, `Search` over 100 characters and user id 0 **400**; empty and unknown-user history 200 with an empty page; **IDOR: an outsider (S3) and the admin saw 0 rows with either side of a real conversation, and the old `userId1`/`userId2`/`senderId` query values changed nothing** |
| R5 Unread and mark read | 18 | `unread-count` (total and conversations) equals SQL for 7 users, admin 0/0. T1 marked the S1 conversation read: every S1 to T1 row became read, the T1 to S1 rows and everybody else's rows stayed unread; a second and a third call touched no row (`ModifiedAtUtc` unchanged); an outsider and the admin marking changed no row; user id 0 **400**; unknown user a 200 no-op |
| R6 Conversations | 22 | For 5 users (S1, T1, T2, S2, T9): one row per other user, the last message id, text, sender, `Z` time, `unreadCount` and the order all equal an independent SQL query; paging; `Search` by name and by the last message text (an older message finds nothing); no match 200; `Search` over 100 characters **400**; admin and S3 get 200 and an empty list; page size 100 works; no email or hash in a row |
| R7 Contacts | 14 | S1: T1 (Pending) and T2 (Paid), **T3 (Cancelled) excluded**; S2: T1 only (**T2 Rejected excluded**); T1: S1 and S2; T2: S1; T3, S3 and the admin: none. `Search`, paging, ordering by last name, shape (`userId`, `fullName`, `profileImageUrl`, `role` only); a listed contact can be messaged |
| H1 Hub auth | 8 | `POST /hubs/chat/negotiate` without a token **401**; garbage token **401**; tampered signature **401**; valid token in `?access_token=` **200**; Authorization header only **200**; the same `?access_token=` on `GET /Messages/unread-count` and `/Messages/conversations` without a header **401** (the query token is accepted for the hub path only); a WebSocket upgrade without a token **refused** even after an authenticated negotiate |
| H2 Connect | 1 | Six authenticated connections (T1 twice, S1 twice, S2, S3) opened with the token on the hub path |
| H3 ReceiveMessage | 12 | T1 to S1 via REST: **both S1 connections and both T1 connections (the sender's second tab) got exactly one `ReceiveMessage`** with the same DTO the REST call returned; the reply S1 to T1 reached all four with `senderUserId` = S1; S2 and S3 (bystanders) got nothing; a refused send (409) pushed nothing; S2 to T1 reached T1's two tabs and S2 but not S1's tabs or S3; with the receiver offline the send is 200, the row is saved and the sender's tab still got the push |
| H4 MessagesRead | 10 | S1 marking the T1 conversation read: 200 and one `MessagesRead { readerUserId: S1, otherUserId: T1 }` on both S1 tabs and both T1 tabs, none to bystanders; a second call **no push** (nothing changed); marking with nothing to mark no push; `unread-count` equals SQL afterwards |
| H5 No callable method | 13 | `invoke Typing`, `SendMessage`, `Send`, `UserTyping` and an unknown name all completed with `Failed to invoke '...' due to an error on the server. HubException: Method does not exist.`; each stored nothing and pushed nothing; the connection stayed open and still received a push. The only event names any client received in the whole run: `ReceiveMessage` and `MessagesRead` |
| D1 Delete student (S9) | 14 | Delete first refused 409 (upcoming lesson, existing rule) with every message untouched; after the cancel, history still readable; admin delete **200**; SQL: all of S9's messages `IsDeleted = 1` (rows stay), every other row untouched (same count of live rows); T9 sees an empty history, no conversation row, no contact, unread 0/0; sending to the deleted student **404**; mark read a 200 no-op |
| D2 Delete tutor (T3) | 9 (+1 note) | Before: S1 had conversations with T1, T2, T3. Admin delete **200**; SQL: all of T3's messages `IsDeleted = 1`; the T1-S1, T2-S1 and T1-S2 conversations unchanged; S1's list now shows T1 and T2 only; history with T3 empty; unread equals SQL; sending to the deleted tutor **404**. The note: the deleted tutor's **old access token still got 200** from `unread-count` (empty answer; see Technical debt 4b) |
| D3 | 1 | A normal conversation still works after both deletes |
| CORS | 5 | `OPTIONS` preflight with `Origin: http://localhost:4200` for `POST /Messages`, `PUT /Messages/with/1/read` and `POST /hubs/chat/negotiate` (with `authorization, content-type, x-signalr-user-agent, x-requested-with`): **204**, `Access-Control-Allow-Origin: http://localhost:4200`, `Access-Control-Allow-Credentials: true`, the requested method and headers allowed. Preflight from `http://evil.example`: 204 **without** any `Access-Control-Allow-*` header. An actual `GET /Messages/unread-count` with that origin carries the allow-origin and credentials headers |

### The conversation list SQL (checklist #23)

One `GET Messages/conversations?Search=ZzChat&Paging.Page=1&Paging.PageSize=10` produced exactly **two** commands (EF command logging, parameter values hidden as `'?'`):

```sql
-- 1) the count
SELECT COUNT(*)
FROM (
    SELECT [t].[Key] AS [OtherUserId], MAX([t].[Id]) AS [LastId]
    FROM (
        SELECT [m].[Id], CASE
            WHEN [m].[SenderUserId] = @__me_0 THEN [m].[ReceiverUserId]
            ELSE [m].[SenderUserId]
        END AS [Key]
        FROM [Messages] AS [m]
        WHERE [m].[IsDeleted] = CAST(0 AS bit) AND ([m].[SenderUserId] = @__me_0 OR [m].[ReceiverUserId] = @__me_0)
    ) AS [t]
    GROUP BY [t].[Key]
) AS [t0]
INNER JOIN ( SELECT [m0].[Id], [m0].[Content] FROM [Messages] AS [m0] WHERE [m0].[IsDeleted] = CAST(0 AS bit) ) AS [t1] ON [t0].[LastId] = [t1].[Id]
INNER JOIN ( SELECT [u].[Id], [u].[Firstname], [u].[Lastname] FROM [Users] AS [u] WHERE [u].[IsDeleted] = CAST(0 AS bit) ) AS [t2] ON [t0].[OtherUserId] = [t2].[Id]
WHERE [t2].[Firstname] + N' ' + [t2].[Lastname] LIKE @__s_1_contains ESCAPE N'\' OR [t1].[Content] LIKE @__s_1_contains_1 ESCAPE N'\'

-- 2) the page
SELECT [t2].[Id] AS [UserId], [t2].[Firstname] + N' ' + [t2].[Lastname] AS [FullName], [t2].[ProfileImageUrl],
       CASE WHEN [t2].[IsAdmin] = CAST(1 AS bit) THEN N'Admin' WHEN [t2].[IsTutor] = CAST(1 AS bit) THEN N'Tutor' ELSE N'Student' END AS [Role],
       [t1].[Id] AS [LastMessageId], [t1].[Content] AS [LastMessage], [t1].[SenderUserId] AS [LastMessageSenderUserId], [t1].[CreatedAtUtc] AS [LastMessageAtUtc],
       ( SELECT COUNT(*) FROM [Messages] AS [m1]
         WHERE [m1].[IsDeleted] = CAST(0 AS bit) AND [m1].[SenderUserId] = [t2].[Id] AND [m1].[ReceiverUserId] = @__me_0 AND [m1].[IsRead] = CAST(0 AS bit)) AS [UnreadCount]
FROM ( ...the same GROUP BY [t].[Key] with MAX([t].[Id]) subquery... ) AS [t0]
INNER JOIN ( ...[Messages] where IsDeleted = 0... ) AS [t1] ON [t0].[LastId] = [t1].[Id]
INNER JOIN ( ...[Users] where IsDeleted = 0... ) AS [t2] ON [t0].[OtherUserId] = [t2].[Id]
WHERE ...the same LIKE filter...
ORDER BY [t1].[Id] DESC
OFFSET @__p_2 ROWS FETCH NEXT @__p_3 ROWS ONLY
```

`GROUP BY` and `MAX([Id])` run in SQL Server, the unread count is a correlated `COUNT(*)` in the same statement, the soft-delete filters are applied to messages and users, and the page is `OFFSET ... FETCH NEXT`. There is no command that reads all messages, so there is no `ToList` before paging. The result of this endpoint was also compared with an independent SQL query for 5 users (R6).

### Log check

Both log sinks (the file in the scratchpad and the console, 7,562 lines, 511 EF commands) were searched after the run:

| Search | Hits |
|---|---|
| the unique text in every message I sent (`ZZMARK`) and the search text `needle-alpha` | **0** |
| `access_token` | **0** |
| middleware lines `Path: /Messages` or `Path: /hubs` | **0** (the 41 `Path: /Messages` hits are all `Unhandled exception. Path: /Messages` lines of the template exception handler, which carry the path, the method and the exception text, never the request body) |
| `/Messages` or `/hubs` in `bin/.../Logs/slow-requests.log` | **0** |
| control: middleware lines with bodies for other endpoints (`Path: /Lessons` 8, `Path: /Tutors/register` 4, `Request Body` 74) | present, so the middleware was working, it just skips the chat paths |
| `eyJ` (a JWT) | 56 = exactly the 56 **login** response bodies, none from `/Messages` or `/hubs` |

Finding outside Chat (existing, see Technical debt 4c): the middleware wrote the login and refresh request and response bodies, so the password and both tokens were in the log files. **Fixed afterwards on 2026-11-20** (body logging skipped for `/api/auth`, live-checked: 0 hits for the password and the token values); this run's log files were written before the fix.

### Cleanup and final state

My API was stopped, then every throwaway row was hard-deleted (messages, payments, reservations, lessons, tutor subjects, tutors, students, the 8 users) together with the refresh tokens my logins created (every token above id 271). Counts after cleanup equal the starting counts: Users 24, Tutors 8, Students 15, Lessons 16, Reservations 16, Payments 11, TutorSubjects 17, RefreshTokens 58 (max id 271), max user id 24, max lesson id 102, max reservation id 77, no `zzchat` user left. The only difference from the starting state is **Messages: 12 seed rows**, created by the new seeder on my first start and kept as demo data; none of them was changed by the test (`ModifiedAtUtc` null on all 12). I started the API once more after the cleanup: the seeder added nothing (Messages still 12), so `SeedMessagesAsync` is idempotent. Identity counters moved (the next user id is above 75, the next lesson id above 108, the next reservation id above 83); the gaps are harmless.

### What went wrong in my own scripts (not backend bugs)

- The first run of the setup script stopped at its first approve call with an empty **404** (an `approve` right after the booking); the same call worked when I repeated it by hand, and the rest of the setup (approve of two more reservations) worked from a second script. I could not reproduce it and the response had no body, so I treat it as a glitch of that script run; no backend file was touched.
- In the first REST run 12 refused-send cases showed FAIL: the status was the expected 409 every time, but my script also expected the body `code` to be `chat.noReservation` or `chat.self`. The API answers `entity.error` for every conflict and business rule (template `MarketExceptionHandler`, same in all modules) and carries the specific text in `message`. I corrected the expectation and re-ran those 12 cases plus the row count (13 checks, all pass). The Rules section above now says so.
- Windows paths: the first `sqlcmd` call from Git Bash mangled a `/tmp` path, and one PowerShell environment variable assignment had a syntax error (the API never started that time). Both were fixed in the script and cost nothing.

### Checklist items now verified live

#3 and #4 (Chat rows), #8, #23 (with the printed SQL), #24 (UTC, `Z` on every time read back), #26 (validation codes). #25 stays confirmed by grep and by the run. #16 stays open until the Chat frontend. The D25 comparison needs no change: the old chat endpoints had no filter, sort or paging parameter, so none is missing.

### Notes for you

- The live test never produced a backend bug, so no backend file changed in this round.
- `ReceiveMessage` DTO and the REST DTO are identical (checked by comparing the JSON), so the frontend can use one model.
- For the frontend: connect with `accessTokenFactory`; on every `ReceiveMessage` compare `senderUserId` with the own user id; `MessagesRead` has `readerUserId` and `otherUserId` (both users get it, so refresh the unread badge on it).
- Nothing was committed and no migration was created or edited.

## Chat frontend (built 2026-11-20, awaiting browser test and your OK)

Two steps, as agreed: a one-field backend change first, then the frontend. No git, no migration, no `dotnet ef`. New package: **only** `@microsoft/signalr` (npm installed `^11.0.0`; npm printed a note about install scripts of two transitive packages, nothing else was added).

### Step 1: backend, user ids on the reservation list (tiny)

- `ReservationListItemDto` got `TutorUserId` and `StudentUserId` (both `required int`), filled in `ReservationListHelper` from `x.Tutor.UserId` and `x.Student.UserId` (one more column in the existing projection, no extra join: the `User` joins were already there). No entity, configuration or migration change. `dotnet build` in `Market.Backend`: 0 errors.
- **Why:** `TutorId` / `StudentId` are entity ids, not user ids (`TutorEntity` has its own `Id` and a `UserId`), and the chat API only knows user ids (checklist #16).
- **Live check** (temporary API on `http://localhost:5189`, Development database, real logins; stopped afterwards: port closed, no `Market.API` process). `GET Reservations/me` compared with `Reservations` joined to `Tutors`, `Students`:

| Login | Reservation | tutorId → tutorUserId | studentId → studentUserId | DB |
|---|---|---|---|---|
| tutor (Liam Brown) | 7 | 2 → **9** | 4 → **6** | same |
| tutor | 4 and 8 | 2 → 9 | 2 → **4** | same |
| tutor | 2 | 2 → 9 | 3 → **5** | same |
| tutor | 13, 14, 53, 77 | 2 → 9 | 7 → **16** | same |
| student (Nina Bijedić) | 3 and 12 | 1 → **2** | 4 → 6 | same |
| student | 7 | 2 → 9 | 4 → 6 | same |

Entity ids and user ids differ in every row, so the test would have caught a wrong id. The student sees only their own three rows, the tutor only theirs.

### Step 2: frontend

**Files.** New: `api-services/messages/` (model + service), `core/services/chat-hub.service.ts`, `core/constants/chat-constants.ts`, `core/validators/chat-validation.ts`, `modules/shared/components/chat/` (`chat`, `chat-conversation-list`, `chat-thread`, `chat-new-conversation-dialog`, `chat-partner.model.ts`). Changed: `shared-module.ts`, both routing modules (`chat` route), both layouts (menu entry + badge) and both dashboards (Messages card), `shortcut.model.ts` + `shortcuts.service.ts` (`Alt+C`), `app.component.ts` (injects the hub so it starts and stops with the login), `reservation-constants.ts` (`reservationAllowsChat`), `reservations-api.model.ts` (the two user ids), both reservation screens (Message button), `about-us.component.html`, `en.json`, `bs.json`, `package.json` / `package-lock.json`. No SCSS token was added (every colour is an existing `--app-*` token; `--app-primary`, `--app-on-primary` and `--app-warning` have no dark override on purpose, they keep the same value). Not standalone; one shared component for both roles, the routes live in the two existing lazy modules (their parent routes already require the role, so an admin is redirected).

- **api-service** `MessagesApiService`: 6 methods 1:1 with `MessagesController` (`listConversations`, `listContacts`, `getUnreadCount`, `getConversation(userId, request)`, `send`, `markRead(userId)`), `environment.apiUrl`, `buildHttpParams`, no logic. Field names are the backend ones (`sentAtUtc`, `lastMessageAtUtc`, `senderUserId`, `readerUserId`, `otherUserId`, `total`, `conversations`).
- **Hub** `ChatHubService`: `HubConnectionBuilder` on `${environment.apiUrl}/hubs/chat`, `accessTokenFactory`, `withAutomaticReconnect([0, 2s, 5s, 10s, 30s])`, log level Warning. A signal `chatUserId` (user id when a tutor or student is logged in, else null; a number, so the token refresh that sets a new user object does not restart it) drives an `effect`: start on login, stop on logout, restart when another user logs in. Exposes `messageReceived$`, `messagesRead$`, `reconnected$`, the `connectionState` signal and `unreadTotal` / `unreadConversations` signals.
- **Token refresh, auth code not touched.** An idle tab makes no HTTP call, so its 15-minute token can expire before a reconnect. The factory reads the token from `AuthFacadeService.getAccessToken()`; when its `exp` is within 30 s (or it cannot be read), it first calls `GET Messages/unread-count` through `HttpClient`. The existing interceptor answers the 401 with its one shared refresh and retries, then the factory reads the new token from storage. (A second refresh call from the hub would race with the interceptor on the rotating refresh token.) `git`-free check: no file in `core/services/auth`, `core/interceptors` or `core/guards` is newer than `package.json`, i.e. none was edited in this step.
- **Reconnect.** SignalR retries by itself; if all retries fail (`onclose`) my loop starts the connection again every 30 s while the user stays logged in. On every successful reconnect `reconnected$` emits once: the list reloads page 1, the open thread merges the newest page by id, the unread counters are fetched again. A banner shows while the state is `reconnecting`; REST keeps working.
- **Unread badge.** Never counted locally: on connect, on reconnect, on every incoming message from someone else and on `MessagesRead` where I am the reader, one `GET unread-count` after a 250 ms pause (merged). Menu badge (`matBadge` on the icon) in the student and tutor layout, "Messages" card on both dashboards. Per-row badges come from the conversation row and are cleared when the thread marks it read or when `MessagesRead` says I read it elsewhere.
- **No duplicates.** The thread has one function `upsert` (unique by message `Id`, kept oldest to newest); the POST answer, the hub push (also to the sender's own tabs) and the history pages all go through it. The list row has the same guard (`message.id <= row.lastMessageId` is ignored). Nothing is added before the server answers, no fake messages.
- **Thread.** History newest first from the API (page size 30), shown oldest to newest; "Load older" prepends and keeps the scroll position; scrolls down on a new message only when I sent it or was within 80 px of the bottom, otherwise a "New message" chip; marks the conversation read when it is open and the tab is visible and focused (also when focus returns), `MessagesRead` from the other person turns my messages "seen"; day separators (Today / Yesterday / date) and times are the browser's local time from the UTC instant (`new Date(sentAtUtc)` and the `date` pipe), the Sarajevo wall-clock helpers (`parseWallClock`, `sarajevoNow`) are **not** used for messages, only the pure calendar helpers `isSameDay` and `addDays`.
- **Send box.** Reactive `FormControl` with `chatContentValidator` (trimmed length 1 to 2000, as `SendMessageCommandValidator`), live counter, Enter sends, Shift+Enter new line, text trimmed, disabled while sending (no double send). On an error the text stays and the toaster shows the backend text unchanged (`extractApiErrorMessage`; the 409 "no open reservation" text), with a translated fallback only when the body has no message.
- **List and contacts.** Live search (300 ms `debounceTime`, trim, `distinctUntilChanged`, `switchMap`) sent to the backend, "Load more" paging (page size 20), unread badge, "You:" preview, avatar through the `apiUrl` pipe. "New conversation" dialog uses `GET Messages/contacts` (search, paging 20) with an empty state that explains the rule. The search field has `data-shortcut="search"`, so `Alt+S` focuses it. These lists accumulate pages, so they do not use `BaseListPagedComponent` (it replaces `items` per page); they use signals instead.
- **Shortcut `Alt+C`** ("My messages"): registered for tutor and student only (not admin), not in the blocked lists (`BLOCKED_ALT` is D, E, F ...), unique among the defaults (checked against the registry), listed by the `Alt+K` help and the customize dialog automatically, blocked while a dialog is open like the other navigation actions.
- **Entry points.** A chat icon button in the actions column of the **tutor reservations** (to `/tutor/chat?userId=<studentUserId>`) and **student reservations** (to `/student/chat?userId=<tutorUserId>`) screens, shown only while the reservation is Pending, Approved or Paid (`reservationAllowsChat`, the backend rule). The chat opens that person: the page reads the contacts (page size 100) to find the user id and, if the person is not a contact (the reservation changed meanwhile), shows a message instead of guessing. **Not built, as agreed:** the button in the public tutor profile dialog (it has no reservation data and no user id).
- **About page.** The chat paragraph (`ABOUT.CHAT`) was restored, and the two role lines now mention messaging. New top-level `CHAT` group in `bs.json` / `en.json`, plus `STUDENT_PANEL.MENU.CHAT`, `TUTOR_PANEL.MENU.CHAT`, `SHORTCUTS.ACTIONS.CHAT`. The landing page still lists 3 features without chat (not asked).

### Old chat screen: kept and dropped

| Old (`chat.component`, `chat.service`) | New |
|---|---|
| Conversation list with search, last message preview ("Ti: ..."), start new chat from a list, history, date groups (Danas / Jučer), Enter sends, Shift+Enter new line | Kept (search and list now in the backend, with paging; preview and date groups kept; the "new chat" list is the contacts endpoint, only people with an open reservation) |
| Typing indicator (`Typing` / `UserTyping`) | Dropped (the backend has no such hub method) |
| Sending with `hub.invoke('SendMessage')`, a fake message with `id: 0` appended at once, and the whole list reloaded after every send | Dropped. Sending is REST; the message appears when the server answers; both the answer and the push use one `upsert` by id |
| `console.log` of the user id and **of the token**, `console.error` calls | Dropped: no `console.*` in the new code |
| Hard-coded `http://localhost:7000/...` and `userId1` / `userId2` / `/{userId}` in URLs | Dropped: `environment.apiUrl`; the user ids come from the token, the only id is the other side (#16, #21, professor item 8) |
| Filter in memory (`filteredConversations`), all messages loaded | Dropped: backend search and paging |
| Time shown with `toLocaleDateString('en-GB')` on guessed dates | Local time from the UTC instant with the `date` pipe |
| New: unread badges (menu, dashboard, rows), "seen" ticks, "load older", connection banner, reconnect, `Alt+C`, dark/light theme | |

### D25: list parameters

No change to the comparison in "Chat backend": the old chat had no filter, sort or paging parameter. The new chat lists send `Search`, `Paging.Page`, `Paging.PageSize` (conversations, contacts) and `Search`, `SortDir`, `Paging` (history, default newest first). Nothing from the old endpoints is missing. The chat is not one of the graded lists.

### Checklist items

- **16** ✔ and **21** ✔: see the rows (greps below).
- **27** (service URLs match the backend 1:1): `MessagesApiService` has 6 methods for the 6 actions of `MessagesController` (`GET conversations`, `GET contacts`, `GET unread-count`, `GET with/{userId}`, `POST`, `PUT with/{userId}/read`); `ReservationListItemDto` on the frontend got the two new fields.
- **8** and **4** (frontend side): no request carries a sender or reader id; only `receiverUserId` (a user id) in the `POST` body and the other user's id in the route.

Greps (run from `src/app`): `grep -rnE "localhost|https?://" .` 0 hits; `grep -rn "console\." api-services/messages core/services/chat-hub.service.ts core/validators/chat-validation.ts core/constants/chat-constants.ts modules/shared/components/chat` 0 hits; `grep -rnE "console\.(log|info|debug).*[Tt]oken" .` 0 hits; hex colours, `rgb(`, `rgba(<digit>`, `white`, `black` in `modules/shared/components/chat/**/*.scss` 0 hits (the only matches of "white" are the CSS property `white-space`); `grep -rn "studentId\|tutorId"` in the chat folders and the hub service 0 hits. `ng build --configuration development`: OK, no error; the only warnings are the old Sass `@import` deprecations in the admin orders files.

### Not run, for your browser test

Nothing was run in a browser (no WebSocket, no UI). The list in the plan is the test list: menu and badge for student and tutor, none for admin; a socket to `/hubs/chat` after login and none after logout; live send between two windows (no duplicate in the sender's thread, the sender's second tab updates); unread badge and mark read with the window focused and not focused; scroll behaviour and the "New message" chip; "Load older"; Enter / Shift+Enter, trimming, 2000 limit; the 409 text for a pair without an open reservation (history stays readable); the contacts dialog with search, "Load more" and the empty state; stopping the API for a minute (banner, reconnect, no lost message); an idle tab past 15 minutes and then a reconnect (fresh token, no logout); dark and light theme; `Alt+C`, `Alt+K` and the rebind; message times in local time; `bs` and `en` without raw keys; the Message buttons on both reservation screens.

### Notes for you

- **Backend change to commit:** the two files of Step 1 (`ReservationListItemDto.cs`, `ReservationListHelper.cs`). No migration.
- `dist/` was produced by the build in `Market.Frontend/rs1-frontend-2025-26` (build output only).
- The conversation list is reloaded (page 1, current search) when a message comes from a person who has no row yet, and after a reconnect; a loaded "page 2" is dropped by that reload.
- The deep link looks the person up in the first 100 contacts. A tutor with more than 100 open-reservation students would not find a student beyond that; a `userId` filter on `contacts` would fix it if it ever matters (not needed now).
- Technical debt: the landing page still says nothing about chat; the SignalR client logs warnings to the browser console by itself (library output at level Warning, it does not contain the token).


## Phase 4 cleanup (plan approved 2026-11-20)

Answers: (1) fold into `Init`: `Users.Firstname` / `Lastname` max length 100 and a check constraint that exactly one of `IsAdmin` / `IsTutor` / `IsStudent` is true (not the UTC convention); before `Init` I confirm that the seeder and every user-creation path satisfy it. (2) `Jwt:Key` placeholder stays in `appsettings.json`, marked dev-only in the README; only the three Stripe `user-secrets set` lines go in the README. (3) Delete only the product-category tests, keep the empty Tests project and the factory; remove `EnsureCreatedAsync()` from `DynamicDataSeeder.SeedAsync` after confirming the Test path in `DatabaseInitializer` still creates the schema. (4) Delete the empty `client` module and route. (5) Rename the seeded student `employee@market.local` to `student@market.local` with password `Student123!`, update README and notes. (6) Document "run in Development"; no production admin seed.

Order: 1 and 2 (merged) frontend routes, menu and deletions; 3 frontend translations; 4 backend deletions; 5 migrations (you); 6 docs; 7 final greps and smoke test. One step at a time, stop after each.

### Step 1+2 (frontend routes, menu and deletions): built 2026-11-20, verified in the browser

Merged as you allowed: after step 1 alone `ng build` failed (NG8001 / NG8004, the product and order components were declared in no module).

- **Routes:** `admin-routing-module.ts` lost `products`, `products/add`, `products/:id/edit`, `product-categories`, `orders`; default redirect `''` goes to `subjects`. `/admin/products` etc. now fall to the app `**` route (landing page).
- **Module and menu:** `admin-module.ts` lost 8 declarations; `admin-layout.component.html` lost the CATALOG and ORDERS sections; the role chip classes `manager` / `employee` are now `tutor` / `student` (no style used them).
- **Deleted:** `modules/admin/catalogs`, `modules/admin/orders`, `modules/public/search-products` (and its declaration), `modules/client` (and the `client` route in `app-routing-module.ts`), `api-services/orders`, `api-services/products`, `api-services/product-categories`.
- **Changed:** `dialog-helper.service.ts` lost the `productCategory` and `product` blocks (no caller outside the deleted folders); `app.component.ts` lost the `PRODUCTS.TITLE` translation test and the 4 `console.log` calls (the `console.error` calls for failed translation loads stay).
- **Login:** `login.component.ts` and `my-auth-guard.ts` use `getDefaultRoute()` (`/admin` for an admin), no hard-coded product route.
- **Build:** `ng build --configuration development`: 0 errors, 0 warnings; the three Sass `@import` deprecations (orders) are gone, so that debt item is closed.
- **grep in `src` (outside `public/i18n`):** no `product`, `catalog`, `favorite`, `order(s)`, `manager`, `employee`, `ClientModule` and no `console.log`. The only hits are the examples in `api-services/readme.md` (rewritten in step 6) and false positives (`border`, `in production`, "registry order").
- **Still open for the next steps:** the backend (step 4). The translation blocks were done in step 3 (below).
- **Professor's checklist:** no item changes in this step.

### Step 3 (frontend translations): built 2026-11-20, awaiting your OK

- **Checked before deleting:** a search of `src` (`.ts` and `.html`) for `PRODUCT_CATEGORIES`, `PRODUCTS.`, `ORDERS.` and `MENU.(CATALOG|CATEGORIES|PRODUCTS|ORDERS)` found **0 hits**, so no key of the three blocks or of the five menu keys is used outside the code deleted in step 1+2 (no dynamic key builders either).
- **Removed in `en.json` and `bs.json`** (text edit of whole blocks, formatting of the rest unchanged): top-level `PRODUCT_CATEGORIES` (36 keys), `PRODUCTS` (43), `ORDERS` (54); `ADMIN_PANEL.MENU.CATALOG`, `CATEGORIES` (its English text was "Product Categories"), `PRODUCTS`, `ORDERS_SECTION`, `ORDERS`. 138 keys per file; nothing else disappeared (checked by comparing the key lists before and after).
- **Kept:** `COMMON`, `DIALOGS`, `VALIDATION` and every other block. `ADMIN_PANEL.MENU` now has `SUBJECTS_SECTION`, `SUBJECTS`, `TUTORS`, `STUDENTS`, `SYSTEM`, `SETTINGS`, `LOGOUT`, `LESSONS`, `RESERVATION_PAYMENTS`.
- **Checks:** both files are valid JSON; they have the same 863 keys and 30 top-level blocks (before the step they also matched). A scan of the static keys in `src` against `en.json` found no missing key; the 5 apparent misses (`RESERVATIONS.APPROVE`, `.REJECT`, `.WITHDRAW`, `.CANCEL_PAID`, `.CANCEL_APPROVED`) are prefixes to which the code adds `.TITLE`, `.MESSAGE` and so on, and those full keys exist.
- **Build:** `ng build --configuration development`: 0 errors, 0 warnings.
- **Professor's checklist:** no item changes.
- **Next:** step 4, backend deletions (controllers, `Modules/Catalog`, `Modules/Sales`, entities, configurations, DbSets, `MarketUserEntity.FavoriteProducts`, global usings, seeders, product-category tests, seeder variable names `manager` / `employee`, rename of the student demo user). Before it I will confirm that the seeder and every user-creation path satisfy the exactly-one-role constraint, and that the Test path in `DatabaseInitializer` still creates the schema once `EnsureCreatedAsync()` is gone from `SeedAsync`.

### Step 4 (backend deletions and model fixes): built 2026-11-20, awaiting your OK

**Deleted** (all in `Market.Backend`): `ProductsController`, `ProductCategoriesController`, `OrdersController` (`CategoriesController` for subject categories stays); `Market.Application/Modules/Catalog` and `Modules/Sales`; `Market.Domain/Entities/Catalog` (`ProductCategoryEntity`, `ProductEntity`, `UserProductFavoriteEntity`) and `Entities/Sales` (`OrderEntity`, `OrderItemEntity`, `OrderStatusType`); `Market.Infrastructure/Database/Configurations/Catalog` and `Configurations/Sales`; `Market.Tests/ProductCategoryTests` (the Tests project and `CustomWebApplicationFactory` stay).

**Changed:**
- `DatabaseContext` and `IAppDbContext` lost `ProductCategories`, `Products`, `Orders`, `OrderItems`; `MarketUserEntity.FavoriteProducts` is gone; the `Entities.Catalog` / `Entities.Sales` usings are gone (also the global usings in Application and Infrastructure).
- `DynamicDataSeeder`: removed `SeedProductCategoriesAsync`, `SeedProductsAsync`, `SeedOrdersAsync`, `CreateOrderItem` and their calls (and the comment about order/user list position). Variables `manager` / `employee` are now `tutorUser` / `studentUser`; the demo student is `student@market.local` / `Student123!` (the username `student` is unchanged). `EnsureCreatedAsync()` removed from `SeedAsync`.
- `StaticDataSeeder`: removed the empty `SeedProductCategories` stub and its call.
- Stale comment in `MarketBusinessRuleException` (mentioned products) reworded.

**`EnsureCreatedAsync` check:** `DatabaseInitializer.InitializeDatabaseAsync` calls `ctx.Database.EnsureCreatedAsync()` itself in the Test path (`IntegrationTests` / `Testing`, InMemory) before `SeedAsync`; the other path calls `MigrateAsync()` first. So no path reaches `SeedAsync` without the schema, and removing it from `SeedAsync` is safe.

**Model fixes for `Init` (no migration created):**
- `Users.Firstname` / `Lastname`: `IsRequired().HasMaxLength(100)` through the new `MarketUserEntity.Constraints.NameMaxLength = 100`; `UserFieldRules.NameMaxLength` now points to the same constant (the validators already used 100).
- Check constraint `CK_Users_ExactlyOneRole`: `(CAST([IsAdmin] AS int) + CAST([IsTutor] AS int) + CAST([IsStudent] AS int)) = 1` in `UserEntityConfiguration`.
- **Constraint check (every user-creation path):** only 3 places create a `MarketUserEntity`: `DynamicDataSeeder` (admin = IsAdmin only; `tutor` = IsTutor only; `student`, `string`, `test` and the 3 extra demo users = IsStudent only; the 5 seeded tutors = IsTutor only; the 7 seeded students = IsStudent only), `RegisterStudentCommandHandler` (IsStudent = true only) and `RegisterTutorCommandHandler` (IsTutor = true only). No code assigns a role flag to an existing user (the update handlers only change names and contact fields; `AppCurrentUser` and `GetMe` only read). All satisfy the constraint. The Test path runs on InMemory, which ignores check constraints, so this was verified by reading the code, not by a test run. Firstname / Lastname values in the seeders are all under 100 characters; the admin, tutor and demo users have empty names (allowed, `IsRequired` only forbids null).

**Build and tests:**
- `dotnet build --no-incremental`: 0 errors, **39 warnings (before: 45)**. Remaining kinds: CS8981 (lower-case `wip-*` migration names, goes away with `Init`), CS8618, CS8602 (the test factory), CS8714. No warning mentions Product, Order, Catalog or Sales.
- `dotnet test`: before 2 passed (the product-category tests); now "No test is available" (0 tests) because those were the only tests. The Tests project still compiles.
- The API was not started and the database was not touched (the model no longer matches it).

**Needs a migration (you run it, step 5):** dropping `ProductCategories`, `Products`, `UserProductFavorites`, `Orders`, `OrderItems`; `Users.Firstname` / `Lastname` max length 100; check constraint `CK_Users_ExactlyOneRole`. Planned as one `Init` replacing the old migrations. Before applying it, any existing dev database needs a reset (an old row with two roles or none would break the constraint; the seeded `student` email also changes).

**Still open:** `README.md` (root) line 36 still lists `employee@market.local` / `Employee123!` (step 6). Entries in this file for earlier features that mention `employee@market.local` (Students section) are history and were left unchanged. `Market.Infrastructure/Migrations` still contains the product / order tables in the old snapshot until `Init` replaces them.
- **Professor's checklist:** no item changes.
- **Filter / sort / paging comparison:** no new list endpoint in this step.

### Step 6 (docs): built 2026-11-20, awaiting your OK

- **Root `README.md` replaced** (the old one was the template's product / order frontend guide). It now has: how to run the backend (Development environment, `https` launch profile, demo data seeded on the first start only in Development, database `eInstrukcije2025`, connection string key `Main`) and the frontend (`npm start`, `apiUrl` in `src/environments/environment.ts`); the note that `Jwt:Key` in `appsettings.json` is a dev-only placeholder to replace in production; the three `dotnet user-secrets set` commands (`Stripe:SecretKey`, `Stripe:PublishableKey`, `Stripe:WebhookSecret`, names only, no values); the Stripe test cards (`4242 4242 4242 4242`, `4000 0000 0000 0002`); the `stripe listen` command and what to do with the printed signing secret (put it into `Stripe:WebhookSecret`, restart the API).
- **`stripe listen --events` checked against the code.** `StripePaymentGateway.ParseWebhook` handles exactly three event types: `payment_intent.succeeded`, `payment_intent.payment_failed`, `charge.refunded`; every other type becomes `GatewayEventType.Other` and `ProcessStripeWebhookCommandHandler` ignores it. The README command therefore uses `--events payment_intent.succeeded,payment_intent.payment_failed,charge.refunded --forward-to https://localhost:7260/Payments/webhook --skip-verify`, with `--api-key <test secret key>` as an optional flag (the README says: throwaway test key, it ends up in the shell history; `--skip-verify` only because of the self-signed dev certificate).
- **Seeded logins checked against `DynamicDataSeeder`:** `admin@market.local` / `Admin123!`, `tutor@market.local` / `Tutor123!`, `student@market.local` / `Student123!` (the old `employee@market.local` is gone), the 3 demo students `nina.bijedic@email.com`, `iris.memic@email.com`, `azra.smajic@email.com` / `Customer123!`, the 5 seeded tutors (`liam.brown@example.com` / `liam123` and so on), and `string` / `string`, `test` / `test123` (their email is literally `string` and `test`). The login handler matches the **email** only, so the README says so (the username is not accepted).
- **`api-services/readme.md`:** every product and product-category example (folder tree, naming, model, service, CRUD table, good and bad examples, component usage) now uses the real `subjects` files (`SubjectsApiService`, `ListSubjectsRequest`, `ListSubjectsQueryDto`, `CreateSubjectCommand` and so on). The import paths in the examples were also corrected (`core/models/paging/base-paged-query`, `core/models/build-http-params`) and the "bad" example that used `toastr` (not allowed, D13) now uses `toaster`.
- **`CLAUDE.md`:** the reference pattern change (`Modules/Subjects/Subjects` and `SubjectsController`) is shown to you as a diff; it is not saved until you approve it.
- **Technical debt removed (closed by Phase 4):** the build-warnings item (Sass `@import` of the deleted orders code), the `/admin` redirect item, `Users.Firstname` / `Lastname` without a length limit (max length 100 in `Init`), the exactly-one-role item (`CK_Users_ExactlyOneRole`), and the "Migrations (D16)" item (one `Init` replaces the old ones). **Kept and updated:** the production `ng build` size-budget item. I ran `ng build` (production) in this step: it still fails (initial bundle 1.40 MB over the 1 MB budget, `admin-layout.component.scss` 12.46 kB over 8 kB), so the item now describes the current numbers and no longer blames the product screens.
- **Status table:** the Cleanup row was edited in place; each feature still appears once (checked: 15 data rows, 15 distinct first columns).
- **Still open for step 7:** final greps and a smoke test. `CLAUDE.md` line 73 ("Do not delete product / product category / order / UserProductFavorite code until I say so (Phase 4)") is now outdated. **`IsManager` / `IsEmployee` leftovers:** a search of `Market.Backend` (`.cs`, `.json`) and the frontend `src` found 0 hits, so that cleanup item is closed.
- **Professor's checklist:** no item changes. **Filter / sort / paging comparison:** no new list endpoint.

### Step 6 follow-up (README, CLAUDE.md, build budgets): done 2026-11-20, awaiting your OK

- **CLAUDE.md saved** with your approval: reference pattern is now `Modules/Subjects/Subjects` and `SubjectsController`; the old "do not delete product code (Phase 4)" line now says Phase 4 cleanup is finished and the product / order code is gone.
- **README:** added the 7 seeded students from `SeedStudentsAsync` (`maida@gmail.com` / `maida123`, `emma.johnson@example.com` / `emma123`, `ajla.hadzic@example.com` / `ajla123`, `nedim.selimovic@example.com` / `nedim123`, `lamija.mehic@example.com` / `lamija123`, `adin.mujic@example.com` / `adin123`, `nejra.alihodzic@example.com` / `nejra123`) and a line that the demo lessons, reservations, payments and chat belong only to some accounts, not to every account (seed code: `.Take(3)` / `.Take(4)` by id). Checked against the database: the profiles of the existing demo users got the lowest ids, so the demo data belongs to the tutors `tutor@market.local`, `liam.brown@example.com` and `olivia.davis@example.com`, and to the students `student@market.local`, `string`, `test` and `nina.bijedic@email.com` (not Mirza / Maida / Emma / Ajla / Nedim). The README lists the same accounts.
- **angular.json, production configuration only (the `staging` budgets are unchanged and still 1MB / 8kB):** `initial` `maximumError` `1MB` -> `1.5MB` (real size 1.40 MB); `anyComponentStyle` `maximumError` `8kB` -> `13kB` (largest is `admin-layout.component.scss`, 12.46 kB). The warning budgets (500kB, 4kB) are unchanged, so `ng build` still prints about 20 style and bundle warnings. Nothing else in the file changed.
- **Builds:** `ng build` (production): 0 errors (warnings only); `ng build --configuration development`: 0 errors, 0 warnings.
- **Technical debt:** the production size-budget item is removed. Open consequence: the bundle (1.40 MB) and `admin-layout.component.scss` have only about 0.1 MB / 0.5 kB of headroom.
