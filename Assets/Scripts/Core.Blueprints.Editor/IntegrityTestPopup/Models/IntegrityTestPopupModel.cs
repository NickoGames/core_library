using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <inheritdoc cref="IIntegrityTestPopupModel"/>>
	public class IntegrityTestPopupModel : IIntegrityTestPopupModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IBlueprintResultModel, IBlueprintResultModel> OnSelectedBlueprintChanged =>
			onSelectedBlueprintChanged;
		private readonly MultiRegisterEvent<IBlueprintResultModel, IBlueprintResultModel> onSelectedBlueprintChanged =
			new();

		/// <inheritdoc />
		public IBlueprintResultModel SelectedBlueprint =>
			blueprintResultsByBlueprint[blueprints[selectedBlueprintIndex]];

		/// <inheritdoc />
		public bool SelectedBlueprintIsFirst => selectedBlueprintIndex == 0;

		/// <inheritdoc />
		public bool SelectedBlueprintIsLast => selectedBlueprintIndex == blueprints.Count - 1;

		/// <inheritdoc />
		public bool FixesWereRun { get; private set; }

		private readonly Dictionary<IBlueprintModel, BlueprintResultModel> blueprintResultsByBlueprint = new();
		private readonly List<IBlueprintModel> blueprints = new();
		private int selectedBlueprintIndex;

		public IntegrityTestPopupModel(IEnumerable<IBlueprintTestFailResult> failResults)
		{
			Dictionary<IBlueprintModel, List<IBlueprintTestFailResult>> failResultsByBlueprint = new();
			foreach (IBlueprintTestFailResult failResult in failResults)
			{
				if (!failResultsByBlueprint.ContainsKey(failResult.Target))
				{
					failResultsByBlueprint.Add(failResult.Target, new List<IBlueprintTestFailResult>());
				}

				failResultsByBlueprint[failResult.Target].Add(failResult);
			}

			foreach (IBlueprintModel blueprint in failResultsByBlueprint.Keys)
			{
				var blueprintResultModel = new BlueprintResultModel(blueprint, failResultsByBlueprint[blueprint]);
				blueprintResultModel.OnSuccessfulFixAmountChanged.Register(SuccessfulFixAmountChanged);

				blueprints.Add(blueprint);
				blueprintResultsByBlueprint.Add(blueprint, blueprintResultModel);
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foreach (BlueprintResultModel resultModel in blueprintResultsByBlueprint.Values)
			{
				resultModel.Dispose();
			}
		}

		/// <inheritdoc />
		public void SelectNextBlueprint()
		{
			if (selectedBlueprintIndex == blueprints.Count - 1)
			{
				return;
			}

			IBlueprintResultModel previousBlueprint = SelectedBlueprint;

			selectedBlueprintIndex++;
			onSelectedBlueprintChanged.Invoke(SelectedBlueprint, previousBlueprint);
		}

		/// <inheritdoc />
		public void SelectPreviousBlueprint()
		{
			if (selectedBlueprintIndex == 0)
			{
				return;
			}

			IBlueprintResultModel previousBlueprint = SelectedBlueprint;

			selectedBlueprintIndex--;
			onSelectedBlueprintChanged.Invoke(SelectedBlueprint, previousBlueprint);
		}

		private void SuccessfulFixAmountChanged(int amount)
		{
			FixesWereRun = true;
		}
	}
}
