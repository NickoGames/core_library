namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Alignment of the <see cref="IEditorPopup"/> in relation to the mouse.
	/// </summary>
	public enum PopupMouseAlignment
	{
		/// <summary>
		/// No alignment to the mouse.
		/// </summary>
		None = 0,

		Center = 1,
		Left = 2,
		Right = 3,
		Top = 4,
		Bottom = 5,
		TopLeft = 6,
		BottomLeft = 7,
		TopRight = 8,
		BottomRight = 9
	}
}
