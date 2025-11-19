using System;
using System.Collections.Generic;
using System.Linq;
using Core.ECS.Editor.Hierarchy;
using Core.ECS.Editor.Inspector;
using Core.ECS.Editor.Models;
using Unity.Core.Editor.Popups;
using UnityEngine;

namespace Core.ECS.Editor
{
	/// <summary>
	/// Presenter of the <see cref="EcsEditor"/>.
	/// </summary>
	public class EcsEditorPresenter : IDisposable
	{
		public IEcsEditorModel Model { get; }
		public IEcsEditorView View { get; }

		private readonly HierarchyPresenter hierarchyPresenter;
		private readonly InspectorPresenter inspectorPresenter;

		private IEcsStateModel displayedEcsState;

		public EcsEditorPresenter(IEcsEditorModel model, IEcsEditorView view)
		{
			Model = model;
			View = view;

			hierarchyPresenter = new HierarchyPresenter(Model, view.HierarchyView);
			inspectorPresenter = new InspectorPresenter(Model, view.InspectorView);

			SelectEcsState(Model.SelectedState);

			UpdateViewEnabling();

			Model.OnSelectedStateChanged.Register(SelectEcsState);

			View.OnOpenStateSelection.Register(OpenEcsStateSelection);
			View.OnCreateState.Register(OpenStateCreationPopup);
			View.OnDeleteState.Register(DeleteDisplayedEcsState);
			View.OnStateNameChanged.Register(SetEcsStateName);
			View.OnReload.Register(TriggerDataReload);
			View.OnShowHiddenFieldsChanged.Register(ShowHiddenFields);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnSelectedStateChanged.Unregister(SelectEcsState);

			View.OnOpenStateSelection.Unregister(OpenEcsStateSelection);
			View.OnCreateState.Unregister(OpenStateCreationPopup);
			View.OnDeleteState.Unregister(DeleteDisplayedEcsState);
			View.OnStateNameChanged.Unregister(SetEcsStateName);
			View.OnShowHiddenFieldsChanged.Unregister(ShowHiddenFields);

			displayedEcsState?.OnSelectedEntityChanged.Unregister(SelectedEntityChanged);

			hierarchyPresenter.Dispose();
			inspectorPresenter.Dispose();
		}

		private void SelectEcsState(IEcsStateModel ecsState)
		{
			displayedEcsState?.OnSelectedEntityChanged.Unregister(SelectedEntityChanged);
			displayedEcsState = ecsState;

			if (displayedEcsState == null)
			{
				hierarchyPresenter.SetNoEcsState();
				inspectorPresenter.SetNoEntity();
				return;
			}

			displayedEcsState.OnSelectedEntityChanged.Register(SelectedEntityChanged);

			View.SelectedEcsStateName = displayedEcsState.Name;
			hierarchyPresenter.SetEcsState(displayedEcsState);

			if (displayedEcsState.SelectedEntity != null)
			{
				inspectorPresenter.SetEntity(displayedEcsState.SelectedEntity);
			}
			else
			{
				SelectFirstEntity(displayedEcsState);
			}

			UpdateViewEnabling();
		}

		private void SelectFirstEntity(IEcsStateModel ecsState)
		{
			if (ecsState.HasEntities)
			{
				IEntityStateModel selectedEntity = ecsState.Entities.First();
				selectedEntity.IsSelected = true;
				inspectorPresenter.SetEntity(selectedEntity);
			}
			else
			{
				inspectorPresenter.SetNoEntity();
			}
		}

		private void OpenEcsStateSelection()
		{
			var searchItems = new SearchItem[Model.EcsStateCount];

			int index = 0;
			foreach (IEcsStateModel ecsState in Model.EcsStates)
			{
				IEcsStateModel currentState = ecsState;
				searchItems[index] = new SearchItem(
					currentState.Name,
					() => { currentState.IsSelected = true; });
				index++;
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Ecs State",
					Width = 200,
					Height = 200,
					MouseAlignment = PopupMouseAlignment.BottomLeft,
					Items = searchItems,
				});
		}

		private void OpenStateCreationPopup()
		{
			EditorPopupProvider.CreateStringInputPopup(
				new StringInputPopupConfiguration
				{
					Caption = "Enter EcsState Name",
					InputValidator = ecsStateName => !Model.HasEcsStateWithName(ecsStateName),
					MouseAlignment = PopupMouseAlignment.BottomLeft,
				},
				popup => { popup.OnConfirm.Register(Model.CreateEcsState); });
		}

		private void SelectedEntityChanged(IEntityStateModel entity)
		{
			inspectorPresenter.SetEntity(entity);
		}

		private void DeleteDisplayedEcsState()
		{
			displayedEcsState.Delete();
		}

		private void SetEcsStateName(string name)
		{
			Model.SelectedState.Name = name;

			if (Model.SelectedState.Name != name)
			{
				View.SelectedEcsStateName = Model.SelectedState.Name;
			}
		}

		private void UpdateViewEnabling()
		{
			View.SetNameInputEnabled = Model.Settings.RenameEcsStates;
			View.SetCreateButtonEnabled = Model.Settings.CreateEcsStates;
			View.SetDeleteButtonEnabled = Model.EcsStateCount > 1 && Model.Settings.DeleteEcsStates;
		}

		private void TriggerDataReload()
		{
			Model.Reload();
		}

		private void ShowHiddenFields(bool show)
		{
			Model.ShowHiddenFields = show;
		}
	}
}
