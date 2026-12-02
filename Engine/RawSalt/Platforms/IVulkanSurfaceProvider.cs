namespace RawSalt.Platforms;

public interface IVulkanSurfaceProvider
{
	/// <summary>
	/// Primary handle.
	/// </summary>
	nint Handle { get; }
	/// <summary>
	/// Secondary context handle.
	/// </summary>
	nint ModuleHandle { get; }
}