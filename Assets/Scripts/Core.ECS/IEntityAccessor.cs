using System.Collections.Generic;

namespace Core.ECS
{
	/// <summary>
	/// Provides access to entites by <see cref="EntityId"/>.
	/// </summary>
	public interface IEntityAccessor
	{
		IEnumerable<Entity> Entities { get; }

		bool HasEntityWithId(EntityId id);

		Entity GetEntity(EntityId entityId);

		bool TryGetEntity(EntityId entityId, out Entity entity);
	}
}
