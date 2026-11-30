using System.Diagnostics.CodeAnalysis;

namespace RawSalt.Platforms.Win32;

/// <summary>
/// Builder extensions.
/// </summary>
[Experimental("RAWSALT_APP_V2")]
public static class ApplicationBuilderExtensions
{
	/// <summary>
	/// Add Vulkan API as backend cadidate.
	/// </summary>
	/// <param name="builder">Builder instance.</param>
	/// <returns>Builder instance.</returns>
	public static ApplicationBuilder AddWin32Platform(this ApplicationBuilder builder)
	{
		return builder.AddPlatformCandidate<Win32Platform>();
	}
}