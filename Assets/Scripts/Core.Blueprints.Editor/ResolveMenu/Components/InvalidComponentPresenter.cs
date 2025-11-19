using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.ResolveMenu.Components.Field;
using Core.Disposing;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	public class InvalidComponentPresenter : BasePresenter<IInvalidComponentModel, IComponentView>, IDisposable
	{
		private readonly DisposableList<InvalidFieldPresenter> fieldPresenters = new();

		/// <inheritdoc />
		public InvalidComponentPresenter(IInvalidComponentModel model, IComponentView view) : base(model, view)
		{
			View.CanResolveComponent = false;
			View.Name = Model.Type.Name;
			View.ResolveFieldInfo =
				$"The component \"{Model.Type.Name}\" has {Model.InvalidFields.Count()} fields that could not be found.";

			CreateFields(Model.InvalidFields);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			ClearFieldList();
		}

		private void CreateFields(IEnumerable<IInvalidFieldModel> invalidFields)
		{
			ClearFieldList();

			foreach (IInvalidFieldModel invalidField in invalidFields)
			{
				IInvalidFieldView view = View.CreateFieldView();
				var presenter = new InvalidFieldPresenter(invalidField, view);

				fieldPresenters.Add(presenter);
			}
		}

		private void ClearFieldList()
		{
			foreach (InvalidFieldPresenter fieldPresenter in fieldPresenters)
			{
				View.DestroyFieldView(fieldPresenter.View);
			}

			fieldPresenters.Dispose();
		}
	}
}
