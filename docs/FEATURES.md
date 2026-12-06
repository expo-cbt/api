# Feature-Based Structure Guide

Each feature is a complete, self-contained vertical slice with all layers included.

## Current Structure

```
Features/
├── Users/
│   ├── UsersController.cs         (HTTP layer)
│   ├── UserService.cs             (Business logic)
│   ├── IUserService.cs            (Service interface)
│   ├── UserRepository.cs          (Data access)
│   ├── IUserRepository.cs         (Repository interface)
│   ├── User.cs                    (Domain model)
│   └── DTOs/
│       ├── CreateUserRequest.cs
│       ├── UpdateUserRequest.cs
│       └── UserResponse.cs
```

## Adding a New Feature

### 1. Create Feature Folder

```bash
Features/Products/
```

### 2. Create Domain Model

**Features/Products/Product.cs**

```csharp
namespace ChloeApi.Features.Products;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### 3. Create DTOs

**Features/Products/DTOs/CreateProductDto.cs**

```csharp
namespace ChloeApi.Features.Products.DTOs;

public class CreateProductDto
{
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public int Stock { get; set; }
}
```

### 4. Create Repository Interface

**Features/Products/IProductRepository.cs**

```csharp
namespace ChloeApi.Features.Products;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product> CreateAsync(Product product);
    Task<Product?> UpdateAsync(int id, Product product);
    Task<bool> DeleteAsync(int id);
}
```

### 5. Create Repository Implementation

**Features/Products/ProductRepository.cs**

```csharp
namespace ChloeApi.Features.Products;

public class ProductRepository : IProductRepository
{
    private static List<Product> _products = new();
    private static int _nextId = 1;

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await Task.FromResult(_products);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.Id = _nextId++;
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;
        _products.Add(product);
        return await Task.FromResult(product);
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing == null) return null;

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;
        existing.UpdatedAt = DateTime.UtcNow;
        return await Task.FromResult(existing);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) return false;

        _products.Remove(product);
        return await Task.FromResult(true);
    }
}
```

### 6. Create Service Interface

**Features/Products/IProductService.cs**

```csharp
using ChloeApi.Features.Products.DTOs;

namespace ChloeApi.Features.Products;

public interface IProductService
{
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
}
```

### 7. Create Service Implementation

**Features/Products/ProductService.cs**

```csharp
using ChloeApi.Features.Products.DTOs;

namespace ChloeApi.Features.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repository)
    {
        _repo = repository;
    }

    // Implement interface methods...
}
```

### 8. Create Controller

**Features/Products/ProductsController.cs**

```csharp
using Microsoft.AspNetCore.Mvc;
using ChloeApi.Features.Products;
using ChloeApi.Features.Products.DTOs;

namespace ChloeApi.Features.Products;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll()
    {
        return Ok(await _service.GetAllProductsAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(int id)
    {
        var product = await _service.GetProductByIdAsync(id);
        return product == null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>> Create(CreateProductDto dto)
    {
        var product = await _service.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductResponseDto>> Update(int id, UpdateProductDto dto)
    {
        var product = await _service.UpdateProductAsync(id, dto);
        return product == null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteProductAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
```

### 9. Register in Program.cs

Add to `Program.cs`:

```csharp
// Register feature services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
```

## Endpoints

- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

## Benefits

✅ **Self-contained** - Each feature has everything it needs  
✅ **Easy to scale** - Add new features without touching existing code  
✅ **Testable** - Each layer can be tested independently  
✅ **Maintainable** - Changes are localized to specific features  
✅ **Flexible** - Use dependency injection for testability  
✅ **Clear structure** - Everyone knows where to find code
