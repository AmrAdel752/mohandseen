# المهندسين | Mohandseen

**Building Materials Marketplace & Quote Request Platform** — an ASP.NET Core MVC app that lets
visitors discover construction materials, request a price quote, and lets admins manage the
catalog and incoming requests from a dedicated dashboard. Originally built as a graduation
project; rebuilt here into a production-shaped, portfolio-ready application.

> 🇪🇬 المهندسين هي منصة رقمية تساعد العملاء على اكتشاف مواد البناء وإرسال طلب شراء أو عرض سعر
> ومتابعته، مع لوحة تحكم كاملة للأدمن لإدارة الكتالوج والطلبات.

## Highlights

- **Database-driven catalog** — categories & products with search/filter, image upload, and
  featured items, replacing the original hard-coded homepage cards.
- **Quote request workflow** — anonymous or signed-in visitors submit a request; status moves
  through `Pending → UnderReview → Quoted → Accepted/Rejected → Completed`.
- **Product ratings & reviews** — signed-in customers rate and review any product once; average
  rating rolls up onto catalog cards, product details, and an admin moderation screen.
- **Contact form & inbox** — a public "تواصل معنا" page backed by a `ContactMessage` table, with
  an admin inbox (unread badges, mark-as-read, delete) instead of a dead `mailto:`/`href="#"` link.
- **Content pages** — About ("من نحن") and an FAQ ("الأسئلة الشائعة") accordion round out the site
  beyond the core CRUD flows.
- **Role-based admin console** (`/Admin/...`) — dashboard with live stats (including reviews and
  unread messages), product & category CRUD with image uploads, review/message moderation, all
  behind an `Admin` role policy.
- **"My requests"** — signed-in customers track the status of every quote they've submitted.
- **ASP.NET Core Identity** with seeded demo Admin/Customer accounts for local evaluation.
- **RTL-first Arabic UI**, redesigned from scratch with a small custom design system (no UI kit).
- **Branded error handling** — Arabic 404/error pages instead of the default ASP.NET scaffolding.
- **CI** — GitHub Actions workflow builds and runs the test suite on every push/PR.
- Upgraded from an unsupported **.NET 7** baseline to **.NET 8 LTS**.
- xUnit test suite covering the service layer (quote requests, catalog, categories, reviews, contact).

## Tech stack

| Layer      | Choice                                                              |
|------------|----------------------------------------------------------------------|
| Framework  | ASP.NET Core MVC + Razor Pages (Identity UI), .NET 8                |
| Data       | Entity Framework Core 8, SQL Server                                  |
| Auth       | ASP.NET Core Identity, role-based policies (`Admin`, `Customer`)     |
| Frontend   | Razor views, Bootstrap 5 grid/utilities, a custom CSS design system, Font Awesome 6 |
| Testing    | xUnit + EF Core InMemory provider                                    |

## Project layout

```
Mohandsen/
  Areas/Admin/          Admin console (dashboard, products, categories) — role-gated
  Areas/Identity/        ASP.NET Core Identity UI (login/register/manage)
  Controllers/           Public site controllers (Home, Products, PurchaesRequests, Customers)
  Data/                  EF Core DbContext
  Migrations/            EF Core migrations
  Models/                Domain entities
  Services/               Service layer (business logic, kept out of controllers)
  ViewModels/             Input/output models per feature — controllers never bind EF entities directly
  Views/                  Razor views for the public site
  wwwroot/                Static assets (css/js/img, vendored libs)
tests/Mohandsen.Tests/    xUnit tests for the service layer
docs/                     Design/audit notes from the modernization effort
```

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, SQL Server Express, or a full instance)

### Setup

1. Point `Mohandsen/appsettings.Development.json` at your SQL Server instance
   (`ConnectionStrings:MyConnection`). The default targets `.\SQLEXPRESS`; LocalDB also works if
   available on your machine.
2. Apply migrations:

   ```bash
   dotnet ef database update --project Mohandsen/Mohandsen.csproj --startup-project Mohandsen/Mohandsen.csproj
   ```

3. Run the app:

   ```bash
   dotnet run --project Mohandsen/Mohandsen.csproj
   ```

On first run in `Development` (or with `SeedDemoData=true`), the app seeds:

- Two demo accounts — **Admin**: `admin@mohandseen.local` / `Admin123!`, **Customer**:
  `customer@mohandseen.local` / `Customer123!` (change these before any non-local deployment).
- A starter catalog (7 categories, 12 products) mirroring the original homepage content, so the
  catalog isn't empty on first run.

Demo passwords live in `appsettings.Development.json` for local convenience only — see
[Deployment](#deployment-notes) below for production configuration.

### Running tests

```bash
dotnet test tests/Mohandsen.Tests/Mohandsen.Tests.csproj
```

## Key flows to try

| Flow | Path |
|------|------|
| Browse the catalog | `/Products` (search + category filter) |
| Request a quote | Any product → "اطلب عرض سعر" → `/PurchaesRequests/Create` |
| Track your requests | Sign in → `/PurchaesRequests/MyRequests` |
| Rate & review a product | Sign in → any product page → "تقييمات العملاء" |
| Send a contact message | `/Contact` |
| Read About / FAQ | `/Home/About`, `/Home/Faq` |
| Admin dashboard | Sign in as Admin → `/Admin/Dashboard` |
| Manage products/categories | `/Admin/Products`, `/Admin/Categories` |
| Moderate reviews | `/Admin/Reviews` (Admin only) |
| Read contact inbox | `/Admin/ContactMessages` (Admin only) |
| Review quote requests | `/PurchaesRequests` (Admin only) |

## Deployment notes

- Set `SeedDemoData=false` (or omit `DemoAccounts` configuration entirely) outside local
  development — the seeder never overwrites an existing user's password, but demo accounts
  shouldn't exist in a public deployment with their documented passwords.
- Replace `DevelopmentEmailSender` with a real `IEmailSender` implementation before relying on
  account confirmation / password reset emails in production.
- Provide the SQL Server connection string via environment variables or a secret store, not
  source control, for any non-local environment.

## Project history

This codebase started as a university graduation project. `docs/` records the modernization
effort in the order it happened:

1. [`LEGACY-AUDIT.md`](docs/LEGACY-AUDIT.md) — full audit of the original app.
2. [`PORTFOLIO-ROADMAP.md`](docs/PORTFOLIO-ROADMAP.md) — phased modernization plan and progress.
3. [`AUTHENTICATION.md`](docs/AUTHENTICATION.md) — Identity/roles design.
4. [`BUSINESS-FLOW.md`](docs/BUSINESS-FLOW.md) — domain/workflow design.

## License

Personal portfolio project. No license granted for reuse.
