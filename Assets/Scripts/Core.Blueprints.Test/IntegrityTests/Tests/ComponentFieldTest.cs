using System.Reflection;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on a single <see cref="FieldInfo"/> of an <see cref="IComponentDefinition"/> of an <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	/// <typeparam name="TComponent">The type of the component to test.</typeparam>
	/// <typeparam name="TFieldValue">The type of the value that is stored in the <see cref="TargetField"/>.</typeparam>
	public abstract class ComponentFieldTest<TComponent, TFieldValue> : ComponentTest<TComponent>
		where TComponent : IComponentDefinition
	{
		/// <summary>
		/// The <see cref="FieldInfo"/> of the field that should be tested.
		/// </summary>
		protected FieldInfo TargetField { get; }

		protected ComponentFieldTest(FieldInfo targetField)
		{
			TargetField = targetField;
		}

		/// <inheritdoc />
		protected override bool Run(
			TComponent component,
			InheritanceBlueprintDefinition owner,
			IBlueprintTestContext context,
			out IComponentDefinitionFailResult failResult)
		{
			TFieldValue value = GetValue(component, owner, context);
			if (Run(
				    value,
				    component,
				    owner,
				    context,
				    out IComponentDefinitionFieldFailResult fieldFailResult))
			{
				failResult = fieldFailResult;
				return true;
			}

			failResult = null;
			return false;
		}

		private TFieldValue GetValue(
			TComponent component,
			InheritanceBlueprintDefinition owner,
			IBlueprintTestContext context)
		{
			if (owner.setFields.Contains(TargetField))
			{
				return (TFieldValue)TargetField.GetValue(component);
			}

			return owner.definition.parentId == BlueprintId.Invalid
				       ? default
				       : SearchValueInParent(context.GetBlueprint(owner.definition.parentId), context);
		}

		private TFieldValue SearchValueInParent(
			InheritanceBlueprintDefinition parent,
			IBlueprintTestContext context)
		{
			if (parent.setFields.Contains(TargetField))
			{
				foreach (IComponentDefinition component in parent.definition.components)
				{
					if (component is TComponent)
					{
						return (TFieldValue)TargetField.GetValue(component);
					}
				}
			}

			if (parent.definition.parentId == BlueprintId.Invalid)
			{
				return default;
			}

			return SearchValueInParent(context.GetBlueprint(parent.definition.parentId), context);
		}

		/// <summary>
		/// Runs the test on the given <see cref="fieldValue"/> of the <see cref="component"/> of the given <see cref="owner"/>.
		/// </summary>
		/// <param name="fieldValue">The value of the field of the <see cref="component"/>.</param>
		/// <param name="component">Component to test.</param>
		/// <param name="owner"><see cref="InheritanceBlueprintDefinition"/> that owns the <see cref="component"/>.</param>
		/// <param name="context">The context of the target.</param>
		/// <param name="failResult">The result in case the test failed.</param>
		/// <returns>True in case the test failed and <see cref="failResult"/> was set.</returns>
		/// <remarks>
		/// The <see cref="fieldValue"/> will contain the inherited value in case the <see cref="component"/> does not define a value.
		/// </remarks>
		protected abstract bool Run(
			TFieldValue fieldValue,
			TComponent component,
			InheritanceBlueprintDefinition owner,
			IBlueprintTestContext context,
			out IComponentDefinitionFieldFailResult failResult);
	}
}
