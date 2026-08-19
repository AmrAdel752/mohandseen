# Mohandseen Legacy Audit

Audit date: 2026-08-15

## Scope

This is Phase 0 only. No application behavior was changed. Existing migrations, controllers, models, views, uploaded/static files, and database data were not deleted or rewritten.

## Git State

The workspace folder is not currently a Git repository.

- `git status`: failed with `fatal: not a git repository (or any of the parent directories): .git`
- `git branch --show-current`: failed with the same message
- `git log --oneline -10`: failed with the same message

## Current Architecture

The solution contains one ASP.NET Core MVC web project:

- Solution: `Mohandsen.sln`
- Project: `Mohandsen/Mohandsen.csproj`
- Target framework: `net7.0`
- Application type: ASP.NET Core MVC plus Razor Pages for Identity
- Data access: Entity Framework Core with a single `AppDbContext`
- Database provider: SQL Server
- Authentication: ASP.NET Core Identity default UI
- Static frontend: Razor views, Bootstrap, jQuery, Font Awesome, custom `site.css`

Important files:

- `Mohandsen/Program.cs`
- `Mohandsen/Data/AppDbContext.cs`
- `Mohandsen/Controllers/HomeController.cs`
- `Mohandsen/Controllers/CustomersController.cs`
- `Mohandsen/Controllers/PurchaesRequestsController.cs`
- `Mohandsen/Areas/Identity/Pages/Account`
- `Mohandsen/Migrations/20240429153924_UP.cs`
- `Mohandsen/Views/Shared/_Layout.cshtml`
- `Mohandsen/Views/Home/Index.cshtml`

## Platform And Package Versions

- .NET target framework: `net7.0`
- ASP.NET Core version family: 7.0, inferred from target framework and package versions
- EF Core version: `7.0.18`
- SQL Server EF provider: `Microsoft.EntityFrameworkCore.SqlServer` `7.0.18`
- Identity packages: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `7.0.18`, `Microsoft.AspNetCore.Identity.UI` `7.0.18`
- Bootstrap: local library assets under `wwwroot/lib/bootstrap`. The CSS/JS contents match the Bootstrap 5 asset structure. There is no local `package.json` or LibMan manifest to prove the exact Bootstrap patch version.
- Font Awesome: local library assets under `wwwroot/lib/fontawesome` and duplicated minified assets under `wwwroot/css` and `wwwroot/js`

The project also references `Microsoft.EntityFrameworkCore.Relational.Design` `2.0.0-preview1-final`, which is obsolete and does not match the EF Core 7 package family.

## Application Startup

`Program.cs` registers MVC controllers/views, `AppDbContext`, Identity default UI, and Razor Pages.

Issues:

- `Mohandsen.Data` is imported twice.
- `UseAuthentication()` is missing. Identity is registered, but the middleware pipeline only calls `UseAuthorization()`. This can break sign-in recognition and authorization behavior.
- Razor Pages are mapped twice: once through `UseEndpoints(endpoint => endpoint.MapRazorPages())` and again through `app.MapRazorPages()`.
- The app uses top-level route mapping and legacy `UseEndpoints` together.
- The SQL Server connection string is read from configuration in `Program.cs`, but `AppDbContext.OnConfiguring` also hard-codes the same machine-specific SQL Server connection.

## Database Configuration

Configured connection strings in `appsettings.json`:

- `MyConnection`: `Server=DESKTOP-HMJ4LTN\SQLEXPRESS;Database=Mohandsen;Integrated Security=true;Trusted_Connection = True;TrustServerCertificate=True;`
- `MohandsenContextConnection`: localdb connection, apparently unused by runtime startup

`AppDbContext.OnConfiguring` hard-codes `DESKTOP-HMJ4LTN\SQLEXPRESS`, which makes the project non-portable and may override environment-specific configuration.

Database provider: SQL Server.

No seed logic was found.

## Existing Database Model

The app uses `IdentityDbContext<IdentityUser>` plus five domain tables.

Domain entities:

- `Customer`
  - `cutomerid` primary key
  - `cutomerName`
  - `cutomerAddress`
  - `Email`
  - `EmployeeId`
- `Product`
  - `productId` primary key
  - `productName`
  - `productPrice`
  - `cutomerid`
- `Empolyee`
  - `EmployeeId` primary key
  - `EmployeeName`
  - `EmployeePhone`
  - `EmployeeEmail`
  - `EmployeeAge`
  - `EmployeeSalary`
- `Supplier`
  - `SupplierId` primary key
  - `SupplierName`
  - `SupplierPhone`
  - `EmployeeId`
- `PurchaesRequest`
  - `ID_PR` primary key
  - `CutomerName`
  - `Address`
  - `Mobile`
  - `Email`
  - `Qty`
  - `Unit`
  - `RequestDate`
  - `PayTerms`
  - `Notes`

Identity tables:

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetRoleClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`

Relationships:

- The domain model declares `[ForeignKey]` attributes on `Customer.EmployeeId`, `Product.cutomerid`, and `Supplier.EmployeeId`.
- The EF migration does not create actual foreign key constraints for those domain relationships.
- There are no navigation properties between these domain entities.
- Identity relationships exist normally inside the Identity tables.

Naming issues:

- `PurchaesRequest` should likely be `PurchaseRequest`.
- `Empolyee` should likely be `Employee`.
- `cutomerid`, `cutomerName`, and `CutomerName` should likely be `Customer...`.
- `Bluk_Cement` and `Eleccric` are misspelled route/action names.

## Authentication Model

ASP.NET Core Identity is installed and scaffolded.

Runtime configuration:

- `AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)`
- `AddEntityFrameworkStores<AppDbContext>()`
- Identity UI pages exist for register, login, and logout.

User creation:

- Users register through `Areas/Identity/Pages/Account/Register.cshtml.cs`.
- The register page creates a plain `IdentityUser`.
- The email is used as both username and email.
- Identity generates and stores the password hash through `UserManager.CreateAsync`.
- Email confirmation is required before sign-in.
- The code attempts to generate an email confirmation link and send it through `IEmailSender`.

Important issue:

- No `IEmailSender` implementation or email provider configuration was found. Registration may fail at runtime due to dependency injection or email confirmation flow problems.
- `ApplicationUser` exists with `FirstName` and `LastName`, but the app does not use it in `AppDbContext` or Identity registration.
- `ApplicationUserEntityConfigration` is incomplete and throws `NotImplementedException`, but it is not currently applied.

Existing roles:

- The Identity schema includes roles.
- No `AddRoles`, role seeding, role assignment, `[Authorize(Roles = "...")]`, or role usage was found.
- Effective current roles: none configured by application code.

Safe demo account later:

- A safe development/demo account can be seeded later with `UserManager<IdentityUser>` and a known development-only password, but it should also mark `EmailConfirmed = true` or include a working local email confirmation flow. Do not reuse or reverse existing password hashes.

## Existing Routes And Pages

Configured conventional MVC route:

- `/{controller=Home}/{action=Index}/{id?}`

Configured area route:

- `/{area:exists}/{controller=Home}/{action=Index}/{id?}`

Razor Pages:

- Identity pages under `/Identity/Account/...`

Home routes:

- `/`
- `/Home/Index`
- `/Home/Privacy`
- `/Home/Steel`
- `/Home/Bluk_Cement`
- `/Home/Cement_Block`
- `/Home/Ready_Mixed_Concrete`
- `/Home/Red_Block`
- `/Home/Solid_Cement_Block`
- `/Home/EnterLock`
- `/Home/Sand`
- `/Home/Eleccric`
- `/Home/PurchaseRequest`
- `/Home/Terms`

Customer CRUD routes:

- `/Customers`
- `/Customers/Index`
- `/Customers/Details/{id}`
- `/Customers/Create`
- `/Customers/Edit/{id}`
- `/Customers/Delete/{id}`

Purchase request CRUD routes:

- `/PurchaesRequests`
- `/PurchaesRequests/Index`
- `/PurchaesRequests/Details/{id}`
- `/PurchaesRequests/Create`
- `/PurchaesRequests/Edit/{id}`
- `/PurchaesRequests/Delete/{id}`

## Existing Features

Working or partially working features:

- Homepage hero in Arabic for a construction materials marketplace.
- Static catalog cards for common construction materials.
- Static product/detail pages for steel, cement, concrete, blocks, interlock, sand, and electrical materials.
- Terms page.
- Scaffolded customer CRUD.
- Scaffolded purchase request CRUD.
- Identity register/login/logout pages are present.

Incomplete or unclear features:

- No real product catalog CRUD despite a `Product` entity/table.
- No suppliers CRUD despite a `Supplier` entity/table.
- No employees CRUD despite an `Empolyee` entity/table.
- No admin area/dashboard.
- No search behavior behind the navbar search form.
- No order status, quote response, supplier fulfillment, or admin review workflow.
- No uploaded-image workflow was found. Images are static assets stored in `wwwroot/img`.

## Detected Business Workflow

The apparent intended flow is:

1. Visitor opens the Arabic homepage.
2. Visitor browses construction material categories.
3. Visitor opens a product/material page.
4. Visitor clicks `طلب شراء`.
5. Visitor should submit a purchase request or quote request.
6. Someone should review incoming requests.

Current implementation gap:

- `طلب شراء` links route to `PurchaesRequests/Index`, not `PurchaesRequests/Create`.
- `PurchaesRequests/Index` is `[Authorize]`, so anonymous buyers clicking `طلب شراء` are likely redirected to login instead of seeing a request form.
- `PurchaesRequests/Create` is public, so the actual form is reachable directly but not linked from product cards.
- After create, the user is redirected to the authorized request index, which can create a confusing post-submit flow for anonymous users.

## Arabic Navigation Audit

Items requested for inspection:

- `المهندسين`
  - Current navigation: `Home/Index`.
  - Status: valid.

- `كيف يعمل ؟`
  - Current navigation: `Home/Index`.
  - Intended target appears to be the homepage section with `id="99"`.
  - Status: route is valid, but it does not deep-link to the section. Footer has `href="#99"`, which only works when already on a page containing that anchor.

- `أحدث الطلبات`
  - Current navigation: `Home/Index`.
  - Intended target likely should be request listings or a public recent requests section.
  - Status: route is valid but semantically wrong. There is no homepage section for latest requests, and `PurchaesRequests/Index` is protected and exposes full request data.

- `خدماتنا`
  - Current navigation: `Home/Index`.
  - Intended target appears to be homepage section `id="ser"`.
  - Status: route is valid but does not deep-link to `#ser`.

- `اتفاقية الاستخدام`
  - Current navigation: `Home/Terms`.
  - Status: valid.

- `طلب شراء`
  - Current navigation from homepage/product cards: `PurchaesRequests/Index`.
  - Intended target should likely be `PurchaesRequests/Create`.
  - Status: broken user workflow. It sends users to a protected admin-like list instead of the buyer form.

Footer links:

- Product footer links all use `href="#"`, so they do not navigate.
- Footer `إنضم لنا` uses `href="#"`, so it does not navigate.
- Footer latest requests uses `href="#"`, so it does not navigate.

## Broken Or Suspicious Pages

- `Views/Home/PurchaseRequest.cshtml` contains commented/broken Razor syntax and references a non-existent `Items` controller. It is still included and matched by `HomeController.PurchaseRequest`.
- `Views/Home/PurchaseRequset.cshtml` has a misspelled filename, is removed from content in the `.csproj`, and also references `Items`. It appears unused/dead.
- `Views/Home/View.cshtml` duplicates Terms-like content but has no matching action, so it is unused.
- `Views/Red_Block.cshtml` exists outside `Views/Home`, duplicates a red block view, and has no matching controller route under the default MVC conventions.
- `Views/Home/Index.cshtml` has malformed markup at the electrical material card: `<<a asp-controller="Home" asp-action="Eleccric">`.
- `Views/Shared/_Layout.cshtml` has malformed header markup: `class="align-items-center id="header" class="fixed-top...`.
- `Views/Home/Index.cshtml` references `../JS/bootstrap.bundle.min.js` and `../JS/all.min.js` with uppercase `JS`, while actual files are under `wwwroot/js`. On case-sensitive hosting this will fail; it is also duplicate script loading because the layout already loads scripts.

## Controllers And Actions That Appear Unused

Potentially unused or admin-only without navigation:

- `HomeController.Privacy`
- `HomeController.PurchaseRequest`
- `CustomersController` all actions
- `PurchaesRequestsController.Details/Edit/Delete` from public UI, though the scaffolded index links to them

Dead or unsupported views:

- `Views/Home/View.cshtml`
- `Views/Home/PurchaseRequset.cshtml`
- `Views/Red_Block.cshtml`

## Product Workflow

Current product workflow is static:

- Product cards are hard-coded in `Views/Home/Index.cshtml`.
- Product detail pages are static Razor views.
- Prices are hard-coded as `100`.
- Product entity/table exists but no `ProductsController`, no product CRUD, and no product relationship is used by purchase requests.
- Some card/category mappings are inaccurate:
  - packaged cement uses `Home/Bluk_Cement`.
  - mosaic tile and interlock both use `Home/EnterLock`.
  - steel fiber uses `Home/Steel`.

## Order / Request Workflow

Current request workflow:

- `PurchaesRequestsController` provides scaffolded CRUD.
- `Index` requires authentication.
- `Create`, `Details`, `Edit`, and `Delete` are public unless protected elsewhere.
- Request fields are all simple scalar fields.
- There is no selected product/material field.
- There is no status field.
- There is no user association.
- There is no admin ownership or review status.
- Mobile is stored as nullable `int`, which is risky for leading zeroes and international formats.

## Admin Functionality

No real admin functionality was found.

There are scaffolded CRUD pages that behave like admin pages, but:

- They are not grouped under an admin area.
- They are not role-protected.
- `CustomersController` has no authorization.
- `PurchaesRequestsController.Index` is protected, but details/edit/delete are not protected.
- No roles are seeded or used.

## Uploaded Images / Static Images

No upload handling was found:

- No `IFormFile` usage.
- No upload directory.
- No image path stored in models.
- No image processing or validation.

Existing images are static files in `wwwroot/img`.

## Frontend Problems

- HTML language is `lang="en"` while content is Arabic and `dir="rtl"`.
- Layout header tag has malformed attributes.
- Navbar uses `text-dark` classes that conflict with green nav CSS intent.
- Homepage has malformed anchor markup.
- Duplicate Bootstrap and Font Awesome files exist both in root `wwwroot/css`/`wwwroot/js` and under `wwwroot/lib`.
- Homepage manually loads scripts already loaded by the shared layout.
- Service section uses placeholder English/Lorem Ipsum content.
- CSS has invalid comment syntax near `# Portfolio Details`.
- Layout footer uses `height:5px`, which conflicts with a large footer section.
- Product cards use fixed widths and Bootstrap grid classes together, likely causing responsive issues.
- Footer links are mostly placeholders.
- Product images use relative `../img/...` paths instead of `~/img/...`.

## Backend Problems

- No repositories/services were found; controllers access `AppDbContext` directly.
- Entity names and property names contain spelling errors that have leaked into table/schema names.
- Domain foreign keys are not enforced by the migration.
- No validation attributes for request/customer email, phone, quantity, or required business fields.
- Potential overposting in scaffolded actions, including IDs in bind lists.
- No anti-forgery issue on scaffolded posts; anti-forgery is present.
- No logging around request creation or admin operations.
- No tests.
- No DTOs/view models were found.
- No product data comes from the database despite a `Product` entity.

## Security Risks

- Missing `UseAuthentication()` in the middleware pipeline.
- `RequireConfirmedAccount = true` without visible email sender configuration makes account confirmation unusable.
- Hard-coded machine-specific connection string in `AppDbContext`.
- Public access to customer CRUD.
- Public access to purchase request details/edit/delete/create except index.
- Purchase request index displays personal data.
- Customer CRUD exposes personal data.
- No role-based admin authorization.
- No privacy policy beyond the default placeholder `Privacy.cshtml`.
- Search form has no action and no handling.
- `TrustServerCertificate=True` is acceptable for development but should be reviewed for production.
- `.csproj.user`, service dependency `.user` files, `bin`, and `obj` are present in the workspace; if Git is initialized later, they should be ignored.

## Build And Test Status

Commands run:

- `dotnet restore Mohandsen.sln`
- `dotnet build Mohandsen.sln`

Restore status:

- Succeeded.
- Warning: `NETSDK1138` because `net7.0` is out of support.

Build status:

- Succeeded.
- 0 errors.
- 11 warnings.

Warnings that matter:

- `NETSDK1138`: `net7.0` is out of support and no longer receives security updates.
- `CS0105`: duplicate `using Mohandsen.Data` in `Program.cs`.
- `CS8618`: non-nullable properties in `ApplicationUser`, `Supplier`, `Product`, and `Customer` are not initialized.
- `ASP0014`: suggests replacing `UseEndpoints` with top-level route registrations.

Tests:

- No test projects or common .NET test package references were found.
- No tests were run because none exist.

## Database Issues

- Runtime depends on a local SQL Server instance named `DESKTOP-HMJ4LTN\SQLEXPRESS`.
- The database may not exist on other machines.
- Domain FK-like properties do not produce actual FK constraints.
- The migration creates all tables in one initial migration.
- No seed data or demo data strategy exists.
- `AppDbContext` uses both dependency-injected options and `OnConfiguring`, which can make environment configuration confusing.

## Technical Debt

- Legacy scaffolded CRUD mixed with public marketplace UI.
- Static product catalog duplicated across many views.
- No view models.
- No service layer for business workflows.
- No authorization model.
- No environment-safe configuration.
- No tests.
- No typed product/request relationship.
- Hard-coded prices and text.
- Misspelled types/routes/schema names.
- Generated assets and user-local files are present in the workspace.

## Recommended Modernization Plan

1. Stabilize and protect the current app before adding features.
   - Add Git if desired and define `.gitignore`.
   - Remove hard-coded connection configuration from `AppDbContext`.
   - Add `UseAuthentication()`.
   - Decide dev email confirmation behavior and seed a safe demo account.
   - Protect scaffolded admin-like pages.

2. Repair broken navigation and request flow.
   - Send `طلب شراء` to a buyer-safe create/request form.
   - Deep-link homepage nav items to the correct sections.
   - Replace placeholder footer links.
   - Add a success/thank-you page after request submission.

3. Normalize the domain carefully without destroying existing data.
   - Add new migrations that preserve old columns/tables or map them explicitly.
   - Introduce `Product`, `PurchaseRequest`, `RequestStatus`, and user/admin ownership concepts.
   - Store phone numbers as strings.
   - Add validation and display names in Arabic.

4. Introduce admin functionality.
   - Seed roles such as `Admin` and possibly `Customer`.
   - Move request management behind role-based authorization.
   - Add request status management.

5. Modernize UI incrementally.
   - Convert static product cards into data-driven components.
   - Clean duplicate assets.
   - Improve RTL, responsive layout, and Arabic content.
   - Replace placeholder services text with real portfolio-quality content.

6. Add production readiness.
   - Add tests for request creation and authorization.
   - Upgrade from .NET 7 to a supported LTS after stabilization.
   - Add structured logging and safe production configuration.
   - Add deployment documentation and a demo data strategy.

## Phase 1 Stabilization Results

Stabilization date: 2026-08-15

### Git

The workspace is still not a Git repository.

- `git status`: failed with `fatal: not a git repository (or any of the parent directories): .git`
- `git branch --show-current`: failed with the same message

No commits or pushes were made.

### Startup Fixes

The ASP.NET Core startup pipeline was stabilized:

- Removed the duplicate `Mohandsen.Data` import from `Program.cs`.
- Added `app.UseAuthentication()` before `app.UseAuthorization()`.
- Replaced mixed/duplicate Razor Pages endpoint registration with a single `app.MapRazorPages()`.
- Added the Developer Exception Page for the Development environment.
- Kept production exception handling and HSTS for non-Development environments.
- Registered a development-safe `IEmailSender` implementation that logs email messages instead of requiring a real SMTP/provider setup.

### Configuration Fixes

Database configuration was made more development-friendly without deleting data:

- Removed the hard-coded SQL Server connection from `AppDbContext.OnConfiguring`.
- Runtime database selection now comes from configuration.
- `appsettings.json` uses a passwordless LocalDB-style default connection.
- `appsettings.Development.json` uses the available local `.\SQLEXPRESS` instance with integrated security.
- No production passwords or external secrets were added to source.

LocalDB could not be used in this environment because `SqlLocalDB.exe` was blocked by host security software. SQL Server Express was running and already contained the existing `Mohandsen` database, so Development was pointed at that existing database.

### Package Cleanup

Removed the obsolete `Microsoft.EntityFrameworkCore.Relational.Design` `2.0.0-preview1-final` package reference. EF Core 7 design/tools packages remain.

### Routing And Link Fixes

Obvious broken routes were corrected without creating fake actions:

- Legacy `Home/PurchaseRequest` now redirects to the real `PurchaesRequests/Create` form.
- Product and material `طلب شراء` buttons now route to `PurchaesRequests/Create` instead of the protected request index.
- Navbar `كيف يعمل ؟` deep-links to the existing homepage section `#99`.
- Navbar `خدماتنا` deep-links to the existing homepage section `#ser`.
- Navbar/footer `أحدث الطلبات` routes to the existing protected `PurchaesRequests/Index`.
- Footer product links now point to existing product/material actions.
- Footer `إنضم لنا` routes to Identity registration.
- Fixed malformed layout header markup.
- Fixed malformed homepage electrical material anchor.
- Removed duplicate uppercase `../JS/...` script references from the homepage.

### Authorization Stabilization

The scaffolded admin-like data pages are no longer publicly exposed:

- `CustomersController` now requires authentication.
- `PurchaesRequestsController` now requires authentication by default.
- `PurchaesRequests/Create` remains anonymous so the existing buyer/request workflow still has a public entry point.

Role-based authorization is still not implemented; that remains for a later phase.

### EF Core And Database Validation

Commands run with `ASPNETCORE_ENVIRONMENT=Development`:

- `dotnet ef migrations list --project Mohandsen/Mohandsen.csproj --startup-project Mohandsen/Mohandsen.csproj`
- `dotnet ef database update --project Mohandsen/Mohandsen.csproj --startup-project Mohandsen/Mohandsen.csproj`

Results:

- EF built successfully.
- EF connected to `.\SQLEXPRESS`.
- Migration `20240429153924_UP` is present and applied.
- `database update` reported that no migrations were applied because the database is already up to date.
- Existing tables verified in SQL Server: `AspNetUsers`, `Customers`, `Empolyees`, `Products`, `PurchaesRequests`, `Suppliers`.
- Existing request data was preserved; `PurchaesRequests` contained 2 rows during verification.

Also fixed the EF model precision warning for `Empolyee.EmployeeSalary` by explicitly mapping it as `decimal(18,2)`, matching the existing migration.

### Runtime Verification

The app was started locally in Development on `http://localhost:5093`.

Verified endpoints:

- `/` returned `200`.
- `/css/site.css` returned `200`.
- `/lib/bootstrap/dist/css/bootstrap.min.css` returned `200`.
- `/js/site.js` returned `200`.
- `/Identity/Account/Login` returned `200`.
- `/Identity/Account/Register` returned `200`.
- `/PurchaesRequests/Create` returned `200`.
- `/PurchaesRequests` returned `302` to `/Identity/Account/Login?ReturnUrl=%2FPurchaesRequests`.
- `/Customers` returned `302` to `/Identity/Account/Login?ReturnUrl=%2FCustomers`.

The verification server was stopped after testing.

### Build And Test Status After Stabilization

Commands run:

- `dotnet restore Mohandsen.sln`
- `dotnet build Mohandsen.sln`

Results:

- Restore succeeded.
- Build succeeded.
- 0 errors.
- 2 warnings, both `NETSDK1138` because `net7.0` is out of support.

No test projects or test package references were found, so no tests were available to run.

### Remaining Blockers And Risks

- The project still targets unsupported `net7.0`; upgrade should wait until the baseline remains stable.
- Git is not initialized in this workspace.
- Role-based admin authorization is still missing.
- Identity still requires confirmed accounts; the development email sender logs confirmation emails, but no production email provider is configured.
- `ApplicationUser` exists but the app still uses plain `IdentityUser`.
- The domain model still has legacy misspellings and weak relationships.
- Public request creation is still scaffolded and minimally validated.
- Product pages are still static and hard-coded.
- UI redesign and content polish are intentionally deferred.
