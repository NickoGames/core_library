using System;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="ISearchPopupConfiguration"/>>
	public class SearchPopupConfiguration : BasePopupConfiguration<ISearchPopupConfiguration>, ISearchPopupConfiguration
	{
		/// <inheritdoc />
		public string Caption
		{
			get => caption ??= "Search";
			set => caption = value;
		}
		private string caption;

		/// <inheritdoc />
		public SearchItem[] Items
		{
			get => items ??= Array.Empty<SearchItem>();
			set => items = value;
		}
		private SearchItem[] items;

		/// <inheritdoc />
		protected override float DefaultWidth => 200;

		/// <inheritdoc />
		protected override float DefaultHeight => 200;
	}
}
