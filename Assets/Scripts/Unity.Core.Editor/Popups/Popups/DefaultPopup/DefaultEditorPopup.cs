using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IDefaultPopup"/>
	internal class DefaultEditorPopup : BaseEditorPopup<IDefaultPopupConfiguration>, IDefaultPopup
	{
		/// <inheritdoc />
		protected override void OnGUICreated()
		{
			rootVisualElement.style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);
		}
	}
}
