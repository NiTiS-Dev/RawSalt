using System.Diagnostics.CodeAnalysis;
using RawSalt.Graphics;
using RawSalt.Platforms;

namespace RawSalt;

[Experimental("RAWSALT_APP_V2")]
internal sealed class HeadlessApplication : ApplicationV2
{
	public override bool UseGraphics => false;
	public override Platform? Platform => null;
	public override GraphicsBackend? Backend => null;

	protected override bool MainLoop()
	{
		throw new NotImplementedException();
	}
}