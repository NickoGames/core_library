using System;
using System.Reflection;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Represents an <see cref="FieldInfo"/> that could not be loaded because the serialized field of the <see cref="IComponentDefinition"/> could not be found in its <see cref="Type"/>.
	/// There is only one <see cref="InvalidFieldInfo"/> per field type, even multiple <see cref="InheritanceBlueprintDefinition"/>s had the component with the invalid field.
	/// </summary>
	public class InvalidFieldInfo
	{
		/// <summary>
		/// The type of the <see cref="IComponentDefinition"/> that contains the field.
		/// </summary>
		public Type ComponentType { get; }

		/// <summary>
		/// The name of the field.
		/// </summary>
		public string Name { get; }

		public InvalidFieldInfo(Type componentType, string name)
		{
			ComponentType = componentType;
			Name = name;
		}
	}
}
