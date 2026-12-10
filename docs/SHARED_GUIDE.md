# Shared Folder Guide

The `Shared/` folder contains cross-cutting concerns and reusable abstractions used across all features.

## 📁 Directory Structure

```
Shared/
├── Abstractions/      (Interfaces & Base Classes)
├── Behaviors/         (Cross-cutting Concerns)
├── Exceptions/        (Custom Exceptions)
├── Responses/         (API Response Models)
├── Middleware/        (HTTP Pipeline)
├── Extensions/        (Extension Methods)
└── SHARED_GUIDE.md    (This file)
```

---

## 🎯 Abstractions/

**Purpose:** Define contracts and base classes used across features

### Examples:

**IRepository.cs** - Generic repository interface

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<T?> UpdateAsync(int id, T entity);
    Task<bool> DeleteAsync(int id);
}
```

**IService.cs** - Generic service interface

```csharp
public interface IService<TRequest, TResponse>
{
    Task<TResponse?> GetAsync(int id);
    Task<IEnumerable<TResponse>> GetAllAsync();
    Task<TResponse> CreateAsync(TRequest request);
    Task<TResponse?> UpdateAsync(int id, TRequest request);
    Task<bool> DeleteAsync(int id);
}
```

**IUnitOfWork.cs** - Coordinate multiple repositories

```csharp
public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IProductRepository Products { get; }
    Task SaveChangesAsync();
}
```

**What to put here:**

- ✅ Interfaces for core operations
- ✅ Abstract base classes
- ✅ Generic contracts
- ✅ Feature-agnostic interfaces

**What NOT to put here:**

- ❌ Concrete implementations
- ❌ Feature-specific logic
- ❌ Feature models

---

## ⚙️ Behaviors/

**Purpose:** Cross-cutting concerns that apply to multiple features

### Examples:

**LoggingBehavior.cs** - Log all requests/responses

```csharp
public class LoggingBehavior
{
    public void LogRequest(string endpoint, string method, object? data)
    {
        _logger.LogInformation("Request: {Method} {Endpoint}", method, endpoint);
    }

    public void LogResponse(string endpoint, int statusCode, long durationMs)
    {
        _logger.LogInformation("Response: {Endpoint} - {StatusCode}", endpoint, statusCode);
    }
}
```

**ValidationBehavior.cs** - Reusable validation logic

```csharp
public class ValidationBehavior
{
    public static void ValidateEmail(string email) { }
    public static void ValidateString(string value, int minLength, int maxLength) { }
    public static void ValidateNotNull<T>(T? value, string fieldName) where T : class { }
}
```

**CachingBehavior.cs** - Caching decorator pattern

```csharp
public class CachingBehavior
{
    private readonly IMemoryCache _cache;

    public T GetOrCreate<T>(string key, Func<T> factory, TimeSpan duration) { }
    public void Remove(string key) { }
}
```

**AuthorizationBehavior.cs** - Permission checks

```csharp
public class AuthorizationBehavior
{
    public void ValidateAccess(User user, string permission) { }
    public void RequireRole(User user, string role) { }
}
```

**What to put here:**

- ✅ Logging logic
- ✅ Validation rules
- ✅ Caching strategies
- ✅ Authorization checks
- ✅ Performance monitoring
- ✅ Audit trails

**What NOT to put here:**

- ❌ Feature-specific behavior
- ❌ Business logic
- ❌ Feature models

---

## 📋 Other Folders

### **Exceptions/**

Custom exception types used across features.

```csharp
// Examples
- AppException.cs         (Base exception)
- NotFoundException.cs
- UnauthorizedException.cs
- ConflictException.cs
- ValidationException.cs
```

### **Responses/**

Standardized API response models.

```csharp
// Examples
- ApiResponse<T>.cs       (Generic wrapper)
- PaginatedResponse<T>.cs (Paging support)
- ErrorResponse.cs        (Error format)
```

### **Middleware/**

HTTP pipeline middlewares.

```csharp
// Examples
- ExceptionHandlingMiddleware.cs   (Error handling)
- RequestLoggingMiddleware.cs      (Log requests)
- PerformanceMonitoringMiddleware.cs
- AuthenticationMiddleware.cs
```

### **Extensions/**

Extension methods for DI and middleware setup.

```csharp
// Examples
- ServiceCollectionExtensions.cs   (Register services)
- EndpointExtensions.cs            (Map endpoints)
- MiddlewareExtensions.cs          (Use middleware)
```

---

## 📖 Usage Patterns

### Pattern 1: Repository Pattern

```csharp
// In Features/Users/UserRepository.cs
public class UserRepository : IRepository<User>
{
    // Implements IRepository<User>
}
```

### Pattern 2: Service with Behavior

```csharp
// In Features/Users/UserService.cs
public class UserService
{
    private readonly ValidationBehavior _validation;
    private readonly LoggingBehavior _logging;

    public async Task<UserResponse> CreateAsync(CreateUserRequest dto)
    {
        _validation.ValidateString(dto.Name, "Name");
        _validation.ValidateEmail(dto.Email);
        _logging.LogRequest("/users", "POST", dto);

        // Process...
    }
}
```

### Pattern 3: Middleware Chain

```csharp
// In Program.cs
app.UseExceptionHandling();     // Shared/Middleware
app.UseRequestLogging();        // Shared/Middleware
app.MapControllers();           // Features
```

---

## 🎓 Best Practices

✅ **Keep it generic** - Abstractions should work across features  
✅ **Single responsibility** - Each behavior does one thing  
✅ **Reusable** - Don't duplicate logic in features  
✅ **Well-documented** - Comments explain why, not what  
✅ **DRY principle** - Don't repeat yourself  
✅ **Loose coupling** - Use interfaces, not concrete types

---

## 📝 Adding New Abstractions/Behaviors

### New Repository Type?

Create in `Abstractions/`:

```csharp
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByPriceRangeAsync(decimal min, decimal max);
}
```

### New Cross-Cutting Concern?

Create in `Behaviors/`:

```csharp
public class AuditBehavior
{
    public async Task LogAuditAsync(string action, int userId, string details) { }
}
```

Then register in `Program.cs`:

```csharp
builder.Services.AddScoped<AuditBehavior>();
```

---

## 🔄 Dependency Injection

Register shared services in `Program.cs`:

```csharp
// Behaviors
builder.Services.AddScoped<LoggingBehavior>();
builder.Services.AddScoped<ValidationBehavior>();
builder.Services.AddScoped<CachingBehavior>();

// Middleware (via extensions)
builder.Services.AddFeatures();  // Calls extension method
```

---

## ✨ Summary

| Folder            | Purpose                | Contains                               |
| ----------------- | ---------------------- | -------------------------------------- |
| **Abstractions/** | Contracts & interfaces | IRepository, IService, base classes    |
| **Behaviors/**    | Cross-cutting logic    | Logging, validation, caching, auth     |
| **Exceptions/**   | Custom exceptions      | AppException, NotFoundException, etc.  |
| **Responses/**    | API response models    | ApiResponse<T>, ErrorResponse          |
| **Middleware/**   | HTTP pipeline          | Exception handling, logging middleware |
| **Extensions/**   | Setup helpers          | DI registration, endpoint mapping      |
