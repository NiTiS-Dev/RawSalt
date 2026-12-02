using Microsoft.Extensions.DependencyInjection;
using RawSalt.Graphics;
using RawSalt.Platforms;

namespace RawSalt;

internal sealed class HeadlessApplication : Application
{
	public ServiceProvider Provider { get; }
	public override bool UseGraphics => false;
	public override Platform? Platform => null;
	public override GraphicsBackend? Backend => null;

	public HeadlessApplication(ServiceProvider provider)
	{
		Provider = provider;
	}

	protected override bool MainLoop()
	{
		throw new NotImplementedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing) return;

		Provider.Dispose();
	}
}