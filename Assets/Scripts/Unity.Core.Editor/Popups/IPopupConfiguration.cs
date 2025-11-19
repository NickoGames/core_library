using UnityEngine;

namespace Unity.Core.Editor.Popups
{
	internal interface IPopupConfiguration
	{
		/// <summary>
		/// The <see cref="AutoClose"/> rule for the popup.
		/// </summary>
		public AutoClose AutoClose { set; }

		/// <summary>
		/// Title of the <see cref="EditorWindow"/>.
		/// </summary>
		/// <remarks>
		/// The title is not visible if the <see cref="Mode"/> is set to <see cref="PopupMode.Seamless"/>
		/// </remarks>
		public string WindowTitle { set; }

		/// <summary>
		/// The position of the window on the screen.
		/// </summary>
		/// <remarks>
		/// The position overwritten if the <see cref="MouseAlignment"/> is not <see cref="PopupMouseAlignment.None"/>.
		/// </remarks>
		Vector2 Position { set; }

		/// <summary>
		/// Width of the popup.
		/// </summary>
		float Width { set; }

		/// <summary>
		/// Height of the popup.
		/// </summary>
		float Height { set; }

		/// <summary>
		/// Alignment of the popup.
		/// </summary>
		PopupMouseAlignment MouseAlignment { set; }

		/// <summary>
		/// <see cref="PopupMode"/> of the popup.
		/// </summary>
		PopupMode Mode { set; }
	}
}
