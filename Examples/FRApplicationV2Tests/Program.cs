using RawSalt;
using RawSalt.Graphics.Vulkan;
using RawSalt.Logging;
using RawSalt.Platforms.Win32;

Log.AddSink(new ConsoleSink());

using var app = Application.CreateBuilder()
	.AddWin32Platform()
	.AddVulkanBackend()
	.ConfigureMainWindow(config =>
	{
		config.MinimumSize = new(400, 220);
	})
	.Build();

app.Run();