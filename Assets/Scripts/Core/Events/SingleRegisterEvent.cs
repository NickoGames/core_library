using System;

namespace Core.Events
{
	/// <summary>
	/// Provides functionality to register/unregister and to invoke this event.<br/>
	/// Only a single callback can be registered to this event.<br/>
	/// Calling <see cref="BaseSingleRegisterEvent{Action}.Register"/> while <see cref="BaseSingleRegisterEvent{Action}.HasRegistration"/> is true will cause a <see cref="InvalidOperationException"/>.
	/// </summary>
	public class SingleRegisterEvent : BaseSingleRegisterEvent<Action>, ISingleRegisterEvent
	{
		/// <summary>
		/// Invokes the registered callback, if registered.
		/// </summary>
		public void Invoke()
		{
			Listener?.Invoke();
		}
	}

	/// <inheritdoc cref="SingleRegisterEvent"/>
	public class SingleRegisterEvent<TArg0> : BaseSingleRegisterEvent<Action<TArg0>>, ISingleRegisterEvent<TArg0>
	{
		/// <inheritdoc cref="SingleRegisterEvent.Invoke"/>
		public void Invoke(TArg0 arg0)
		{
			Listener?.Invoke(arg0);
		}
	}

	/// <inheritdoc cref="SingleRegisterEvent"/>
	public class SingleRegisterEvent<TArg0, TArg1>
		: BaseSingleRegisterEvent<Action<TArg0, TArg1>>,
		  ISingleRegisterEvent<TArg0, TArg1>
	{
		/// <inheritdoc cref="SingleRegisterEvent.Invoke"/>
		public void Invoke(TArg0 arg0, TArg1 arg1)
		{
			Listener?.Invoke(arg0, arg1);
		}
	}

	/// <inheritdoc cref="SingleRegisterEvent"/>
	public class SingleRegisterEvent<TArg0, TArg1, TArg2>
		: BaseSingleRegisterEvent<Action<TArg0, TArg1, TArg2>>,
		  ISingleRegisterEvent<TArg0, TArg1, TArg2>
	{
		/// <inheritdoc cref="SingleRegisterEvent.Invoke"/>
		public void Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2)
		{
			Listener?.Invoke(arg0, arg1, arg2);
		}
	}

	/// <inheritdoc cref="SingleRegisterEvent"/>
	public class SingleRegisterEvent<TArg0, TArg1, TArg2, TArg3>
		: BaseSingleRegisterEvent<Action<TArg0, TArg1, TArg2, TArg3>>,
		  ISingleRegisterEvent<TArg0, TArg1, TArg2, TArg3>
	{
		/// <inheritdoc cref="SingleRegisterEvent.Invoke"/>
		public void Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
		{
			Listener?.Invoke(arg0, arg1, arg2, arg3);
		}
	}
}
