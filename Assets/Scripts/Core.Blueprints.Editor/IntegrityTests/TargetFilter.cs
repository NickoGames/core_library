namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Filter for the targets of the <see cref="BaseBlueprintTest"/> to run on.
	/// </summary>
	public enum TargetFilter
	{
		/// <summary>
		/// All blueprints.
		/// </summary>
		All = 0,

		/// <summary>
		/// Only blueprints with children or variants.
		/// </summary>
		ParentsOnly = 1,

		/// <summary>
		/// Only on children of blueprints that do not have children.
		/// </summary>
		ChildrenOnly = 2,

		/// <summary>
		/// Only on variants of blueprints
		/// </summary>
		VariantsOnly = 3,

		/// <summary>
		/// <see cref="ChildrenOnly"/> and <see cref="VariantsOnly"/>.
		/// </summary>
		ChildrenAndVariants = 4
	}
}
