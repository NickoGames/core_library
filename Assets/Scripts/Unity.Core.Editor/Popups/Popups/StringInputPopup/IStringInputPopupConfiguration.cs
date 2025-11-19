using System;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Configuration for the <see cref="IStringInputPopup"/>.
	/// </summary>
	public interface IStringInputPopupConfiguration : IReadOnlyPopupConfiguration
	{
		/// <summary>
		/// Caption to display over the input field.
		/// </summary>
		string Caption { get; }

		/// <summary>
		/// Initial value of the input field.
		/// </summary>
		string InitialValue { get; }

		/// <summary>
		/// Validator to use to validate the input.
		/// </summary>
		/// <remarks>
		/// The input can only be confirmed if the validator returns true.
		/// </remarks>
		Func<string, bool> InputValidator { get; }
	}
}
