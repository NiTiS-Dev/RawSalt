namespace RawSalt.Platforms;

/// <summary>
/// Window creation configuration.
/// </summary>
/// <remarks>
/// Some platforms may ignore several properties.
/// </remarks>
public record WindowConfiguration
{
	/// <summary>
	/// Title shown in the topbar of the application window.
	/// </summary>
	public string Title { get; set; }

	/// <summary>
	/// Initial window position within virtual space.
	/// </summary>
	/// <remarks>
	/// If <see langword="null"/> OS determine where to place the window.
	/// </remarks>
	public Vec2i? Position { get; set; }

	/// <summary>
	/// Size of the window client space. Does not include window borders or decorations.
	/// </summary>
	public Vec2i Size { get; set; }

	/// <summary>
	/// If not <see langword="null"/>, restrict minimal allowed window size.
	/// </summary>
	public Vec2i? MinimumSize { get; set; }

	/// <summary>
	/// If not <see langword="null"/>, restrict maximal allowed window size.
	/// </summary>
	public Vec2i? MaximumSize { get; set; }
}