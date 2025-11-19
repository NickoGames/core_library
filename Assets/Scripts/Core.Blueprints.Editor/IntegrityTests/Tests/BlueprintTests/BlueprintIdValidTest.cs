using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class BaseBlueprintIdValidTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.All;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return target.Id == BlueprintId.Invalid;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			failDetails = new FailDetails(
				"Id is invalid.",
				$"The {nameof(BlueprintId)} of the blueprint is {nameof(BlueprintId.Invalid)}.");
			return true;
		}
	}
}
