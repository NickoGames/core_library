namespace Core.Collections
{
	/// <summary>
	/// Stack implementation with size limitation. <br/>
	/// If stack is full drops bottom element on push.
	/// </summary>
	/// <remarks>
	/// Default size is 10.
	/// </remarks>
	/// <typeparam name="T">Stack type</typeparam>
	public class DropOutStack<T>
	{
		private const uint DefaultSize = 10;
		
		private readonly T[] elements;

		private int top;
		
		public DropOutStack() : this(DefaultSize) { }

		public DropOutStack(uint size)
		{
			elements = new T[size];
			top = 0;
		}
		
		public bool TryPeek(out T element)
		{
			element = Peek();
			return element != null;
		}
			
		public T Peek()
		{
			return elements[top];
		}

		public bool TryPop(out T element)
		{
			element = Pop();
			return element != null;
		}

		public T Pop()
		{
			top = top == 0 ? 0 : top - 1;
			T result = elements[top];
			return result;
		}

		public void Push(T element)
		{
			elements[top] = element;
			top = (top + 1) % elements.Length;
		}
	}
}
