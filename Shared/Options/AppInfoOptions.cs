namespace ExpoCbtApi.Shared.Options;

public class AppInfoOptions
{
    public const string SectionName = "AppInfo";

    public string Icon { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public ApiDto Api { get; set; } = new ApiDto();
    public LicenseDto License { get; set; } = new LicenseDto();
    public OwnerDto Owner { get; set; } = new OwnerDto();
}

public class ApiDto
{
    public string Version { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public long Build { get; set; }
}
public class LicenseDto
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
public record OwnerDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
}