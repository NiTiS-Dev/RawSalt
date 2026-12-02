using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using RawSalt.Threading;

namespace RawSalt;

/// <summary>
/// Application module.
/// </summary>
public abstract class ApplicationModule : Disposable
{
	private Application? _host = null;

	/// <summary>
	/// Returns a boolean value indicating whether this instance has been disposed or not.
	/// </summary>
	public bool IsAttached => _host != null;

	/// <summary>
	/// Application this module attached to.
	/// </summary>
	[MemberNotNullWhen(true, nameof(IsAttached))]
	public Application? Host => _host;

	internal void OnAttachedCore(Application application)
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
	protected virtual void OnAttached(Application application)
	{ }

	internal void OnDetachedCore(Application application)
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
	protected virtual void OnDetached(Application application)
	{ }

	/// <summary>
	/// Invoked by application every logic update.
	/// </summary>
	/// <param name="updateId">Unique incremental update id.</param>
	/// <param name="deltaTime">Time between this and previous update.</param>
	[ThreadSafety(AllowedThread.Main)]
	protected internal virtual void OnUpdate(ulong updateId, float deltaTime)
	{ }
}