using System.Collections.Generic;
using Core.Blueprints;

namespace Core.ECS.States
{
	public class EntityState
	{
		public EntityId entityId;

		public BlueprintId blueprintId;

		public List<IComponentState> components = new();
	}
}
