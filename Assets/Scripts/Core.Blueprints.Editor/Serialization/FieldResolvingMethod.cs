using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Defines different ways to handle missing field of an <see cref="IComponentDefinition"/> when deserializing an <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public enum FieldResolvingMethod
	{
		/// <summary>
		/// The field will be deleted.
		/// </summary>
		Delete = 0,

		/// <summary>
		/// The type be changed to another field.
		/// </summary>
		ChangeField = 1
	}
}
