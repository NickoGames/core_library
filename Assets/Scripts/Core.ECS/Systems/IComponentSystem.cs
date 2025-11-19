using System;
using Core.ECS.Components;

namespace Core.ECS.Systems
{
	/// <summary>
	/// An ecs system which contains one type of <see cref="IComponent"/>.
	/// </summary>
	public interface IComponentSystem : ISystem
	{
		/// <summary>
		/// The type of <see cref="IComponent"/> contained by this system.
		/// </summary>
		Type ComponentType { get; }

		void RemoveComponentFromEntity(EntityId entityId);

		bool TryRemoveComponentFromEntity(EntityId entityId);
	}

	/// <inheritdoc cref="IComponentSystem"/>
	/// <typeparam name="TComponent">The type of component contained by this system.</typeparam>
	public interface IComponentSystem<TComponent> : IComponentSystem
		where TComponent : IComponent
	{
		TComponent this[EntityId entityId] { get; }

		TComponent GetComponent(EntityId entityId);

		bool TryGetComponent(EntityId entityId, out TComponent component);
	}
}
