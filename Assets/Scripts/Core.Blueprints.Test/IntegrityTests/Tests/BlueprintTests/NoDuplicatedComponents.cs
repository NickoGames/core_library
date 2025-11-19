using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class NoDuplicatedComponents : BlueprintDefinitionTest
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			return target.definition.components.Length > 0;
		}

		/// <inheritdoc />
		public override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			HashSet<Type> componentTypes = new();
			HashSet<Type> duplicatedTypes = new();

			foreach (IComponentDefinition component in target.definition.components)
			{
				Type componentType = component.GetType();

				if (componentTypes.Contains(componentType))
				{
					if (!duplicatedTypes.Contains(componentType))
					{
						duplicatedTypes.Add(componentType);
					}
					continue;
				}

				componentTypes.Add(componentType);
			}

			if (duplicatedTypes.Count > 0)
			{
				failResult = new BlueprintDefinitionFailResult(
					nameof(NoDuplicatedComponents),
					target,
					"The blueprint has multiple components of the same type.",
					$"Blueprint has {duplicatedTypes.Count} duplicated component(s): {string.Join(',', duplicatedTypes.Select(x => x.Name))}");
				return true;
			}

			failResult = null;
			return false;
		}
	}
}
