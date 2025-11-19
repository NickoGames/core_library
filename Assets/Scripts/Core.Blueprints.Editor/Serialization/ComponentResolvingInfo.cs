using System;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Contains information for resolving an <see cref="IComponentDefinition"/> which type could not be found during deserialization.
	/// </summary>
	public struct ComponentResolvingInfo
	{
		/// <summary>
		/// The name of the component.
		/// </summary>
		public string ComponentName { get; }

		/// <summary>
		/// The method to use for resolving the component.
		/// </summary>
		public ComponentResolvingMethod Method { get; }

		/// <summary>
		/// The new type of <see cref="IComponentDefinition"/> to use for resolving the component type.
		/// </summary>
		public Type NewType { get; }

		public ComponentResolvingInfo(string componentName, ComponentResolvingMethod method, Type newType)
		{
			ComponentName = componentName;
			Method = method;
			NewType = newType;
		}
	}
}
