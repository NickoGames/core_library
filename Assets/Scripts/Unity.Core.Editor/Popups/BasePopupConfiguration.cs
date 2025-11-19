using UnityEngine;

namespace Unity.Core.Editor.Popups
{
	public abstract class BasePopupConfiguration<TReadOnly>
		: IPopupConfiguration, IReadOnlyPopupConfiguration
		where TReadOnly : IReadOnlyPopupConfiguration
	{
		/// <inheritdoc cref="IPopupConfiguration"/>>
		public AutoClose AutoClose
		{
			get => autoClose ?? DefaultAutoClose;
			set => autoClose = value;
		}
		private AutoClose? autoClose;
		public virtual AutoClose DefaultAutoClose { get; } = AutoClose.OnFocusLost;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public string WindowTitle
		{
			get => windowTitle ?? DefaultWindowTitle;
			set => windowTitle = value;
		}
		private string windowTitle;
		protected virtual string DefaultWindowTitle { get; } = string.Empty;

		private bool? closeOnFocusLoss;
		protected virtual bool DefaultCloseOnFocusLoss { get; } = true;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public virtual Vector2 Position
		{
			get => position ?? Vector2.zero;
			set => position = value;
		}
		private Vector2? position;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public float Width
		{
			get => width ?? DefaultWidth;
			set => width = value;
		}
		private float? width;
		protected virtual float DefaultWidth { get; } = 200;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public float Height
		{
			get => height ?? DefaultHeight;
			set => height = value;
		}
		private float? height;
		protected virtual float DefaultHeight { get; } = 200;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public PopupMouseAlignment MouseAlignment
		{
			get => alignment ?? (position == null ? PopupMouseAlignment.BottomLeft : PopupMouseAlignment.None);
			set => alignment = value;
		}
		protected PopupMouseAlignment? alignment;

		/// <inheritdoc cref="IPopupConfiguration"/>>
		public PopupMode Mode
		{
			get => mode ?? DefaultMode;
			set => mode = value;
		}
		private PopupMode? mode;
		protected virtual PopupMode DefaultMode { get; } = PopupMode.Seamless;
	}
}
