using System.Collections.Generic;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class NoDuplicatedVariantIdsTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.All;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return target.VariantCount > 1;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			HashSet<string> variantIds = new();
			HashSet<string> duplicatedVariantIds = new();

			foreach (IBlueprintModel variant in target.Variants)
			{
				VariantId variantId = variant.VariantId;

				if (variantIds.Contains(variantId.StringValue))
				{
					if (!duplicatedVariantIds.Contains(variantId.StringValue))
					{
						duplicatedVariantIds.Add(variantId.StringValue);
					}
				}
				else
				{
					variantIds.Add(variantId.StringValue);
				}
			}

			if (duplicatedVariantIds.Count > 0)
			{
				failDetails = new FailDetails(
					"Blueprint has duplicated variant ids.",
					$"Blueprint has {duplicatedVariantIds.Count} variant(s) with duplicated id: {string.Join(',', duplicatedVariantIds)}.");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
