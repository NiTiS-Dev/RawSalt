namespace RawSalt;

/// <summary>
/// Application configuration class.
/// </summary>
public sealed record ApplicationConfiguration
{
	public string? ApplicationName { get; set; }
	public string? CompanyName { get; set; }
	public string? Version { get; set; }
	public bool UseGraphics { get; set; } = true;
}