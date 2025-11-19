using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <inheritdoc cref="IBlueprintResultModel"/>>
	public class BlueprintResultModel : IBlueprintResultModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent<int> OnSuccessfulFixAmountChanged => onSuccessfulFixAmountChanged;
		private readonly MultiRegisterEvent<int> onSuccessfulFixAmountChanged = new();

		/// <inheritdoc />
		public IEvent<int> OnFailedFixAmountChanged => onFailedFixAmountChanged;
		private readonly MultiRegisterEvent<int> onFailedFixAmountChanged = new();

		/// <inheritdoc />
		public string BlueprintName =>
			blueprint.IsVariant ? $"{blueprint.Name} [{blueprint.VariantId.StringValue}]" : blueprint.Name;

		/// <inheritdoc />
		public int FailedTestCount => failResults.Count;

		/// <inheritdoc />
		public int AvailableFixCount { get; }

		/// <inheritdoc />
		public IEnumerable<IFailResultModel> FailResults => failResults;
		private readonly List<FailResultModel> failResults = new();

		private readonly IBlueprintModel blueprint;

		private int successfulFixes;
		private int failedFixes;

		public BlueprintResultModel(IBlueprintModel blueprint, IEnumerable<IBlueprintTestFailResult> failResults)
		{
			this.blueprint = blueprint;

			foreach (IBlueprintTestFailResult failResult in failResults)
			{
				AvailableFixCount += failResult.Fixes.Length;

				var model = new FailResultModel(failResult);
				model.OnFixSucceed.Register(FixSucceed);
				model.OnFixFailed.Register(FixFailed);

				this.failResults.Add(model);
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foreach (FailResultModel failResult in failResults)
			{
				failResult.OnFixSucceed.Unregister(FixSucceed);
				failResult.OnFixFailed.Unregister(FixFailed);

				failResult.Dispose();
			}
		}

		private void FixSucceed()
		{
			successfulFixes++;
			onSuccessfulFixAmountChanged.Invoke(successfulFixes);
		}

		private void FixFailed()
		{
			failedFixes++;
			onFailedFixAmountChanged.Invoke(failedFixes);
		}
	}
}
