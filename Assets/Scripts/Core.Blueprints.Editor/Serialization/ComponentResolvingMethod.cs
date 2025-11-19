using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Defines different ways to handle missing types of <see cref="IComponentDefinition"/> when deserializing an <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public enum ComponentResolvingMethod
	{
		/// <summary>
		/// The component will be deleted from the blueprint.
		/// </summary>
		Delete = 0,

		/// <summary>
		/// The type of the component will be changed to another type.
		/// </summary>
		ChangeType = 1
	}
}
