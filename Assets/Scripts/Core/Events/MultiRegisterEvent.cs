using System;

namespace Core.Events
{
	/// <summary>
	/// Provides functionality to register/unregister and invoke this event.
	/// </summary>
	public class MultiRegisterEvent : BaseMultiRegisterEvent<Action>, IMultiRegisterEvent
	{
		/// <summary>
		/// Invokes all registered callbacks, if any.
		/// </summary>
		/// <exception cref="AggregateException">Thrown after all listeners were invoked, iff any exception occur while invoking listeners.</exception>
		public void Invoke()
		{
			AggregateException exception = null;

			for (int i = listeners.Count; i-- > 0; /*empty*/)
			{
				try
				{
					Action listener = listeners[i];
					listener.Invoke();
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}

	/// <inheritdoc cref="MultiRegisterEvent" />
	public class MultiRegisterEvent<TArg0> : BaseMultiRegisterEvent<Action<TArg0>>, IMultiRegisterEvent<TArg0>
	{
		/// <inheritdoc cref="MultiRegisterEvent.Invoke" />
		public void Invoke(TArg0 arg0)
		{
			AggregateException exception = null;

			for (int i = listeners.Count; i-- > 0; /*empty*/)
			{
				try
				{
					Action<TArg0> listener = listeners[i];
					listener.Invoke(arg0);
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}

	/// <inheritdoc cref="MultiRegisterEvent" />
	public class MultiRegisterEvent<TArg0, TArg1>
		: BaseMultiRegisterEvent<Action<TArg0, TArg1>>,
		  IMultiRegisterEvent<TArg0, TArg1>
	{
		/// <inheritdoc cref="MultiRegisterEvent.Invoke" />
		public void Invoke(TArg0 arg0, TArg1 arg1)
		{
			AggregateException exception = null;

			for (int i = listeners.Count; i-- > 0; /*empty*/)
			{
				try
				{
					Action<TArg0, TArg1> listener = listeners[i];
					listener.Invoke(arg0, arg1);
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}

	/// <inheritdoc cref="MultiRegisterEvent" />
	public class MultiRegisterEvent<TArg0, TArg1, TArg2>
		: BaseMultiRegisterEvent<Action<TArg0, TArg1, TArg2>>,
		  IMultiRegisterEvent<TArg0, TArg1, TArg2>
	{
		/// <inheritdoc cref="MultiRegisterEvent.Invoke" />
		public void Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2)
		{
			AggregateException exception = null;

			for (int i = listeners.Count; i-- > 0; /*empty*/)
			{
				try
				{
					Action<TArg0, TArg1, TArg2> listener = listeners[i];
					listener.Invoke(arg0, arg1, arg2);
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}

	/// <inheritdoc cref="MultiRegisterEvent" />
	public class MultiRegisterEvent<TArg0, TArg1, TArg2, TArg3>
		: BaseMultiRegisterEvent<Action<TArg0, TArg1, TArg2, TArg3>>,
		  IMultiRegisterEvent<TArg0, TArg1, TArg2, TArg3>
	{
		/// <inheritdoc cref="MultiRegisterEvent.Invoke" />
		public void Invoke(TArg0 arg0, TArg1 arg1, TArg2 arg2, TArg3 arg3)
		{
			AggregateException exception = null;

			for (int i = listeners.Count; i-- > 0; /*empty*/)
			{
				try
				{
					Action<TArg0, TArg1, TArg2, TArg3> listener = listeners[i];
					listener.Invoke(arg0, arg1, arg2, arg3);
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}
}
