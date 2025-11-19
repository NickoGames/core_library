using System;
using System.Linq;
using System.Reflection;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.Serialization;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.ResolveMenu.Components.Field
{
	public class InvalidFieldPresenter : BasePresenter<IInvalidFieldModel, IInvalidFieldView>, IDisposable
	{
		/// <inheritdoc />
		public InvalidFieldPresenter(IInvalidFieldModel model, IInvalidFieldView view) : base(model, view)
		{
			View.Name = Model.Name;

			View.ResolveOptionsView.ResolveValues = Model.AvailableFields.ToArray();
			View.ResolveOptionsView.OverrideSelectedResolveMethod(Model.ResolvingMethod);
			View.ResolveOptionsView.CanSelectValue = Model.ResolvingMethod == FieldResolvingMethod.ChangeField;

			View.ResolveOptionsView.OnResolveMethodChanged.Register(ResolveMethodChanged);
			View.ResolveOptionsView.OnSelectedResolveValueChanged.Register(ResolveValueChanged);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			View.ResolveOptionsView.OnResolveMethodChanged.Unregister(ResolveMethodChanged);
			View.ResolveOptionsView.OnSelectedResolveValueChanged.Unregister(ResolveValueChanged);
		}

		private void ResolveMethodChanged(FieldResolvingMethod resolveMethod)
		{
			Model.ResolvingMethod = resolveMethod;
			View.ResolveOptionsView.CanSelectValue = resolveMethod == FieldResolvingMethod.ChangeField;
		}

		private void ResolveValueChanged(FieldInfo resolvedField)
		{
			Model.ResolvedField = resolvedField;
		}
	}
}
