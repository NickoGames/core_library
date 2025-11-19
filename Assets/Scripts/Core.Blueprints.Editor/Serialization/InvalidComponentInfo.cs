using System;
using System.Collections.Generic;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Represents an <see cref="IComponentDefinition"/> with <see cref="InvalidFieldInfo"/>s.<br/>
	/// There is only one <see cref="InvalidComponentInfo"/> per component type, even multiple <see cref="InheritanceBlueprintDefinition"/>s had the invalid component.
	/// </summary>
	public class InvalidComponentInfo
	{
		/// <summary>
		/// The type of the <see cref="IComponentDefinition"/>.
		/// </summary>
		public Type Type { get; }

		/// <summary>
		/// All <see cref="InvalidFieldInfo"/>s that could not be loaded.
		/// </summary>
		public IEnumerable<InvalidFieldInfo> Fields => fields;
		private readonly List<InvalidFieldInfo> fields = new();

		public InvalidComponentInfo(Type type, IEnumerable<InvalidFieldInfo> fields)
		{
			Type = type;

			foreach (InvalidFieldInfo field in fields)
			{
				AddField(field);
			}
		}

		public void AddField(InvalidFieldInfo field)
		{
			fields.Add(field);
		}
	}
}
