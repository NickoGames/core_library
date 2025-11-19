using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.IntegrityTestPopup.Models;
using Core.Events;

namespace Core.Blueprints.Editor.Models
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
		public IBlueprintCatalogModel Catalog { get; }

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

		private readonly Dictionary<BlueprintId, Dictionary<Type, bool>> componentFoldingCache = new();
		private readonly Dictionary<BlueprintId, bool> blueprintFoldingCache = new();

		private BlueprintId selectedBlueprintId;

		public BlueprintEditorModel(IBlueprintCatalogModel catalog)
		{
			Catalog = catalog;
			Catalog.OnBlueprintDeleted.Register(BlueprintDeleted);

			selectedComponentDefinitionSource = catalog.ComponentDefinitionSources[0];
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
		public bool GetBlueprintFoldingCache(IBlueprintModel blueprint)
		{
			if (blueprintFoldingCache.TryGetValue(blueprint.Id, out bool isUnfolded))
			{
				return isUnfolded;
			}

			blueprintFoldingCache.Add(
				blueprint.Id,
				true);

			return true;
		}

		/// <inheritdoc />
		public void SetBlueprintFoldingCache(IBlueprintModel blueprint, bool isUnfolded)
		{
			if (!blueprintFoldingCache.ContainsKey(blueprint.Id))
			{
				blueprintFoldingCache.Add(
					blueprint.Id,
					isUnfolded);

				return;
			}

			blueprintFoldingCache[blueprint.Id] = isUnfolded;
		}

		/// <inheritdoc />
		public bool GetComponentFoldingCache(IComponentModel component)
		{
			if (componentFoldingCache.TryGetValue(component.Owner.Id, out Dictionary<Type, bool> cache))
			{
				if (cache.TryGetValue(component.DefinitionType, out bool isUnfolded))
				{
					return isUnfolded;
				}

				cache.Add(component.DefinitionType, false);
				return false;
			}

			componentFoldingCache.Add(
				component.Owner.Id,
				new Dictionary<Type, bool>
				{
					{ component.DefinitionType, false }
				});

			return false;
		}

		/// <inheritdoc />
		public void SetComponentFoldingCache(IComponentModel component, bool isUnfolded)
		{
			if (!componentFoldingCache.ContainsKey(component.Owner.Id))
			{
				componentFoldingCache.Add(
					component.Owner.Id,
					new Dictionary<Type, bool>
					{
						{ component.DefinitionType, isUnfolded }
					});

				return;
			}

			if (!componentFoldingCache[component.Owner.Id].ContainsKey(component.DefinitionType))
			{
				componentFoldingCache[component.Owner.Id].Add(component.DefinitionType, isUnfolded);
				return;
			}

			componentFoldingCache[component.Owner.Id][component.DefinitionType] = isUnfolded;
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
					if (blueprint.Parent.VariantCount > 0)
					{
						SelectedBlueprint = blueprint.Parent.Variants.First();
					}
					else
					{
						SelectedBlueprint = blueprint.Parent;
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
