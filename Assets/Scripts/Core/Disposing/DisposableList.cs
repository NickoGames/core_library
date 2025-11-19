using System;
using System.Collections.Generic;

namespace Core.Disposing
{
	/// <summary>
	/// A list of disposables that provides a save way to <see cref="Dispose"/> all entries.
	/// </summary>
	public class DisposableList<T> : List<T>, IDisposable
		where T : IDisposable
	{
		/// <summary>
		/// Disposes all entries in reverse order and clears afterwards. (Last added entries are disposed first.)
		/// </summary>
		/// <exception cref="AggregateException">Thrown when at least one entry throws an exception during disposal. Contains all exceptions thrown during disposal.</exception>
		public void Dispose()
		{
			AggregateException exception = null;
			for (int i = Count; i-- > 0; /*empty*/)
			{
				try
				{
					this[i]?.Dispose();
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}
			}

			Clear();

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}
}
