namespace Core.Events
{
	/// <summary>
	/// Capable of sending events.
	/// Also provides functionality to subscribe for a certain type of event.
	/// </summary>
	public interface IEventBus : IEventSender, IEventReceiver { }

	/// <summary>
	/// Capable of sending <see cref="TEvent"/>s.
	/// Also provides functionality to subscribe for a certain type of event.
	/// </summary>
	/// <typeparam name="TEvent">Base class of all events that can be emitted and subscribed for.</typeparam>
	public interface IEventBus<in TEvent> : IEventSender<TEvent>, IEventReceiver<TEvent> { }
}
