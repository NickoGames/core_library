using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Editor.Models;
using Core.Extensions;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that do run on an <see cref="IComponentModel"/> of an <see cref="IBlueprintModel"/>.
	/// </summary>
	/// <typeparam name="TComponent">The type of the component to test.</typeparam>
	/// <typeparam name="TReadOnlyComponent">The readonly type of the <see cref="TComponent"/>.</typeparam>
	/// <remarks>
	/// This class already filters the targets to only run on <see cref="IBlueprintModel"/> that do have an component of type <see cref="TComponent"/>.
	/// </remarks>
	public abstract class ComponentTest<TComponent, TReadOnlyComponent> : BaseBlueprintTest
		where TComponent : class, TReadOnlyComponent
		where TReadOnlyComponent : class, IComponentDefinition
	{
		/// <inheritdoc />
		protected override bool CanRunInternal(
			IBlueprintModel target,
			BlueprintCatalogModel context)
		{
			return TryGetComponent(target.Id, context, out TComponent component) && CanRunInternal(component, context);
		}

		/// <inheritdoc cref="BaseBlueprintTest.CanRunInternal"/>>
		protected abstract bool CanRunInternal(
			TReadOnlyComponent component,
			BlueprintCatalogModel context);

		/// <inheritdoc />
		protected sealed override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out IBlueprintTestFailResult failResult)
		{
			// We need the component model and the component definition itself.
			// The blueprint and the (readonly) definition can be accessed by the context.
			if (!target.TryGetComponent(typeof(TComponent), out IComponentModel componentModel)
			    || !context.TryGetBlueprint(target.Id, out IBlueprint blueprint)
			    || !blueprint.TryGetComponent(out TReadOnlyComponent readOnlyComponent))
			{
				failResult = null;
				return false;
			}

			if (!RunInternal(
				    readOnlyComponent,
				    context,
				    out FailDetails<TComponent> failDetails))
			{
				failResult = null;
				return false;
			}

			var fixMethods = new List<ComponentFixMethod<TComponent>>();
			foreach (IComponentFixMethod<TComponent> fixMethod in failDetails.Fixes)
			{
				fixMethods.Add(
					new ComponentFixMethod<TComponent>((TComponent)readOnlyComponent, componentModel, fixMethod));
			}

			failResult = new ComponentTestFailResult(
				GetType().Name,
				componentModel,
				target,
				failDetails.Message,
				failDetails.Details,
				fixMethods.ToArray());
			return true;
		}

		/// <inheritdoc cref="BaseBlueprintTest.Run"/>.
		protected abstract bool RunInternal(
			TReadOnlyComponent component,
			IBlueprintCatalog context,
			out FailDetails<TComponent> failDetails);

		/// <summary>
		/// Information about a failed <see cref="ComponentTest{TComponent,TReadOnlyComponent}"/>.<br/>
		/// This class only contains the specific information about the failed test. 
		/// </summary>
		protected struct FailDetails<TComponentDefinition>
			where TComponentDefinition : IComponentDefinition
		{
			/// <inheritdoc cref="IBlueprintTestFailResult.Message"/>.
			public string Message { get; }

			/// <inheritdoc cref="IBlueprintTestFailResult.Details"/>.
			public string Details { get; }

			/// <inheritdoc cref="IBlueprintTestFailResult.Fixes"/>.
			public IComponentFixMethod<TComponentDefinition>[] Fixes { get; }

			public FailDetails(string message, string details)
			{
				Message = message;
				Details = details;
				Fixes = Array.Empty<IComponentFixMethod<TComponentDefinition>>();
			}

			public FailDetails(string message, string details, params IComponentFixMethod<TComponentDefinition>[] fixes)
			{
				Message = message;
				Details = details;
				Fixes = fixes;
			}

			/// <summary>
			/// Default value in case the test did not fail.
			/// </summary>
			public static FailDetails<TComponentDefinition> None => new FailDetails<TComponentDefinition>();
		}

		/// <summary>
		/// This is the real <see cref="IFixMethod"/> for the tests.<br/>
		/// Its capable of using the <see cref="AutomaticComponentFixMethod{TComponentDefinition}"/> and the <see cref="InteractiveComponentFixMethod{TComponentDefinition}"/> to apply the fixes on the component.<br/>
		/// Its is necessary separate the actual fix because the test implementations wont have access to the <see cref="TComponentDefinition"/> (only the read only version).
		/// </summary>
		private class ComponentFixMethod<TComponentDefinition> : IFixMethod
			where TComponentDefinition : IComponentDefinition
		{
			/// <inheritdoc />
			public string Caption { get; }

			/// <inheritdoc />
			public string Details { get; }

			private readonly TComponentDefinition component;
			private readonly IComponentModel componentModel;

			private readonly Action<TComponentDefinition> automaticFixMethod;
			private readonly InteractiveComponentFixDelegate<TComponentDefinition> interactiveFixDelegate;

			public ComponentFixMethod(
				TComponentDefinition component,
				IComponentModel componentModel,
				IComponentFixMethod<TComponentDefinition> fixMethod)
			{
				Caption = fixMethod.Caption;
				Details = fixMethod.Details;

				this.component = component;
				this.componentModel = componentModel;

				switch (fixMethod)
				{
					case AutomaticComponentFixMethod<TComponentDefinition> automaticFix:
						automaticFixMethod = automaticFix.FixMethod;
						break;

					case InteractiveComponentFixMethod<TComponentDefinition> interactiveFix:
						interactiveFixDelegate = interactiveFix.FixDelegate;
						break;
				}
			}

			/// <inheritdoc />
			public void Run(Action onSucceed, Action onFailed)
			{
				if (automaticFixMethod != null)
				{
					automaticFixMethod(component);
					WriteFixedComponentToModel(component, componentModel);

					onSucceed.Invoke();
				}
				else
				{
					interactiveFixDelegate(
						component,
						() =>
						{
							WriteFixedComponentToModel(component, componentModel);
							onSucceed.Invoke();
						},
						onFailed);
				}
			}

			private void WriteFixedComponentToModel(
				TComponentDefinition fixedComponent,
				IComponentModel targetComponentModel)
			{
				foreach (IFieldModel fieldModel in targetComponentModel.Fields)
				{
					object fixedValue = fieldModel.FieldInfo.GetValue(fixedComponent);
					object fieldValue = fieldModel.CalculateValue();

					if (!fieldValue.MemberwiseEquals(fixedValue))
					{
						fieldModel.SetValue(fixedValue);
					}
				}
			}
		}
	}
}
