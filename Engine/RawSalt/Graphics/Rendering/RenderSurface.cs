using RawSalt.Platforms;
using RawSalt.Threading;

namespace RawSalt.Graphics.Rendering;

[ThreadSafety(AllowedThread.Main | AllowedThread.Render)]
public abstract class RenderSurface : Disposable
{
	public Window Window { get; }

	protected RenderSurface(Window window)
	{
		Window = window;
	}
}