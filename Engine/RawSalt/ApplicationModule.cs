using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using RawSalt.Threading;

namespace RawSalt;

/// <summary>
/// Application module.
/// </summary>
[Experimental("RAWSALT_APP_V2")]
public abstract class ApplicationModule : Disposable
{
	private ApplicationV2? _host = null;

	/// <summary>
	/// Returns a boolean value indicating whether this instance has been disposed or not.
	/// </summary>
	public bool IsAttached => _host != null;

	/// <summary>
	/// Application this module attached to.
	/// </summary>
	[MemberNotNullWhen(true, nameof(IsAttached))]
	public ApplicationV2? Host => _host;

	internal void OnAttachedCore(ApplicationV2 application)
	{
		application.AssertMainThread();
		Debug.Assert(application != null);

		if (Interlocked.CompareExchange(ref _host, application, null) != null)
		{
			throw new InvalidOperationException("Module is already attached to some application.");
		}

		OnAttached(application);
	}

	/// <summary>
	/// Invoked by application when module is attached.
	/// </summary>
	/// <param name="application">Host application.</param>
	[ThreadSafety(AllowedThread.Main)]
	protected virtual void OnAttached(ApplicationV2 application)
	{ }

	internal void OnDetachedCore(ApplicationV2 application)
	{
		application.AssertMainThread();
		Debug.Assert(IsAttached);

		var attachedTo = Interlocked.CompareExchange(ref _host, null, application);
		Debug.Assert(attachedTo == application);

		OnDetached(application);
	}

	/// <summary>
	/// Invoked by application after module is detached.
	/// </summary>
	/// <param name="application">Host application.</param>
	[ThreadSafety(AllowedThread.Main)]
	protected virtual void OnDetached(ApplicationV2 application)
	{ }

	/// <summary>
	/// Invoked by application every logic update.
	/// </summary>
	[ThreadSafety(AllowedThread.Main)]
	protected internal virtual void OnUpdate()
	{ }
}