using System;
using System.Collections.Generic;
using Core.Blueprints;
using Core.Blueprints.Editor;
using Core.Blueprints.Editor.Models;
using Core.ECS.Attributes;
using Core.ECS.States;
using Core.Events;
using Unity.Core.Editor.ClassRendering;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Model of the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public interface IEcsEditorModel
	{
		/// <summary>
		/// Will be called when a new <see cref="IEcsStateModel"/> was created.
		/// </summary>
		IEvent<IEcsStateModel> OnStateCreated { get; }

		/// <summary>
		/// Will be called when the selected <see cref="IEcsStateModel"/> changed.
		/// </summary>
		IEvent<IEcsStateModel> OnSelectedStateChanged { get; }

		/// <summary>
		/// Will be called when the editor data was reloaded.
		/// </summary>
		IEvent OnDataReloaded { get; }

		/// <summary>
		/// Will be called when <see cref="ShowHiddenFields"/> changed.
		/// </summary>
		IEvent<bool> OnShowHiddenFieldsChanged { get; }

		/// <summary>
		/// All existing <see cref="IEcsStateModel"/>s.
		/// </summary>
		IEnumerable<IEcsStateModel> EcsStates { get; }

		/// <summary>
		/// The currently selected <see cref="IEcsStateModel"/>.
		/// </summary>
		/// <remarks>
		/// Changing this will call the <see cref="OnStateCreated"/> event.
		/// </remarks>
		IEcsStateModel SelectedState { get; }

		/// <summary>
		/// The amount of <see cref="IEcsStateModel"/>.
		/// </summary>
		int EcsStateCount { get; }

		/// <summary>
		/// The model of the linked <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.
		/// </summary>
		IBlueprintCatalogModel Catalog { get; }

		/// <summary>
		/// The <see cref="RendererProvider"/> to use when building the ui. 
		/// </summary>
		public RendererProvider RendererProvider { get; }

		/// <summary>
		/// Configuration of the <see cref="EcsEditorWindow{TModel,TWindow}"/>.
		/// </summary>
		IEcsEditorSettings Settings { get; }

		/// <summary>
		/// Should fields with the <see cref="HideFieldInEditor"/> attribute be shown.
		/// </summary>
		bool ShowHiddenFields { get; set; }

		/// <summary>
		/// Creates a new <see cref="IEcsStateModel"/> with the given name.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="OnStateCreated"/> event.
		/// </remarks>
		void CreateEcsState(string name);

		/// <summary>
		/// Does an <see cref="IEcsEditorModel"/> with the name already exist?
		/// </summary>
		bool HasEcsStateWithName(string name);

		/// <summary>
		/// Tries to create an <see cref="IComponentState"/> for the given type of <see cref="IComponentDefinition"/>.
		/// </summary>
		bool TryCreateComponentStateForDefinitionType(Type definitionType, out IComponentState component);

		/// <summary>
		/// Tries to get the <see cref="Type"/> of the <see cref="IComponentState"/> implementation linked to the given <see cref="Type"/> of a <see cref="IComponentDefinition"/>.
		/// </summary>
		bool TryGetComponentStateTypeForDefinitionType(Type definitionType, out Type stateType);

		/// <summary>
		/// Reloads the whole editor data.
		/// </summary>
		void Reload();

		/// <summary>
		/// Opens the blueprint for the given id in an <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.
		/// </summary>
		/// <param name="blueprintId"></param>
		void OpenBlueprintInEditor(BlueprintId blueprintId);
	}
}
