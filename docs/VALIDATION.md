# Validation

**FluentValidation** is an alternative to Data Annotations for validating your request DTOs.

### **1. Install package**

```
dotnet add package FluentValidation
dotnet add package FluentValidation.DependencyInjectionExtensions
```

### **2. Keep your record clean**

```
public record CreateTodoRequest(
    int UserId,
    string Title,
    bool IsCompleted = false
);
```

### **3. Create a validator**

```
using FluentValidation;

public class CreateTodoRequestValidator
    : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(200);
    }
}
```

### **4. Register validators in&#x20;**`Program.cs`

```
builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoRequestValidator>();
```

### **5. Validate in your controller**

FluentValidation does **not automatically validate** `[ApiController]` requests with this setup. Inject and call the validator:

```
private readonly IValidator<CreateTodoRequest> _validator;

public TodosController(IValidator<CreateTodoRequest> validator)
{
    _validator = validator;
}

[HttpPost]
public async Task<IActionResult> Create(
    CreateTodoRequest request,
    CancellationToken ct)
{
    var result = await _validator.ValidateAsync(request, ct);

    if (!result.IsValid)
        return BadRequest(result.Errors);

    // Continue creating the todo...
}
```

**Why use it?** Validation rules stay separate from DTOs, and you can organize complex rules, conditional validation, and custom messages more cleanly.
