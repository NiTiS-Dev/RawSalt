namespace RawSalt;

/// <summary>
/// Represents an optional bool as a single byte.
/// </summary>
public enum ThreeState : byte
{
	/// <summary>
	/// Undetermined state.
	/// </summary>
	Unknown = 0,
	/// <summary>
	/// <see langword="false"/> state.
	/// </summary>
	False = 1,
	/// <summary>
	/// <see langword="true"/> state.
	/// </summary>
	True = 2,
}

/// <summary>
/// Extensions for <see cref="ThreeState"/>.
/// </summary>
public static class ThreeStateExtensions
{
	extension(ThreeState threeState)
	{
		/// <summary>
		/// Returns <see langword="true"/> if state is <see cref="ThreeState.True"/>.
		/// </summary>
		public bool IsTrue => threeState == ThreeState.True;

		/// <summary>
		/// Returns <see langword="true"/> if state is <see cref="ThreeState.True"/> or <see cref="ThreeState.Unknown"/>.
		/// </summary>
		public bool IsTrueOrUnknown => threeState != ThreeState.False;

		/// <summary>
		/// Returns <see langword="true"/> if state is <see cref="ThreeState.False"/>.
		/// </summary>
		public bool IsFalse => threeState == ThreeState.False;

		/// <summary>
		/// Returns <see langword="true"/> if state is <see cref="ThreeState.False"/> or <see cref="ThreeState.Unknown"/>.
		/// </summary>
		public bool IsFalseOrUnknown => threeState != ThreeState.True;

		/// <summary>
		/// Equality check between <see cref="ThreeState"/> and <see langword="bool"/>.
		/// </summary>
		/// <param name="first">State parameter.</param>
		/// <param name="second">Boolean parameter.</param>
		/// <returns>Equality result</returns>
		public static bool operator ==(ThreeState first, bool second)
		{
			return first == (second ? ThreeState.True : ThreeState.False);
		}

		/// <summary>
		/// Inequality check between <see cref="ThreeState"/> and <see langword="bool"/>.
		/// </summary>
		/// <param name="first">State parameter.</param>
		/// <param name="second">Boolean parameter.</param>
		/// <returns>Equality result</returns>
		public static bool operator !=(ThreeState first, bool second)
		{
			return !(first == second);
		}
	}
}