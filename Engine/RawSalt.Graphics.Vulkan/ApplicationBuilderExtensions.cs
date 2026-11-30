using System.Diagnostics.CodeAnalysis;

namespace RawSalt.Graphics.Vulkan;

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
	public static ApplicationBuilder AddVulkanBackend(this ApplicationBuilder builder)
	{
		return builder.AddBackendCandidate<VulkanBackend>();
	}
}