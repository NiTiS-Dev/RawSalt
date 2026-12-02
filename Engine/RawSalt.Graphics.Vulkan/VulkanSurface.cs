using RawSalt.Graphics.Rendering;
using RawSalt.Platforms;

namespace RawSalt.Graphics.Vulkan;

public sealed class VulkanSurface : RenderSurface
{
	public VkSurfaceKHR Surface { get; }

	internal VulkanSurface(Window view, VkSurfaceKHR surface) : base(view)
	{
		Surface = surface;
	}
}