using System;

namespace Core.Events
{
	/// <summary>
	///     Provides functionality to register/unregister from this event.<br />
	///     Only a single callback can be registered to this event.<br />
	///     Calling <see cref="IEvent.Register" /> while <see cref="HasRegistration" /> is true will cause a
	///     <see cref="InvalidOperationException" />.
	/// </summary>
	public interface ISingleRegisterEvent : IEvent
	{
		/// <summary>
		///     Indicates if this event already has a registration.
		/// </summary>
		/// <remarks>
		///     Calling <see cref="IEvent.Register" /> while this is true will cause a <see cref="InvalidOperationException" />.
		/// </remarks>
		bool HasRegistration { get; }
	}

	/// <inheritdoc cref="ISingleRegisterEvent" />
	public interface ISingleRegisterEvent<TArg0> : IEvent<TArg0>
	{
		/// <inheritdoc cref="ISingleRegisterEvent.HasRegistration" />
		bool HasRegistration { get; }
	}

	/// <inheritdoc cref="ISingleRegisterEvent" />
	public interface ISingleRegisterEvent<TArg0, TArg1> : IEvent<TArg0, TArg1>
	{
		/// <inheritdoc cref="ISingleRegisterEvent.HasRegistration" />
		bool HasRegistration { get; }
	}

	/// <inheritdoc cref="ISingleRegisterEvent" />
	public interface ISingleRegisterEvent<TArg0, TArg1, TArg2> : IEvent<TArg0, TArg1, TArg2>
	{
		/// <inheritdoc cref="ISingleRegisterEvent.HasRegistration" />
		bool HasRegistration { get; }
	}

	/// <inheritdoc cref="ISingleRegisterEvent" />
	public interface ISingleRegisterEvent<TArg0, TArg1, TArg2, TArg3> : IEvent<TArg0, TArg1, TArg2, TArg3>
	{
		/// <inheritdoc cref="ISingleRegisterEvent.HasRegistration" />
		bool HasRegistration { get; }
	}
}
