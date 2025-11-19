using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class NoDuplicatedComponentsTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.All;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return target.ComponentCount > 1;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			HashSet<Type> componentTypes = new();
			HashSet<Type> duplicatedTypes = new();

			foreach (IComponentModel component in target.GetComponents())
			{
				Type definitionType = component.DefinitionType;

				if (componentTypes.Contains(definitionType))
				{
					if (!duplicatedTypes.Contains(definitionType))
					{
						duplicatedTypes.Add(definitionType);
					}
					continue;
				}

				componentTypes.Add(definitionType);
			}

			if (duplicatedTypes.Count > 0)
			{
				failDetails = new FailDetails(
					"The blueprint has multiple components of the same type.",
					$"Blueprint has {duplicatedTypes.Count} duplicated component(s): {string.Join(',', duplicatedTypes.Select(x => x.Name))}");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
