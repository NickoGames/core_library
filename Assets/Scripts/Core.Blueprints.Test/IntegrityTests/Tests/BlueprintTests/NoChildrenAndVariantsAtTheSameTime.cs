using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class NoChildrenAndVariantsAtTheSameTime : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return true;
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			bool hasChildren = context.BlueprintHasChildren(target);
			bool hasVariants = context.BlueprintHasVariants(target);

			if (hasChildren && hasVariants)
			{
				failResult = new BlueprintDefinitionFailResult(
					nameof(NoChildrenAndVariantsAtTheSameTime),
					target,
					"Blueprint has children and variants.",
					$"Blueprint has {context.GetBlueprintChildCount(target)} children and {context.GetBlueprintVariantCount(target)} variants. "
					+ "Blueprints cannot have children and variants at the same time.");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
