using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Different types of the <see cref="IComponentModel"/>.
	/// </summary>
	public enum BlueprintSearchFilter 
	{
		/// <summary>
		/// All blueprints.
		/// </summary>
		All = 1,

		/// <summary>
		/// Parents that do not have a parent themselves.
		/// </summary>
		BaseParents = 2,

		/// <summary>
		/// Children that do not have any other children.
		/// </summary>
		FullChildren = 3,

		/// <summary>
		/// Variants.
		/// </summary>
		Variants = 4,

		/// <summary>
		/// <see cref="FullChildren"/> & <see cref="Variants"/>.
		/// </summary>
		FullChildrenAndVariants = 5,
	}
}
