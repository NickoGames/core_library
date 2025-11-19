using Core.Events;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// A popup to get a custom string input.
	/// </summary>
	public interface IStringInputPopup : IEditorPopup
	{
		/// <summary>
		/// Will be called after the input was confirmed.
		/// </summary>
		IEvent<string> OnConfirm { get; }

		/// <summary>
		/// Will be called when the input was aborted.
		/// </summary>
		IEvent OnAbort { get; }
	}
}
