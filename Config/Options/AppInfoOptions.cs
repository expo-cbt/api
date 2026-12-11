namespace ExpoCbtApi.Config.Options;

public class AppInfoOptions
{
    public const string SectionName = "AppInfo";

    public string Icon { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public AppInfoApi Api { get; set; } = new AppInfoApi();
    public AppInfoLicense License { get; set; } = new AppInfoLicense();
    public AppInfoOwner Owner { get; set; } = new AppInfoOwner();
}

public class AppInfoApi
{
    public string Version { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public long Build { get; set; }
}
public class AppInfoLicense
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
public record AppInfoOwner
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
}