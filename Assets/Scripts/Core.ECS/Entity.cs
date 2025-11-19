using System;
using Core.Blueprints;
using Core.ECS.Components;

namespace Core.ECS
{
	/// <summary>
	/// Access wrapper for entity data, handed out by an ECS.
	/// </summary>
	public readonly struct Entity : IEquatable<Entity>
	{
		public static readonly Entity Invalid = new Entity();

		public EntityId Id { get; }

		public IBlueprint Blueprint => blueprintAccessor.GetBlueprint(Id);

		private readonly IComponentAccessor componentAccessor;
		private readonly IBlueprintAccessor blueprintAccessor;

		public Entity(EntityId id, IComponentAccessor componentAccessor, IBlueprintAccessor blueprintAccessor)
		{
			Id = id;
			this.componentAccessor = componentAccessor;
			this.blueprintAccessor = blueprintAccessor;
		}

		/// <inheritdoc cref="IComponentAccessor.EntityHasComponent{T}"/>
		public bool HasComponent<TComponent>() where TComponent : class, IComponent
		{
			return componentAccessor.EntityHasComponent<TComponent>(Id);
		}

		/// <inheritdoc cref="IComponentAccessor.GetComponent{T}"/>
		public TComponent GetComponent<TComponent>() where TComponent : class, IComponent
		{
			return componentAccessor.GetComponent<TComponent>(Id);
		}

		/// <inheritdoc cref="IComponentAccessor.TryGetComponent{T}"/>
		public bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IComponent
		{
			return componentAccessor.TryGetComponent(Id, out component);
		}

		public override bool Equals(object other)
		{
			return other is Entity otherEntity && Equals(otherEntity);
		}

		public bool Equals(Entity other)
		{
			return this == other;
		}

		public override int GetHashCode()
		{
			unchecked
			{
				int hashcode = 1430287;
				hashcode = (hashcode * 7302013) ^ Id.GetHashCode();
				hashcode = (hashcode * 7302013) ^ componentAccessor.GetHashCode();
				return hashcode;
			}
		}

		public static bool operator ==(Entity a, Entity b)
		{
			return a.Id.Equals(b.Id);
		}

		public static bool operator !=(Entity a, Entity b)
		{
			return !(a == b);
		}

		public override string ToString()
		{
			return $"({Id}, {componentAccessor})";
		}
	}
}
