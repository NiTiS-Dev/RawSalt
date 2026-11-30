#pragma warning disable RAWSALT_APP_V2
using RawSalt;
using RawSalt.Graphics.Vulkan;
using RawSalt.Platforms.Win32;

using var app = ApplicationV2.CreateBuilder()
	.AddWin32Platform()
	.AddVulkanBackend()
	.Build();

app.Run();

#pragma warning restore RAWSALT_APP_V2