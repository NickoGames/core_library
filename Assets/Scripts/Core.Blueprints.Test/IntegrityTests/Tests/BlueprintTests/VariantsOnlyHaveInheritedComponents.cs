using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class VariantsOnlyHaveInheritedComponents : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.VariantsOnly;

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
			HashSet<Type> parentComponentTypes = new();
			InheritanceBlueprintDefinition parent = context.GetBlueprint(target.definition.parentId);
			foreach (IComponentDefinition parentComponent in parent.definition.components)
			{
				Type componentType = parentComponent.GetType();
				parentComponentTypes.Add(componentType);
			}

			HashSet<Type> variantOnlyComponentTypes = new();
			foreach (IComponentDefinition variantComponent in target.definition.components)
			{
				Type componentType = variantComponent.GetType();
				if (!parentComponentTypes.Contains(componentType))
				{
					variantOnlyComponentTypes.Add(componentType);
				}
			}

			if (variantOnlyComponentTypes.Count > 0)
			{
				failResult = new BlueprintDefinitionFailResult(
					nameof(VariantsOnlyHaveInheritedComponents),
					target,
					$"{variantOnlyComponentTypes.Count} not inherited component(s).",
					$"The variant has {variantOnlyComponentTypes.Count} components that are not inherited; {string.Join(", ", variantOnlyComponentTypes.Select(x => x.Name))}.");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
