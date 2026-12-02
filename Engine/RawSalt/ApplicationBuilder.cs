using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using RawSalt.Graphics;
using RawSalt.Platforms;

namespace RawSalt;

/// <summary>
/// Application builder, use this object to configure building application and alter its configuration.
/// </summary>
public sealed class ApplicationBuilder
{
	private readonly ServiceCollection _serviceCollection = new();

	// Use Application.CreateBuilder instead
	internal ApplicationBuilder()
	{ }

	/// <summary>
	/// Configure application.
	/// </summary>
	/// <param name="configuration">Application configuration delegate.</param>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder Configure(Action<ApplicationConfiguration> configuration)
	{
		_serviceCollection.Configure(configuration);
		return this;
	}

	/// <summary>
	/// Configure main application window.
	/// </summary>
	/// <param name="configuration">Window configuration delegate.</param>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder ConfigureMainWindow(Action<WindowConfiguration> configuration)
	{
		_serviceCollection.Configure(configuration);
		return this;
	}

	/// <summary>
	/// Add platform to application candidates.
	/// </summary>
	/// <param name="platform">Platform candidate.</param>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddPlatformCandidate(Platform platform)
	{
		_serviceCollection.AddSingleton(platform);
		return this;
	}

	/// <summary>
	/// Add platform to application candidates.
	/// </summary>
	/// <typeparam name="TargetPlatform">Candidate platform type.</typeparam>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddPlatformCandidate<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TargetPlatform>()
		where TargetPlatform : Platform
	{
		_serviceCollection.AddSingleton<Platform, TargetPlatform>();
		return this;
	}

	/// <summary>
	/// Add backend to application candidates.
	/// </summary>
	/// <param name="backend">Backend candidate.</param>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddBackendCandidate(GraphicsBackend backend)
	{
		_serviceCollection.AddSingleton(backend);
		return this;
	}

	/// <summary>
	/// Add backend to application candidates.
	/// </summary>
	/// <typeparam name="TargetBackend">Candidate platform type.</typeparam>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddBackendCandidate<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TargetBackend>()
		where TargetBackend : GraphicsBackend
	{
		_serviceCollection.AddSingleton<GraphicsBackend, TargetBackend>();
		return this;
	}

	/// <summary>
	/// Adds application module at application startup.
	/// </summary>
	/// <param name="module">Module instance.</param>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddModule(ApplicationModule module)
	{
		_serviceCollection.AddSingleton(module);
		return this;
	}

	/// <summary>
	/// Adds application module at application startup.
	/// </summary>
	/// <typeparam name="TargetModule">Module type.</typeparam>
	/// <returns>Builder instance.</returns>
	public ApplicationBuilder AddModule<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TargetModule>()
		where TargetModule : ApplicationModule
	{
		_serviceCollection.AddSingleton<ApplicationModule, TargetModule>();
		return this;
	}

	private static GraphicsBackend SelectBestGraphicsBackend(params IList<GraphicsBackend> backends)
	{
		// TODO: Allow user to provide custom IBackendCandidateResolver
		// Provide internal DefaultBackendCandidateResolver
		// Same for platforms
		if (backends.Count == 0)
		{
			throw new ArgumentException("No graphics backend candidates provided.", nameof(backends));
		}

		return backends[0];
	}

	private static Platform SelectBestPlatform(params IList<Platform> platforms)
	{
		switch (platforms.Count)
		{
			case 0:
				throw new ArgumentException("No platform candidates provided.", nameof(platforms));
			case 1:
				return platforms[0];
		}

		// Prefer wayland over Xlib
		Platform? best;
		if (OperatingSystem.IsLinux() &&
		    (best = platforms.FirstOrDefault(t => t.Api == WellKnownPlatformApi.Wayland)) != null)
		{
			return best;
		}

		return platforms[0];
	}

	/// <summary>
	/// Builds application.
	/// </summary>
	/// <returns>New application instance.</returns>
	public Application Build()
	{
		var provider = _serviceCollection.BuildServiceProvider();

		var config = provider.GetConfig<ApplicationConfiguration>();

		Application app;
		if (config.UseGraphics)
		{
			Platform platform = SelectBestPlatform([..provider.GetServices<Platform>()]);
			GraphicsBackend backend = SelectBestGraphicsBackend([..provider.GetServices<GraphicsBackend>()]);

			app = new GraphicsApplication(provider, platform, backend);
			app.AttachModule(platform);
			app.AttachModule(backend);
		}
		else
		{
			app = new HeadlessApplication(provider);
		}

		foreach (ApplicationModule module in provider.GetServices<ApplicationModule>())
		{
			app.AttachModule(module);
		}

		app.DrainDispatcher();
		return app;
	}
}