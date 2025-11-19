using System;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on an <see cref="IComponentDefinition"/> of an <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	/// <typeparam name="TComponent">The type of the component to test.</typeparam>
	/// <remarks>
	/// This class already uses the <see cref="CanRunAt(InheritanceBlueprintDefinition, IBlueprintTestContext)"/> method to only to run on <see cref="InheritanceBlueprintDefinition"/> that do have a <see cref="TComponent"/>.
	/// </remarks>
	public abstract class ComponentTest<TComponent> : BlueprintDefinitionTest
		where TComponent : IComponentDefinition
	{
		/// <inheritdoc />
		protected override bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context)
		{
			foreach (IComponentDefinition component in target.definition.components)
			{
				if (component is TComponent asComponent)
				{
					return CanRunAt(target, asComponent, context);
				}
			}

			return false;
		}

		/// <summary>
		/// Determines whether the test can run on the <see cref="component"/>.
		/// </summary>
		/// <returns>True if the test can run.</returns>
		protected abstract bool CanRunAt(
			InheritanceBlueprintDefinition target,
			TComponent component,
			IBlueprintTestContext context);

		/// <inheritdoc />
		public sealed override bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult)
		{
			foreach (IComponentDefinition component in target.definition.components)
			{
				if (component is TComponent asTargetComponent)
				{
					if (Run(asTargetComponent, target, context, out IComponentDefinitionFailResult componentFailResult))
					{
						failResult = componentFailResult;
						return true;
					}

					failResult = null;
					return false;
				}
			}

			throw new ArgumentException(
				$"The ComponentTest {GetType().Name} did not find any component of type {typeof(TComponent).Name}.");
		}

		/// <summary>
		/// Runs the test on the given <see cref="component"/> of the given <see cref="owner"/>.
		/// </summary>
		/// <param name="component">Component to test.</param>
		/// <param name="owner"><see cref="InheritanceBlueprintDefinition"/> that owns the <see cref="component"/>.</param>
		/// <param name="context">The context of the target.</param>
		/// <param name="failResult">The result in case the test failed.</param>
		/// <returns>True in case the test failed and <see cref="failResult"/> was set.</returns>
		protected abstract bool Run(
			TComponent component,
			InheritanceBlueprintDefinition owner,
			IBlueprintTestContext context,
			out IComponentDefinitionFailResult failResult);
	}
}
