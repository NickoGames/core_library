using UnityEditor;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// How a <see cref="IEditorPopup"/> is displayed as <see cref="EditorWindow"/>.
	/// </summary>
	public enum PopupMode
	{
		/// <summary>
		/// No seams around the window.
		/// </summary>
		Seamless = 0,

		/// <summary>
		/// Like a normal editor window.
		/// </summary>
		Windowed = 1,

		/// <summary>
		/// Overlay to all other editor windows. Needs to be closed in order to continue workings.
		/// </summary>
		Modal = 2,
	}
}
