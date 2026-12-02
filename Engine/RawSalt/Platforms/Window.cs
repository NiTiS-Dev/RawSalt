using NiTiS.Mathematics;
using RawSalt.Logging;
using RawSalt.Threading;

namespace RawSalt.Platforms;

[ThreadSafety(AllowedThread.Main)]
public abstract class Window : Disposable
{
	public abstract Platform Platform { get; }

	[Obsolete]
	public abstract bool IsAlive { get; }

	/// <summary>
	/// Total size of the window including decorations like border.
	/// </summary>
	public abstract Vec2i TotalSize { get; }

	/// <summary>
	/// Size of drawable surface in pixels.
	/// </summary>
	public virtual Vec2i SurfaceSize => TotalSize;

	/// <summary>
	/// Window safe area that doesn't overlap by system UI or display cutouts.
	/// </summary>
	/// <remarks>Origin is at left-bottom corner.</remarks>
	public virtual Region2<int> SafeArea => new(Vec2i.Zero, SurfaceSize);

	[Obsolete("Use module update instead.")]
	public virtual void PumpEvents() { }

	/// <summary>
	/// Hide window.
	/// </summary>
	public abstract void Hide();

	/// <summary>
	/// Show window.
	/// </summary>
	public abstract void Show();

	/// <summary>
	/// Kill this window. Invalidates window handle.
	/// </summary>
	protected abstract void Kill();

	/// <inheritdoc/>
	protected sealed override void Dispose(bool disposing)
	{
		if (!disposing) return;

		// Even though Win32 platform allow calling Kill from any thread, all other platforms still require calling kill from main thread!
		if (Platform.Host?.IsCurrentThreadTheMain == true)
		{
			Kill();
			return;
		}

		if (Platform.Host != null)
		{
			Log.Error("Window.Dispose called from different thread!!!");
		}
	}
}