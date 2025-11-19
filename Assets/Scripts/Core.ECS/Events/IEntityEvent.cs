using System;
using Core.ECS.Components;

namespace Core.ECS.Events
{
	/// <summary>
	/// Informs that an <see cref="Entity"/> has been created.
	/// </summary>
	public readonly struct EntityCreatedEvent
	{
		public Entity Entity { get; }

		public EntityCreatedEvent(Entity entity)
		{
			Entity = entity;
		}
	}

	/// <summary>
	/// Informs that an <see cref="Entity"/> has been destroyed.
	/// </summary>
	public readonly struct EntityDestroyedEvent
	{
		public EntityId EntityId { get; }

		public EntityDestroyedEvent(EntityId entityId)
		{
			EntityId = entityId;
		}
	}

	/// <summary>
	/// Informs that the data of an <see cref="Entity"/>'s component has changed.
	/// </summary>
	public readonly struct ComponentChangedEvent
	{
		public EntityId EntityId { get; }

		public Type ComponentType { get; }

		/// <summary>
		/// Creates an instance depending on the <see cref="TComponent"/>'s type.
		/// </summary>
		public static ComponentChangedEvent From<TComponent>(TComponent component) where TComponent : IComponent
		{
			return new(component.Entity.Id, typeof(TComponent));
		}
		
		/// <inheritdoc cref="From{TComponent}"/>
		public static ComponentChangedEvent From(EntityId entityId, Type componentType)
		{
			return new(entityId, componentType);
		}

		public ComponentChangedEvent(EntityId entityId, Type componentType)
		{
			EntityId = entityId;
			ComponentType = componentType;
		}
	}
}
