# eInstrukcije

Platform for private tutoring: tutors, students, subjects, lesson booking, reservations, Stripe payments and chat.

- Backend: `Market.Backend` (ASP.NET Core, Clean Architecture + CQRS, EF Core, SQL Server)
- Frontend: `Market.Frontend/rs1-frontend-2025-26` (Angular, Angular Material)

---

## Run it

### Requirements
- .NET SDK (the version in `Market.Backend`), SQL Server (LocalDB or a local instance), Node.js and npm
- Stripe CLI (only needed for payments, see below)

### Backend

The database is `eInstrukcije2025`. The connection string key is `Main` in `Market.API/appsettings.json`
(`Server=localhost;Database=eInstrukcije2025;Trusted_Connection=True;...`); change the server there if needed.

```bash
cd Market.Backend/Market.API
dotnet run --launch-profile https
```

Run it in the **Development** environment (the `https` launch profile does this). On start the API applies the
migrations and, only in Development, seeds the demo data on the first start (when the tables are empty).
The API listens on `https://localhost:7260`, Swagger is at `https://localhost:7260/swagger`.

> `Jwt:Key` in `appsettings.json` is a **development-only placeholder**. Replace it with a long random secret
> (user-secrets or an environment variable) before any production use.

### Frontend

```bash
cd Market.Frontend/rs1-frontend-2025-26
npm install
npm start
```

Opens on `http://localhost:4200`. The API URL is `apiUrl` in `src/environments/environment.ts`
(`https://localhost:7260`). Check the build with `ng build --configuration development`.

---

## Stripe setup (test mode)

The Stripe keys are never stored in the repository. Set them once with user-secrets (use test-mode keys from the
Stripe dashboard):

```bash
cd Market.Backend
dotnet user-secrets set "Stripe:SecretKey" "<secret key>" --project Market.API
dotnet user-secrets set "Stripe:PublishableKey" "<publishable key>" --project Market.API
dotnet user-secrets set "Stripe:WebhookSecret" "<signing secret printed by stripe listen>" --project Market.API
```

The payment status is changed only by the verified Stripe webhook, so the webhook must reach the API.
Locally this is done with the Stripe CLI. The webhook handler processes exactly these event types, so listen only to them:

```bash
stripe listen --events payment_intent.succeeded,payment_intent.payment_failed,charge.refunded --forward-to https://localhost:7260/Payments/webhook --skip-verify --api-key <test secret key>
```

- The CLI requires `--events` (or `--all-snapshot` / `--all-thin`).
- `--skip-verify` is needed only because the local development certificate is self-signed.
- `--api-key` is optional if you are logged in with `stripe login`. If you pass it, use a throwaway test key:
  it ends up in the shell history.
- `stripe listen` prints a signing secret (`whsec_...`). Put it into `Stripe:WebhookSecret` with the third command
  above and **restart the API**. If signatures are rejected later, run `stripe listen --print-secret` and update the value.

### Test cards

| Card | Result |
|------|--------|
| `4242 4242 4242 4242` | Payment succeeds |
| `4000 0000 0000 0002` | Card declined (payment becomes Failed) |

Any future expiry date and any CVC.

---

## Demo logins

Seeded on the first start in Development.

| Role | Login | Password |
|------|-------|----------|
| Admin | `admin@market.local` | `Admin123!` |
| Tutor | `tutor@market.local` | `Tutor123!` |
| Student | `student@market.local` | `Student123!` |

Other seeded accounts:
- Students: `nina.bijedic@email.com`, `iris.memic@email.com`, `azra.smajic@email.com` / `Customer123!`
- Tutors (email / password): `liam.brown@example.com` / `liam123`, `olivia.davis@example.com` / `olivia123`,
  `mirza.omerovic@example.com` / `mirza123`, `sabina.delic@example.com` / `sabina123`, `edin.colic@example.com` / `edin123`
- More students (email / password): `maida@gmail.com` / `maida123`, `emma.johnson@example.com` / `emma123`,
  `ajla.hadzic@example.com` / `ajla123`, `nedim.selimovic@example.com` / `nedim123`,
  `lamija.mehic@example.com` / `lamija123`, `adin.mujic@example.com` / `adin123`, `nejra.alihodzic@example.com` / `nejra123`
- `string` / `string` and `test` / `test123` (students, for Swagger and quick tests; their email is literally `string` and `test`)

The demo lessons, reservations and payments belong only to these accounts. Tutors: `tutor@market.local`, `liam.brown@example.com` and `olivia.davis@example.com`. Students: `student@market.local`, `string`, `test` and `nina.bijedic@email.com`. The three demo chat conversations are between `tutor@market.local` and `student@market.local`, `test` and `nina.bijedic@email.com`. Every other account starts empty, with no lessons, reservations, payments or chats: the tutors Mirza, Sabina and Edin, and the students `iris.memic@email.com`, `azra.smajic@email.com`, Maida, Emma, Ajla, Nedim, Lamija, Adin and Nejra. To try the app with data, log in as `tutor@market.local` or `student@market.local`.

The login field is the **email**. The seed runs only when the tables are empty: to get fresh demo data, drop the
`eInstrukcije2025` database and start the API again.

---

## Features

- Login / logout with JWT and refresh token (automatic refresh after a 401)
- Subjects and categories, tutors, students (admin CRUD, registration for tutors and students)
- Lessons, week schedule, reservations (request, approve, reject, cancel)
- Reservation payments with Stripe, refunds, admin CRUD of payments
- Chat (SignalR)
- Backend paging, filtering and sorting on every list, live filter, column-header sorting
- Dark / light theme, customizable keyboard shortcuts, Bosnian and English
