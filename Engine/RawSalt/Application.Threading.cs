using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using RawSalt.Threading;

namespace RawSalt;

public partial class Application
{
	private readonly ConcurrentQueue<Action> _dispatcher = [];
	private int _mainThread = Environment.CurrentManagedThreadId;

	/// <summary>
	/// Returns whatever current thread is the main thread.
	/// </summary>
	public bool IsCurrentThreadTheMain => _mainThread == Environment.CurrentManagedThreadId;

	/// <summary>
	/// Enqueue action execution to the main application thread.
	/// </summary>
	/// <param name="action">Delegate to execute on main thread.</param>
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
		if (_mainThread == 0)
		{
			// If thread is zero, then application is disposed
			ThrowIfDisposed();
		}
		ArgumentNullException.ThrowIfNull(action);
		if (allowImmediate && IsCurrentThreadTheMain)
		{
			action();
		}
		else
		{
			_dispatcher.Enqueue(action);
		}
	}

	/// <summary>
	/// Enqueue action execution to the main application thread and receive task.
	/// </summary>
	/// <param name="function">Delegate to execute on main thread.</param>
	/// <param name="allowImmediate">
	/// If this method invoked from main thread and value equals <see langword="true"/>
	/// executes this <paramref name="function"/> immediately.
	/// </param>
	/// <exception cref="ObjectDisposedException">Application disposed.</exception>
	/// <exception cref="ArgumentNullException"><paramref name="function"/> is null.</exception>
	public Task<T> Post<T>([ThreadSafety(AllowedThread.Main)] Func<T> function, bool allowImmediate = false)
	{
		ThrowIfDisposed();
		ArgumentNullException.ThrowIfNull(function);

		if (allowImmediate && IsCurrentThreadTheMain)
		{
			return Task.FromResult(function());
		}

		// BUG: If disposed before function completion, the task will stuck
		TaskCompletionSource<T> completionSource = new();
		_dispatcher.Enqueue(() =>
		{
			try
			{
				completionSource.SetResult(function());
			}
			catch (Exception exception)
			{
				completionSource.SetException(exception);
			}
		});

		return completionSource.Task;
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

	[StackTraceHidden]
	protected void ThrowIfWrongThread()
	{
		if (!IsCurrentThreadTheMain)
		{
			throw new InvalidOperationException("Method invoked on non-main thread, but action is supposed to be executed only on main thread!");
		}
	}

	internal void DrainDispatcher()
	{
		AssertMainThread();

		while (_dispatcher.TryDequeue(out Action? action))
		{
			action();
		}
	}

	protected void Update(ulong updateId, float deltaTime)
	{
		Debug.Assert(IsCurrentThreadTheMain);

		foreach (ApplicationModule module in CollectionsMarshal.AsSpan(_modules))
		{
			module.OnUpdate(updateId, deltaTime);
		}
	}

	protected abstract bool MainLoop();
}