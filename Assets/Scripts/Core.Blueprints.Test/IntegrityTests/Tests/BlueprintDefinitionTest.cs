using System;
using Core.Blueprints.Inheritance;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on a single <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	/// <remarks>
	/// This class automatically filters by th <see cref="TargetFilter"/>.
	/// </remarks>
	public abstract class BlueprintDefinitionTest
		: ITest<InheritanceBlueprintDefinition, IBlueprintTestContext,
			IBlueprintDefinitionFailResult>
	{
		/// <summary>
		/// The filter for the <see cref="InheritanceBlueprintDefinition"/> to run on.
		/// </summary>
		/// <remarks>
		/// The default is <see cref="TargetFilter.All"/>.
		/// </remarks>
		protected virtual TargetFilter TargetFilter { get; set; } = TargetFilter.All;

		/// <inheritdoc />
		public bool CanRun(InheritanceBlueprintDefinition target, IBlueprintTestContext context)
		{
			switch (TargetFilter)
			{
				case TargetFilter.All:
					return CanRunAt(target, context);

				case TargetFilter.ParentsOnly:
					if (context.BlueprintHasChildren(target) || context.BlueprintHasVariants(target))
					{
						return CanRunAt(target, context);
					}
					return false;

				case TargetFilter.ChildrenOnly:
					if (target.definition.parentId != BlueprintId.Invalid &&
					    !context.BlueprintHasChildren(target) && 
					    target.definition.variantId == VariantId.Invalid)
					{
						return CanRunAt(target, context);
					}
					return false;

				case TargetFilter.VariantsOnly:
					if (target.definition.variantId != VariantId.Invalid)
					{
						return CanRunAt(target, context);
					}
					return false;

				case TargetFilter.ChildrenAndVariants:
					if (target.definition.parentId != BlueprintId.Invalid &&
					    !context.BlueprintHasChildren(target) ||
					    target.definition.variantId != VariantId.Invalid)
					{
						return CanRunAt(target, context);
					}
					return false;

				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		/// <inheritdoc cref="ITest{TTarget,TContext,TFailResult}.CanRun"/>>.
		protected abstract bool CanRunAt(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context);

		/// <inheritdoc />
		public abstract bool Run(
			InheritanceBlueprintDefinition target,
			IBlueprintTestContext context,
			out IBlueprintDefinitionFailResult failResult);
	}
}
