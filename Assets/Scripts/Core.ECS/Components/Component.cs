using System;
using Core.ECS.Events;
using Core.Events;

namespace Core.ECS.Components
{
	/// <summary>
	/// Grants access to the <see cref="Entity"/> this component belongs to.
	/// </summary>
	public abstract class Component : IComponent
	{
		/// <inheritdoc />
		public Entity Entity { get; internal set; }

		internal IEventSender EventSender { get; set; }

		/// <inheritdoc cref="Core.ECS.Entity.HasComponent{T}"/>
		public bool HasComponent<TComponent>() where TComponent : class, IComponent
		{
			return Entity.HasComponent<TComponent>();
		}

		/// <inheritdoc cref="Core.ECS.Entity.GetComponent{T}"/>
		public TComponent GetComponent<TComponent>() where TComponent : class, IComponent
		{
			return Entity.GetComponent<TComponent>();
		}

		/// <inheritdoc cref="Core.ECS.Entity.TryGetComponent{T}"/>
		public bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IComponent
		{
			return Entity.TryGetComponent(out component);
		}

		/// <summary>
		/// Changes the referenced <see cref="stateValue"/>, iff if differs from the given <see cref="newValue"/>.<br/>
		/// Will emit a <see cref="ComponentChangedEvent"/> on change.
		/// </summary>
		protected bool ChangeState<TValue>(ref TValue stateValue, TValue newValue) where TValue : IEquatable<TValue>
		{
			if (stateValue.Equals(newValue))
			{
				return false;
			}

			stateValue = newValue;

			Dirty();

			return true;
		}

		/// <summary>
		/// Will emit a <see cref="ComponentChangedEvent"/>.
		/// </summary>
		protected void Dirty()
		{
			EventSender.Emit(ComponentChangedEvent.From(Entity.Id, GetType()));
		}
	}
}
