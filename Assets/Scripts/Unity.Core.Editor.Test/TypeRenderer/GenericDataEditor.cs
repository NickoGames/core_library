using Core.Factory;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Test.TypeRenderer
{
	public class GenericDataEditor
		: MvpEditor<GenericDataEditorModel, IGenericDataEditorView, GenericDataEditorView, GenericDataEditorPresenter>
	{
		public GenericDataEditor(IFactory factory, GenericDataEditorModel model, VisualElement root) : base(
			factory,
			model,
			root) { }

		/// <inheritdoc />
		protected override void OnDispose() { }
	}
}
