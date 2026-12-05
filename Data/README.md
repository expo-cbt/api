# Database Setup - SQLite

This project uses **SQLite** for data persistence, which is lightweight and requires no separate server installation.

## 📦 Database Configuration

**Connection String:** `Data Source=ChloeApi.db`

The SQLite database file (`ChloeApi.db`) will be created automatically in the project root when you first run the application.

## 🚀 Getting Started

### 1. Create the Database

The database and tables are created automatically on first run, but you can manually create them:

```powershell
cd C:\Users\DELL\Downloads\chloe\ChloeApi
dotnet ef database update
```

This applies all pending migrations and creates the SQLite database file.

### 2. Run the Application

```powershell
dotnet run
```

The database file `ChloeApi.db` will be created in the project root.

## 📝 Database Migrations

### Create a New Migration

After modifying entity models, create a migration:

```powershell
dotnet ef migrations add YourMigrationName
```

This generates migration files in the `Migrations/` folder.

### Apply Migrations

```powershell
dotnet ef database update
```

### Remove Last Migration

```powershell
dotnet ef migrations remove
```

### View Migration History

```powershell
dotnet ef migrations list
```

## 🔍 Viewing Data

### Using SQLite Browser (Optional)

Download **DB Browser for SQLite** to view/edit data visually:
- https://sqlitebrowser.org/

Open `ChloeApi.db` with the browser to inspect tables and data.

### Using PowerShell

```powershell
# Install sqlite3 CLI (Windows)
choco install sqlite

# Query the database
sqlite3 ChloeApi.db "SELECT * FROM Users;"
```

## 📊 Database Schema

**Users Table:**
```sql
CREATE TABLE [Users] (
    [Id] INTEGER PRIMARY KEY AUTOINCREMENT,
    [Name] TEXT NOT NULL,
    [Email] TEXT NOT NULL,
    [CreatedAt] TEXT NOT NULL DEFAULT datetime('now'),
    [UpdatedAt] TEXT NOT NULL DEFAULT datetime('now')
);
```

## ⚙️ Configuration

**appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=ChloeApi.db"
  }
}
```

**Program.cs:**
```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
```

## ✨ Benefits of SQLite

✅ No server installation needed  
✅ Single file database  
✅ Perfect for development & small projects  
✅ Zero configuration  
✅ Built-in with .NET  
✅ Easy to backup (just copy the .db file)  

## 🔧 Switching Databases

To switch to another database (SQL Server, PostgreSQL, etc.):

1. Replace the EF Core provider package
2. Update the connection string in `appsettings.json`
3. Update the `UseSqlite()` call in `Program.cs` to the appropriate provider
4. Delete migrations and create new ones
5. Update any database-specific SQL in the code

## 📂 Database Files

- `ChloeApi.db` - SQLite database file (created on first run)
- `Migrations/` - Migration history and snapshots
