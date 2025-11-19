using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class SetFieldsIsNotNull : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return target.setFields == null;
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			failResult = new BlueprintDefinitionFailResult(
				nameof(SetFieldsIsNotNull),
				target,
				$"{nameof(InheritanceBlueprintDefinition.setFields)} is null.",
				$"The {nameof(InheritanceBlueprintDefinition.setFields)} field is null.");
			return true;
		}
	}
}
