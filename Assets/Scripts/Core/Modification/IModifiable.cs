using System;
using System.Collections.Generic;

namespace Core.Modification
{
	/// <summary>
	/// Provides methods to add and remove modifications from an <see cref="IModified{TValue,TModification}"/>.
	/// </summary>
	/// <typeparam name="TValue">The type of the value that can be modified.</typeparam>
	/// <typeparam name="TModification">The type of the modifications that can be applied to the value.</typeparam>
	public interface IModifiable<TValue, TModification> : IModified<TValue, TModification>
	{
		/// <summary>
		/// Sets the <see cref="IModified{TValue,TModification}.BaseValue"/>.
		/// </summary>
		/// <remarks>
		/// This will also call the <see cref="IModified{TValue,TModification}.OnModified"/> event since the total value will change.
		/// </remarks>
		void SetBaseValue(TValue baseValue);

		/// <summary>
		/// Adds a new modification to the <see cref="IModified{TValue,TModification}.BaseValue"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="IModified{TValue,TModification}.OnModified"/> event.
		/// </remarks>
		/// <exception cref="ArgumentException">In case the modification has already been added.</exception>
		void AddModification(TModification modification);

		/// <summary>
		/// Adds a collection new modification to the <see cref="IModified{TValue,TModification}.BaseValue"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="IModified{TValue,TModification}.OnModified"/> event once.
		/// </remarks>
		/// <exception cref="ArgumentException">In case a modification has already been added.</exception>
		void AddModifications(IEnumerable<TModification> modifications);

		/// <summary>
		/// Removes a modification from the <see cref="IModified{TValue,TModification}.BaseValue"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="IModified{TValue,TModification}.OnModified"/> event.
		/// </remarks>
		/// <exception cref="ArgumentException">In case the modification has not been added before.</exception>
		void RemoveModification(TModification modification);

		/// <summary>
		/// Removes a collection new modification from the <see cref="IModified{TValue,TModification}.BaseValue"/>.
		/// </summary>
		/// <remarks>
		/// This will call the <see cref="IModified{TValue,TModification}.OnModified"/> event once.
		/// </remarks>
		/// <exception cref="ArgumentException">In case a modification has not been added before.</exception>
		void RemoveModifications(IEnumerable<TModification> modifications);
	}
}
