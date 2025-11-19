namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Configuration for the <see cref="IContextButtonPopup"/>.
	/// </summary>
	public interface IContextButtonConfiguration : IReadOnlyPopupConfiguration
	{
		/// <summary>
		/// The buttons to display.
		/// </summary>
		ContextButton[] Buttons { get; }
	}
}
