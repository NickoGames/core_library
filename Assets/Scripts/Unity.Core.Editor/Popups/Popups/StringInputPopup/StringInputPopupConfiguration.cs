using System;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IStringInputPopupConfiguration"/>>
	public class StringInputPopupConfiguration
		: BasePopupConfiguration<IStringInputPopupConfiguration>, IStringInputPopupConfiguration
	{
		/// <inheritdoc />
		public string Caption
		{
			get => caption ??= "Enter Value";
			set => caption = value;
		}
		private string caption;

		/// <inheritdoc />
		public string InitialValue
		{
			get => initialValue ??= string.Empty;
			set => initialValue = value;
		}
		private string initialValue;

		/// <inheritdoc />
		public Func<string, bool> InputValidator
		{
			get => inputValidator ??= null;
			set => inputValidator = value;
		}
		private Func<string, bool> inputValidator;

		/// <inheritdoc />
		protected override float DefaultWidth => 300;

		/// <inheritdoc />
		protected override float DefaultHeight => 75;
	}
}
