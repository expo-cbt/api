namespace ExpoCbtApi.Shared.Behaviors;

/// <summary>
/// Validation behavior for cross-cutting concerns
/// Can be used to validate DTOs before processing
/// </summary>
public class ValidationBehavior
{
    public static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            throw new ArgumentException("Invalid email format", nameof(email));
        }
    }

    public static void ValidateString(string value, string fieldName, int minLength = 1, int maxLength = 255)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{fieldName} is required", fieldName);
        }

        if (value.Length < minLength || value.Length > maxLength)
        {
            throw new ArgumentException(
                $"{fieldName} must be between {minLength} and {maxLength} characters",
                fieldName
            );
        }
    }

    public static void ValidateNotNull<T>(T? value, string fieldName) where T : class
    {
        if (value == null)
        {
            throw new ArgumentException($"{fieldName} cannot be null", fieldName);
        }
    }
}
