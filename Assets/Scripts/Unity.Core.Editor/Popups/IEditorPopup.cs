using Core.Events;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// A simple editor popup that can be created using the <see cref="EditorPopupProvider"/>.
	/// </summary>
	public interface IEditorPopup
	{
		/// <summary>
		/// Will be called when the popup was closed either by the <see cref="IEditorPopup.TryClose"/> method or by losing the focus.
		/// </summary>
		IMultiRegisterEvent OnClosed { get; }

		/// <summary>
		/// True if the popup is still open.
		/// </summary>
		bool IsOpen { get; }

		/// <summary>
		/// The root visual element of the popup.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// Tries to close the popup. 
		/// </summary>
		void TryClose();
	}
}
