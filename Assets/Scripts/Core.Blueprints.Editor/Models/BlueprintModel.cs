using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Inheritance;
using Core.Dirty;
using Core.Events;
using UnityEditor;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IBlueprintModel"/>
	public class BlueprintModel : DirtyableObject<BlueprintModel>, IBlueprintModel
	{
		/// <inheritdoc />
		public IEvent<string> OnNameChanged => onNameChanged;
		private readonly MultiRegisterEvent<string> onNameChanged = new();

		/// <inheritdoc />
		public IEvent<int> OnChildCountChanged => onChildCountChanged;
		private readonly MultiRegisterEvent<int> onChildCountChanged = new();

		/// <inheritdoc />
		public IEvent<int> OnVariantCountChanged => onVariantCountChanged;
		private readonly MultiRegisterEvent<int> onVariantCountChanged = new();

		/// <inheritdoc />
		public IEvent<VariantId> OnVariantIdChanged => onVariantIdChanged;
		private readonly MultiRegisterEvent<VariantId> onVariantIdChanged = new();

		/// <inheritdoc />
		public IEvent<IComponentModel> OnComponentCreated => onComponentCreated;
		private readonly MultiRegisterEvent<IComponentModel> onComponentCreated =
			new();

		/// <inheritdoc />
		public IEvent<IComponentModel> OnComponentDeleted => onComponentDeleted;
		private readonly MultiRegisterEvent<IComponentModel> onComponentDeleted =
			new();

		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnParentChanged => onParentChanged;
		private readonly MultiRegisterEvent<IBlueprintModel> onParentChanged =
			new();

		/// <inheritdoc />
		public BlueprintId Id => blueprint.definition.id;

		/// <inheritdoc />
		public BlueprintId ParentId => blueprint.definition.parentId;

		/// <inheritdoc />
		public VariantId VariantId
		{
			get => blueprint.definition.variantId;
			set
			{
				if (value == blueprint.definition.variantId)
				{
					return;
				}

				if (!IsVariant)
				{
					EditorUtility.DisplayDialog(
						"Error",
						"The blueprint is no variant.",
						"ok");

					return;
				}

				if (GetParent().HasVariantWithId(value))
				{
					EditorUtility.DisplayDialog(
						"Error",
						$"There already is a variant with id {value.StringValue}.",
						"ok");

					return;
				}

				if (blueprint.definition.variantId != value)
				{
					blueprint.definition.variantId = value;
					onVariantIdChanged.Invoke(value);

					IsDirty = true;
				}
			}
		}

		/// <inheritdoc />
		public int ComponentCount => componentsByModel.Count;

		/// <inheritdoc />
		public string Name
		{
			get => blueprint.definition.name;
			set
			{
				if (value == blueprint.definition.name)
				{
					return;
				}

				if (value.Contains("(") || value.Contains(")"))
				{
					EditorUtility.DisplayDialog(
						"Blueprint Editor",
						"The characters \"(\" and \")\" are not supported for blueprint names.",
						"Ok");

					return;
				}

				if (!IsVariant && catalog.HasBlueprintWithName(value))
				{
					EditorUtility.DisplayDialog(
						"Blueprint Editor",
						$"There is already a blueprint with name \"{value}\".",
						"Ok");

					return;
				}

				blueprint.definition.name = value;
				onNameChanged.Invoke(value);

				foreach (IBlueprintModel variant in Variants)
				{
					variant.Name = value;
				}

				IsDirty = true;
			}
		}

		/// <inheritdoc />
		public bool IsVariant => VariantId != VariantId.Invalid;

		/// <inheritdoc />
		public IEnumerable<IBlueprintModel> Children => GetChildren();
		private HashSet<IBlueprintModel> children;

		/// <inheritdoc />
		public int ChildCount => GetChildren().Count;

		/// <inheritdoc />
		public IEnumerable<IBlueprintModel> Variants => GetVariants();
		private List<IBlueprintModel> variants;

		/// <inheritdoc />
		public int VariantCount => Variants.ToArray().Length;

		private readonly InheritanceBlueprintDefinition blueprint;
		private readonly IBlueprintCatalogModel catalog;

		private readonly Dictionary<ComponentModel, IComponentDefinition> componentsByModel =
			new Dictionary<ComponentModel, IComponentDefinition>();

		public BlueprintModel(
			InheritanceBlueprintDefinition blueprint,
			IBlueprintCatalogModel catalog)
		{
			this.blueprint = blueprint;
			this.catalog = catalog;

			catalog.OnBlueprintCreated.Register(BlueprintCreated);
			catalog.OnBlueprintDeleted.Register(BlueprintDeleted);

			CreateComponentModels();
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			catalog.OnBlueprintCreated.Unregister(BlueprintCreated);
			catalog.OnBlueprintDeleted.Unregister(BlueprintDeleted);
		}

		private void CreateComponentModels()
		{
			foreach (IComponentDefinition component in blueprint.definition.components)
			{
				CreateComponentModel(component);
			}
		}

		/// <inheritdoc />
		public IBlueprintModel GetParent()
		{
			return catalog.TryGetBlueprint(blueprint.definition.parentId, out IBlueprintModel parent) ? parent : null;
		}

		/// <inheritdoc />
		public IEnumerable<IComponentModel> GetComponents()
		{
			// The order of the components in the blueprint.definition.components is important,
			// therefore we cannot jsut return componentsByModel.Keys!
			var result = new IComponentModel[blueprint.definition.components.Length];
			for (int i = 0; i < result.Length; i++)
			{
				foreach (ComponentModel component in componentsByModel.Keys)
				{
					if (componentsByModel[component] == blueprint.definition.components[i])
					{
						result[i] = component;
						break;
					}
				}
			}

			return result;
		}

		/// <inheritdoc />
		public bool TryGetComponent(Type definitionType, out IComponentModel componentModel)
		{
			foreach (ComponentModel component in componentsByModel.Keys)
			{
				if (component.DefinitionType == definitionType)
				{
					componentModel = component;
					return true;
				}
			}

			componentModel = null;
			return false;
		}

		/// <inheritdoc />
		public bool HasComponentWithDefinitionType(Type definitionType)
		{
			foreach (IComponentDefinition componentDefinition in componentsByModel.Values)
			{
				if (componentDefinition.GetType() == definitionType)
				{
					return true;
				}
			}

			return false;
		}

		/// <inheritdoc />
		public void CreateComponent(Type definitionType)
		{
			CreateOrMoveComponent(definitionType, blueprint.definition.components.Length);
		}

		/// <inheritdoc />
		public void CreateOrMoveComponent(Type definitionType, int index)
		{
			if (HasComponentWithDefinitionType(definitionType))
			{
				return;
			}

			List<IComponentDefinition> componentList = blueprint.definition.components.ToList();

			if (!TryMoveComponentToIndex(definitionType, index, componentList))
			{
				var component = (IComponentDefinition)Activator.CreateInstance(definitionType);

				ComponentModel componentModel = CreateComponentModel(component);

				if (index >= componentList.Count)
				{
					componentList.Add(component);
				}
				else
				{
					componentList.Insert(index, component);
				}

				onComponentCreated.Invoke(componentModel);
			}

			blueprint.definition.components = componentList.ToArray();

			foreach (IBlueprintModel childBlueprint in Children)
			{
				childBlueprint.CreateOrMoveComponent(definitionType, index);
			}

			foreach (IBlueprintModel variant in Variants)
			{
				variant.CreateOrMoveComponent(definitionType, index);
			}

			IsDirty = true;
		}

		private bool TryMoveComponentToIndex(Type definitionType, int index, List<IComponentDefinition> componentList)
		{
			for (int i = 0; i < componentList.Count; i++)
			{
				if (componentList[i].GetType() == definitionType)
				{
					IComponentDefinition existingComponent = componentList[i];
					componentList.RemoveAt(i);
					componentList.Insert(index, existingComponent);

					return true;
				}
			}

			return false;
		}

		/// <inheritdoc />
		public void DeleteComponent(IComponentModel component)
		{
			var newComponentArray =
				new IComponentDefinition[blueprint.definition.components.Length - 1];

			int index = 0;
			foreach (IComponentDefinition curComponent in blueprint.definition.components)
			{
				if (curComponent.GetType() == component.DefinitionType)
				{
					continue;
				}

				newComponentArray[index] = curComponent;
				index++;
			}

			// TODO how to avoid the cast here?
			componentsByModel.Remove((ComponentModel)component);
			RemoveDirtyChild((ComponentModel)component);

			blueprint.definition.components = newComponentArray;

			foreach (IBlueprintModel childBlueprint in Children)
			{
				childBlueprint.DeleteComponent(component.DefinitionType);
			}

			foreach (IBlueprintModel variant in Variants)
			{
				variant.DeleteComponent(component.DefinitionType);
			}

			onComponentDeleted.Invoke(component);
			IsDirty = true;
		}

		/// <inheritdoc />
		public void DeleteComponent(Type definitionType)
		{
			ComponentModel componentModel = null;
			foreach (ComponentModel component in componentsByModel.Keys)
			{
				if (component.DefinitionType == definitionType)
				{
					componentModel = component;
					break;
				}
			}

			if (componentModel != null)
			{
				DeleteComponent(componentModel);
				return;
			}

			throw new ArgumentException(
				$"The blueprint {Name} has no component with definition of type {definitionType.Name}.");
		}

		/// <inheritdoc />
		public void SetParent(IBlueprintModel parent)
		{
			if (parent == GetParent() || parent == this)
			{
				return;
			}

			if (parent == null)
			{
				blueprint.definition.parentId = BlueprintId.Invalid;
				onParentChanged.Invoke(this);

				IsDirty = true;
				return;
			}

			if (parent.IsChildOf(this))
			{
				EditorUtility.DisplayDialog(
					"Error",
					"Cannot set parent to child of the blueprint itself.",
					"ok");

				return;
			}

			if (parent.VariantCount > 0)
			{
				EditorUtility.DisplayDialog(
					"Error",
					"You cannot parent a blueprint to another blueprint with variants.",
					"ok");

				return;
			}

			RemoveInheritedComponents();
			AddComponentsFromParent(parent);

			onParentChanged.Invoke(this);

			IsDirty = true;
		}

		/// <inheritdoc />
		public bool IsChildOf(IBlueprintModel parent)
		{
			IBlueprintModel currentParent = GetParent();

			while (currentParent != null)
			{
				if (currentParent == parent)
				{
					return true;
				}

				currentParent = currentParent.GetParent();
			}

			return false;
		}

		/// <inheritdoc />
		public bool HasVariantWithId(VariantId variantId)
		{
			foreach (IBlueprintModel variant in Variants)
			{
				if (variant.VariantId == variantId)
				{
					return true;
				}
			}

			return false;
		}

		private ComponentModel CreateComponentModel(IComponentDefinition component)
		{
			var componentModel =
				new ComponentModel(component, blueprint.setFields, this);

			componentsByModel.Add(componentModel, component);
			AddDirtyChild(componentModel);

			return componentModel;
		}

		private HashSet<IBlueprintModel> GetChildren()
		{
			if (children is null)
			{
				children = new HashSet<IBlueprintModel>();

				foreach (IBlueprintModel currentBlueprint in catalog.GetBlueprints())
				{
					if (currentBlueprint.GetParent() == this
					    && !currentBlueprint.IsVariant)
					{
						children.Add(currentBlueprint);
					}
				}
			}

			return children;
		}

		private List<IBlueprintModel> GetVariants()
		{
			if (variants is null)
			{
				variants = new List<IBlueprintModel>();

				foreach (IBlueprintModel currentBlueprint in catalog.GetBlueprints(BlueprintSearchFilter.Variants))
				{
					if (currentBlueprint.GetParent() == this)
					{
						variants.Add(currentBlueprint);
					}
				}

				SortVariants();
			}

			return variants;
		}

		private void SortVariants()
		{
			variants.Sort(
				(variantA, variantB) =>
				{
					string variantAName = variantA.VariantId.StringValue;
					string variantBName = variantB.VariantId.StringValue;

					if (int.TryParse(variantAName, out int xInt) && int.TryParse(variantBName, out int yInt))
					{
						return xInt >= yInt ? 1 : -1;
					}

					return string.Compare(variantAName, variantBName);
				});
		}

		private void BlueprintCreated(IBlueprintModel blueprint)
		{
			if (blueprint.GetParent() != this)
			{
				return;
			}

			if (blueprint.IsVariant)
			{
				variants.Add(blueprint);
				SortVariants();

				onVariantCountChanged.Invoke(variants.Count);
			}
			else
			{
				children.Add(blueprint);
				onChildCountChanged.Invoke(children.Count);
			}
		}

		private void BlueprintDeleted(IBlueprintModel blueprint)
		{
			if (blueprint.GetParent() != this)
			{
				return;
			}

			if (blueprint.IsVariant)
			{
				variants.Remove(blueprint);
				onVariantCountChanged.Invoke(variants.Count);
			}
			else
			{
				children.Remove(blueprint);
				onChildCountChanged.Invoke(children.Count);
			}
		}

		private void RemoveInheritedComponents()
		{
			foreach (IComponentModel component in componentsByModel.Keys.ToArray())
			{
				if (component.IsInherited)
				{
					DeleteComponent(component);
				}
			}
		}

		private void AddComponentsFromParent(IBlueprintModel parent)
		{
			IComponentModel[] parentComponents = parent.GetComponents().ToArray();
			for (int index = parentComponents.Length - 1; index >= 0; index--)
			{
				IComponentModel component = parentComponents[index];
				CreateOrMoveComponent(component.DefinitionType, 0);
			}

			blueprint.definition.parentId = parent.Id;
		}
	}
}
