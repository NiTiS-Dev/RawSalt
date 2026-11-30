namespace RawSalt;

public partial class ApplicationV2
{
	// Same module can't be attached twice, can use simple list
	private readonly List<ApplicationModule> _modules = new(4);

	/// <summary>
	/// Attach module to the application.
	/// </summary>
	/// <param name="module">Module instance.</param>
	/// <exception cref="ArgumentNullException"><paramref name="module"/> is null.</exception>
	public void AttachModule(ApplicationModule module)
	{
		ArgumentNullException.ThrowIfNull(module);

		Post(() =>
		{
			_modules.Add(module);
			module.OnAttachedCore(this);
		}, allowImmediate: false);
	}

	/// <summary>
	/// Detach module from the application.
	/// </summary>
	/// <param name="module">Module instance.</param>
	/// <remarks>
	/// Does not throw, if module was not attached to this or any other application.
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="module"/> is null.</exception>
	public void DetachModule(ApplicationModule module)
	{
		ArgumentNullException.ThrowIfNull(module);

		Post(() =>
		{
			if (_modules.Remove(module))
			{
				module.OnDetachedCore(this);
			}
		}, allowImmediate: false);
	}
}