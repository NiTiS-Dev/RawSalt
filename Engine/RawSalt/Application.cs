using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using RawSalt.Graphics;
using RawSalt.Logging;
using RawSalt.Platforms;
using RawSalt.Threading;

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
	protected bool IsRunning => _isRunning;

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

			foreach (ApplicationModule module in _modules)
			{
				module.OnClosed();
			}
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

		DrainDispatcher();
		_mainThread = 0;
	}

	/// <summary>
	/// Send close request to application.
	/// </summary>
	/// <param name="forced">Cannot be canceled if value is <see langword="true"/>.</param>
	[ThreadSafety(AllowedThread.Main)]
	public void CloseRequest(bool forced = false)
	{
		ThrowIfDisposed();
		ThrowIfWrongThread();

		if (forced)
		{
			_isRunning = false;
			return;
		}

		Span<ApplicationModule> modules = CollectionsMarshal.AsSpan(_modules);
		bool cancelled = false;
		foreach (ApplicationModule module in modules)
		{
			cancelled |= module.OnCloseRequest();
		}

		_isRunning = cancelled;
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