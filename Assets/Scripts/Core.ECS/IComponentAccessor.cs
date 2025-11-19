using System;
using Core.ECS.Components;

namespace Core.ECS
{
	/// <summary>
	/// Provides access to components of existing entities.
	/// </summary>
	public interface IComponentAccessor
	{
		/// <summary>
		/// Checks if an <see cref="Entity"/> has a <see cref="TComponent"/>.
		/// </summary>
		bool EntityHasComponent<TComponent>(EntityId entityId) where TComponent : class, IComponent;

		/// <inheritdoc cref="TryGetComponent{TComponent}(EntityId,out TComponent)"/>
		/// <exception cref="InvalidOperationException">Thrown if the <see cref="Entity"/> does not have the requested <see cref="TComponent"/>.</exception>
		TComponent GetComponent<TComponent>(EntityId entityId) where TComponent : class, IComponent;

		/// <summary>
		/// Grants access to an <see cref="Entity"/>'s <see cref="TComponent"/>.
		/// </summary>
		bool TryGetComponent<TComponent>(EntityId entityId, out TComponent component)
			where TComponent : class, IComponent;
	}
}
