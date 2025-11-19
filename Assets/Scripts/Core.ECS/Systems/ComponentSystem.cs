using System;
using System.Collections.Generic;
using Core.ECS.Components;
using Core.Events;

namespace Core.ECS.Systems
{
	/// <summary>
	/// Default implementation that is optimized for O(1) access to components of specific entities.
	/// </summary>
	/// <typeparam name="TComponent">The type of <see cref="IComponent"/> contained by this system.</typeparam>
	public abstract class ComponentSystem<TComponent> : IComponentSystem<TComponent>, IDisposable
		where TComponent : class, IComponent
	{
		protected IEventSender EventSender { get; }

		protected ComponentSystem(IEventSender eventSender)
		{
			EventSender = eventSender;
		}

		/// <inheritdoc />
		public Type ComponentType => typeof(TComponent);

		protected IEnumerable<TComponent> Components => componentsByEntityId.Values;

		protected IEnumerable<EntityId> EntityIds => componentsByEntityId.Keys;

		private readonly Dictionary<EntityId, TComponent> componentsByEntityId =
			new Dictionary<EntityId, TComponent>();

		/// <inheritdoc />
		public void Dispose()
		{
			OnDispose();
			componentsByEntityId.Clear();
		}

		protected virtual void OnDispose() { }

		public bool HasComponent(Entity entity) => HasComponent(entity.Id);

		public bool HasComponent(EntityId entityId) => componentsByEntityId.ContainsKey(entityId);

		public TComponent this[EntityId entityId] => GetComponent(entityId);

		public TComponent GetComponent(EntityId entityId)
		{
			if (!TryGetComponent(entityId, out TComponent component))
			{
				throw new InvalidOperationException(
					$"Cannot get component {typeof(TComponent).Name} for entity {entityId}.");
			}

			return component;
		}

		/// <inheritdoc />
		public bool TryGetComponent(EntityId entityId, out TComponent component)
		{
			return componentsByEntityId.TryGetValue(entityId, out component);
		}

		/// <inheritdoc />
		public void RemoveComponentFromEntity(EntityId entityId)
		{
			if (!TryRemoveComponentFromEntity(entityId))
			{
				throw new InvalidOperationException(
					$"Cannot remove component {typeof(TComponent).Name} from entity {entityId}.");
			}
		}

		/// <inheritdoc />
		public bool TryRemoveComponentFromEntity(EntityId entityId)
		{
			if (!componentsByEntityId.TryGetValue(entityId, out TComponent component))
			{
				return false;
			}

			OnBeforeComponentRemovedFromEntity(component.Entity, component);

			return componentsByEntityId.Remove(entityId);
		}

		protected bool AddComponentForEntity(Entity entity, TComponent component)
		{
			if (HasComponent(entity))
			{
				throw new InvalidOperationException($"Entity {entity} already has a {typeof(TComponent).Name}.");
			}

			componentsByEntityId[entity.Id] = component;

			OnComponentAddedForEntity(entity, component);

			return true;
		}

		protected virtual void OnComponentAddedForEntity(Entity entity, TComponent component) { }

		protected virtual void OnBeforeComponentRemovedFromEntity(Entity entity, TComponent component) { }
	}
}
