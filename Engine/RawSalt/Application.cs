using System.Diagnostics.CodeAnalysis;
using RawSalt.Graphics;
using RawSalt.Platforms;

namespace RawSalt;

public closed partial class Application : Disposable
{
	/// <summary>
	/// Returns <see langword="true"/> if application use graphics.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Platform), nameof(Backend), nameof(MainWindow))]
	public abstract bool UseGraphics { get; }

	/// <summary>
	/// Platform this application uses for windowing.
	/// </summary>
	public abstract Platform? Platform { get; }

	public virtual Window? MainWindow => null;

	/// <summary>
	/// Backend this application uses to draw and present.
	/// </summary>
	public abstract GraphicsBackend? Backend { get; }

	private bool _isRunning = false; // Prevent running application several times
	/// <summary>
	/// Startup application lifecycle.
	/// </summary>
	/// <exception cref="InvalidOperationException">Application already running.</exception>
	public void Run()
	{
		AssertMainThread();

		ThrowIfDisposed();
		if (Interlocked.Exchange(ref _isRunning, true) != false)
		{
			throw new InvalidOperationException("Application already running.");
		}

		string? previousName = Thread.CurrentThread.Name;
		Thread.CurrentThread.Name = "RawSalt/MainThread";

		try
		{
			MainLoop();
		}
		finally
		{
			Thread.CurrentThread.Name = previousName;
			_isRunning = false;
		}
	}

	/// <inheritdoc/>
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			foreach (ApplicationModule module in _modules)
			{
				DetachModule(module);
			}
		}
	}

	/// <summary>
	/// Creates application builder
	/// </summary>
	/// <returns>Application builder instance.</returns>
	public static ApplicationBuilder CreateBuilder()
	{
		return new ApplicationBuilder();
	}
}