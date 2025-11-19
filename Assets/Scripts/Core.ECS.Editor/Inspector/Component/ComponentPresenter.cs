using System;
using System.Collections.Generic;
using Core.ECS.Editor.Inspector.Component.Field;
using Core.ECS.Editor.Models;

namespace Core.ECS.Editor.Inspector.Component
{
	/// <summary>
	/// Presenter of a component in the <see cref="Inspector"/>.
	/// </summary>
	public class ComponentPresenter : IDisposable
	{
		public IComponentStateModel Model { get; }
		public IComponentView View { get; }

		/// <summary>
		/// Sets the visibility of the component.
		/// </summary>
		public bool IsVisible
		{
			set { View.IsVisible = value; }
		}

		/// <summary>
		/// Should hidden fields ne shown.
		/// </summary>
		public bool ShowHiddenFields
		{
			set
			{
				foreach (FieldPresenter fieldPresenter in fieldPresenterByModel.Values)
				{
					fieldPresenter.ShowIfHidden = value;
				}
			}
		}

		private readonly Dictionary<IFieldModel, FieldPresenter> fieldPresenterByModel = new();

		public ComponentPresenter(IComponentStateModel model, IComponentView view, bool editComponents)
		{
			Model = model;
			View = view;

			View.IsEditable = editComponents;
			View.Name = Model.Name;
			View.IsUnfolded = Model.IsUnfolded;

			View.OnFoldingChanged.Register(FoldingChanged);

			if (Model.FieldCount == 0)
			{
				View.IsFoldable = false;
			}
			else
			{
				View.IsFoldable = true;
				CreateFields();
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			View.OnFoldingChanged.Unregister(FoldingChanged);

			foreach (FieldPresenter fieldPresenter in fieldPresenterByModel.Values)
			{
				fieldPresenter.Dispose();
			}
		}

		private void CreateFields()
		{
			foreach (IFieldModel fieldModel in Model.Fields)
			{
				IFieldView view = View.CreateFieldView(fieldModel.FieldInfo);
				var presenter = new FieldPresenter(fieldModel, view);

				fieldPresenterByModel.Add(fieldModel, presenter);
			}
		}

		private void FoldingChanged(bool isUnfolded)
		{
			Model.IsUnfolded = isUnfolded;
		}
	}
}
