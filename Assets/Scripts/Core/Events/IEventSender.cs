namespace Core.Events
{
	/// <summary>
	/// Capable of emitting event objects.
	/// </summary>
	public interface IEventSender
	{
		/// <summary>
		/// Emit an event object.
		/// </summary>
		/// <typeparam name="TEvent">The type of the event.</typeparam>
		void Emit<TEvent>(TEvent typedEvent);
	}

	/// <summary>
	/// Capable of emitting <see cref="TEvent"/> objects.
	/// </summary>
	/// <typeparam name="TEvent">Base class of all events that can be emitted.</typeparam>
	public interface IEventSender<in TEvent>
	{
		/// <summary>
		/// Emit an event object.
		/// </summary>
		/// <typeparam name="TTypedEvent">The type of the event.</typeparam>
		void Emit<TTypedEvent>(TTypedEvent typedEvent)
			where TTypedEvent : TEvent;
	}
}
