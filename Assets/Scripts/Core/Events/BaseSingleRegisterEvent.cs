using System;

namespace Core.Events
{
	public abstract class BaseSingleRegisterEvent : IDisposable
	{
		public abstract bool HasRegistration { get; }

		public abstract void Dispose();
	}

	public abstract class BaseSingleRegisterEvent<TCallback> : BaseSingleRegisterEvent where TCallback : class
	{
		protected TCallback Listener { get; private set; }

		public override bool HasRegistration => Listener != null;

		public override void Dispose()
		{
			Listener = null;
		}

#region ISingleRegisterEvent
		/// <inheritdoc cref="IEvent.IsRegistered" />
		public bool IsRegistered(TCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			return Listener == callback;
		}

		public void Register(TCallback callback)
		{
			if (!TryRegister(callback))
			{
				throw new InvalidOperationException($"Maximum number of callbacks (1) already registered.");
			}
		}

		public bool TryRegister(TCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			if (Listener != null)
			{
				return false;
			}

			Listener = callback;
			return true;
		}

		public void Unregister(TCallback callback)
		{
			if (!TryUnregister(callback))
			{
				throw new InvalidOperationException($"{callback} not registered.");
			}
		}

		public bool TryUnregister(TCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			// Using the ==operator here would not work if the user passes a function reference directly!
			if (!callback.Equals(Listener))
			{
				return false;
			}

			Listener = null;
			return true;
		}
#endregion
	}
}
