using System.Collections.Generic;
using System.Reflection;

namespace Core.Blueprints.Inheritance
{
	/// <summary>
	/// A <see cref="BlueprintDefinition"/> with additional information about the inheritance of the blueprint.
	/// </summary>
	public class InheritanceBlueprintDefinition
	{
		public BlueprintDefinition definition;

		/// <summary>
		/// Fields of the <see cref="IComponentDefinition"/>s in <see cref="BlueprintDefinition.components"/> that contain a set value.
		/// </summary>
		public HashSet<FieldInfo> setFields;
	}
}