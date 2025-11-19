using System;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IContextButtonConfiguration"/>>
	/// <remarks>
	/// The height will be set to fit the <see cref="Buttons"/> amount if not overriden.
	/// </remarks>
	public class ContextButtonPopupConfiguration
		: BasePopupConfiguration<IContextButtonConfiguration>, IContextButtonConfiguration
	{
		/// <inheritdoc />
		public ContextButton[] Buttons
		{
			get => buttons ??= Array.Empty<ContextButton>();
			set => buttons = value;
		}
		private ContextButton[] buttons;

		/// <inheritdoc />
		protected override float DefaultWidth => 250;

		/// <inheritdoc />
		protected override float DefaultHeight => 22f * Buttons.Length + 2;
	}
}
