using Core.Blueprints;
using Core.ECS.States;

namespace Core.ECS.Components
{
	/// <summary>
	/// A component which consists of a mutable part (<see cref="TComponentState"/>) and a immutable part (<see cref="TComponentDefinition"/>).
	/// </summary>
	/// <typeparam name="TComponentState">Changes to the component can only be stored here.</typeparam>
	/// <typeparam name="TComponentDefinition">Must be <see cref="IComponentDefinition.ReadOnlyType"/>.</typeparam>
	public interface IStateDefinitionComponent<TComponentState, TComponentDefinition> : IComponent
		where TComponentState : IComponentState
		where TComponentDefinition : IComponentDefinition { }
}
