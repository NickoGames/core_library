using UnityEditor;
using UnityEngine;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Provides read-only access to the <see cref="IPopupConfiguration"/>.
	/// </summary>
	public interface IReadOnlyPopupConfiguration
	{
		/// <summary>
		/// The <see cref="AutoClose"/> rule for the popup.
		/// </summary>
		public AutoClose AutoClose { get; }

		/// <summary>
		/// Title of the <see cref="EditorWindow"/>.
		/// </summary>
		/// <remarks>
		/// The title is not visible if the <see cref="Mode"/> is set to <see cref="PopupMode.Seamless"/>
		/// </remarks>
		public string WindowTitle { get; }

		/// <summary>
		/// The position of the window on the screen.
		/// </summary>
		/// <remarks>
		/// The position overwritten if the <see cref="MouseAlignment"/> is not <see cref="PopupMouseAlignment.None"/>.
		/// </remarks>
		Vector2 Position { get; }

		/// <summary>
		/// Width of the popup.
		/// </summary>
		float Width { get; }

		/// <summary>
		/// Height of the popup.
		/// </summary>
		float Height { get; }

		/// <summary>
		/// Alignment of the popup.
		/// </summary>
		PopupMouseAlignment MouseAlignment { get; }

		/// <summary>
		/// <see cref="PopupMode"/> of the popup.
		/// </summary>
		PopupMode Mode { get; }
	}

	public enum AutoClose
	{
		/// <summary>
		/// The popup does not automatically close.
		/// </summary>
		Disabled = 0,

		/// <summary>
		/// The popup closes itself as soon as another window is focused.
		/// </summary>
		OnFocusLost = 1,

		/// <summary>
		/// The popup closes itself as soon as another window is focused.<br/>
		/// Except for if another <see cref="IEditorPopup"/> was focused.<br/>
		/// In that case, the popup will stay open and automatically re-focus itself as soon as the other popup as been closed.
		/// </summary>
		NonePopupFocused = 2,
	}
}
