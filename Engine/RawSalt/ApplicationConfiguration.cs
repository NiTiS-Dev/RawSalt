namespace RawSalt;

/// <summary>
/// Application configuration class.
/// </summary>
public sealed record ApplicationConfiguration
{
	// UNUSED: probably use these properties at config storage?
	public string? ApplicationName { get; set; }
	public string? CompanyName { get; set; }
	public string? Version { get; set; }

	/// <summary>
	/// Determines whatever user graphics or not. When set to <see langword="false"/> application will not try to create window.
	/// </summary>
	public bool UseGraphics { get; set; } = true;

	/// <summary>
	/// Main thread update time threshold in milliseconds.
	/// <br/><br/>
	/// Application will try to update at least this rate, even if this mean to skip frame collection.
	/// </summary>
	/// <remarks>
	/// Headless applications treat this value as maximum update rate.
	/// <br/><br/>
	/// <see langword="ulong.MaxValue"/> is treated as default value: 10Hz.
	/// </remarks>
	public ulong UpdateThresholdMilliseconds { get; set; } = ulong.MaxValue;
}