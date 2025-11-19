using System;
using Core.Collections;

namespace Core.Events
{
	/// <summary>
	/// An <see cref="IEventBus"/> which defers any emitted/enqueued event until <see cref="Dequeue"/> is called.
	/// </summary>
	public interface IEventQueue : IEventBus, IInputQueue
	{
		/// <summary>
		/// Number of queued events.
		/// </summary>
		int Count { get; }

		/// <inheritdoc cref="TryDequeue"/>
		/// <exception cref="InvalidOperationException">Thrown if the queue is empty.</exception>
		void Dequeue();

		/// <summary>
		/// Dequeues the next queued event and emits it.
		/// </summary>
		bool TryDequeue();
	}
}
