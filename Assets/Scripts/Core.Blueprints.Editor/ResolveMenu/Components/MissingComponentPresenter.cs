using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.ResolveMenu.Components.Field;
using Core.Blueprints.Editor.Serialization;
using Core.Disposing;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	public class MissingComponentPresenter : BasePresenter<IMissingComponentModel, IComponentView>, IDisposable
	{
		private readonly DisposableList<InvalidFieldPresenter> fieldPresenters = new();

		/// <inheritdoc />
		public MissingComponentPresenter(IMissingComponentModel model, IComponentView view) : base(model, view)
		{
			Model.OnInvalidFieldsChanged.Register(ReloadComponentList);

			View.ResolveOptionsView.ResolveValues = Model.AvailableTypes.ToArray();
			View.ResolveOptionsView.OverrideSelectedResolveMethod(Model.ResolvingMethod);
			View.ResolveOptionsView.CanSelectValue = Model.ResolvingMethod == ComponentResolvingMethod.ChangeType;

			View.ResolveOptionsView.OnResolveMethodChanged.Register(ResolveMethodChanged);
			View.ResolveOptionsView.OnSelectedResolveValueChanged.Register(ResolveValueChanged);

			View.CanResolveComponent = true;
			View.Name = Model.Name;
			View.ResolveComponentInfo = $"The component of type \"{Model.Name}\" could not be found.";
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnInvalidFieldsChanged.Unregister(ReloadComponentList);

			View.ResolveOptionsView.OnResolveMethodChanged.Unregister(ResolveMethodChanged);
			View.ResolveOptionsView.OnSelectedResolveValueChanged.Unregister(ResolveValueChanged);

			ClearComponentList();
		}

		private void ReloadComponentList(IEnumerable<IInvalidFieldModel> invalidFields)
		{
			ClearComponentList();

			int invalidFieldCount = 0;
			foreach (IInvalidFieldModel invalidField in invalidFields)
			{
				IInvalidFieldView view = View.CreateFieldView();
				var presenter = new InvalidFieldPresenter(invalidField, view);

				fieldPresenters.Add(presenter);
				invalidFieldCount++;
			}

			View.ResolveFieldInfo =
				$"{invalidFieldCount} fields could not be found in the resolved type \"{Model.ResolvedType.Name}\".";
		}

		private void ClearComponentList()
		{
			foreach (InvalidFieldPresenter fieldPresenter in fieldPresenters)
			{
				View.DestroyFieldView(fieldPresenter.View);
				fieldPresenter.Dispose();
			}
		}

		private void ResolveMethodChanged(ComponentResolvingMethod resolveMethod)
		{
			Model.ResolvingMethod = resolveMethod;
			View.ResolveOptionsView.CanSelectValue = resolveMethod == ComponentResolvingMethod.ChangeType;
		}

		private void ResolveValueChanged(Type resolvedType)
		{
			Model.ResolvedType = resolvedType;
		}
	}
}
