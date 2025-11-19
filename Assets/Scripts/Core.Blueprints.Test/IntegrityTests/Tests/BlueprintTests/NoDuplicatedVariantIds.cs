using System.Collections.Generic;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class NoDuplicatedVariantIds : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return context.BlueprintHasVariants(target);
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			IEnumerable<InheritanceBlueprintDefinition> variants = context.GetBlueprintVariants(target);
			HashSet<string> variantIds = new();
			HashSet<string> duplicatedVariantIds = new();

			foreach (InheritanceBlueprintDefinition blueprint in variants)
			{
				VariantId variantId = blueprint.definition.variantId;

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
				failResult = new BlueprintDefinitionFailResult(
					nameof(NoDuplicatedVariantIds),
					target,
					"Blueprint has duplicated variant ids.",
					$"Blueprint has {duplicatedVariantIds.Count} variant(s) with duplicated id: {string.Join(',', duplicatedVariantIds)}.");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
