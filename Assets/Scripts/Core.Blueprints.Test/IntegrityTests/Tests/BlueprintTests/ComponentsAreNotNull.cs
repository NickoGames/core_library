using System;
using Core.Blueprints.Inheritance;
namespace Core.Blueprints.Test.IntegrityTests.Tests.BlueprintTests
{
	public class ComponentsAreNotNull : BlueprintDefinitionTest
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
			int nullComponents = 0;
			foreach (IComponentDefinition component in target.definition.components)
			{
				if (component is null)
				{
					nullComponents++;
				}
			}

			if (nullComponents > 0)
			{
				var fix = new FixMethod(
					"Remove all null components.",
					"This is going to remove all components that are null.",
					(onSucceed, onFailed) => RemoveNullComponents(target, nullComponents, onSucceed, onFailed));

				failResult = new BlueprintDefinitionFailResult(
					nameof(ComponentsAreNotNull),
					target,
					"Blueprint has null components",
					$"The blueprint {target.definition.name} has {nullComponents} component that are null.",
					fix);
				return true;
			}

			failResult = null;
			return false;
		}

		private static void RemoveNullComponents(
			InheritanceBlueprintDefinition target,
			int nullComponents,
			Action onSucceed,
			Action onFailed)
		{
			try
			{
				var result = new IComponentDefinition[target.definition.components.Length - nullComponents];

				int index = 0;
				for (int i = 0; i < target.definition.components.Length; i++)
				{
					if (target.definition.components[i] != null)
					{
						result[index] = target.definition.components[i];
					}

					index++;
				}

				onSucceed.Invoke();
			}
			catch
			{
				onFailed.Invoke();
			}
		}
	}
}
