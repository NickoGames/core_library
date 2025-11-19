namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Configuration for the <see cref="ISearchPopup"/>.
	/// </summary>
	public interface ISearchPopupConfiguration : IReadOnlyPopupConfiguration
	{
		/// <summary>
		/// Caption to describe what should be searched.
		/// </summary>
		string Caption { get; }

		/// <summary>
		/// The available items to select.
		/// </summary>
		SearchItem[] Items { get; }
	}
}
