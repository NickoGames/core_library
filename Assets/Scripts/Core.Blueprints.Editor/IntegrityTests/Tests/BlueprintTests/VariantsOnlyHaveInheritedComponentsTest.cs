using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class VariantsOnlyHaveInheritedComponentsTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.VariantsOnly;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return true;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			HashSet<Type> parentComponentTypes = new();

			foreach (IComponentModel parentComponent in target.GetParent().GetComponents())
			{
				parentComponentTypes.Add(parentComponent.DefinitionType);
			}

			HashSet<Type> variantOnlyComponentTypes = new();
			foreach (IComponentModel variantComponent in target.GetComponents())
			{
				if (!parentComponentTypes.Contains(variantComponent.DefinitionType))
				{
					variantOnlyComponentTypes.Add(variantComponent.DefinitionType);
				}
			}

			if (variantOnlyComponentTypes.Count > 0)
			{
				failDetails = new FailDetails(
					$"{variantOnlyComponentTypes.Count} not inherited component(s).",
					$"The variant has {variantOnlyComponentTypes.Count} components that are not inherited; {string.Join(", ", variantOnlyComponentTypes.Select(x => x.Name))}.");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
