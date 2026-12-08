using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using RawSalt.Graphics;
using RawSalt.Graphics.Rendering;
using RawSalt.Logging;
using RawSalt.Platforms;

namespace RawSalt;

internal sealed class GraphicsApplication : Application
{
	public override bool UseGraphics => true;

	public ServiceProvider Provider { get; }
	public override Platform Platform { get; }
	public override GraphicsBackend Backend { get; }

	private Window? _window;
	private readonly FramePacer _pacer;
	private readonly RenderThread _renderThread;

	public override Window MainWindow => _window!;

	public GraphicsApplication(ServiceProvider provider, Platform platform, GraphicsBackend backend)
	{
		Debug.Assert(platform != null);
		Debug.Assert(backend != null);

		Provider = provider;
		Platform = platform;
		Backend = backend;

		_pacer = new();
		_renderThread = new(this, _pacer);
	}

	protected override bool MainLoop()
	{
		long last = Stopwatch.GetTimestamp();

		ulong updateMs = Provider.GetConfig<ApplicationConfiguration>().UpdateThresholdMilliseconds;
		if (updateMs == ulong.MaxValue)
		{
			updateMs = DefaultUpdateMs;
		}

		try
		{
			_window = Platform.CreateWindow(Provider.GetConfig<WindowConfiguration>());
			_renderThread.Start();

			bool firstFrame = true;
			ulong updateId = 0;
			while (IsRunning)
			{
				DrainDispatcher();

				if (firstFrame && _renderThread.FirstFramePresented)
				{
					_window.Show();
					firstFrame = false;
				}

				// At least update @10Hz
				RenderSnapshot? snapshot = _pacer.AcquireForUpdate(TimeSpan.FromMilliseconds(unchecked((long)updateMs)));

				long now = Stopwatch.GetTimestamp();
				float deltaTime = (now - last) / (float)Stopwatch.Frequency;
				Update(updateId, deltaTime);
				// TODO: Move to the Window or Platform?
				//Keyboard.Update(updateId, deltaTime);
				//Mouse.Update(updateId, deltaTime);
				updateId++;

				last = now;

				if (snapshot != null)
				{
					snapshot.Size = _window.SurfaceSize;
					//snapshot.Camera = cameraData;
					_pacer.Submit(snapshot);
				}
			}

			DrainDispatcher();
		}
		catch (Exception exception)
		{
			Platform.TryCreateErrorMessage(exception.Message);
			Log.Error(exception, "Exception was caught during application loop.");
		}
		finally
		{
			_window?.Dispose();
			_window = null;
		}

		return true;
	}

	protected override void Dispose(bool disposing)
	{
		Exception? exception = null;
		if (disposing)
		{
			try
			{
				_renderThread.Stop();
			}
			catch (Exception ex)
			{
				exception = ex;
			}

			_window?.Dispose();
		}

		Provider.Dispose();
		base.Dispose(disposing);

		if (exception != null)
		{
			// Rethrow exception after everything is disposed
			throw exception;
		}
	}
}