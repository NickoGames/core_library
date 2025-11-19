using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class BlueprintIdValid : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return target.definition.id == BlueprintId.Invalid;
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			failResult = new BlueprintDefinitionFailResult(
				nameof(BlueprintIdValid),
				target,
				"Id is invalid.",
				$"The {nameof(BlueprintId)} of the blueprint is {nameof(BlueprintId.Invalid)}.");
			return true;
		}
	}
}
