using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class ChildrenAndVariantsHaveAllParentComponents : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.ChildrenAndVariants;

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
			HashSet<Type> childComponentTypes = new();

			foreach (IComponentDefinition childComponent in target.definition.components)
			{
				Type componentType = childComponent.GetType();
				childComponentTypes.Add(componentType);
			}

			InheritanceBlueprintDefinition parent = context.GetBlueprint(target.definition.parentId);
			HashSet<Type> notInheritedComponents = new();
			foreach (IComponentDefinition parentComponent in parent.definition.components)
			{
				Type componentType = parentComponent.GetType();
				if (!childComponentTypes.Contains(componentType))
				{
					notInheritedComponents.Add(componentType);
				}
			}

			if (notInheritedComponents.Count > 0)
			{
				failResult = new BlueprintDefinitionFailResult(
					nameof(ChildrenAndVariantsHaveAllParentComponents),
					target,
					$"{notInheritedComponents.Count} Component(s) not inherited.",
					$"The blueprint does not inherited {notInheritedComponents.Count} components from its parent: {string.Join(", ", notInheritedComponents.Select(x => x.Name))}.");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
