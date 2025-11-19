using System.Collections.Generic;
using Core.Blueprints.Editor.Models;
using Core.Events;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Allows to asynchronously run tests for a collection of blueprints.<br/>
	/// The tests will run for an specific time span on each frame on the main thread.<br/>
	/// The events of the session can therefore be used to update the UI or do other unity-related things
	/// </summary>
	/// <remarks>
	/// The exposed properties will be reset every time the <see cref="StartTests"/> method is called.<br/>
	/// </remarks>
	public interface IAsyncTestSession
	{
		/// <summary>
		/// Will be called when the <see cref="State"/> changed.
		/// </summary>
		IEvent<TestSessionState> OnStateChanged { get; }

		/// <summary>
		/// Will be called in case all tests for a certain <see cref="IBlueprintModel"/> run and some or all failed..
		/// </summary>
		IEvent<IBlueprintTestReport> OnBlueprintTestsFinished { get; }

		/// <summary>
		/// Will be called in case all tests of a certain <see cref="IBlueprintModel"/> succeed.
		/// </summary>
		/// <remarks>
		/// In that case, there wont be any <see cref="IBlueprintTestReport"/> available.
		/// </remarks>
		IEvent<IBlueprintModel> OnAllTestsForBlueprintSucceed { get; }

		/// <summary>
		/// Will be called every time the progress of the tests changed.<br/>
		/// The provided parameter is the relative progress between 0 and 1.
		/// </summary>
		IEvent<float> OnProgressChanged { get; }

		/// <summary>
		/// The total amount of <see cref="IBlueprintTest"/> that will run.
		/// </summary>
		int TotalTestAmount { get; }

		/// <summary>
		/// The total amount of <see cref="IBlueprintTest"/> that already run.
		/// </summary>
		int RunTestsAmount { get; }

		/// <summary>
		/// The total amount of <see cref="IBlueprintTest"/> that already failed.
		/// </summary>
		int FailedTestsAmount { get; }

		/// <summary>
		/// The relative progress on a scale from 0 to 1.
		/// </summary>
		float Progress { get; }

		/// <summary>
		/// The current state of the handle.
		/// </summary>
		/// <remarks>
		/// The <see cref="OnStateChanged"/> event will be called each time this <see cref="State"/> changed.
		/// </remarks>
		TestSessionState State { get; }

		/// <summary>
		/// The current <see cref="IBlueprintTestReport"/>s for all blueprints where testes failed.
		/// </summary>
		IEnumerable<IBlueprintTestReport> TestReports { get; }

		/// <summary>
		/// The <see cref="IBlueprintModel"/>s where all tests already run but none failed.
		/// </summary>
		IEnumerable<IBlueprintModel> BlueprintsWithoutFailedTests { get; }

		/// <summary>
		/// Starts to run all available tests for the given <see cref="blueprints"/>.
		/// </summary>
		/// <remarks>
		/// The current test cycle will be canceled in case it did not finish and new tests for the provided <see cref="blueprints"/> will run.
		/// </remarks>
		void StartTests(IEnumerable<IBlueprintModel> blueprints);

		/// <summary>
		/// Pauses the executing of the tests until <see cref="Continue"/> is called.
		/// </summary>
		void Pause();

		/// <summary>
		/// Continues the executing of the tests.
		/// </summary>
		void Continue();
	}
}
