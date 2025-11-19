using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class ParentExistsTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.All;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return target.ParentId != BlueprintId.Invalid;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			if (!context.TryGetBlueprint(target.ParentId, out IBlueprint parentBlueprint))
			{
				failDetails = new FailDetails(
					"Parent is missing.",
					$"The parent of the blueprint with id {target.ParentId.StringValue} does not exist.");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
