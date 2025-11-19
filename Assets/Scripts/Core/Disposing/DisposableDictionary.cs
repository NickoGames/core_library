using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Core.Disposing
{
	/// <summary>
	/// A dictionary of disposable values that provides a save way to <see cref="Dispose"/> all value entries.
	/// </summary>
	public class DisposableDictionary<TKey, TDisposableValue> : Dictionary<TKey, TDisposableValue>, IDisposable
		where TDisposableValue : IDisposable
	{
		/// <summary>
		/// Disposes all values and clears afterwards.
		/// </summary>
		/// <exception cref="AggregateException">Thrown when at least one entry throws an exception during disposal. Contains all exceptions thrown during disposal.</exception>
		public void Dispose()
		{
			AggregateException exception = null;

			while (Count > 0)
			{
				using Enumerator enumerator = GetEnumerator();
				_ = enumerator.MoveNext();

				try
				{
					enumerator.Current.Value.Dispose();
				}
				catch (Exception e)
				{
					exception = new AggregateException(exception ?? e);
				}

				Remove(enumerator.Current.Key);
			}

			Debug.Assert(Count == 0);

			if (exception != null)
			{
				throw exception.Flatten();
			}
		}
	}
}
