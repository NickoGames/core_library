using Core.ECS.Editor.Models;
using Core.Factory;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Core.ECS.Editor
{
	/// <summary>
	/// The editor of the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public class EcsEditor
		: MvpEditor<IEcsEditorModel, IEcsEditorView, EcsEditorView, EcsEditorPresenter>
	{
		public EcsEditor(
			IFactory factory,
			IEcsEditorModel model,
			VisualElement root) : base(
			factory,
			model,
			root) { }

		/// <inheritdoc />
		protected override void OnDispose() { }
	}
}
