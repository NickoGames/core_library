using Core.Blueprints.Editor.Models;
using Core.Factory;
﻿using Core.Blueprints.Editor.Models.Editor;
using Core.Dependency;
using UnityEngine.UIElements;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// The editor of the <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public class BlueprintEditor<TEditorModel>
		: MvpEditor<TEditorModel, IBlueprintEditorView, BlueprintEditorView, BlueprintEditorPresenter>
		where TEditorModel : class, IBlueprintEditorModel
	{
		public BlueprintEditor(
			IFactory factory,
			TEditorModel model,
			VisualElement root) : base(
			factory,
			model,
			root) { }

		/// <inheritdoc />
		protected override void OnDispose() { }

		/// <summary>
		/// Selects the blueprint with the given blueprint id.
		/// </summary>
		/// <param name="blueprintId"></param>
		public void SelectBlueprint(BlueprintId blueprintId)
		{
			if (blueprintId != BlueprintId.Invalid)
			{
				Model.SelectBlueprint(blueprintId);
			}
		}
	}
}
