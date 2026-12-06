# ASP.NET Core Identity

`AspNetUsers` has these columns, like Laravel's `users` table with extra auth fields built in:

#### Properties

- **Id:** primary key (string GUID by default)
- **UserName:** login name
- **NormalizedUserName:** uppercase copy used for lookups
- **Email:** email address
- **NormalizedEmail:** uppercase copy used for lookups
- **EmailConfirmed:** whether the email is verified (like `email_verified_at`)
- **PasswordHash:** hashed password (like `password`)
- **SecurityStamp:** random value that changes when credentials change, used to invalidate sessions
- **ConcurrencyStamp:** random value for optimistic concurrency checks
- **PhoneNumber:** phone number
- **PhoneNumberConfirmed:** whether the phone is verified
- **TwoFactorEnabled:** whether 2FA is on
- **LockoutEnd:** date and time the lockout ends
- **LockoutEnabled:** whether lockout can apply to this user
- **AccessFailedCount:** failed login attempts, used for lockout

Identity has no `created_at` or `updated_at` columns (unlike Laravel), so add your own by subclassing `IdentityUser`.
