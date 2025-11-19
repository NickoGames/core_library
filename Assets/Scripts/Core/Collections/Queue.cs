using System.Collections.Generic;

namespace Core.Collections
{
	/// <summary>
	/// Writable part of a queue.
	/// </summary>
	public interface IInputQueue
	{
		void Enqueue<T>(T item);
	}

	/// <inheritdoc cref="IInputQueue"/>
	public interface IInputQueue<in T>
	{
		void Enqueue(T item);
	}

	/// <summary>
	/// Readable part of a queue.
	/// </summary>
	public interface IOutputQueue<T>
	{
		T Dequeue();
		T Peek();
		bool Contains(T item);
	}

	/// <summary>
	/// A queue that provides interface segregation for the readable and writable part.
	/// </summary>
	public class Queue<T> : System.Collections.Generic.Queue<T>, IInputQueue<T>, IOutputQueue<T>
	{
		public Queue() : base() { }

		public Queue(int capacity) : base(capacity) { }

		public Queue(IEnumerable<T> collection) : base(collection) { }
	}
}
