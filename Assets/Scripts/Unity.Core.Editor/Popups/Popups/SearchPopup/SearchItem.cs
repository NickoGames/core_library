using System;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Item to display in the <see cref="ISearchPopup"/>.
	/// </summary>
	public readonly struct SearchItem
	{
		internal string Caption { get; }
		internal Action Callback { get; }
		internal bool Enabled { get; }
		internal SearchItem[] ChildItems { get; }

		public SearchItem(string caption, Action callback, params SearchItem[] childItems)
		{
			Caption = caption;
			Callback = callback;
			Enabled = true;
			ChildItems = childItems;
		}

		public SearchItem(string caption, bool enabled, Action callback, params SearchItem[] childItems)
		{
			Caption = caption;
			Callback = callback;
			Enabled = enabled;
			ChildItems = childItems;
		}
	}
}
