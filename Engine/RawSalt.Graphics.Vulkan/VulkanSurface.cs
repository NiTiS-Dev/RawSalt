using RawSalt.Graphics.Rendering;
using RawSalt.Platforms;

namespace RawSalt.Graphics.Vulkan;

public sealed class VulkanSurface : RenderSurface
{
	private readonly VkInstanceApi _api;
	public VkSurfaceKHR Surface { get; }

	internal VulkanSurface(VkInstanceApi api, Window view, VkSurfaceKHR surface) : base(view)
	{
		_api = api;
		Surface = surface;
	}

	protected override void Dispose(bool disposing)
	{
		_api.vkDestroySurfaceKHR(Surface);
	}
}