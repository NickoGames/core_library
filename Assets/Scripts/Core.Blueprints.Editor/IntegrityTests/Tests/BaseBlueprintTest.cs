using System;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Inheritance;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on a single <see cref="IBlueprintModel"/>.
	/// </summary>
	/// <remarks>
	/// This class automatically filters the targets by the <see cref="TargetFilter"/> to only run on certain defined blueprints.<br/>
	/// Furthermore it provides an <see cref="IBlueprintCatalog"/> for all its implementations as context.
	/// </remarks>
	public abstract class BaseBlueprintTest : IBlueprintTest
	{
		/// <summary>
		/// The filter for the <see cref="IBlueprintModel"/> to run on.
		/// </summary>
		/// <remarks>
		/// By default the value will be set to <see cref="TargetFilter.All"/> and therefore the tests runs on all blueprints.
		/// </remarks>
		protected abstract TargetFilter TargetFilter { get; }

		/// <inheritdoc />
		public bool CanRun(IBlueprintModel target, BlueprintCatalogModel context)
		{
			switch (TargetFilter)
			{
				case TargetFilter.All:
					return CanRunInternal(target, context);

				case TargetFilter.ParentsOnly:
					if (!target.IsVariant && target.ChildCount == 0)
					{
						return CanRunInternal(target, context);
					}
					return false;

				case TargetFilter.ChildrenOnly:
					if (target.ChildCount == 0 && !target.IsVariant)
					{
						return CanRunInternal(target, context);
					}
					return false;

				case TargetFilter.VariantsOnly:
					if (target.IsVariant)
					{
						return CanRunInternal(target, context);
					}
					return false;

				case TargetFilter.ChildrenAndVariants:
					if (target.ChildCount == 0 || target.IsVariant)
					{
						return CanRunInternal(target, context);
					}
					return false;

				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		/// <inheritdoc cref="ITest{TTarget,TContext,TFailResult}.CanRun"/>>.
		protected abstract bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context);

		/// <inheritdoc />
		public bool Run(
			IBlueprintModel target,
			BlueprintCatalogModel context,
			out IBlueprintTestFailResult failResult)
		{
			var dynamicCatalog = new DynamicBlueprintCatalog(context);
			return RunInternal(target, dynamicCatalog, out failResult);
		}

		/// <inheritdoc cref="IBlueprintTest.Run"/>
		protected abstract bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out IBlueprintTestFailResult failResult);

		/// <summary>
		/// Tries to get the component with the given <see cref="component"/> of the component with the given <see cref="id"/>.
		/// </summary>
		/// <param name="id">Id of the blueprint.</param>
		/// <param name="context">The catalog to get the blueprint from.</param>
		/// <param name="component">The component.</param>
		protected bool TryGetComponent<TComponent>(
			BlueprintId id,
			BlueprintCatalogModel context,
			out TComponent component)
			where TComponent : class, IComponentDefinition
		{
			if (context.TryGetBlueprint(id, out InheritanceBlueprintDefinition blueprint))
			{
				Type componentType = typeof(TComponent);
				foreach (IComponentDefinition componentInBlueprint in blueprint.definition.components)
				{
					if (componentInBlueprint.GetType() == componentType)
					{
						component = (TComponent)componentInBlueprint;
						return true;
					}
				}
			}

			component = null;
			return false;
		}
	}
}
