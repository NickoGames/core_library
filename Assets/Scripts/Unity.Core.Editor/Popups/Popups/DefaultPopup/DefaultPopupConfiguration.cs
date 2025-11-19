namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IDefaultPopupConfiguration"/>>
	public class DefaultPopupConfiguration
		: BasePopupConfiguration<IDefaultPopupConfiguration>, IDefaultPopupConfiguration
	{
		/// <inheritdoc />
		protected override float DefaultWidth => 200;

		/// <inheritdoc />
		protected override float DefaultHeight => 200;
	}
}
