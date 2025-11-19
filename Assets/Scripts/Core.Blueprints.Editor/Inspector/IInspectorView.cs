using Core.Blueprints.Editor.Inspector.Component;
using Core.Blueprints.Editor.Models;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Inspector
{
	/// <summary>
	/// View of the <see cref="Inspector"/>.
	/// </summary>
	public interface IInspectorView
	{
		/// <summary>
		/// Will be called when the search value for components changed.
		/// </summary>
		IEvent<string> OnComponentSearchValueChanged { get; }

		/// <summary>
		/// Will be called when the create component button was clicked.
		/// </summary>
		IEvent OnCreateComponent { get; }

		/// <summary>
		/// Will be called when the selected component category changed. <br/>
		/// The integer parameter is the index of the selected category.
		/// </summary>
		IEvent<int> OnComponentCategoryChanged { get; }

		/// <summary>
		/// Will be called when the name field of the blueprint was edited.
		/// </summary>
		IEvent<string> OnBlueprintNameChanged { get; }
		/// <summary>
		/// Will be called when delete blueprint button was clicked.
		/// </summary>
		IEvent OnDeleteBlueprint { get; }

		/// <summary>
		/// Will be called when the create variant button was clicked.
		/// </summary>
		IEvent OnCreateVariant { get; }

		/// <summary>
		/// Will be called when the name field of the blueprint was edited.
		/// </summary>
		IEvent<string> OnVariantIdChanged { get; }

		/// <summary>
		/// Will be called when the variant selection popup should be opened.
		/// </summary>
		IEvent OnOpenVariantSelection { get; }

		/// <summary>
		/// Will be called when the previous variant should be selected.
		/// </summary>
		IEvent OnDisplayPreviousVariant { get; }

		/// <summary>
		/// Will be called when the next variant should be selected.
		/// </summary>
		IEvent OnDisplayNextVariant { get; }

		/// <summary>
		/// The root visual element of the view.
		/// </summary>
		VisualElement Root { get; }

		/// <summary>
		/// The name of the selected blueprint.
		/// </summary>
		string BlueprintName { set; }

		/// <summary>
		/// The id of the selected variant.
		/// </summary>
		string VariantId { set; }

		/// <summary>
		/// Enables or disables all interactable elements.
		/// </summary>
		bool Enabled { set; }

		/// <summary>
		/// Can the blueprint name be edited.
		/// </summary>
		bool BlueprintNameEditable { set; }

		/// <summary>
		/// Can new components be created.
		/// </summary>
		bool CreateComponentsEnabled { set; }

		/// <summary>
		/// Edit the selected variant's id enabled.
		/// </summary>
		bool VariantIdEditable { set; }

		/// <summary>
		/// Can other variants be selected?
		/// </summary>
		bool VariantSelectionEnabled { set; }

		/// <summary>
		/// Can the hierarchically previous variant be selected.
		/// </summary>
		bool SelectPreviousVariantEnabled { set; }

		/// <summary>
		/// Can the hierarchically next variant be selected.
		/// </summary>
		bool SelectNextVariantEnabled { set; }

		/// <summary>
		/// Can new variants be created?
		/// </summary>
		bool CreateVariantEnabled { set; }

		/// <summary>
		/// Sets the value of the component search field.
		/// </summary>
		/// <remarks>
		/// This will not invoke the <see cref="OnComponentSearchValueChanged"/> event.
		/// </remarks>
		string ComponentSearchValue { get; set; }

		/// <summary>
		/// Creates a new view for a component in the component list for the given component.
		/// </summary>
		/// <returns>The created view.</returns>
		IComponentView CreateComponentView(IComponentModel component);

		/// <summary>
		/// Destroys the component view associated with the given component. 
		/// </summary>
		void DestroyComponentView(IComponentModel component);

		/// <summary>
		/// Sets the different categories of components to be selected by the user.<br/>
		/// </summary>
		/// <remarks>
		/// Check out <see cref="ComponentDefinitionSource"/> for further information.
		/// </remarks>
		void SetComponentCategories(string[] categories, int selectedIndex);
	}
}
