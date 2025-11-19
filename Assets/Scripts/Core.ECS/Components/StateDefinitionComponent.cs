using Core.Blueprints;
using Core.ECS.States;

namespace Core.ECS.Components
{
	/// <inheritdoc cref="IStateDefinitionComponent{TComponentState, TComponentDefinition}"/>
	/// <typeparam name="TComponentState">Changes to the component can only be stored here.</typeparam>
	/// <typeparam name="TComponentDefinition">Must be <see cref="IComponentDefinition.ReadOnlyType"/>.</typeparam>
	public abstract class StateDefinitionComponent<TComponentState, TComponentDefinition>
		: Component, IStateDefinitionComponent<TComponentState, TComponentDefinition>
		where TComponentState : class, IComponentState
		where TComponentDefinition : class, IComponentDefinition
	{
		protected internal TComponentState State
		{
			get => state;
			internal set
			{
				state = value;
				OnStateChanged(state);
				Dirty();
			}
		}
		private TComponentState state;

		protected internal TComponentDefinition Definition
		{
			get => definition;
			internal set
			{
				definition = value;
				OnDefinitionChanged(definition);
				Dirty();
			}
		}
		private TComponentDefinition definition;

		/// <summary>
		/// Will be called when the <see cref="State"/> has changed.
		/// </summary>
		protected virtual void OnStateChanged(TComponentState state) { }

		/// <summary>
		/// Will be called when the <see cref="Definition"/> changed.
		/// </summary>
		protected virtual void OnDefinitionChanged(TComponentDefinition definition) { }
	}
}
