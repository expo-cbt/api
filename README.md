# ExpoCBT API

![C#](https://img.shields.io/badge/C%23-15.x-239120.svg)
![.NET](https://img.shields.io/badge/.NET-11.x-5C2D91.svg)
![PostgreSQL](https://img.shields.io/badge/Postgres-18.x-316192.svg)

![Azure](https://img.shields.io/badge/azure-%230072C6.svg?style=for-the-badge&logo=microsoftazure&logoColor=white)
![Postgres](https://img.shields.io/badge/postgres-%23316192.svg?style=for-the-badge&logo=postgresql&logoColor=white)

<!-- ![Swagger](https://img.shields.io/badge/Swagger-%2385EA2D.svg?style=for-the-badge&logo=swagger&logoColor=black) -->
<!-- ![Supabase](https://img.shields.io/badge/Supabase-3ECF8E?style=for-the-badge&logo=supabase&logoColor=white) -->

## Setup

```sh
git clone https://github.com/expo-cbt/api.git
cd api

dotnet restore
dotnet ef database update
dotnet watch run

#  Local:   http://localhost:8000/api
#  Live:    https://expocbt.azurewebsites.net/api
```

## Documentation

#### Startup

[Download and install .NET SDK](https://dotnet.microsoft.com/en-us/download)

```sh
dotnet msbuild -getProperty:LangVersion
dotnet --version

mkdir api
cd api

dotnet new webapi -o .

# Database
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package EFCore.NamingConventions

# ORM
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design

# Auth
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

# Swagger
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Swashbuckle.AspNetCore

# Env
dotnet add package DotNetEnv

# Validation
dotnet add package FluentValidation.DependencyInjectionExtensions

# Seeder
dotnet add package Bogus

# Mailer
dotnet add package MailKit
```

#### VS Code Extensions

- .NET Install Tool - Microsoft
- C# - Microsoft
- C# Dev Kit - Microsoft ☑️
- REST Client - Huachao Mao
- SQLite - alexcvzz
- PostgreSQL - Microsoft
- Others...
  - Code Spell Checker - Street Side Software
  - Prettier - Code formatter - Prettier

## Cheatsheet

#### Upgrade Packages

```sh
dotnet tool install --global dotnet-outdated-tool
dotnet outdated --upgrade
```

#### Migrations

```sh
dotnet ef migrations add CreateTodo --output-dir Data/Migrations
dotnet ef database update

# Rollback
dotnet ef migrations remove

# Fresh: drop DB, re-apply everything
dotnet ef database drop --force
dotnet ef database update

# Refresh: roll back via Down(), then re-apply
dotnet ef database update 0
dotnet ef database update

# Troubleshoot
dotnet clean
Remove-Item -Recurse -Force bin, obj
dotnet nuget locals all --clear
dotnet restore
dotnet watch run
```

#### PostgreSQL (Powershell)

```sh
winget search PostgreSQL.PostgreSQL
winget install PostgreSQL.PostgreSQL.18

# Add C:\Program Files\PostgreSQL\18\bin to User/System PATH
psql --version

# Login
psql -U postgres

# Connection String
Host=localhost;Port=5432;Database=<database_name>;Username=postgres;Password=<password>
```

## Resources

- [Julio Casal - ASP.NET Core Full Course For Beginners (.NET 10) - ](https://youtu.be/YbRe4iIVYJk)
- [Patrick God - .NET 9 Web API & Entity Framework 🚀 Full Course: CRUD, Code-First Migrations & SQL Server](https://youtu.be/AKjG2tjI07U)
- [Patrick God - JWT Authentication with .NET 9 🚀 Full Course with Roles, JSON Web Tokens & Refresh Tokens](https://youtu.be/6EEltKS8AwA)
- [Sameer Saini - ASP.NET Authentication using Identity in 10 Minutes - Authentication and Authorization in .NET8](https://youtu.be/V-S5JZJUvvU)
- [Nick Chapsas - The New Way to Seed Your Database in .NET 9](https://youtu.be/ESPp3uVmKhU)
- [Pooma Soysa - Master the Options Pattern in .NET 9 with Dependency Injection | ASP.NET Core Tutorial](https://youtu.be/IGnTWoX4YLY)
