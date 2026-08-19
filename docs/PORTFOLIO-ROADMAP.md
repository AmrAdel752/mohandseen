# Mohandseen Portfolio Modernization Roadmap

This roadmap assumes the existing project should be preserved and improved incrementally, not rewritten.

## Phase 0 - Legacy Audit

Status: complete.

Outputs:

- `docs/LEGACY-AUDIT.md`
- `docs/PORTFOLIO-ROADMAP.md`

No behavior changes.

## Phase 1 - Stabilization And Safety

Goal: make the existing app predictable, portable, and safe to work on.

Recommended work:

- Initialize Git if this is intended to become a portfolio repo.
- Add a proper `.gitignore` for ASP.NET Core, Visual Studio, `bin`, `obj`, `.user`, and local secrets.
- Remove the hard-coded SQL Server connection from `AppDbContext.OnConfiguring`.
- Use configuration and user secrets/environment variables for local database settings.
- Add `app.UseAuthentication()` before `app.UseAuthorization()`.
- Replace duplicate Razor Pages endpoint registration with the standard .NET 7 pattern.
- Remove obsolete EF Core 2 preview package unless proven necessary.
- Decide whether local development uses LocalDB, SQL Server Express, or Docker SQL Server.
- Document local setup in `README.md`.

Acceptance target:

- `dotnet restore` and `dotnet build` pass.
- A new developer can run the app from documented setup without editing source code.
- Authentication pages load consistently.

## Phase 2 - Authentication And Authorization

Goal: make identity useful and safe.

Recommended work:

- Decide whether to use `IdentityUser` or the existing `ApplicationUser`.
- Add a development email sender or a development-only confirmed demo seed user.
- Seed roles safely, for example `Admin` and `Customer`.
- Restrict customer/request management pages to admins.
- Keep public users away from raw request/customer lists.
- Add clear Arabic login/register UI text.

Acceptance target:

- Demo admin can log in without reversing or reusing old password hashes.
- Anonymous users can submit a request if that remains the desired business flow.
- Admin-only pages cannot be reached anonymously.

## Phase 3 - Repair Navigation And Buyer Request Flow

Goal: make the current visible Arabic UI work as users expect.

Recommended work:

- Point `المهندسين` to home.
- Point `كيف يعمل ؟` to the homepage how-it-works section.
- Point `خدماتنا` to the homepage services section.
- Decide whether `أحدث الطلبات` is public marketing content or admin/private request data.
- Point `طلب شراء` to a buyer request form, not the request index.
- Add a success page after request submission.
- Remove or quarantine broken `PurchaseRequest` / `PurchaseRequset` / `Items` references.
- Fix malformed layout/homepage HTML.

Acceptance target:

- Every navbar and footer link either navigates to a real page/section or is intentionally removed.
- Buyer request submission has a clear start and end.

## Phase 4 - Domain Model Cleanup

Goal: evolve the schema without destroying existing data.

Recommended work:

- Introduce corrected domain names in code while planning database migrations carefully.
- Add proper relationships between products and purchase requests.
- Add request status fields such as `Pending`, `Reviewed`, `Quoted`, `Closed`, or `Cancelled`.
- Store phone numbers as strings.
- Add validation attributes and Arabic display names.
- Create view models for public request forms and admin edit pages.
- Decide whether `Customer`, `Supplier`, and `Employee` are needed in the final portfolio scope.

Acceptance target:

- The database model reflects the real business workflow.
- Existing data can be migrated or preserved.
- Request creation no longer binds database IDs or admin fields from public forms.

## Phase 5 - Product Catalog

Goal: turn hard-coded product pages into a maintainable catalog.

Recommended work:

- Create product/category seed data for demo use.
- Add product fields such as name, category, unit, image path, summary, description, and optional price/range.
- Replace hard-coded homepage cards with data-driven views.
- Add admin product management if useful for the portfolio story.
- Keep existing static product content as source material while migrating.

Acceptance target:

- Homepage and product pages are powered by the database or a deliberate seeded catalog.
- Product detail pages connect directly to the purchase request form.

## Phase 6 - UI And Content Polish

Goal: make the project portfolio-presentable.

Recommended work:

- Set Arabic language metadata correctly: `lang="ar"` and `dir="rtl"`.
- Clean duplicate Bootstrap/Font Awesome assets.
- Use one frontend asset strategy.
- Replace placeholder English services with real Arabic value propositions.
- Improve responsive product grid and forms.
- Add polished empty, success, error, and validation states.
- Audit images and replace weak/mismatched assets.

Acceptance target:

- The app feels like a coherent Arabic construction-materials platform.
- Main flows work on desktop and mobile.

## Phase 7 - Tests And Quality Gates

Goal: prevent regressions while modernizing.

Recommended work:

- Add unit tests for validation and workflow services.
- Add integration tests for public request submission and admin authorization.
- Add build/test instructions.
- Optionally add GitHub Actions after a remote repository exists.

Acceptance target:

- `dotnet test` covers the most important request and auth behavior.
- Failed authorization or request regressions are caught automatically.

## Phase 8 - Framework Upgrade And Production Hardening

Goal: move from graduation project to production-quality demo.

Recommended work:

- Upgrade from unsupported .NET 7 to a supported LTS after stabilization.
- Upgrade EF Core and Identity packages together.
- Add production-safe connection string management.
- Add structured logging.
- Add error handling and a production privacy policy.
- Prepare deployment profile and environment documentation.
- Add screenshots, demo credentials, and portfolio README.

Acceptance target:

- The app builds and runs on a supported .NET version.
- It has a clear demo workflow, demo account strategy, and deployment story.

## Recommended Next Phase

Proceed to Phase 1: stabilization and safety.

The first implementation step should be small and protective: fix startup/auth/configuration and introduce project hygiene before changing the database model or rebuilding UI flows.

## Phases 4-8 Modernization Results

Modernization date: 2026-08-19.

This pass picked up where Phase 3 left off (see `AUTHENTICATION.md` and `BUSINESS-FLOW.md` for
the Phase 2/3 output) and pushed through domain cleanup, the product catalog, an admin console, a
full UI redesign, tests, and the framework upgrade in one continuous effort.

### Git

The workspace is now a Git repository (it was not before this pass). The initial commit captures
the pre-upgrade baseline for history; all work described here is on top of that commit.

### Phase 4/5 - Domain Cleanup & Product Catalog

- Replaced the legacy `Product` schema (`productId`/`productName`/`productPrice`/`cutomerid`,
  the last of which was an unused, semantically confused FK to `Customer`) with a clean model:
  `Id`, `Name`, `Price` (`decimal`), `CategoryId`, `Unit`, `Description`, `ImagePath`, `Tags`,
  `IsFeatured`, `CreatedAt`. No real data existed in `Products` prior to this change (confirmed in
  the Phase 0 audit), so the migration recreates the table outright instead of attempting a lossy
  in-place rename. `PurchaesRequest`/`Customer` legacy naming was deliberately left alone, per the
  Phase 3 decision recorded in `BUSINESS-FLOW.md`, since those tables hold real submitted data.
- Added `Category.IconClass` and `SortOrder` for catalog navigation.
- New service layer: `IProductCatalogService`/`ProductCatalogService` (public catalog with
  search + category filter, product details with related products, admin CRUD),
  `ICategoryService`/`CategoryService` (admin CRUD, refuses deleting a category that still has
  products), `IFileUploadService`/`FileUploadService` (validated image upload - jpg/png/webp/gif,
  3 MB max - under `wwwroot/img/products`).
- New public `ProductsController` (`/Products`, `/Products/Details/{id}`) - the homepage and all
  material cards are now database-driven instead of hard-coded Razor markup.
- `CatalogSeedData` seeds 7 categories and 12 products mirroring the original static homepage
  content (same images, same material names) so the new catalog isn't empty on first run.
- Legacy per-material `HomeController` actions (`Steel`, `Bluk_Cement`, `Sand`, ...) now redirect
  to a filtered `/Products` search instead of serving static, hard-coded pages; the corresponding
  dead views (including the already-broken `PurchaseRequest.cshtml`/`PurchaseRequset.cshtml` and
  the orphaned `Views/Red_Block.cshtml`) were deleted.

### New feature - Admin console

- New `Admin` area (`/Admin/...`) with its own layout, sidebar nav, and `AdminOnly` policy:
  `DashboardController` (live stats: products, categories, customers, request counts by status,
  5 most recent requests), `ProductsController` and `CategoriesController` (full CRUD, image
  upload on products).
- `PurchaesRequestsController` authorization was split from a single class-level policy into
  per-action attributes so a new `MyRequests` action could be added for any authenticated user
  (not just Admins) without loosening the admin-only list/edit/delete/details actions.
- `IQuoteRequestService.GetByUserAsync` powers the new "طلباتي" (My Requests) page for signed-in
  customers, and the quote-request `Create` form now accepts `productName`/`unit` query
  parameters so "طلب شراء" buttons on product cards prefill the form.

### Phase 6 - UI redesign

- Full custom design system in `site.css` (CSS variables for color/radius/shadow, typography via
  Cairo, buttons, navbar, hero, product cards, category chips, status badges, forms, footer) plus
  a matching `admin.css` for the admin console. No third-party UI kit - hand-built to a "modern
  minimal / premium" direction on top of Bootstrap's grid/utilities.
  `lang="ar"`/`dir="rtl"` were already correct on the layout; this pass fixed the actual
  Font-Awesome asset wiring (the CSS bundle pointed at `../webfonts/` which didn't exist at that
  path - icons were silently broken), removed duplicate/dead Bootstrap and Font-Awesome asset
  copies, and replaced the Lorem-Ipsum services section with real Arabic content.
- Every user-facing view was rewritten: homepage, product catalog/details, quote request
  create/thank-you/my-requests, and the admin-only customer/request management screens (now on
  the admin layout for a consistent console experience even though their controllers stayed at
  the root route for backward compatibility).

### Phase 7 - Tests

- Added `tests/Mohandsen.Tests` (xUnit + EF Core InMemory): 14 tests covering
  `QuoteRequestService` (status transitions, request numbering, per-user filtering),
  `ProductCatalogService` (search/category filtering, CRUD round-trip), and `CategoryService`
  (delete-blocked-by-products guard). All passing.

### Phase 8 - Framework upgrade

- `net7.0` -> `net8.0` (LTS); EF Core / Identity packages bumped to `8.0.11`.
- Dropped the unused `Microsoft.VisualStudio.Web.CodeGeneration.Design` dev-time-only package.

### Verification

- `dotnet build Mohandsen.sln` - 0 warnings, 0 errors.
- `dotnet test tests/Mohandsen.Tests` - 14/14 passing.
- `dotnet ef database update` applied cleanly against the existing local SQL Server Express
  database; pre-existing `PurchaesRequests` rows were preserved.
- Manual smoke test against a running instance (login, catalog browse/search, product details,
  anonymous quote request submission end-to-end to the Thank You page, admin dashboard/product
  CRUD with a real image upload/delete, My Requests) - all passing, no unhandled exceptions.

### Remaining for a future pass

- Deployment to monsterasp.net and publishing to GitHub (pending hosting/repo details).
- `Customer`/`Supplier`/`Employee` legacy entities are still unused by any real workflow - worth
  a decision on whether to keep, wire up, or remove for the final portfolio scope.
- No automated CI (GitHub Actions) yet - natural next step once a GitHub remote exists.

