using System;
using System.Collections.Generic;
using Core.Blueprints;
using Core.Blueprints.Editor;
using Core.Blueprints.Editor.Renderer;
using Core.ECS.Editor.Inspector.Component;
using Core.ECS.Editor.Models;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector
{
	/// <summary>
	/// Presenter of the <see cref="Inspector"/>.
	/// </summary>
	public class InspectorPresenter : IDisposable
	{
		public IEcsEditorModel Model { get; }
		public IInspectorView View { get; }

		private readonly Dictionary<IComponentStateModel, ComponentPresenter> componentPresenterByModel = new();

		private IEntityStateModel displayedEntity;
		private readonly BaseBlueprintIdRenderer blueprintRenderer;

		public InspectorPresenter(IEcsEditorModel model, IInspectorView view)
		{
			Model = model;
			View = view;

			Model.OnShowHiddenFieldsChanged.Register(ShowHiddenFields);

			View.SetDeleteEntityEnabled = Model.Settings.DeleteEntities;
			View.OnSearchValueChanged.Register(UpdateEntries);
			View.OnOpenBlueprintEditor.Register(OpenBlueprintEditor);
			View.OnDelete.Register(DeleteEcsState);

			if (Model.RendererProvider.TryCreateTypeRenderer(
				string.Empty,
				BlueprintId.Invalid,
				typeof(BlueprintId),
				out BaseTypeRenderer renderer))
			{
				blueprintRenderer = (BaseBlueprintIdRenderer)renderer;

				blueprintRenderer.VisualElement.style.visibility = new StyleEnum<Visibility>(Visibility.Hidden);
				blueprintRenderer.SearchFilter = BlueprintSearchFilter.FullChildrenAndVariants;
				blueprintRenderer.OnValueChanged.Register(BlueprintIdChanged);

				View.BlueprintRendererElement = blueprintRenderer.VisualElement;
				View.SetBlueprintSelectionEnabled = model.Settings.ChangeBlueprints;
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			ClearComponents();

			blueprintRenderer.OnValueChanged.Unregister(BlueprintIdChanged);

			Model.OnShowHiddenFieldsChanged.Unregister(ShowHiddenFields);

			View.OnSearchValueChanged.Unregister(UpdateEntries);
			View.OnOpenBlueprintEditor.Unregister(OpenBlueprintEditor);
			View.OnDelete.Unregister(DeleteEcsState);

			displayedEntity?.OnBlueprintChanged.TryUnregister(UpdateComponentsAndName);
			displayedEntity?.OnDelete.TryUnregister(DisplayedEntityWasDeleted);
		}

		/// <summary>
		/// Sets the <see cref="IEntityStateModel"/> to display in the inspector.
		/// </summary>
		/// <param name="entity"></param>
		public void SetEntity(IEntityStateModel entity)
		{
			if (displayedEntity == entity)
			{
				return;
			}

			displayedEntity?.OnBlueprintChanged.TryUnregister(UpdateComponentsAndName);
			displayedEntity?.OnDelete.TryUnregister(DisplayedEntityWasDeleted);

			displayedEntity = entity;

			displayedEntity.OnBlueprintChanged.TryRegister(UpdateComponentsAndName);
			displayedEntity.OnDelete.TryRegister(DisplayedEntityWasDeleted);

			blueprintRenderer.VisualElement.style.visibility = new StyleEnum<Visibility>(Visibility.Visible);
			blueprintRenderer.OverrideValue(entity.BlueprintId);

			View.Name = entity.Name;

			UpdateComponentsAndName();
		}

		/// <summary>
		/// Sets the inspector to display no entity.
		/// </summary>
		public void SetNoEntity()
		{
			ClearComponents();

			displayedEntity?.OnBlueprintChanged.Unregister(UpdateComponentsAndName);
			displayedEntity = null;
			blueprintRenderer.VisualElement.style.visibility = new StyleEnum<Visibility>(Visibility.Hidden);

			View.Name = string.Empty;
		}

		private void BlueprintIdChanged(object newId)
		{
			displayedEntity.BlueprintId = (BlueprintId)newId;
		}

		private void UpdateEntries(string searchValue = null)
		{
			foreach (ComponentPresenter presenter in componentPresenterByModel.Values)
			{
				presenter.IsVisible = NameAppliesSearchValue(presenter.Model.Name, searchValue);
			}
		}

		private void UpdateComponentsAndName()
		{
			ClearComponents();
			foreach (IComponentStateModel component in displayedEntity.Components)
			{
				IComponentView view = View.CreateComponentView(component.ComponentStateType);
				var presenter = new ComponentPresenter(component, view, Model.Settings.EditComponents);
				presenter.IsVisible = NameAppliesSearchValue(presenter.Model.Name, View.SearchValue);

				componentPresenterByModel.Add(component, presenter);
			}

			View.Name = displayedEntity.Name;
			blueprintRenderer.OverrideValue(displayedEntity.BlueprintId);
		}

		private bool NameAppliesSearchValue(string name, string searchValue)
		{
			string upperSearchValue = string.IsNullOrEmpty(searchValue) ? string.Empty : searchValue.ToUpper();

			return string.IsNullOrEmpty(searchValue)
			       || name.ToUpper().Contains(upperSearchValue);
		}

		private void OpenBlueprintEditor()
		{
			Model.OpenBlueprintInEditor(displayedEntity.BlueprintId);
		}

		private void DeleteEcsState()
		{
			displayedEntity?.Delete();
		}

		private void DisplayedEntityWasDeleted(IEntityStateModel entity)
		{
			SetNoEntity();
		}

		private void ShowHiddenFields(bool show)
		{
			foreach (ComponentPresenter componentPresenter in componentPresenterByModel.Values)
			{
				componentPresenter.ShowHiddenFields = show;
			}
		}

		private void ClearComponents()
		{
			foreach (ComponentPresenter componentPresenter in componentPresenterByModel.Values)
			{
				componentPresenter.Dispose();
			}

			componentPresenterByModel.Clear();
			View.ClearComponents();
		}
	}
}
