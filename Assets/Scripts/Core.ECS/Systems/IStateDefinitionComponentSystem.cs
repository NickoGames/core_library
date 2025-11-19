using System;
using Core.Blueprints;
using Core.ECS.Components;
using Core.ECS.States;

namespace Core.ECS.Systems
{
	/// <summary>
	/// An ecs system which contains one type of <see cref="IStateDefinitionComponent{TComponentState, TComponentDefinition}"/>.
	/// </summary>
	public interface IStateDefinitionComponentSystem : IComponentSystem
	{
		/// <summary>
		/// The type of <see cref="IComponentState"/> used by <see cref="IStateDefinitionComponent{TComponentState, TComponentDefinition}"/>s of this system.
		/// </summary>
		Type StateType { get; }

		/// <summary>
		/// The type of <see cref="IComponentDefinition"/> used by <see cref="IStateDefinitionComponent{TComponentState, TComponentDefinition}"/>s of this system.
		/// </summary>
		Type DefinitionType { get; }

		/// <inheritdoc cref="CreateComponentForEntity(Entity,IComponentState,IComponentDefinition)"/>
		/// <remarks>Creates an empty state to be used by the created <see cref="IStateDefinitionComponent{TState,TDefinition}"/>.</remarks>
		IComponent CreateComponentForEntity(
			Entity entity,
			IComponentDefinition componentDefinition);

		/// <summary>
		/// Creates a <see cref="IStateDefinitionComponent{TState,TDefinition}"/> for the given <see cref="Entity"/> from now on accessible via <see cref="Entity.GetComponent{T}"/>.
		/// </summary>
		/// <param name="entity">The <see cref="Entity"/> that receives the new component.</param>
		/// <param name="componentState">The state used in the created <see cref="IStateDefinitionComponent{TState,TDefinition}"/>.</param>
		/// <param name="componentDefinition">The definition used in the created <see cref="IStateDefinitionComponent{TState,TDefinition}"/>.</param>
		/// <returns>The created component.</returns>
		IComponent CreateComponentForEntity(
			Entity entity,
			IComponentState componentState,
			IComponentDefinition componentDefinition);

		/// <inheritdoc cref="CreateComponentForEntity(Entity,IComponentDefinition)"/>
		bool TryCreateComponentForEntity(
			Entity entity,
			IComponentDefinition componentDefinition,
			out IComponent component);

		/// <inheritdoc cref="CreateComponentForEntity(Entity,IComponentState,IComponentDefinition)"/>
		bool TryCreateComponentForEntity(
			Entity entity,
			IComponentState componentState,
			IComponentDefinition componentDefinition,
			out IComponent component);

		/// <summary>
		/// Creates an empty <see cref="IComponentState"/> like a factory.<br/>
		/// </summary>
		/// <returns>A new <see cref="IComponentState"/> instance that is not connected to anything.</returns>
		IComponentState CreateComponentState();

		/// <summary>
		/// Exchanges the <see cref="IComponentDefinition"/> on the <see cref="IStateDefinitionComponent{TState,TDefinition}"/> of a given entity.
		/// </summary>
		/// <exception cref="ArgumentNullException">If <paramref name="newDefinition"/> is null.</exception>
		/// <exception cref="ArgumentException">If the given <see cref="Entity"/> has no component in this system.</exception>
		/// <exception cref="ArgumentException">If the given <paramref name="newDefinition"/>'s <see cref="Type"/> is not compatible with <see cref="DefinitionType"/>.</exception>
		void ChangeComponentDefinition(EntityId entityId, IComponentDefinition newDefinition);

		/// <inheritdoc cref="ChangeComponentDefinition"/>
		/// <returns>True, the component could be exchanged.</returns>
		bool TryChangeComponentDefinition(EntityId entityId, IComponentDefinition newDefinition);
	}
}
