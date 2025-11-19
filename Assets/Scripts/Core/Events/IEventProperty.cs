using System;

namespace Core.Events
{
	/// <inheritdoc cref="IEventProperty{TValue}"/>
	public interface IEventProperty : IMultiRegisterEvent { }

	/// <summary>
	/// Holds a value and invokes all registered listeners when the value changes.
	/// </summary>
	/// <typeparam name="TValue">The type of value held.</typeparam>
	public interface IEventProperty<out TValue> : IEventProperty, IMultiRegisterEvent<TValue>
		where TValue : IEquatable<TValue>
	{
		TValue Value { get; }
	}
}
