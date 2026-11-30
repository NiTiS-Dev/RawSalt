using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using RawSalt.Threading;

namespace RawSalt;

public partial class ApplicationV2
{
	private readonly ConcurrentQueue<Action> _post = [];
	private readonly int _mainThread = Environment.CurrentManagedThreadId;

	/// <summary>
	/// Returns whatever current thread is the main thread.
	/// </summary>
	public bool IsCurrentThreadTheMain => _mainThread == Environment.CurrentManagedThreadId;

	/// <summary>
	/// Enqueue action execution to the main application thread.
	/// </summary>
	/// <param name="action">Action to execute on main thread.</param>
	/// <param name="allowImmediate">
	/// If this method invoked from main thread and value equals <see langword="true"/>
	/// executes this <paramref name="action"/> immediately.
	/// </param>
	/// <remarks>
	/// Does not wrap execution in try catch block.
	/// </remarks>
	/// <exception cref="ObjectDisposedException">Application disposed.</exception>
	/// <exception cref="ArgumentNullException"><paramref name="action"/> is null.</exception>
	public void Post([ThreadSafety(AllowedThread.Main)] Action action, bool allowImmediate = false)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(action);
		if (allowImmediate && IsCurrentThreadTheMain)
		{
			action();
		}
		else
		{
			_post.Enqueue(action);
		}
	}

	/// <summary>
	/// Fails if invoked by other than main thread. Debug only.
	/// </summary>
	[Conditional("DEBUG")]
	public void AssertMainThread()
	{
		if (!IsCurrentThreadTheMain)
		{
			Debug.Fail("Method invoked on non-main thread, but action is supposed to be executed only on main thread!");
		}
	}

	protected void Update()
	{
		Debug.Assert(IsCurrentThreadTheMain);

		foreach (ApplicationModule module in CollectionsMarshal.AsSpan(_modules))
		{
			module.OnUpdate();
		}
	}

	protected abstract bool MainLoop();
}