using System;

namespace Core.Blueprints
{
	/// <summary>
	/// Declares a the data part of a component which does not change during runtime.<br/>
	/// </summary>
	/// <seealso cref="ComponentDefinition{TReadOnlyInterface}"/>
	public interface IComponentDefinition
	{
		/// <summary>
		/// The <see cref="Type"/> of the interface which grants read-only access to the data class.
		/// </summary>
		Type ReadOnlyType { get; }
	}
}
