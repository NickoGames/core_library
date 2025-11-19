using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on a single <see cref="IFieldModel"/> of an <see cref="IComponentModel"/> of an <see cref="IBlueprintModel"/>.
	/// </summary>
	/// <typeparam name="TComponent">The type of the component to test.</typeparam>
	/// <typeparam name="TReadOnlyComponent">The readonly type of the <see cref="TComponent"/>.</typeparam>
	/// <typeparam name="TFieldValue">The type of the value that is stored in the <see cref="TargetField"/>.</typeparam>
	public abstract class FieldTest<TComponent, TReadOnlyComponent, TFieldValue>
		: BaseBlueprintTest
		where TComponent : class, TReadOnlyComponent
		where TReadOnlyComponent : class, IComponentDefinition
	{
		/// <summary>
		/// The <see cref="FieldInfo"/> of the field that should be tested.
		/// </summary>
		protected FieldInfo TargetField { get; }

		protected FieldTest(FieldInfo targetField)
		{
			TargetField = targetField;
		}

		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return TryGetComponent(target.Id, context, out TComponent component) && CanRunInternal(component, context);
		}

		/// <inheritdoc cref="BaseBlueprintTest.CanRunInternal"/>
		protected abstract bool CanRunInternal(
			TReadOnlyComponent component,
			BlueprintCatalogModel context);

		/// <inheritdoc />
		protected sealed override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out IBlueprintTestFailResult failResult)
		{
			if (!target.TryGetComponent(typeof(TComponent), out IComponentModel component)
			    || !component.TryGetField(TargetField, out IFieldModel field))
			{
				failResult = null;
				return false;
			}

			var value = (TFieldValue)field.CalculateValue();
			if (!RunInternal(
				    value,
				    context,
				    out FailDetails failDetails))
			{
				failResult = null;
				return false;
			}

			var fixMethods = new List<FieldFixMethod<TFieldValue>>();
			foreach (IFieldFixMethod fixMethod in failDetails.Fixes)
			{
				fixMethods.Add(new FieldFixMethod<TFieldValue>(field, fixMethod));
			}

			failResult = new FieldTestFailResult(
				GetType().Name,
				field,
				component,
				target,
				failDetails.Message,
				failDetails.Details,
				fixMethods.ToArray());
			return true;
		}

		/// <inheritdoc cref="BaseBlueprintTest.Run"/>
		protected abstract bool RunInternal(
			TFieldValue fieldValue,
			IBlueprintCatalog context,
			out FailDetails failDetails);

		/// <summary>
		/// Information about a failed <see cref="FieldTest{TComponent,TReadOnlyComponent,TFieldValue}.<br/>
		/// This class only contains the specific information about the failed test. 
		/// </summary>
		protected struct FailDetails
		{
			/// <inheritdoc cref="IBlueprintTestFailResult.Message"/>.
			public string Message { get; }

			/// <inheritdoc cref="IBlueprintTestFailResult.Details"/>.
			public string Details { get; }

			/// <inheritdoc cref="IBlueprintTestFailResult.Fixes"/>.
			public IFieldFixMethod[] Fixes { get; }

			public FailDetails(string message, string details)
			{
				Message = message;
				Details = details;
				Fixes = Array.Empty<IFieldFixMethod>();
			}

			public FailDetails(string message, string details, params IFieldFixMethod[] fixes)
			{
				Message = message;
				Details = details;
				Fixes = fixes;
			}

			/// <summary>
			/// Default value in case the test did not fail.
			/// </summary>
			public static FailDetails None => new FailDetails();
		}

		/// <summary>
		/// This is the real <see cref="IFixMethod"/> for the tests.<br/>
		/// Its capable of using the <see cref="AutomaticFieldFix{TFieldValue}"/> and the <see cref="InteractiveFieldFix{TFieldValue}"/> to apply the fixes on the field.<br/>
		/// Its is necessary separate the actual fix because the test implementations wont have access to the <see cref="IFieldModel"/> of the field to fix.
		/// </summary>
		private class FieldFixMethod<TFieldValue> : IFixMethod
		{
			/// <inheritdoc />
			public string Caption { get; }

			/// <inheritdoc />
			public string Details { get; }

			private readonly IFieldModel fieldModel;
			private readonly Func<TFieldValue> automaticFixMethod;
			private readonly InteractiveFieldFixDelegate<TFieldValue> interactiveFixDelegate;

			public FieldFixMethod(
				IFieldModel fieldModel,
				IFieldFixMethod fixMethod)
			{
				Caption = fixMethod.Caption;
				Details = fixMethod.Details;

				this.fieldModel = fieldModel;

				switch (fixMethod)
				{
					case AutomaticFieldFix<TFieldValue> automaticFix:
						automaticFixMethod = automaticFix.FixMethod;
						break;

					case InteractiveFieldFix<TFieldValue> interactiveFix:
						interactiveFixDelegate = interactiveFix.FixDelegate;
						break;
				}
			}

			/// <inheritdoc />
			public void Run(Action onSucceed, Action onFailed)
			{
				if (automaticFixMethod != null)
				{
					TFieldValue newValue = automaticFixMethod();
					fieldModel.SetValue(newValue);

					onSucceed.Invoke();
				}
				else
				{
					interactiveFixDelegate(
						newValue =>
						{
							fieldModel.SetValue(newValue);
							onSucceed.Invoke();
						},
						onFailed);
				}
			}
		}
	}
}
