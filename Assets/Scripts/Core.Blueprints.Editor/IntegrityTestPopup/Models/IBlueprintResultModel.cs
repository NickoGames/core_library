using System.Collections.Generic;
using Core.Blueprints.Editor.Models;
using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <summary>
	/// Provides access to the information about integrity tests that were run for a certain <see cref="IBlueprintModel"/>.
	/// </summary>
	public interface IBlueprintResultModel
	{
		/// <summary>
		/// Will called in case the amount of successful run fixes changed.
		/// </summary>
		IEvent<int> OnSuccessfulFixAmountChanged { get; }

		/// <summary>
		/// Will be called when the <see cref="AvailableFixCount"/> changed.
		/// </summary>
		IEvent<int> OnFailedFixAmountChanged { get; }

		/// <summary>
		/// The name of the <see cref="IBlueprintModel"/>.
		/// </summary>
		string BlueprintName { get; }

		/// <summary>
		/// The total amount of tests that failed.
		/// </summary>
		int FailedTestCount { get; }

		/// <summary>
		/// The total amount of available fixes.
		/// </summary>
		int AvailableFixCount { get; }

		/// <summary>
		/// The available <see cref="IFailResultModel"/>s.
		/// </summary>
		IEnumerable<IFailResultModel> FailResults { get; }
	}
}
