using System;
using Core.Disposing;

namespace Core.Events
{
	/// <inheritdoc cref="IEventQueue"/>
	/// <remarks>
	/// The implementation prevents value type events from being boxed.
	/// </remarks>
	public class EventQueue : IEventQueue, IDisposable
	{
		/// <inheritdoc />
		public int Count => queuedEventTypes.Count;

		private readonly Collections.Queue<Type> queuedEventTypes = new();
		private readonly DisposableDictionary<Type, ITypedEventQueue> typedEventQueues = new();

		/// <inheritdoc />
		public void Dispose()
		{
			queuedEventTypes.Clear();

			typedEventQueues.Dispose();
		}

		/// <inheritdoc />
		public void Register<TEvent>(Action<TEvent> callback) => AccessQueue<TEvent>().Register(callback);

		/// <inheritdoc />
		public void Unregister<TEvent>(Action<TEvent> callback) => AccessQueue<TEvent>().Unregister(callback);

		/// <inheritdoc />
		public void Emit<TEvent>(TEvent typedEvent)
		{
			Enqueue(typedEvent);
		}

		public void Enqueue<TEvent>(TEvent typedEvent)
		{
			TypedEventQueue<TEvent> typedQueue = AccessQueue<TEvent>();

			typedQueue.Enqueue(typedEvent);

			queuedEventTypes.Enqueue(typeof(TEvent));
		}

		public void Dequeue()
		{
			if (!TryDequeue())
			{
				throw new InvalidOperationException("Queue is empty.");
			}
		}

		public bool TryDequeue()
		{
			if (queuedEventTypes.Count == 0)
			{
				return false;
			}

			Type eventType = queuedEventTypes.Dequeue();

			ITypedEventQueue queue = typedEventQueues[eventType];

			queue.DequeueAndEmit();

			return true;
		}

		public void Clear()
		{
			queuedEventTypes.Clear();

			foreach (ITypedEventQueue typedEventQueue in typedEventQueues.Values)
			{
				typedEventQueue.Clear();
			}
		}

		private TypedEventQueue<TEvent> AccessQueue<TEvent>()
		{
			TypedEventQueue<TEvent> typedQueue;
			if (typedEventQueues.TryGetValue(typeof(TEvent), out ITypedEventQueue queue))
			{
				typedQueue = (TypedEventQueue<TEvent>) queue;
			}
			else
			{
				typedQueue = new TypedEventQueue<TEvent>();
				typedEventQueues[typeof(TEvent)] = typedQueue;
			}

			return typedQueue;
		}

		private interface ITypedEventQueue : IDisposable
		{
			void DequeueAndEmit();

			void Clear();
		}

		private class TypedEventQueue<TEvent> : MultiRegisterEvent<TEvent>, ITypedEventQueue
		{
			private readonly Collections.Queue<TEvent> queue = new Collections.Queue<TEvent>();

			/// <inheritdoc />
			public new void Dispose()
			{
				queue.Clear();

				base.Dispose();
			}

			public void Enqueue(TEvent typedEvent)
			{
				queue.Enqueue(typedEvent);
			}

			public void DequeueAndEmit()
			{
				TEvent typedEvent = queue.Dequeue();

				Invoke(typedEvent);
			}

			/// <inheritdoc />
			public void Clear()
			{
				queue.Clear();
			}
		}
	}
}
