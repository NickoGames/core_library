using System;
using Core.Blueprints.Editor.Models.Editor;
using Core.Dependency;
using UnityEditor;
using UnityEngine;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// The unity <see cref="EditorWindow"/> of the <see cref="BlueprintEditor{TEditorModel}"/>.
	/// </summary>
	public abstract class BlueprintEditorWindow<TEditorModel, TWindow> : BaseEditorWindow<TWindow>
		where TEditorModel : class, IBlueprintEditorModel
		where TWindow : BlueprintEditorWindow<TEditorModel, TWindow>
	{
		/// <inheritdoc />
		protected override string VisualTreeAssetPath =>
			"Assets/Scripts/Core.Blueprints.Editor/UXML/BlueprintEditor.uxml";

		private static BlueprintId selectedBlueprint;
		private BlueprintEditor<TEditorModel> editorInstance;
		private DependencyContainer dependencyContainer;

		/// <summary>
		/// Opens the editor with an selected blueprint.
		/// </summary>
		/// <remarks>
		/// The blueprint can also be a variant.
		/// </remarks>
		public static void Open(BlueprintId startBlueprint)
		{
			selectedBlueprint = startBlueprint;
			Open();
		}

		[Construct]
		private void Construct(IDependencyResolver dependencyResolver)
		{
			try
			{
				dependencyContainer = dependencyResolver.CreateChildContainer();
				dependencyContainer.Bind<BlueprintEditorView, IBlueprintEditorView>().To<BlueprintEditorView>();
				dependencyContainer.Bind<BlueprintEditorPresenter>().To<BlueprintEditorPresenter>();

				editorInstance = new BlueprintEditor<TEditorModel>(
					dependencyContainer,
					dependencyResolver.Resolve<TEditorModel>(),
					rootVisualElement);

				if (selectedBlueprint != BlueprintId.Invalid)
				{
					editorInstance.SelectBlueprint(selectedBlueprint);
					selectedBlueprint = BlueprintId.Invalid;
				}

				OnWindowOpened(editorInstance);
			}
			catch (Exception e)
			{
				Debug.LogError($"Exception occurred when trying to open the {nameof(TWindow)}.");
				Debug.LogException(e);
			}
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			OnWindowClosed(editorInstance);

			dependencyContainer.Dispose();
			editorInstance?.Dispose();
			editorInstance = null;
		}

		/// <inheritdoc />
		protected sealed override void OnRefocused()
		{
			if (selectedBlueprint != BlueprintId.Invalid)
			{
				editorInstance.SelectBlueprint(selectedBlueprint);
				selectedBlueprint = BlueprintId.Invalid;
			}
		}

		/// <summary>
		/// Will be called right before the window as opened.
		/// </summary>
		protected virtual void OnWindowOpened(BlueprintEditor<TEditorModel> window) { }

		/// <summary>
		/// Will be called right after the window was closed.
		/// </summary>
		protected virtual void OnWindowClosed(BlueprintEditor<TEditorModel> window) { }
	}
}
