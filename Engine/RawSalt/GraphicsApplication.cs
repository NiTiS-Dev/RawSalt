using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using RawSalt.Graphics;
using RawSalt.Platforms;

namespace RawSalt;

[Experimental("RAWSALT_APP_V2")]
internal sealed class GraphicsApplication : ApplicationV2
{
	public override bool UseGraphics => true;
	public override Platform Platform { get; }
	public override GraphicsBackend Backend { get; }

	public GraphicsApplication(Platform platform, GraphicsBackend backend)
	{
		Debug.Assert(platform != null);
		Debug.Assert(backend != null);

		Platform = platform;
		Backend = backend;
	}

	protected override bool MainLoop()
	{
		throw new NotImplementedException();
	}
}