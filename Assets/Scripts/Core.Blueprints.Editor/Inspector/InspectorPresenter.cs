using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Inspector.Component;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Models.Editor;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.Inspector
{
	/// <summary>
	/// Presenter of the <see cref="Inspector"/>.
	/// </summary>
	public class InspectorPresenter : BasePresenter<IBlueprintEditorModel, IInspectorView>, IDisposable
	{
		private readonly Dictionary<IComponentModel, ComponentPresenter>
			componentPresenterByComponent = new();

		public InspectorPresenter(
			IBlueprintEditorModel model,
			IInspectorView view) : base(model, view)
		{
			Model.OnSelectedBlueprintChanged.Register(SelectedBlueprintChanged);
			Model.OnCurrentComponentDefinitionSourceChanged.Register(ComponentDefinitionSourceChanged);
			Model.OnInspectorComponentSearchValueChanged.Register(SetComponentSearchValue);
			Model.Catalog.OnDataReloaded.Register(ReselectCurrentBlueprint);

			View.OnComponentSearchValueChanged.Register(ComponentSearchValueChanged);
			View.OnCreateComponent.Register(OpenComponentSelection);
			View.OnComponentCategoryChanged.Register(SetComponentCategory);
			View.OnCreateVariant.Register(CreateVariant);
			View.OnVariantIdChanged.Register(ChangeVariantId);
			View.OnOpenVariantSelection.Register(OpenVariantSelection);
			View.OnDisplayPreviousVariant.Register(DisplayPreviousVariant);
			View.OnDisplayNextVariant.Register(DisplayNextVariant);
			View.OnDeleteBlueprint.Register(DeleteBlueprint);
			View.OnBlueprintNameChanged.Register(SetBlueprintName);

			SetComponentCategories();

			if (Model.SelectedBlueprint != null)
			{
				SelectBlueprint(Model.SelectedBlueprint);
			}
			else
			{
				SetDisabled();
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnSelectedBlueprintChanged.Unregister(SelectedBlueprintChanged);
			Model.OnCurrentComponentDefinitionSourceChanged.Unregister(ComponentDefinitionSourceChanged);
			Model.OnInspectorComponentSearchValueChanged.Unregister(SetComponentSearchValue);
			Model.Catalog.OnDataReloaded.Unregister(ReselectCurrentBlueprint);

			View.OnComponentSearchValueChanged.Unregister(ComponentSearchValueChanged);
			View.OnCreateComponent.Unregister(OpenComponentSelection);
			View.OnComponentCategoryChanged.Unregister(SetComponentCategory);
			View.OnCreateVariant.Unregister(CreateVariant);
			View.OnVariantIdChanged.Unregister(ChangeVariantId);
			View.OnOpenVariantSelection.Unregister(OpenVariantSelection);
			View.OnDisplayPreviousVariant.Unregister(DisplayPreviousVariant);
			View.OnDisplayNextVariant.Unregister(DisplayNextVariant);
			View.OnDeleteBlueprint.Unregister(DeleteBlueprint);
			View.OnBlueprintNameChanged.Unregister(SetBlueprintName);

			Model.SelectedBlueprint?.OnVariantIdChanged.Unregister(VariantIdChanged);
			Model.SelectedBlueprint?.OnComponentCreated.Unregister(CreateComponentItem);
			Model.SelectedBlueprint?.OnComponentDeleted.Unregister(DeleteComponentItem);
			Model.SelectedBlueprint?.OnParentChanged.Unregister(ComponentParentChanged);
		}

		/// <summary>
		/// Displays the hierarchically previous variant if there is any.
		/// </summary>
		public void DisplayPreviousVariant()
		{
			// we cannot select the "previous" variant to the base blueprint!
			if (!Model.SelectedBlueprint.IsVariant)
			{
				return;
			}

			IBlueprintModel formerVariant = null;

			foreach (IBlueprintModel variant in Model.SelectedBlueprint.GetParent().Variants)
			{
				if (variant == Model.SelectedBlueprint)
				{
					if (formerVariant == null)
					{
						Model.SelectedBlueprint = Model.SelectedBlueprint.GetParent();
						return;
					}

					Model.SelectedBlueprint = formerVariant;
					return;
				}

				formerVariant = variant;
			}
		}

		/// <summary>
		/// Displays the hierarchically next variant if there is any.
		/// </summary>
		public void DisplayNextVariant()
		{
			if (!Model.SelectedBlueprint.IsVariant)
			{
				if (Model.SelectedBlueprint.VariantCount > 0)
				{
					Model.SelectedBlueprint = Model.SelectedBlueprint.Variants.First();
				}

				// the base blueprint as no variants
				return;
			}

			bool foundCurrent = false;

			foreach (IBlueprintModel variant in Model.SelectedBlueprint.GetParent().Variants)
			{
				if (foundCurrent)
				{
					Model.SelectedBlueprint = variant;
					break;
				}

				if (variant == Model.SelectedBlueprint)
				{
					foundCurrent = true;
				}
			}
		}

		private void SelectedBlueprintChanged(IBlueprintModel selectedBlueprint, IBlueprintModel previousBlueprint)
		{
			if (previousBlueprint != null)
			{
				previousBlueprint.OnVariantIdChanged.Unregister(VariantIdChanged);
				previousBlueprint.OnComponentCreated.Unregister(CreateComponentItem);
				previousBlueprint.OnComponentDeleted.Unregister(DeleteComponentItem);
				previousBlueprint.OnParentChanged.Unregister(ComponentParentChanged);
			}

			if (selectedBlueprint is null)
			{
				SetDisabled();
				return;
			}

			SelectBlueprint(selectedBlueprint);
		}

		private void SelectBlueprint(IBlueprintModel blueprint)
		{
			blueprint.OnVariantIdChanged.Register(VariantIdChanged);
			blueprint.OnComponentCreated.Register(CreateComponentItem);
			blueprint.OnComponentDeleted.Register(DeleteComponentItem);
			blueprint.OnParentChanged.Register(ComponentParentChanged);

			View.BlueprintName = blueprint.Name;
			View.Enabled = true;
			View.VariantId = blueprint.IsVariant ? blueprint.VariantId.StringValue : "Base";
			View.VariantIdEditable = blueprint.IsVariant;
			View.BlueprintNameEditable = !blueprint.IsVariant;
			View.CreateComponentsEnabled = !blueprint.IsVariant;

			View.CreateVariantEnabled = blueprint.IsVariant || blueprint.ChildCount == 0;
			View.VariantSelectionEnabled =
				blueprint.IsVariant || (blueprint.ChildCount == 0 && blueprint.VariantCount > 0);
			View.SelectPreviousVariantEnabled = blueprint.IsVariant && blueprint.ChildCount == 0;
			View.SelectNextVariantEnabled =
				(!blueprint.IsVariant && blueprint.ChildCount == 0 && blueprint.VariantCount > 0)
				|| (blueprint.IsVariant
				    && blueprint != blueprint.GetParent().Variants.Last());
			View.ComponentSearchValue = string.Empty;

			UpdateComponentList();
		}

		private void SetDisabled()
		{
			View.Enabled = false;
			View.BlueprintName = string.Empty;
			View.VariantId = string.Empty;
			View.ComponentSearchValue = string.Empty;

			ClearComponentList();
		}

		private void SetComponentSearchValue(string searchValue)
		{
			View.ComponentSearchValue = searchValue;
		}

		private void ComponentSearchValueChanged(string searchValue)
		{
			Model.InspectorComponentSearchValue = searchValue;
		}

		private void VariantIdChanged(VariantId variantId)
		{
			View.VariantId = variantId.StringValue;
		}

		private void ComponentDefinitionSourceChanged(ComponentDefinitionSource newSource)
		{
			Model.InspectorComponentSearchValue = string.Empty;
			UpdateComponentList();
		}

		private void ComponentParentChanged(IBlueprintModel component)
		{
			UpdateComponentList();
		}

		private void ReselectCurrentBlueprint()
		{
			SelectedBlueprintChanged(Model.SelectedBlueprint, null);
		}

		private void SetBlueprintName(string newName)
		{
			Model.SelectedBlueprint.Name = newName;
			View.BlueprintName = Model.SelectedBlueprint.Name;
		}

		private void SetComponentCategories()
		{
			string[] categories = new string[Model.ComponentDefinitionSources.Length];
			for (int i = 0; i < Model.ComponentDefinitionSources.Length; i++)
			{
				categories[i] = Model.ComponentDefinitionSources[i].CategoryName;
			}

			View.SetComponentCategories(categories, 0);
		}

		private void CreateVariant()
		{
			if (Model.SelectedBlueprint.IsVariant)
			{
				IBlueprintModel variant = Model.Catalog.CreateVariant(Model.SelectedBlueprint.GetParent());
				Model.SelectedBlueprint = variant;
			}
			else
			{
				IBlueprintModel variant = Model.Catalog.CreateVariant(Model.SelectedBlueprint);
				Model.SelectedBlueprint = variant;
			}
		}

		private void ChangeVariantId(string newId)
		{
			Model.SelectedBlueprint.VariantId = new VariantId(newId);
			View.VariantId = Model.SelectedBlueprint.VariantId.StringValue;
		}

		private void OpenComponentSelection()
		{
			var searchItems = new List<SearchItem>();

			Type[] types = Model.CurrentComponentDefinitionSource.GetComponentDefinitionTypes();
			foreach (Type type in types)
			{
				if (Model.SelectedBlueprint.HasComponentWithDefinitionType(type))
				{
					continue;
				}

				Type componentType = type;
				var searchItem = new SearchItem(
					ComponentModel.ExtractComponentName(type),
					() => { CreateComponent(componentType); });

				searchItems.Add(searchItem);
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Component",
					Width = 300,
					Height = 300,
					MouseAlignment = PopupMouseAlignment.BottomLeft,
					Items = searchItems.ToArray()
				});
		}

		private void SetComponentCategory(int index)
		{
			Model.CurrentComponentDefinitionSource = Model.ComponentDefinitionSources[index];
		}

		private void OpenVariantSelection()
		{
			var searchItems = new List<SearchItem>();

			var baseSearchItem = new SearchItem(
				"Base",
				Model.SelectedBlueprint.IsVariant,
				() => { Model.SelectedBlueprint = Model.SelectedBlueprint.GetParent(); });

			searchItems.Add(baseSearchItem);

			IEnumerable<IBlueprintModel> variants = Model.SelectedBlueprint.IsVariant
				                                        ? Model.SelectedBlueprint.GetParent().Variants
				                                        : Model.SelectedBlueprint.Variants;

			foreach (IBlueprintModel curVariant in variants)
			{
				IBlueprintModel variant = curVariant;
				var searchItem = new SearchItem(
					variant.VariantId.StringValue,
					curVariant != Model.SelectedBlueprint,
					() => { Model.SelectedBlueprint = variant; });

				searchItems.Add(searchItem);
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Variant",
					Width = 300,
					Height = 200,
					MouseAlignment = PopupMouseAlignment.BottomLeft,
					Items = searchItems.ToArray()
				});
		}

		private void CreateComponent(Type definitionType)
		{
			Model.SelectedBlueprint.CreateComponent(definitionType);
		}

		private void DeleteBlueprint()
		{
			Model.Catalog.DeleteBlueprint(Model.SelectedBlueprint);
		}

#region Component List
		private void UpdateComponentList()
		{
			ClearComponentList();

			foreach (IComponentModel component in Model.SelectedBlueprint.GetComponents())
			{
				if (!Model.CurrentComponentDefinitionSource.HasComponentDefinitionOfType(component.DefinitionType))
				{
					continue;
				}

				CreateComponentItem(component);
			}
		}

		private void ClearComponentList()
		{
			foreach (ComponentPresenter presenter in componentPresenterByComponent.Values)
			{
				View.DestroyComponentView(presenter.Model);
				presenter.Dispose();
			}

			componentPresenterByComponent.Clear();
		}

		private void CreateComponentItem(IComponentModel component)
		{
			IComponentTestHub testHub =
				Model.Catalog.GetBlueprintTestHub(component.Owner).GetComponentTestHub(component);
			IComponentView view = View.CreateComponentView(component);
			var itemPresenter = new ComponentPresenter(component, view, Model, testHub);

			componentPresenterByComponent.Add(component, itemPresenter);
		}

		private void DeleteComponentItem(IComponentModel component)
		{
			View.DestroyComponentView(component);
			componentPresenterByComponent.Remove(component);
		}
#endregion
	}
}
