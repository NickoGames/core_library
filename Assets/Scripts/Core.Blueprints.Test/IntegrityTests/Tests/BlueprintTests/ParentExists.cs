using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class ParentExists : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return target.definition.parentId != BlueprintId.Invalid;
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			if (!context.BlueprintExists(target.definition.parentId))
			{
				failResult = new BlueprintDefinitionFailResult(
					nameof(ParentExists),
					target,
					"Parent is missing.",
					$"The parent of the blueprint with id {target.definition.parentId.StringValue} is missing.");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
