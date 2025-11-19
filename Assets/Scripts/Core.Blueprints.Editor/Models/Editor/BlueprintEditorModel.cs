using System;
using System.Collections.Generic;
using System.Linq;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <inheritdoc cref="IBlueprintEditorModel"/>
	public class BlueprintEditorModel
		: IBlueprintEditorModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IBlueprintModel, IBlueprintModel> OnSelectedBlueprintChanged => onSelectedBlueprintChanged;
		private readonly MultiRegisterEvent<IBlueprintModel, IBlueprintModel> onSelectedBlueprintChanged = new();

		/// <inheritdoc />
		public IEvent<ComponentDefinitionSource> OnCurrentComponentDefinitionSourceChanged =>
			onComponentDefinitionSourceChanged;
		private readonly MultiRegisterEvent<ComponentDefinitionSource> onComponentDefinitionSourceChanged = new();

		/// <inheritdoc />
		public IEvent<string> OnHierarchyBlueprintSearchValueChanged => onHierarchyBlueprintSearchValueChanged;
		private readonly MultiRegisterEvent<string> onHierarchyBlueprintSearchValueChanged = new();

		/// <inheritdoc />
		public IEvent<string> OnInspectorComponentSearchValueChanged => onInspectorComponentSearchValueChanged;
		private readonly MultiRegisterEvent<string> onInspectorComponentSearchValueChanged = new();

		/// <inheritdoc />
		public IBlueprintModel SelectedBlueprint
		{
			get
			{
				if (Catalog.TryGetBlueprint(selectedBlueprintId, out IBlueprintModel selectedBlueprint))
				{
					return selectedBlueprint;
				}

				return null;
			}
			set
			{
				IBlueprintModel preciousSelected = SelectedBlueprint;
				if (value is null)
				{
					selectedBlueprintId = BlueprintId.Invalid;
				}
				else
				{
					selectedBlueprintId = value.Id;
				}

				onSelectedBlueprintChanged.Invoke(SelectedBlueprint, preciousSelected);
			}
		}

		/// <inheritdoc />
		public ComponentDefinitionSource[] ComponentDefinitionSources { get; }

		/// <inheritdoc />
		public ComponentDefinitionSource CurrentComponentDefinitionSource
		{
			get => selectedComponentDefinitionSource;
			set
			{
				selectedComponentDefinitionSource = value;
				onComponentDefinitionSourceChanged.Invoke(selectedComponentDefinitionSource);
			}
		}
		private ComponentDefinitionSource selectedComponentDefinitionSource;

		/// <inheritdoc />
		public IEditorBlueprintCatalogModel Catalog { get; }

		/// <inheritdoc />
		public string HierarchyBlueprintSearchValue
		{
			get => hierarchyBlueprintSearchValue;
			set
			{
				hierarchyBlueprintSearchValue = value;
				onHierarchyBlueprintSearchValueChanged.Invoke(value);
			}
		}
		private string hierarchyBlueprintSearchValue;

		/// <inheritdoc />
		public string InspectorComponentSearchValue
		{
			get => inspectorComponentSearchValue;
			set
			{
				inspectorComponentSearchValue = value;
				onInspectorComponentSearchValueChanged.Invoke(value);
			}
		}
		private string inspectorComponentSearchValue;

		private BlueprintId selectedBlueprintId;

		public BlueprintEditorModel(IEditorBlueprintCatalogModel catalog, ComponentDefinitionSource[] componentDefinitionSources)
		{
			this.Catalog = catalog;
			ComponentDefinitionSources = componentDefinitionSources;
			Catalog.OnBlueprintDeleted.Register(BlueprintDeleted);

			selectedComponentDefinitionSource = ComponentDefinitionSources[0];
			SelectFirstBlueprint();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Catalog.OnBlueprintDeleted.Unregister(BlueprintDeleted);
		}

		/// <inheritdoc />
		public void SelectBlueprint(BlueprintId id)
		{
			if (Catalog.TryGetBlueprint(id, out IBlueprintModel blueprintToSelect))
			{
				SelectedBlueprint = blueprintToSelect;
			}
			else
			{
				SelectedBlueprint = null;
			}
		}

		/// <inheritdoc />
		public void SelectBlueprint(IBlueprintModel blueprint)
		{
			SelectedBlueprint = blueprint;
		}

		/// <inheritdoc />
		public void SetHierarchyBlueprintSearchValue(string value)
		{
			HierarchyBlueprintSearchValue = value;
		}

		/// <inheritdoc />
		public void SetInspectorComponentSearchValueValue(string value)
		{
			InspectorComponentSearchValue = value;
		}

		private void BlueprintDeleted(IBlueprintModel blueprint)
		{
			if (blueprint.Id == selectedBlueprintId)
			{
				if (blueprint.IsVariant)
				{
					if (blueprint.GetParent().VariantCount > 0)
					{
						SelectedBlueprint = blueprint.GetParent().Variants.First();
					}
					else
					{
						SelectedBlueprint = blueprint.GetParent();
					}
				}
				else
				{
					SelectedBlueprint = null;
				}
			}
		}

		private void SelectFirstBlueprint()
		{
			try
			{
				IEnumerable<IBlueprintModel> allBlueprints = Catalog.GetBlueprints();
				SelectedBlueprint = allBlueprints.First();
			}
			catch
			{
				SelectedBlueprint = null;
			}
		}
	}
}
