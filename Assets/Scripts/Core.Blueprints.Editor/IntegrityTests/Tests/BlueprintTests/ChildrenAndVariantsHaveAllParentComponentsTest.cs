using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests.BlueprintTests
{
	public class ChildrenAndVariantsHaveAllParentComponentsTest : BlueprintTest
	{
		/// <inheritdoc />
		protected override TargetFilter TargetFilter => TargetFilter.ChildrenAndVariants;

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			// a child without a parent would be a blueprint on the first layer without any children itself.
			return target.ParentId != BlueprintId.Invalid;
		}

		/// <inheritdoc />
		protected override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails)
		{
			HashSet<Type> childComponentTypes = new();

			foreach (IComponentModel childComponent in target.GetComponents())
			{
				childComponentTypes.Add(childComponent.DefinitionType);
			}

			HashSet<Type> notInheritedComponents = new();
			foreach (IComponentModel parentComponent in target.GetParent().GetComponents())
			{
				if (!childComponentTypes.Contains(parentComponent.DefinitionType))
				{
					notInheritedComponents.Add(parentComponent.DefinitionType);
				}
			}

			if (notInheritedComponents.Count > 0)
			{
				failDetails = new FailDetails(
					$"{notInheritedComponents.Count} Component(s) not inherited.",
					$"The blueprint does not inherited {notInheritedComponents.Count} components from its parent: {string.Join(", ", notInheritedComponents.Select(x => x.Name))}.");
				return true;
			}

			failDetails = FailDetails.None;
			return false;
		}
	}
}
