using RawSalt.Threading;

namespace RawSalt.Platforms;

[ThreadSafety(AllowedThread.Main)]
public abstract class Platform : ApplicationModule
{
	public virtual WellKnownPlatformApi Api => WellKnownPlatformApi.Unknown;

	/// <summary>
	/// Returns primary display.
	/// </summary>
	/// <returns>Primary display instance.</returns>
	public virtual Display GetPrimaryDisplay()
	{
		return GetDisplays()[0];
	}

	/// <summary>
	/// Returns available display list.
	/// </summary>
	/// <returns>Display read-only list.</returns>
	public abstract IReadOnlyList<Display> GetDisplays();

	/// <summary>
	/// Request window creation.
	/// </summary>
	/// <param name="configuration">Window creation configuration.</param>
	/// <returns>New created window.</returns>
	/// <remarks>On some platforms, newly created window may be hidden. Use <see cref="Window.Show()"/> to show them explicitly.</remarks>
	/// <exception cref="Exception">Failed to create window.</exception>
	public abstract Window CreateWindow(in WindowConfiguration configuration);

	/// <summary>
	/// Try to create a window with error message.
	/// </summary>
	/// <param name="message">Error message.</param>
	/// <returns><see langword="true"/> if succeed to create an error window; otherwise <see langword="false"/>.</returns>
	public virtual bool TryCreateErrorMessage(string message) => false;
}