using System;

namespace Unity.Core.Editor.Popups
{
	/// <summary>
	/// Button in the <see cref="IContextButtonPopup"/>.
	/// </summary>
	public readonly struct ContextButton
	{
		internal string Caption { get; }
		internal Action Callback { get; }
		internal ContextButton[] ChildButtons { get; }
		internal bool Enabled { get; }

		public ContextButton(string caption, Action callback, params ContextButton[] childButtons)
		{
			Caption = caption;
			Callback = callback;
			ChildButtons = childButtons;
			Enabled = true;
		}

		public ContextButton(string caption, bool enabled, Action callback, params ContextButton[] childButtons)
		{
			Caption = caption;
			Callback = callback;
			ChildButtons = childButtons;
			Enabled = enabled;
		}
	}
}
