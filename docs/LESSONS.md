# ExpoCBT API Lessons ... ^10

## Module 1 - Endpoint Lifecycle ♻️

- [Setup .NET environment](../README.md)
- [Install VS Code extensions](../README.md)
- Initialize Web API project
  - `Ctrl + Shift + P`
    - .NET: New Project...
    - ASP.NET Core Web API
- Add version control - GitHub 🔴
- Update ports in `launchSettings.json` (8000, 8001)
- Test endpoints `Api.http`

### Sub-module 1A

- Prepare folder structure (Vertical Slice)

```sh
# C# Naming Convention
PascalCase: folders, files, classes, props, methods, constants, endpoint names\* (by default)
camelCase: params, args, variables
_camelCase: private props (fields)
snake_case: database name, columns
```

```sh
# Vertical Slice Architecture (VSA)
Api/
│
├── Data/
├── Features/
├── Shared/
├── appsettings.json
├── Api.csproj
├── Api.http
└── Program.cs
```

- Update `Program.cs`
  - Refactor `Program.cs`
- Create [Todos] endpoint - JSONPlaceholder
  - Controller
  - DTOs
  - Repository (Rx)
  - Entity
  - Validation
  - Service (Sx)

## Module 2 - Database 📂

- Configure database adapter - SQLite
  - Configure database schema in `Data/AppDbContext.cs`
  - Register AppDbContext in `Program.cs`
  - Add [ConnectionStrings__Default] to `appsettings.json`
- Refactor [Todos] endpoint
  - Add Timestamps to [Todo] entity
  - Update [TodoRepository] using AppDbContext
- Run migrations in `Dat/Migrations/`
- Explore database `Data/main.db` >> Open Database (in Explorer)

## Module 3 - Deployment 🚀

- Configure Swagger documentation
  - Add [AppInfo] section to `appsettings.json`
  - Refactor `Program.cs`
- [Deploy web service](https://portal.azure.com/)
  - App Services (F1)
  - Static Web Apps

## Module 4 - Capstone Project 💚

- Configure PostgreSQL database - PostgreSQL Flexible Server, Supabase, Neon
  - Configure environment variables
  - Add Options Pattern
- [Create ExpoCBT API endpoints](https://github.com/expo-cbt/_lib/blob/main/lecture-notes/ai-product-engineering/3b_DATA_MODEL.md)
  - Add request validation rules - FluentValidation
  - Add entity configurations
  - Add seed data - Bogus
  - Add `Data/AppDbContext.cs` (Timestamps, SoftDelete, DeletedAtQueryFilter)

### Sub-module 4A

```sh
# Models
/ User
/ Exam
```

### Sub-module 4B

```sh
# Models
/ Question
/ Answer
```

### Sub-module 4C

```sh
# Models
/ Admission
/ Result
```

## Module 5 - Security ⚠️

### Sub-module 5A

- Add authentication (AuthN)
  - Configure [ASP.NET Core Identity]
  - Implement JSON Web Token (JWT)
  - Implement Refresh Token
  - Implement Rate Limiting

```sh
using Microsoft.AspNetCore.Identity;
AppUser : IdentityUser (AspNetUsers)
```

### Sub-module 5B

- Add authorization (AuthZ)
  - Role-based authorization
  - Policy-based authorization

```sh
# Models
/ Resource ❌
/ Role (AspNetRoles)
/ Permission (PermissionsConstant)
/ RolePermission (AspNetRoleClaims)
/ UserRole (AspNetUserRoles)
```

### Sub-module 5C

- Update AllowedHosts in `appsettings.json`
- Configure CORS protection (Cross-Origin Resource Sharing)
- Configure Swagger authentication

## Module 6 - E2E Testing 🧪

- Add integration tests - Playwright
  - Auth flow
  - Exam<>Result flow

## Exam Project ❤️

- Extend ExpoCBT API endpoints

```sh
# Models
/ Setting (or AppSetting)
/ UserSetting
/ Notification (use SignalR)
/ AuditLog
```

## BONUS Project ... ^3 ✨

- (Optional) Implement Result Snapshot data pipeline
  - Background jobs and workers - Hangfire
  - Real-time WebSockets - SignalR
  - Azure Blob Storage

## Resources 🌐

- https://github.com/expo-cbt/_lib/tree/main/lecture-notes/ai-product-engineering
- https://github.com/expo-cbt/_lib/blob/main/lecture-notes/ai-product-engineering/3b_DATA_MODEL.md
- https://jsonplaceholder.typicode.com/todos
- https://jwt.io
