using System.Collections.Generic;
using Core.ECS.Systems;

namespace Core.ECS.States
{
	/// <summary>
	/// A collection of <see cref="EntityState"/> representing a state of a <see cref="StateDefinitionComponentSystem{TComponent,TComponentState,TReadOnlyComponentDefinition}"/>
	/// </summary>
	public class EcsState
	{
		public EcsStateId id;
		public string name;
		public string[] tags;
		public List<EntityState> entityStates;
	}
}
