using System;
using Core.Blueprints.Editor.TestPopup.FailResultEntry;
using Core.Blueprints.Editor.TestPopup.Models;
using Core.Disposing;
using Unity.Core.Editor.Windows;
using UnityEngine;

namespace Core.Blueprints.Editor.TestPopup
{
	public class IntegrityTestPopupPresenter
		: BasePresenter<IIntegrityTestPopupModel, IIntegrityTestPopupView>, IDisposable
	{
		private readonly DisposableList<FailResultEntryPresenter> entryPresenter = new();

		/// <inheritdoc />
		public IntegrityTestPopupPresenter(IIntegrityTestPopupModel model, IIntegrityTestPopupView view) : base(
			model,
			view)
		{
			Model.OnSelectedBlueprintChanged.Register(SelectedBlueprintResultChanged);

			View.OnSelectNextBlueprint.Register(Model.SelectNextBlueprint);
			View.OnSelectPreviousBlueprint.Register(Model.SelectPreviousBlueprint);
			View.OnKeyPressed.Register(KeyPressed);

			SelectedBlueprintResultChanged(Model.SelectedBlueprint, null);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnSelectedBlueprintChanged.Unregister(SelectedBlueprintResultChanged);

			View.OnSelectNextBlueprint.Unregister(Model.SelectNextBlueprint);
			View.OnSelectPreviousBlueprint.Unregister(Model.SelectPreviousBlueprint);

			entryPresenter.Dispose();
		}

		private void SelectedBlueprintResultChanged(
			IBlueprintResultModel selectedBlueprint,
			IBlueprintResultModel previousBlueprint)
		{
			previousBlueprint?.OnSuccessfulFixAmountChanged.TryUnregister(SuccessfulFixAmountChanged);
			previousBlueprint?.OnFailedFixAmountChanged.TryUnregister(FailedFixAmountChanged);

			selectedBlueprint.OnSuccessfulFixAmountChanged.Register(SuccessfulFixAmountChanged);
			selectedBlueprint.OnFailedFixAmountChanged.Register(FailedFixAmountChanged);

			View.BlueprintName = selectedBlueprint.BlueprintName;
			View.FailedTestAmount = selectedBlueprint.FailedTestCount;
			View.AvailableFixesAmount = selectedBlueprint.AvailableFixCount;

			View.CanSelectNextBlueprint = !Model.SelectedBlueprintIsLast;
			View.CanSelectPreviousPrevious = !Model.SelectedBlueprintIsFirst;

			ClearTestEntries();
			CreateTestEntries(selectedBlueprint);
		}

		private void CreateTestEntries(IBlueprintResultModel blueprintResult)
		{
			foreach (IFailResultModel failResult in blueprintResult.FailResults)
			{
				IFailResultEntryView view = View.CreateTestEntryView();
				var presenter = new FailResultEntryPresenter(failResult, view);

				entryPresenter.Add(presenter);
			}
		}

		private void ClearTestEntries()
		{
			foreach (FailResultEntryPresenter presenter in entryPresenter)
			{
				View.DestroyTestEntryView(presenter.View);
			}

			entryPresenter.Dispose();
		}

		private void SuccessfulFixAmountChanged(int amount)
		{
			View.FixesRunAmount = amount;
		}

		private void FailedFixAmountChanged(int amount)
		{
			View.FailedFixesAmount = amount;
		}

		private void KeyPressed(KeyCode keyCode)
		{
			switch (keyCode)
			{
				case KeyCode.RightArrow:
					Model.SelectNextBlueprint();
					break;
				case KeyCode.LeftArrow:
					Model.SelectPreviousBlueprint();
					break;
			}
		}
	}
}
