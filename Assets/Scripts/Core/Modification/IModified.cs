using System.Collections.Generic;
using Core.Events;

namespace Core.Modification
{
	/// <summary>
	/// Provides readonly access to a <see cref="TValue"/> that can be modified.
	/// </summary>
	/// <typeparam name="TValue">The type of the value that can be modified.</typeparam>
	/// <typeparam name="TModification">The type of the modifications that can be applied to the value.</typeparam>
	public interface IModified<out TValue, out TModification>
	{
		/// <summary>
		/// Will be called when the <see cref="Value"/> has changed based on a modification.
		/// </summary>
		IEvent OnModified { get; }

		/// <summary>
		/// The current modified value.
		/// </summary>
		TValue Value { get; }

		/// <summary>
		/// The base value that has been modified.
		/// </summary>
		TValue BaseValue { get; }

		/// <summary>
		/// All current modifications.
		/// </summary>
		IEnumerable<TModification> Modifications { get; }
	}
}
