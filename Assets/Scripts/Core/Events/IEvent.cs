using System;

namespace Core.Events
{
	/// <summary>
	/// Provides functionality to register/unregister from this event.
	/// </summary>
	public interface IEvent
	{
		/// <summary>
		/// Indicates if the given <paramref name="callback"/> has already been registered for this event.
		/// </summary>
		/// <exception cref="ArgumentNullException">If the given <paramref name="callback"/> is null.</exception>
		bool IsRegistered(Action callback);

		/// <inheritdoc cref="TryRegister"/>
		/// <exception cref="InvalidOperationException">If the given <paramref name="callback"/> has already been registered.</exception>
		void Register(Action callback);

		/// <summary>
		/// The given <paramref name="callback"/> will be called when this event is invoked.
		/// </summary>
		/// <exception cref="ArgumentNullException">If the given <paramref name="callback"/> is null.</exception>
		bool TryRegister(Action callback);

		/// <inheritdoc cref="TryUnregister"/>
		/// <exception cref="InvalidOperationException">If the given <paramref name="callback"/> has not been registered before.</exception>
		void Unregister(Action callback);

		/// <summary>
		/// The given <paramref name="callback"/> will no longer be called when this event is invoked.
		/// </summary>
		/// <exception cref="ArgumentNullException">If the given <paramref name="callback"/> is null.</exception>
		bool TryUnregister(Action callback);
	}

	/// <inheritdoc cref="IEvent"/>
	public interface IEvent<out TArg0>
	{
		/// <inheritdoc cref="IEvent.IsRegistered"/>
		bool IsRegistered(Action<TArg0> callback);

		/// <inheritdoc cref="IEvent.Register"/>
		void Register(Action<TArg0> callback);

		/// <inheritdoc cref="IEvent.TryRegister"/>
		bool TryRegister(Action<TArg0> callback);

		/// <inheritdoc cref="IEvent.Unregister"/>
		void Unregister(Action<TArg0> callback);

		/// <inheritdoc cref="IEvent.TryUnregister"/>
		bool TryUnregister(Action<TArg0> callback);
	}

	/// <inheritdoc cref="IEvent"/>
	public interface IEvent<out TArg0, out TArg1>
	{
		/// <inheritdoc cref="IEvent.IsRegistered"/>
		bool IsRegistered(Action<TArg0, TArg1> callback);

		/// <inheritdoc cref="IEvent.Register"/>
		void Register(Action<TArg0, TArg1> callback);

		/// <inheritdoc cref="IEvent.TryRegister"/>
		bool TryRegister(Action<TArg0, TArg1> callback);

		/// <inheritdoc cref="IEvent.Unregister"/>
		void Unregister(Action<TArg0, TArg1> callback);

		/// <inheritdoc cref="IEvent.TryUnregister"/>
		bool TryUnregister(Action<TArg0, TArg1> callback);
	}

	/// <inheritdoc cref="IEvent"/>
	public interface IEvent<out TArg0, out TArg1, out TArg2>
	{
		/// <inheritdoc cref="IEvent.IsRegistered"/>
		bool IsRegistered(Action<TArg0, TArg1, TArg2> callback);

		/// <inheritdoc cref="IEvent.Register"/>
		void Register(Action<TArg0, TArg1, TArg2> callback);

		/// <inheritdoc cref="IEvent.TryRegister"/>
		bool TryRegister(Action<TArg0, TArg1, TArg2> callback);

		/// <inheritdoc cref="IEvent.Unregister"/>
		void Unregister(Action<TArg0, TArg1, TArg2> callback);

		/// <inheritdoc cref="IEvent.TryUnregister"/>
		bool TryUnregister(Action<TArg0, TArg1, TArg2> callback);
	}

	/// <inheritdoc cref="IEvent"/>
	public interface IEvent<out TArg0, out TArg1, out TArg2, out TArg3>
	{
		/// <inheritdoc cref="IEvent.IsRegistered"/>
		bool IsRegistered(Action<TArg0, TArg1, TArg2, TArg3> callback);

		/// <inheritdoc cref="IEvent.Register"/>
		void Register(Action<TArg0, TArg1, TArg2, TArg3> callback);

		/// <inheritdoc cref="IEvent.TryRegister"/>
		bool TryRegister(Action<TArg0, TArg1, TArg2, TArg3> callback);

		/// <inheritdoc cref="IEvent.Unregister"/>
		void Unregister(Action<TArg0, TArg1, TArg2, TArg3> callback);

		/// <inheritdoc cref="IEvent.TryUnregister"/>
		bool TryUnregister(Action<TArg0, TArg1, TArg2, TArg3> callback);
	}
}
