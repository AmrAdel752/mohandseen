# Mohandseen Authentication

Last updated: 2026-08-15

## Identity Architecture

Mohandseen uses ASP.NET Core Identity with the existing EF Core Identity schema.

- User type: `IdentityUser`
- DbContext: `AppDbContext : IdentityDbContext<IdentityUser>`
- Identity tables preserved: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, claims, logins, and tokens
- UI model: scaffolded Razor Pages under `Areas/Identity/Pages/Account`, with the remaining default Identity UI supplied by `Microsoft.AspNetCore.Identity.UI`

Existing compatible users and password hashes are preserved. Password hashes are never decoded or reversed.

## Roles

Two application roles are configured:

- `Admin`
- `Customer`

The roles map to existing Identity role tables. The seeder checks for existing roles first and creates only missing ones.

Authorization:

- `CustomersController` requires the `AdminOnly` policy.
- `PurchaesRequestsController` requires the `AdminOnly` policy by default.
- `PurchaesRequests/Create` remains anonymous so visitors can submit purchase requests.
- Authenticated non-admin users are redirected to `/Identity/Account/AccessDenied`.

## Demo Account Seeding

Demo seeding is handled by `IdentitySeedData`.

Seeding runs only when at least one of these is true:

- `ASPNETCORE_ENVIRONMENT == Development`
- `SeedDemoData=true`

The Development configuration currently defines:

- Admin: `admin@mohandseen.local`
- Customer: `customer@mohandseen.local`

Both demo users are created with `EmailConfirmed = true` so local login works without a real email provider. If a demo user already exists, the seeder does not reset its password. It only confirms the account if needed and ensures the expected role assignment exists.

Passwords are read from configuration:

- `DemoAccounts:Admin:Password`
- `DemoAccounts:Customer:Password`

For production-like environments, provide these through user secrets or environment variables, for example:

- `DemoAccounts__Admin__Password`
- `DemoAccounts__Customer__Password`

Do not enable demo seeding in production.

## Login Flow

The login page uses `SignInManager<IdentityUser>`.

Security behavior:

- Email and password are validated through Identity.
- Failed login attempts count toward Identity lockout.
- Return URLs are accepted only when `Url.IsLocalUrl(returnUrl)` is true.
- External return URLs are normalized to `/` to prevent open redirects.

## Registration Flow

The registration page creates a standard `IdentityUser`.

Behavior:

- Email is used as username and email.
- Password hashing is handled by ASP.NET Core Identity.
- Registered users are not automatically assigned admin privileges.
- The user is signed in immediately after a successful registration and redirected straight into
  the app — there is no email confirmation step.

`RequireConfirmedAccount = false` (2026-08-20 update): the app has no production email provider
configured (`DevelopmentEmailSender` only logs), so requiring email confirmation would have blocked
real registration outside local development. If a real email provider is added later, this can be
flipped back to `true` and the registration page's confirmation-email/redirect-to-RegisterConfirmation
branch (removed in this update) would need to come back too.

## Logout Flow

Logout uses `SignInManager.SignOutAsync()`.

The logout return URL is validated with `Url.IsLocalUrl`. Unsafe or missing return URLs fall back to the default Identity logout page behavior.

## Password Reset Approach

Forgot Password is available through the default Identity UI.

The architecture remains the standard secure Identity approach:

- Generate a password reset token.
- Send a reset link through `IEmailSender`.
- Reset only with a valid Identity token.

No insecure password-reset shortcut endpoint was added.

Development behavior:

- Reset emails are logged by `DevelopmentEmailSender`.

Production requirement:

- Replace `DevelopmentEmailSender` with a real email provider integration.
- Store email provider credentials in environment variables, user secrets, or a managed secret store.
- Do not place production SMTP/API credentials in source-controlled configuration.

## Production Security Considerations

Before production deployment:

- Disable demo seeding unless intentionally deploying a locked-down demo environment.
- Move demo passwords out of checked-in configuration.
- Configure a real email sender for password reset (registration no longer requires email
  confirmation - see Registration Flow above).
- Upgrade from unsupported .NET 7 to a supported LTS after the legacy baseline is stable.
- Review cookie settings for HTTPS-only production deployment.
- Add role-management or admin-user provisioning that does not rely on public registration.
- Add audit logging for admin actions.
- Add integration tests for login, logout, registration, and authorization.

## Verified Phase 2 Behavior

Verified locally in Development against the existing SQL Server Express `Mohandsen` database:

- Anonymous home page loads.
- Access Denied page loads.
- Registration creates an unconfirmed user and redirects to Register Confirmation.
- Demo admin login succeeds and can access `/Customers`.
- Demo admin logout succeeds and protected pages redirect back to login.
- Demo customer login succeeds but `/Customers` redirects to Access Denied.
- External login return URL attempts redirect to `/`, not the external URL.
- Forgot Password page loads and uses the configured email sender pipeline.

