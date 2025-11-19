using Core.Events;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// Model of the <see cref="BlueprintEditor"/>.
	/// </summary>
	public interface IBlueprintEditorModel
	{
		/// <summary>
		/// Will be called when the <see cref="SelectedBlueprint"/> blueprint changed.
		/// </summary>
		IEvent<IBlueprintModel, IBlueprintModel> OnSelectedBlueprintChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="CurrentComponentDefinitionSource"/> changed.
		/// </summary>
		IEvent<ComponentDefinitionSource> OnCurrentComponentDefinitionSourceChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="HierarchyBlueprintSearchValue"/> changed.
		/// </summary>
		IEvent<string> OnHierarchyBlueprintSearchValueChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="InspectorComponentSearchValue"/> changed.
		/// </summary>
		IEvent<string> OnInspectorComponentSearchValueChanged { get; }

		/// <summary>
		/// The currently selected blueprint.
		/// </summary>
		IBlueprintModel SelectedBlueprint { get; set; }

		/// <summary>
		/// The current <see cref="ComponentDefinitionSource"/> to use.
		/// </summary>
		ComponentDefinitionSource CurrentComponentDefinitionSource { get; set; }

		/// <summary>
		/// The <see cref="IBlueprintCatalogModel"/> to use for the editor.
		/// </summary>
		IBlueprintCatalogModel Catalog { get; }

		/// <summary>
		/// The search value to use when displaying blueprints in the <see cref="Hierarchy"/>.
		/// </summary>
		/// <remarks>
		/// Setting this will invoke the <see cref="OnHierarchyBlueprintSearchValueChanged"/> event.
		/// </remarks>
		string HierarchyBlueprintSearchValue { get; set; }

		/// <summary>
		/// The search value to use when displaying components in the <see cref="Inspector"/>.
		/// </summary>
		/// <remarks>
		/// Setting this will invoke the <see cref="OnInspectorComponentSearchValueChanged"/> event.
		/// </remarks>
		string InspectorComponentSearchValue { get; set; }

		/// <summary>
		/// Selects the blueprint with the given <see cref="BlueprintId"/>.
		/// </summary>
		/// <remarks>
		/// Setting this will change the <see cref="SelectedBlueprint"/> and invoke the <see cref="OnSelectedBlueprintChanged"/> event.
		/// </remarks>
		void SelectBlueprint(BlueprintId id);

		/// <summary>
		/// Selects the given <see cref="IBlueprintEditorModel"/>.
		/// </summary>
		/// <remarks>
		/// Setting this will change the <see cref="SelectedBlueprint"/> and invoke the <see cref="OnSelectedBlueprintChanged"/> event.
		/// </remarks>
		void SelectBlueprint(IBlueprintModel blueprint);

		/// <summary>
		/// Gets the folding cache for the given <see cref="IBlueprintModel"/>.
		/// </summary>
		/// <remarks>
		/// If there is none, it will be automatically created with the default value.
		/// </remarks>
		bool GetBlueprintFoldingCache(IBlueprintModel blueprint);

		/// <summary>
		/// Sets the folding cache for the given <see cref="IBlueprintModel"/>.
		/// </summary>
		void SetBlueprintFoldingCache(IBlueprintModel blueprint, bool isUnfolded);

		/// <summary>
		/// Gets the folding cache for the given <see cref="IComponentModel"/>.
		/// </summary>
		/// <remarks>
		/// If there is none, it will be automatically created with the default value.
		/// </remarks>
		bool GetComponentFoldingCache(IComponentModel component);

		/// <summary>
		/// Sets the folding cache for the given <see cref="IComponentModel"/>.
		/// </summary>
		void SetComponentFoldingCache(IComponentModel component, bool isUnfolded);

		/// <summary>
		/// Sets the <see cref="HierarchyBlueprintSearchValue"/>.
		/// </summary>
		void SetHierarchyBlueprintSearchValue(string value);

		/// <summary>
		/// Sets the <see cref="InspectorComponentSearchValue"/>.
		/// </summary>
		void SetInspectorComponentSearchValueValue(string value);
	}
}
