using Core.Blueprints.Editor.TestPopup.Models;
using Core.Factory;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.TestPopup
{
	/// <summary>
	/// <see cref="MvpEditor{TModel,TViewInterface,TView,TPresenter}"/> of the <see cref="IntegrityTestPopup"/>.
	/// </summary>
	public class IntegrityTestPopupEditor
		: MvpEditor<IntegrityTestPopupModel, IIntegrityTestPopupView, IntegrityTestPopupView,
			IntegrityTestPopupPresenter>
	{
		/// <inheritdoc />
		public IntegrityTestPopupEditor(IFactory factory, IntegrityTestPopupModel model, VisualElement root) : base(
			factory,
			model,
			root) { }

		/// <inheritdoc />
		protected override void OnDispose() { }
	}
}
