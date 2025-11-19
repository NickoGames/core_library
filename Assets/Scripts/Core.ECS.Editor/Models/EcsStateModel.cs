using System.Collections.Generic;
using System.Linq;
using Core.Blueprints;
using Core.Blueprints.Editor.Models;
using Core.Dirty;
using Core.ECS.States;
using Core.Events;
using Unity.Core.Editor.ClassRendering;

namespace Core.ECS.Editor.Models
{
	/// <inheritdoc cref="IEcsStateModel"/>>
	public class EcsStateModel : DirtyableObject<EcsStateModel>, IEcsStateModel
	{
		/// <inheritdoc />
		public IEvent<string> OnNameChanged => onNameChanged;
		private readonly MultiRegisterEvent<string> onNameChanged = new();

		/// <inheritdoc />
		public IEvent<IEntityStateModel> OnEntityCreated => onEntityCreated;
		private readonly MultiRegisterEvent<IEntityStateModel> onEntityCreated = new();

		/// <inheritdoc />
		public IEvent<IEntityStateModel> OnSelectedEntityChanged => onSelectedEntityChanged;
		private readonly MultiRegisterEvent<IEntityStateModel> onSelectedEntityChanged = new();

		/// <inheritdoc />
		public IEvent<IEcsStateModel> OnDelete => onDelete;
		private readonly MultiRegisterEvent<IEcsStateModel> onDelete = new();

		/// <inheritdoc />
		public IEvent<IEcsStateModel, bool> OnSelectionChanged => onSelectionChanged;
		private readonly MultiRegisterEvent<IEcsStateModel, bool> onSelectionChanged = new();

		/// <inheritdoc />
		public EcsStateId Id => ecsState.id;

		/// <inheritdoc />
		public string Name
		{
			get { return ecsState.name; }
			set
			{
				ecsState.name = value;
				onNameChanged.Invoke(Name);

				IsDirty = true;
			}
		}

		/// <inheritdoc />
		public bool HasEntities => entityStateModelsById.Count > 0;

		/// <inheritdoc />
		public IEnumerable<IEntityStateModel> Entities => entityStateModelsById.Values;

		/// <inheritdoc />
		public string[] Tags
		{
			get => ecsState.tags;
			set
			{
				ecsState.tags = value;
				IsDirty = true;
			}

		}

		/// <inheritdoc />
		public IEntityStateModel SelectedEntity { get; private set; }

		/// <inheritdoc />
		public bool IsSelected
		{
			get
			{
				return isSelected;
			}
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
					foreach (IEcsStateModel ecsState in editorModel.EcsStates)
					{
						ecsState.IsSelected = false;
					}

					isSelected = true;
				}

				onSelectionChanged.Invoke(this, isSelected);
			}
		}
		private bool isSelected;

		private readonly EcsState ecsState;
		private readonly IEcsStateLoader ecsStateLoader;
		private readonly IEcsEditorModel editorModel;
		private readonly RendererProvider rendererProvider;
		private readonly Dictionary<EntityId, EntityStateModel> entityStateModelsById = new();

		public EcsStateModel(
			EcsState ecsState,
			IEcsStateLoader ecsStateLoader,
			IEcsEditorModel editorModel,
			RendererProvider rendererProvider)
		{
			this.ecsState = ecsState;
			this.ecsStateLoader = ecsStateLoader;
			this.editorModel = editorModel;
			this.rendererProvider = rendererProvider;

			LoadEntityModels();
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			foreach (EntityStateModel entity in entityStateModelsById.Values.ToArray())
			{
				RemoveEntity(entity);
			}
		}

		/// <inheritdoc />
		public void CreateEntity(BlueprintId blueprintId)
		{
			var newEntity = new EntityState
			{
				entityId = CreateNewEntityId(),
				blueprintId = blueprintId,
			};

			IBlueprintModel blueprint = editorModel.Catalog.GetBlueprint(blueprintId);
			foreach (IComponentModel componentModel in blueprint.GetComponents())
			{
				if (!editorModel.TryCreateComponentStateForDefinitionType(
					    componentModel.DefinitionType,
					    out IComponentState componentState))
				{
					continue;
				}

				newEntity.components.Add(componentState);
			}

			EntityStateModel newModel = CreateEntityStateModel(newEntity);
			newModel.IsSelected = true;

			ecsState.entityStates.Add(newEntity);
			ecsStateLoader.Save(ecsState);

			IsDirty = true;
			onEntityCreated.Invoke(newModel);
		}

		private EntityId CreateNewEntityId()
		{
			var newEntityId = new EntityId(1);
			while (true)
			{
				if (entityStateModelsById.ContainsKey(newEntityId))
				{
					newEntityId = new EntityId(newEntityId.UIntValue + 1);
					continue;
				}

				break;
			}

			return newEntityId;
		}

		/// <inheritdoc />
		public bool TryGetEntity(EntityId entityId, out IEntityStateModel entity)
		{
			if (entityStateModelsById.TryGetValue(entityId, out var entityModel))
			{
				entity = entityModel;
				return true;
			}

			entity = null;
			return false;
		}

		/// <inheritdoc />
		public bool HasTag(string tag)
		{
			foreach (string currentTag in ecsState.tags)
			{
				if (currentTag == tag)
				{
					return true;
				}
			}
			return false;
		}

		/// <inheritdoc />
		public void Delete()
		{
			ecsStateLoader.Delete(ecsState);
			onDelete.Invoke(this);
		}

		/// <inheritdoc />
		protected override void OnBecameDirty()
		{
			ecsStateLoader.Save(ecsState);
			UnsetDirty();
		}

		private void LoadEntityModels()
		{
			foreach (EntityState entityState in ecsState.entityStates)
			{
				CreateEntityStateModel(entityState);
			}
		}

		private EntityStateModel CreateEntityStateModel(EntityState entity)
		{
			var newModel = new EntityStateModel(entity, this, editorModel, rendererProvider);

			newModel.OnDelete.Register(RemoveEntity);
			newModel.OnSelectionChanged.Register(EntitySelectionChanged);

			entityStateModelsById.Add(newModel.Id, newModel);
			AddDirtyChild(newModel);
			 
			return newModel;
		}

		private void EntitySelectionChanged(IEntityStateModel entity, bool isSelected)
		{
			if (isSelected)
			{
				SelectedEntity = entity;
				onSelectedEntityChanged.Invoke(SelectedEntity);
			}
		}

		private void RemoveEntity(IEntityStateModel entity)
		{
			entity.OnDelete.Unregister(RemoveEntity);
			entity.OnSelectionChanged.Unregister(EntitySelectionChanged);

			entityStateModelsById[entity.Id].Dispose();
			entityStateModelsById.Remove(entity.Id);

			for (int i = 0; i < ecsState.entityStates.Count; i++)
			{
				if (ecsState.entityStates[i].entityId == entity.Id)
				{
					ecsState.entityStates.RemoveAt(i);
					break;
				}
			}

			IsDirty = true;
		}
	}
}
