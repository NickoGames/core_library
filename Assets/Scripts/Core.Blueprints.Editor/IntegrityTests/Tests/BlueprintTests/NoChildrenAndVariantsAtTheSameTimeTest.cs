using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class NoChildrenAndVariantsAtTheSameTimeTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.All;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return true;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			bool hasChildren = target.ChildCount > 0;
			bool hasVariants = target.VariantCount > 0;

			if (hasChildren && hasVariants)
			{
				failDetails = new FailDetails(
					"Blueprint has children and variants.",
					$"Blueprint has {target.ChildCount} children and {target.VariantCount} variants. "
					+ "Blueprints cannot have children and variants at the same time.");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
