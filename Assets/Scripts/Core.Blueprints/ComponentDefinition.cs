using System;

namespace Core.Blueprints
{
	/// <inheritdoc cref="IComponentDefinition"/>
	/// <typeparam name="TReadOnlyInterface">The interface which grants read-only access to the data class.</typeparam>
	public abstract class ComponentDefinition<TReadOnlyInterface> : IComponentDefinition
	{
		/// <inheritdoc />
		public Type ReadOnlyType => typeof(TReadOnlyInterface);
	}
}
