using Microsoft.AspNetCore.Identity;

namespace ExpoCbtApi.Data.Entities;

/// <summary>
/// Fields inherited from <see cref="Microsoft.AspNetCore.Identity.IdentityUser"/>.
/// </summary>
/// <remarks>
/// <list type="bullet">
///   <item><term>Id</term><description>Primary key (string GUID by default).</description></item>
///   <item><term>UserName</term><description>Login name shown to the user.</description></item>
///   <item><term>NormalizedUserName</term><description>Uppercase UserName, used for case-insensitive lookups.</description></item>
///   <item><term>Email</term><description>Email address.</description></item>
///   <item><term>NormalizedEmail</term><description>Uppercase Email, used for lookups.</description></item>
///   <item><term>EmailConfirmed</term><description>True once the email is verified.</description></item>
///   <item><term>PasswordHash</term><description>Hashed password (never the plain text).</description></item>
///   <item><term>SecurityStamp</term><description>Random value that changes on credential changes, invalidating old sessions and tokens.</description></item>
///   <item><term>ConcurrencyStamp</term><description>Random value changed on every update, used for optimistic concurrency.</description></item>
///   <item><term>PhoneNumber</term><description>Phone number.</description></item>
///   <item><term>PhoneNumberConfirmed</term><description>True once the phone number is verified.</description></item>
///   <item><term>TwoFactorEnabled</term><description>True if two-factor authentication is on.</description></item>
///   <item><term>LockoutEnd</term><description>UTC date and time (DateTimeOffset?) when the lockout expires.</description></item>
///   <item><term>LockoutEnabled</term><description>True if the user can be locked out after failed attempts.</description></item>
///   <item><term>AccessFailedCount</term><description>Number of failed logins since the last success.</description></item>
/// </list>
/// </remarks>


public class User : IdentityUser, IAuditable
{
    public string? Avatar { get; set; }
    public required string Name { get; set; }
    public string? Website { get; set; }
    public UserAddress? Address { get; set; }
    public UserCompany? Company { get; set; }
    // ////////////////////////////////////////////////////////
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

}

public class UserAddress
{
    public string Street { get; set; }
    public string? Suite { get; set; }
    public string? City { get; set; }
    public string? Zipcode { get; set; }
    public UserGeo? Geo { get; set; }
}

public class UserGeo
{
    public double Lat { get; set; }
    public double Lng { get; set; }
}

public class UserCompany
{
    public string Name { get; set; }
    public string? CatchPhrase { get; set; }
    public string? Bs { get; set; }
}