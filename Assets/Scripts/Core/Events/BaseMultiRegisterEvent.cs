using System;
using System.Collections.Generic;

namespace Core.Events
{
	public abstract class BaseMultiRegisterEvent : IDisposable
	{
		public abstract int RegisterCount { get; }

		public abstract void Dispose();
	}

	public abstract class BaseMultiRegisterEvent<TCallback> : BaseMultiRegisterEvent where TCallback : class
	{
		protected readonly List<TCallback> listeners = new List<TCallback>();

		public override int RegisterCount => listeners.Count;

		public sealed override void Dispose()
		{
			listeners.Clear();
		}

#region IMultiRegisterEvent
		public bool IsRegistered(TCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			return listeners.Contains(callback);
		}

		public void Register(TCallback callback)
		{
			if (!TryRegister(callback))
			{
				throw new InvalidOperationException($"{callback} already registered.");
			}
		}
		
		public bool TryRegister(TCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException(nameof(callback));
			}

			if (IsRegistered(callback))
			{
				return false;
			}

			listeners.Add(callback);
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

			return listeners.Remove(callback);
		}
#endregion
	}
}
