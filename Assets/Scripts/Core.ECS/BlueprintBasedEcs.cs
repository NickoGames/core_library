using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints;
using Core.Dependency;
using Core.ECS.Components;
using Core.ECS.Events;
using Core.ECS.States;
using Core.ECS.Systems;
using Core.Events;
using Core.Hash;
using Core.Logging;

namespace Core.ECS
{
	/// <summary>
	/// An Ecs implementation that uses <see cref="IBlueprint"/>s to create new entities and supports <see cref="IStateDefinitionComponentSystem"/> and <see cref="IInitializableSystem"/>.
	/// </summary>
	/// <typeparam name="TEcs">The final implementation of this ECS.</typeparam>
	/// <typeparam name="TTime">The value type used for delta times.</typeparam>
	public abstract class BlueprintBasedEcs<TEcs, TTime> : IEcsAccessor, IDisposable
		where TEcs : BlueprintBasedEcs<TEcs, TTime>
		where TTime : IComparable<TTime>, IEquatable<TTime>
	{
		public IEnumerable<EntityState> EntityStates => entityStatesById.Values;
		private readonly Dictionary<EntityId, EntityState> entityStatesById = new();
		private readonly List<EntityState> entityStatesInOrder = new();

		private readonly Dictionary<Type, ISystem> systemsByType = new();
		private readonly Dictionary<Type, IComponentSystem> systemsByComponentType = new();
		private readonly Dictionary<Type, IStateDefinitionComponentSystem> systemsByComponentStateType = new();
		private readonly Dictionary<Type, IStateDefinitionComponentSystem> systemsByComponentDefinitionReadonlyType =
			new();
		private readonly List<IUpdateableSystem<TTime>> systemsInUpdateOrder = new();
		private readonly List<IInitializableSystem> systemsInInitializationOrder = new();
		private readonly HashSet<IDisposable> disposableSystems = new();

		private readonly DependencyContainer systemsDependencyContainer;

		protected IBlueprintCatalog BlueprintCatalog { get; }
		protected ILogger Logger { get; }

		private readonly IEventSender eventSender;

		private bool isInitialized;

		protected BlueprintBasedEcs(IBlueprintCatalog blueprintCatalog, IEventSender eventSender, ILogger logger)
		{
			this.eventSender = eventSender;
			BlueprintCatalog = blueprintCatalog;
			Logger = logger;

			systemsDependencyContainer = new DependencyContainer();
			systemsDependencyContainer.Bind<IEventSender>().To(eventSender);
			systemsDependencyContainer.Bind<ILogger>().To(Logger);
			systemsDependencyContainer.Bind<IEcsAccessor>().To(this);
			systemsDependencyContainer.Bind<IEntityAccessor>().To(this);
			systemsDependencyContainer.Bind<IComponentAccessor>().To(this);
			systemsDependencyContainer.Bind<ISystemAccessor>().To(this);

			// TODO: remove this
			systemsDependencyContainer.Bind<TEcs>().To((TEcs)this);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			systemsByType.Clear();
			systemsByComponentType.Clear();
			systemsByComponentStateType.Clear();
			entityStatesById.Clear();
			entityStatesInOrder.Clear();
			systemsByComponentDefinitionReadonlyType.Clear();
			systemsInUpdateOrder.Clear();

			foreach (IDisposable disposableSystem in disposableSystems)
			{
				disposableSystem.Dispose();
			}
			disposableSystems.Clear();
		}

#region Hash Computation
		/// <summary>
		/// Calculates the hash for the current state of the ecs.
		/// </summary>
		public int CalculateStateHash()
		{
			entityStatesInOrder.Sort(EntityStateComparison);
			return entityStatesInOrder.ComputeHash();
		}

		private static int EntityStateComparison(EntityState stateA, EntityState stateB)
		{
			return stateA.entityId.UIntValue.CompareTo(stateB.entityId.UIntValue);
		}
#endregion

#region System Registration
		/// <summary>
		/// Registers a new system in the ecs.
		/// </summary>
		/// <exception cref="ArgumentException">In case the ecs was already initialized.</exception>
		public void RegisterSystem<TSystem>() where TSystem : class, ISystem
		{
			ThrowIfInitialized();

			systemsDependencyContainer.Bind<TSystem>().To<TSystem>();
			var system = (ISystem)systemsDependencyContainer.Resolve<TSystem>();
			AddSystem(system);
		}

		/// <summary>
		/// Initializes the ecs and all of its systems.<br/>
		/// This has to be done before calling the ecs can be updated and after all systems have been registered.
		/// </summary>
		/// <exception cref="ArgumentException">In case the ecs was already initialized.</exception>
		public void Initialize()
		{
			ThrowIfInitialized();

			foreach (IInitializableSystem initializableSystem in systemsInInitializationOrder)
			{
				initializableSystem.Initialize();
			}

			isInitialized = true;
		}

		private void AddSystem(ISystem system)
		{
			if (systemsByType.ContainsKey(system.GetType()))
			{
				throw new ArgumentException(
					$"Cannot register {system.GetType().Name}. A system of that type is already registered.");
			}

			systemsByType.Add(system.GetType(), system);

			if (system is IUpdateableSystem<TTime> updateableSystem)
			{
				systemsInUpdateOrder.Add(updateableSystem);
			}

			if (system is IComponentSystem componentSystem)
			{
				systemsByComponentType.Add(componentSystem.ComponentType, componentSystem);
			}

			if (system is IStateDefinitionComponentSystem stateDefinitionComponentSystem)
			{
				systemsByComponentStateType.Add(
					stateDefinitionComponentSystem.StateType,
					stateDefinitionComponentSystem);
				systemsByComponentDefinitionReadonlyType.Add(
					stateDefinitionComponentSystem.DefinitionType,
					stateDefinitionComponentSystem);
			}

			if (system is IInitializableSystem initializableSystem)
			{
				systemsInInitializationOrder.Add(initializableSystem);
			}

			if (system is IDisposable disposableSystem)
			{
				_ = disposableSystems.Add(disposableSystem);
			}
		}

		private void ThrowIfInitialized()
		{
			if (isInitialized)
			{
				throw new InvalidOperationException("The ecs is already initialized.");
			}
		}

		private void ThrowIfNotInitialized()
		{
			if (!isInitialized)
			{
				throw new InvalidOperationException("The ecs is not initialized.");
			}
		}
#endregion System Registration

#region ISystemAccessor
		/// <inheritdoc />
		public IEnumerable<ISystem> Systems => systemsByType.Values;

		/// <inheritdoc />
		public TSystem GetSystem<TSystem>() where TSystem : class, ISystem
		{
			return (TSystem)systemsByType[typeof(TSystem)];
		}
#endregion ISystemAccessor

		/// <exception cref="ArgumentException">In case the ecs is not initialized.</exception>
		public void Update(TTime deltaTime)
		{
			ThrowIfNotInitialized();

			foreach (IUpdateableSystem<TTime> system in systemsInUpdateOrder)
			{
				system.Update(deltaTime);
			}
		}

		public BlueprintId GetBlueprintId(EntityId entityId) => entityStatesById[entityId].blueprintId;

		public IBlueprint GetBlueprint(EntityId entityId) => GetBlueprint(GetBlueprintId(entityId));

		public IBlueprint GetBlueprint(BlueprintId blueprintId) => BlueprintCatalog[blueprintId];

#region IEntityAccessor
		/// <inheritdoc />
		public IEnumerable<Entity> Entities => entityStatesById.Keys.Select(EntityById);

		/// <inheritdoc />
		public bool HasEntityWithId(EntityId id) => entityStatesById.ContainsKey(id);

		/// <inheritdoc />
		public Entity GetEntity(EntityId entityId)
		{
			if (!TryGetEntity(entityId, out Entity entity))
			{
				throw new InvalidOperationException($"No {nameof(Entity)} exists with {nameof(EntityId)} {entityId}");
			}

			return entity;
		}

		/// <inheritdoc />
		public bool TryGetEntity(EntityId entityId, out Entity entity)
		{
			if (!HasEntityWithId(entityId))
			{
				entity = default;
				return false;
			}

			entity = EntityById(entityId);
			return true;
		}

		private Entity EntityById(EntityId entityId)
		{
			return new Entity(entityId, this, this);
		}
#endregion

#region Entity creation
		protected abstract EntityId CreateNewId();

		public Entity CreateEntity(BlueprintId blueprintId)
		{
			EntityId entityId = CreateNewId();

			CreateEntity(entityId, blueprintId);

			return GetEntity(entityId);
		}

		public Entity CreateEntity(EntityId entityId, BlueprintId blueprintId)
		{
			CreateStateAndComponents(entityId, blueprintId);

			Entity entity = GetEntity(entityId);

			eventSender.Emit(new EntityCreatedEvent(entity));

			return entity;
		}

		public Entity CreateEntity(EntityState entityState)
		{
			CompleteStateAndCreateComponents(entityState);

			Entity entity = GetEntity(entityState.entityId);

			eventSender.Emit(new EntityCreatedEvent(entity));

			return entity;
		}

		private void CreateStateAndComponents(EntityId entityId, BlueprintId blueprintId)
		{
			IBlueprint blueprint = BlueprintCatalog[blueprintId];

			Entity entity = EntityById(entityId);

			var entityState = new EntityState { entityId = entityId, blueprintId = blueprintId };
			foreach (IComponentDefinition componentDefinition in blueprint.Components)
			{
				if (systemsByComponentDefinitionReadonlyType.TryGetValue(
					    componentDefinition.ReadOnlyType,
					    out IStateDefinitionComponentSystem system))
				{
					IComponentState componentState = system.CreateComponentState();

					system.CreateComponentForEntity(entity, componentState, componentDefinition);

					entityState.components.Add(componentState);
				}
			}

			entityStatesInOrder.Add(entityState);
			entityStatesById[entityState.entityId] = entityState;
		}

		private void CompleteStateAndCreateComponents(EntityState entityState)
		{
			IBlueprint blueprint = BlueprintCatalog[entityState.blueprintId];

			Entity entity = EntityById(entityState.entityId);

			foreach (IComponentDefinition componentDefinition in blueprint.Components)
			{
				if (systemsByComponentDefinitionReadonlyType.TryGetValue(
					    componentDefinition.ReadOnlyType,
					    out IStateDefinitionComponentSystem system))
				{
					IComponentState componentState =
						entityState.components.FirstOrDefault(comp => comp.GetType() == system.StateType);
					if (componentState == null)
					{
						componentState = system.CreateComponentState();

						entityState.components.Add(componentState);
					}

					system.CreateComponentForEntity(entity, componentState, componentDefinition);
				}
			}

			entityStatesInOrder.Add(entityState);
			entityStatesById[entityState.entityId] = entityState;
		}

		public virtual void RemoveEntity(Entity entity)
		{
			RemoveEntity(entity.Id);
		}

		public virtual void RemoveEntity(EntityId entityId)
		{
			if (!entityStatesById.TryGetValue(entityId, out EntityState _))
			{
				throw new Exception($"Cannot remove entity with id: {entityId} No entity with id exists.");
			}

			entityStatesInOrder.Remove(entityStatesById[entityId]);
			_ = entityStatesById.Remove(entityId);

			foreach (IComponentSystem system in systemsByComponentType.Values)
			{
				system.TryRemoveComponentFromEntity(entityId);
			}

			eventSender.Emit(new EntityDestroyedEvent(entityId));
		}

		/// <summary>
		/// Checks if the blueprint of the given <see cref="Entity"/> can be exchanged with the given variant of its blueprint.
		/// </summary>
		public bool CanChangeEntityBlueprint(EntityId entityId, VariantId newVariantId)
		{
			if (!HasEntityWithId(entityId))
			{
				return false;
			}

			IBlueprint currentBlueprint = GetBlueprint(entityId);

			return currentBlueprint.HasVariant(newVariantId);
		}

		/// <summary>
		/// Exchanges the blueprint of the given <see cref="Entity"/> by a variant of its current blueprint.
		/// </summary>
		public void ChangeEntityBlueprint(EntityId entityId, VariantId newVariantId)
		{
			if (!TryChangeEntityBlueprint(entityId, newVariantId))
			{
				throw new InvalidOperationException(
					$"Cannot change {nameof(Blueprint)} of {nameof(Entity)} {entityId} to variant {newVariantId}");
			}
		}

		/// <inheritdoc cref="ChangeEntityBlueprint"/>
		public bool TryChangeEntityBlueprint(EntityId entityId, VariantId newVariantId)
		{
			if (!entityStatesById.TryGetValue(entityId, out EntityState entityState))
			{
				return false;
			}

			IBlueprint currentBlueprint = GetBlueprint(entityId);
			if (!currentBlueprint.TryGetVariant(newVariantId, out IBlueprint newBlueprint))
			{
				return false;
			}

			foreach (IComponentDefinition newComponentDefinition in newBlueprint.Components)
			{
				if (systemsByComponentDefinitionReadonlyType.TryGetValue(
					    newComponentDefinition.ReadOnlyType,
					    out IStateDefinitionComponentSystem system))
				{
					system.ChangeComponentDefinition(entityId, newComponentDefinition);
				}
			}

			entityState.blueprintId = newBlueprint.Id;
			return true;
		}
#endregion

#region IComponentAccessor
		public bool EntityHasComponent<TComponent>(EntityId entityId) where TComponent : class, IComponent
		{
			return TryGetComponent(entityId, out TComponent _);
		}

		public TComponent GetComponent<TComponent>(EntityId entityId) where TComponent : class, IComponent
		{
			if (!TryGetComponent(entityId, out TComponent component))
			{
				throw new InvalidOperationException($"Cannot get {typeof(TComponent)} for entity {entityId} .");
			}

			return component;
		}

		public bool TryGetComponent<TComponent>(EntityId entityId, out TComponent component)
			where TComponent : class, IComponent
		{
			IComponentSystem system = systemsByComponentType[typeof(TComponent)];
			var typedSystem = (IComponentSystem<TComponent>)system;

			return typedSystem.TryGetComponent(entityId, out component);
		}
#endregion
	}
}
