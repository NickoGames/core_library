using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Inheritance.Serialization;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Represents an <see cref="IComponentDefinition"/> that could not be loaded because the serialized <see cref="System.Type"/> of the component could not be found.<br/>
	/// There is only one <see cref="InvalidComponentInfo"/> per component type, even multiple <see cref="InheritanceBlueprintDefinition"/>s had the invalid component.
	/// </summary>
	public class MissingComponentInfo
	{
		/// <summary>
		/// The name of the component.
		/// </summary>
		/// <remarks>
		/// The <see cref="InheritanceBlueprintConverter"/> does only store the <see cref="System.Type.Name"/> of the component.
		/// </remarks>
		public string Name { get; }

		/// <summary>
		/// The names of all serialized fields of the component that could not be loaded.
		/// </summary>
		public IEnumerable<string> Fields => fields;

		private readonly HashSet<string> fields = new();

		public MissingComponentInfo(string name, IEnumerable<string> fields)
		{
			Name = name;

			foreach (string fieldName in fields)
			{
				AddField(fieldName);
			}
		}

		public void AddField(string fieldName)
		{
			if (!fields.Contains(fieldName))
			{
				fields.Add(fieldName);
			}
		}
	}
}
