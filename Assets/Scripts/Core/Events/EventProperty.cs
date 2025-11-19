using System;
using System.Collections.Generic;

namespace Core.Events
{
	/// <inheritdoc cref="IEventProperty"/>
	public abstract class EventProperty : IEventProperty, IDisposable
	{
		public abstract int RegisterCount { get; }

		public abstract void Dispose();

		public abstract bool IsRegistered(Action callback);

		public abstract void Register(Action callback);

		public abstract bool TryRegister(Action callback);

		public abstract void Unregister(Action callback);

		public abstract bool TryUnregister(Action callback);
	}

	/// <inheritdoc cref="IEventProperty{TValue}"/>
	/// <typeparam name="TValue">The type of value held.</typeparam>
	public class EventProperty<TValue> : EventProperty, IEventProperty<TValue>
		where TValue : IEquatable<TValue>
	{
		/// <summary>
		/// The held value.<br/>
		/// All registered listeners are invoked when the value changes.
		/// </summary>
		public TValue Value
		{
			get { return propertyValue; }
			set
			{
				if (!EqualityComparer<TValue>.Default.Equals(propertyValue, value))
				{
					propertyValue = value;
					Invoke(propertyValue);
				}
			}
		}
		private TValue propertyValue;

		/// <summary>
		/// Number of registered listeners.
		/// </summary>
		public override int RegisterCount
		{
			get { return valueEvent.RegisterCount + nonValueEvent.RegisterCount; }
		}

		private readonly MultiRegisterEvent nonValueEvent = new MultiRegisterEvent();

		private readonly MultiRegisterEvent<TValue> valueEvent = new MultiRegisterEvent<TValue>();

		public EventProperty() { }

		public EventProperty(TValue value)
		{
			Value = value;
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			valueEvent.Dispose();
			nonValueEvent.Dispose();
		}

		public static implicit operator TValue(EventProperty<TValue> rhs)
		{
			return rhs.Value;
		}

		private void Invoke(TValue value)
		{
			valueEvent.Invoke(value);
			nonValueEvent.Invoke();
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return Value.ToString();
		}

#region IMultiRegisterEvent<TValue>
		public bool IsRegistered(Action<TValue> callback)
		{
			return valueEvent.IsRegistered(callback);
		}

		public void Register(Action<TValue> callback)
		{
			valueEvent.Register(callback);
		}

		public bool TryRegister(Action<TValue> callback)
		{
			return valueEvent.TryRegister(callback);
		}

		public void Unregister(Action<TValue> callback)
		{
			valueEvent.Unregister(callback);
		}

		public bool TryUnregister(Action<TValue> callback)
		{
			return valueEvent.TryUnregister(callback);
		}
#endregion IMultiRegisterEvent<TValue>

#region IMultiRegisterEvent
		public override bool IsRegistered(Action callback)
		{
			return nonValueEvent.IsRegistered(callback);
		}

		public override void Register(Action callback)
		{
			nonValueEvent.Register(callback);
		}

		public override bool TryRegister(Action callback)
		{
			return nonValueEvent.TryRegister(callback);
		}

		public override void Unregister(Action callback)
		{
			nonValueEvent.Unregister(callback);
		}

		public override bool TryUnregister(Action callback)
		{
			return nonValueEvent.TryUnregister(callback);
		}
#endregion IMultiRegisterEvent
	}
}
