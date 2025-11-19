using System;
using System.Collections.Generic;
using Core.Blueprints;
using Core.Blueprints.Editor.Models;
using Core.Dirty;
using Core.ECS.States;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using UnityEditor;

namespace Core.ECS.Editor.Models
{
	/// <inheritdoc cref="IEntityStateModel"/>>
	public class EntityStateModel : DirtyableObject<EntityStateModel>, IEntityStateModel
	{
		/// <inheritdoc />
		public IEvent<IEntityStateModel, bool> OnSelectionChanged => onSelectionChanged;
		private readonly MultiRegisterEvent<IEntityStateModel, bool> onSelectionChanged = new();

		/// <inheritdoc />
		public IEvent OnBlueprintChanged => onBlueprintChanged;
		private readonly MultiRegisterEvent onBlueprintChanged = new();

		/// <inheritdoc />
		public IEvent<IEntityStateModel> OnDelete => onDelete;
		private readonly MultiRegisterEvent<IEntityStateModel> onDelete = new();

		/// <inheritdoc />
		public EntityId Id
		{
			get { return entityState.entityId; }
			set { entityState.entityId = value; }
		}

		/// <inheritdoc />
		public BlueprintId BlueprintId
		{
			get { return entityState.blueprintId; }
			set { SetBlueprintId(value); }
		}

		/// <inheritdoc />
		public string Name
		{
			get
			{
				string blueprintName =
					editorModel.Catalog.TryGetBlueprint(BlueprintId, out IBlueprintModel blueprint)
						? blueprint.Name
						: "No Blueprint";

				return $"Entity {Id} ({blueprintName})";
			}
		}

		/// <inheritdoc />
		public bool IsSelected
		{
			get { return isSelected; }
			set
			{
				if (value == isSelected)
				{
					return;
				}

				if (!value)
				{
					isSelected = false;
				}
				else
				{
					foreach (IEntityStateModel entity in ecsState.Entities)
					{
						entity.IsSelected = false;
					}

					isSelected = true;
				}

				onSelectionChanged.Invoke(this, isSelected);
			}
		}
		private bool isSelected;

		/// <inheritdoc />
		public IEnumerable<IComponentStateModel> Components => componentModelsByType.Values;

		private IBlueprintModel Blueprint =>
			editorModel.Catalog.TryGetBlueprint(BlueprintId, out IBlueprintModel blueprint)
				? blueprint
				: null;

		private readonly EntityState entityState;
		private readonly IEcsStateModel ecsState;
		private readonly IEcsEditorModel editorModel;
		private readonly RendererProvider rendererProvider;
		private readonly Dictionary<Type, ComponentStateModel> componentModelsByType = new();

		public EntityStateModel(
			EntityState entityState,
			IEcsStateModel ecsState,
			IEcsEditorModel editorModel,
			RendererProvider rendererProvider)
		{
			this.entityState = entityState;
			this.ecsState = ecsState;
			this.editorModel = editorModel;
			this.rendererProvider = rendererProvider;

			CreateComponentModels();

			// TODO: better way the handle nullchecks? We need them because the blueprintId could be invalid.
			Blueprint?.OnComponentCreated.Register(BlueprintComponentCreated);
			Blueprint?.OnComponentDeleted.Register(BlueprintComponentRemoved);
			Blueprint?.OnNameChanged.Register(BlueprintNameChanged);
			editorModel.Catalog.OnBlueprintDeleted.Register(BlueprintDeleted);
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			Blueprint?.OnComponentCreated.Unregister(BlueprintComponentCreated);
			Blueprint?.OnComponentDeleted.Unregister(BlueprintComponentRemoved);
			Blueprint?.OnNameChanged.Unregister(BlueprintNameChanged);
			editorModel.Catalog.OnBlueprintDeleted.Unregister(BlueprintDeleted);

			foreach (ComponentStateModel component in componentModelsByType.Values)
			{
				component.Dispose();
			}
		}

		/// <inheritdoc />
		public void Delete()
		{
			onDelete.Invoke(this);
		}
		

		/// <inheritdoc />
		public void ValidateComponents()
		{
			if (BlueprintId == BlueprintId.Invalid)
			{
				return;
			}

			var owningComponentStates = new HashSet<Type>(componentModelsByType.Keys);

			foreach (IComponentModel blueprintComponent in Blueprint.GetComponents())
			{
				if (editorModel.TryGetComponentStateTypeForDefinitionType(
					    blueprintComponent.DefinitionType,
					    out Type stateType))
				{
					owningComponentStates.Remove(stateType);

					if (!componentModelsByType.ContainsKey(stateType)
					    && EditorUtility.DisplayDialog(
						    "Component State Missing!",
						    $"The entity {Name} is missing the state for the {blueprintComponent.ComponentName} component. Do you want to add it?",
						    "Yes",
						    "No"))
					{
						CreateComponentForDefinition(blueprintComponent.DefinitionType);
					}
				}
			}

			foreach (Type stateType in owningComponentStates)
			{
				if (EditorUtility.DisplayDialog(
					    "Blueprint Component Missing!",
					    $"The entity {Name} has the component state {stateType.Name} but the Blueprint {Blueprint.Name} has no such component anymore. Do you want to delete it?",
					    "Yes",
					    "No"))
				{
					RemoveComponentState(stateType);
				}
			}
		}

		private void CreateComponentModels()
		{
			componentModelsByType.Clear();
			foreach (IComponentState componentState in entityState.components)
			{
				var newModel = new ComponentStateModel(componentState, rendererProvider);
				componentModelsByType.Add(componentState.GetType(), newModel);
				AddDirtyChild(newModel);
			}
		}

		private void SetBlueprintId(BlueprintId blueprintId)
		{
			Blueprint?.OnComponentCreated.Unregister(BlueprintComponentCreated);
			Blueprint?.OnComponentDeleted.Unregister(BlueprintComponentRemoved);
			Blueprint?.OnNameChanged.Unregister(BlueprintNameChanged);

			entityState.blueprintId = blueprintId;

			Blueprint?.OnComponentCreated.Register(BlueprintComponentCreated);
			Blueprint?.OnComponentDeleted.Register(BlueprintComponentRemoved);
			Blueprint?.OnNameChanged.Register(BlueprintNameChanged);

			RefreshComponents();

			onBlueprintChanged.Invoke();
			IsDirty = true;
		}

		private void BlueprintComponentCreated(IComponentModel component)
		{
			CreateComponentForDefinition(component.DefinitionType);
		}

		private void CreateComponentForDefinition(Type definitionType)
		{
			if (!editorModel.TryCreateComponentStateForDefinitionType(
				    definitionType,
				    out IComponentState componentState))
			{
				return;
			}

			entityState.components.Add(componentState);

			var newModel = new ComponentStateModel(componentState, rendererProvider);
			componentModelsByType.Add(componentState.GetType(), newModel);

			AddDirtyChild(newModel);

			onBlueprintChanged.Invoke();
			IsDirty = true;
		}

		private void BlueprintComponentRemoved(IComponentModel component)
		{
			if (!editorModel.TryGetComponentStateTypeForDefinitionType(
				    component.DefinitionType,
				    out Type stateType))
			{
				return;
			}

			RemoveComponentState(stateType);
		}

		private void RemoveComponentState(Type stateType)
		{
			componentModelsByType[stateType].Dispose();
			componentModelsByType.Remove(stateType);

			for (int i = 0; i < entityState.components.Count; i++)
			{
				if (entityState.components[i].GetType() == stateType)
				{
					entityState.components.RemoveAt(i);
					break;
				}
			}

			onBlueprintChanged.Invoke();
			IsDirty = true;
		}

		private void BlueprintNameChanged(string newName)
		{
			onBlueprintChanged.Invoke();
		}


		private void BlueprintDeleted(IBlueprintModel blueprint)
		{
			if (blueprint.Id == BlueprintId)
			{
				SetBlueprintId(BlueprintId.Invalid);
			}
		}

		private void RefreshComponents()
		{
			foreach (ComponentStateModel componentState in componentModelsByType.Values)
			{
				componentState.Dispose();
			}

			entityState.components.Clear();

			CreateComponentStates();
			CreateComponentModels();
		}

		private void CreateComponentStates()
		{
			if (Blueprint == null)
			{
				return;
			}

			entityState.components.Clear();
			foreach (IComponentModel component in Blueprint.GetComponents())
			{
				if (!editorModel.TryCreateComponentStateForDefinitionType(
					    component.DefinitionType,
					    out IComponentState componentState))
				{
					continue;
				}

				entityState.components.Add(componentState);
			}
		}
	}
}
