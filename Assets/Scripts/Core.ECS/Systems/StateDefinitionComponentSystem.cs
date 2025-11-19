using System;
using System.Diagnostics.SymbolStore;
using Core.Blueprints;
using Core.ECS.Components;
using Core.ECS.States;
using Core.Events;

namespace Core.ECS.Systems
{
	/// <inheritdoc cref="IStateDefinitionComponentSystem"/>
	/// <typeparam name="TComponent">The type of <see cref="IComponent"/> contained by this system.</typeparam>
	/// <typeparam name="TComponentState">The type of <see cref="IComponentState"/> used to store the current state of an entity's component.</typeparam>
	/// <typeparam name="TReadOnlyComponentDefinition">The type of <see cref="IComponentDefinition"/> used to access immutable data of an entities component.</typeparam>
	public abstract class StateDefinitionComponentSystem<TComponent, TComponentState, TReadOnlyComponentDefinition>
		: ComponentSystem<TComponent>, IStateDefinitionComponentSystem
		where TComponent : StateDefinitionComponent<TComponentState, TReadOnlyComponentDefinition>, new()
		where TComponentState : class, IComponentState, new()
		where TReadOnlyComponentDefinition : class, IComponentDefinition
	{
		/// <inheritdoc />
		public Type StateType => typeof(TComponentState);

		/// <inheritdoc />
		public Type DefinitionType => typeof(TReadOnlyComponentDefinition);

		/// <inheritdoc />
		protected StateDefinitionComponentSystem(IEventSender eventSender) : base(eventSender) { }

		/// <inheritdoc />
		public IComponent CreateComponentForEntity(
			Entity entity,
			IComponentDefinition componentDefinition)
		{
			if (!TryCreateComponentForEntity(
				    entity,
				    componentDefinition,
				    out IComponent component))
			{
				throw new InvalidOperationException(
					$"Cannot create component {typeof(TComponent).Name} for entity {entity}.");
			}

			return component;
		}

		/// <inheritdoc />
		public bool TryCreateComponentForEntity(
			Entity entity,
			IComponentDefinition componentDefinition,
			out IComponent component)
		{
			if (DefinitionType.IsInstanceOfType(componentDefinition))
			{
				throw new ArgumentException(
					$"Argument {nameof(componentDefinition)} is of type {componentDefinition.GetType().Name}, but {typeof(TReadOnlyComponentDefinition)} expected.",
					nameof(componentDefinition));
			}

			if (!TryCreateComponentForEntity(
				    entity,
				    (TReadOnlyComponentDefinition) componentDefinition,
				    out TComponent typedComponent))
			{
				component = default;
				return false;
			}

			component = typedComponent;
			return true;
		}

		/// <inheritdoc />
		public IComponent CreateComponentForEntity(
			Entity entity,
			IComponentState componentState,
			IComponentDefinition componentDefinition)
		{
			if (!TryCreateComponentForEntity(
				    entity,
				    componentState,
				    componentDefinition,
				    out IComponent component))
			{
				throw new InvalidOperationException(
					$"Cannot create component {typeof(TComponent).Name} for entity {entity}.");
			}

			return component;
		}

		/// <inheritdoc />
		public bool TryCreateComponentForEntity(
			Entity entity,
			IComponentState componentState,
			IComponentDefinition componentDefinition,
			out IComponent component)
		{
			if (componentState.GetType() != StateType)
			{
				throw new ArgumentException(
					$"Argument {nameof(componentState)} is of type {componentState.GetType().Name}, but {typeof(TComponentState)} expected.",
					nameof(componentState));
			}

			if (componentDefinition.GetType().IsAssignableFrom(DefinitionType))
			{
				throw new ArgumentException(
					$"Argument {nameof(componentDefinition)} is of type {componentDefinition.GetType().Name}, but {typeof(TReadOnlyComponentDefinition)} expected.",
					nameof(componentDefinition));
			}

			if (!TryCreateComponentForEntity(
				    entity,
				    (TComponentState) componentState,
				    (TReadOnlyComponentDefinition) componentDefinition,
				    out TComponent typedComponent))
			{
				component = default;
				return false;
			}

			component = typedComponent;
			return true;
		}

		public TComponent CreateComponentForEntity(
			Entity entity,
			TReadOnlyComponentDefinition componentDefinition)
		{
			if (!TryCreateComponentForEntity(entity, componentDefinition, out TComponent component))
			{
				throw new InvalidOperationException(
					$"Cannot create component {typeof(TComponent).Name} for entity {entity}.");
			}

			return component;
		}

		public bool TryCreateComponentForEntity(
			Entity entity,
			TReadOnlyComponentDefinition componentDefinition,
			out TComponent component)
		{
			if (HasComponent(entity))
			{
				component = default;
				return false;
			}

			var componentState = new TComponentState();

			// TODO: Use IDependencyResolver to create the component?
			component = new TComponent {Entity = entity, EventSender = EventSender, State = componentState, Definition = componentDefinition};

			AddComponentForEntity(entity, component);

			return true;
		}

		public TComponent CreateComponentForEntity(
			Entity entity,
			TComponentState componentState,
			TReadOnlyComponentDefinition componentDefinition)
		{
			if (!TryCreateComponentForEntity(entity, componentState, componentDefinition, out TComponent component))
			{
				throw new InvalidOperationException(
					$"Cannot create component {typeof(TComponent).Name} for entity {entity}.");
			}

			return component;
		}

		public bool TryCreateComponentForEntity(
			Entity entity,
			TComponentState componentState,
			TReadOnlyComponentDefinition componentDefinition,
			out TComponent component)
		{
			if (HasComponent(entity))
			{
				component = default;
				return false;
			}

			// TODO: Use IDependencyResolver to create the component?
			component = new TComponent { Entity = entity, EventSender = EventSender, State = componentState, Definition = componentDefinition};

			AddComponentForEntity(entity, component);

			return true;
		}

		/// <inheritdoc />
		public IComponentState CreateComponentState()
		{
			return new TComponentState();
		}

		/// <inheritdoc />
		public void ChangeComponentDefinition(EntityId entityId, IComponentDefinition newDefinition)
		{
			if (newDefinition == null)
			{
				throw new ArgumentNullException(nameof(newDefinition));
			}

			if (!TryGetComponent(entityId, out TComponent component))
			{
				throw new ArgumentException(
					$"{nameof(Entity)} {entityId} has no {typeof(TComponent).Name}.",
					nameof(entityId));
			}

			if (!(newDefinition is TReadOnlyComponentDefinition typedDefinition))
			{
				throw new ArgumentException(
					$"The given {newDefinition.GetType().Name} is not convertible to {typeof(TReadOnlyComponentDefinition)}",
					nameof(newDefinition));
			}

			component.Definition = typedDefinition;
		}

		/// <inheritdoc />
		public bool TryChangeComponentDefinition(EntityId entityId, IComponentDefinition newDefinition)
		{
			if (!TryGetComponent(entityId, out TComponent component))
			{
				return false;
			}

			if (!(newDefinition is TReadOnlyComponentDefinition typedDefinition))
			{
				return false;
			}

			component.Definition = typedDefinition;

			return true;
		}
	}
}
