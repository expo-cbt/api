# ExpoCBT Web Service API

![C#](https://img.shields.io/badge/C%23-13.x-239120.svg)
![.NET](https://img.shields.io/badge/.NET-9.x-5C2D91.svg)
![PostgreSQL](https://img.shields.io/badge/Postgres-18.x-316192.svg)

![Azure](https://img.shields.io/badge/azure-%230072C6.svg?style=for-the-badge&logo=microsoftazure&logoColor=white)
![Supabase](https://img.shields.io/badge/Supabase-3ECF8E?style=for-the-badge&logo=supabase&logoColor=white)

## Setup

```sh
git clone https://github.com/expo-cbt/api.git
cd api

dotnet restore
dotnet ef database update
dotnet watch run

#  Local:   http://localhost:5248
#  Live:    https://expocbt.azurewebsites.net/api
```

## Documentation

### Startup

---

> Download and install [.NET SDK 9](https://dotnet.microsoft.com/en-us/download)

```sh
mkdir api
cd api

dotnet new webapi -n api --no-https --use-controllers -o .

dotnet add package DotNetEnv
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.14
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9.0.14
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.14
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.4
```

### Extensions

---

- .NET Install Tool - Microsoft
- C# - Microsoft
- C# Dev Kit - Microsoft ☑️
- REST Client - Huachao Mao
- SQLite - alexcvzz
- Misc
  - Code Spell Checker - Street Side Software
  - Prettier - Code formatter - Prettier

### Resources

---

- [Julio Casal - ASP.NET Core Full Course For Beginners (.NET 10) - ](https://youtu.be/YbRe4iIVYJk)
- [Patrick God - .NET 9 Web API & Entity Framework 🚀 Full Course: CRUD, Code-First Migrations & SQL Server](https://youtu.be/AKjG2tjI07U)
- [Patrick God - JWT Authentication with .NET 9 🚀 Full Course with Roles, JSON Web Tokens & Refresh Tokens](https://youtu.be/6EEltKS8AwA)
- [Sameer Saini - ASP.NET Authentication using Identity in 10 Minutes - Authentication and Authorization in .NET8](https://youtu.be/V-S5JZJUvvU)
