using System;
using System.Reflection;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Contains information for resolving field of an <see cref="IComponentDefinition"/> that could not be found during deserialization.
	/// </summary>
	public struct FieldResolvingInfo
	{
		/// <summary>
		/// The type of the <see cref="IComponentDefinition"/> the field belongs to.
		/// </summary>
		public Type ComponentType { get; }

		/// <summary>
		/// The name of the field.
		/// </summary>
		public string FieldName { get; }

		/// <summary>
		/// The method to use for resolving the field.
		/// </summary>
		public FieldResolvingMethod Method { get; }

		/// <summary>
		/// The new field of the <see cref="IComponentDefinition"/> to use for resolving the component field.
		/// </summary>
		public FieldInfo NewField { get; }

		public FieldResolvingInfo(Type componentType, string fieldName, FieldResolvingMethod method, FieldInfo newField)
		{
			ComponentType = componentType;
			FieldName = fieldName;
			Method = method;
			NewField = newField;
		}
	}
}
