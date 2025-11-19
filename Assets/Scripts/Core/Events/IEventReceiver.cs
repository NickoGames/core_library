using System;

namespace Core.Events
{
	/// <summary>
	/// Provides functionality to subscribe for a certain type of event.
	/// </summary>
	public interface IEventReceiver
	{
		/// <summary>
		/// The given <paramref name="callback"/> will be called when a <typeparamref name="TEvent"/> is emitted.
		/// </summary>
		void Register<TEvent>(Action<TEvent> callback);

		/// <summary>
		/// The given <paramref name="callback"/> will no longer be called when a <typeparamref name="TEvent"/> is emitted.
		/// </summary>
		void Unregister<TEvent>(Action<TEvent> callback);
	}

	/// <summary>
	/// Provides functionality to subscribe for a certain type of <see cref="TEvent"/>.
	/// </summary>
	public interface IEventReceiver<in TEvent>
	{
		/// <summary>
		/// The given <paramref name="callback"/> will be called when a <typeparamref name="TTypedEvent"/> is emitted.
		/// </summary>
		void Register<TTypedEvent>(Action<TTypedEvent> callback)
			where TTypedEvent : TEvent;

		/// <summary>
		/// The given <paramref name="callback"/> will no longer be called when a <typeparamref name="TTypedEvent"/> is emitted.
		/// </summary>
		void Unregister<TTypedEvent>(Action<TTypedEvent> callback)
			where TTypedEvent : TEvent;
	}
}
