using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <summary>
	/// <see cref="IBlueprintModel"/> that is responsible for running integrity tests in the blueprint editor.<br/>
	/// </summary>
	public interface IEditorBlueprintCatalogModel : IBlueprintCatalogModel
	{
		/// <summary>
		/// Will be called in case the <see cref="TestState"/> changed.
		/// </summary>
		IEvent<TestState> OnTestStateChanged { get; }

		/// <summary>
		/// Will be called when the test progress changed.<br/>
		/// The given float is on a scale between 0 and 1.
		/// </summary>
		IEvent<float> OnTestProgressChanged { get; }

		/// <summary>
		/// The total amount of failed tests.
		/// </summary>
		int FailedTestAmount { get; }

		/// <summary>
		/// The current state of the running tests.<br/>
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// All currently available <see cref="IBlueprintTestReport"/>s.
		/// </summary>
		IEnumerable<IBlueprintTestReport> TestReports { get; }

		/// <summary>
		/// Gets a <see cref="IBlueprintTestHub"/> that is responsible for the given <see cref="IBlueprintModel"/>.
		/// </summary>
		/// <remarks>
		/// The <see cref="IBlueprintTestHub"/> does not need to be disposed.
		/// </remarks>
		IBlueprintTestHub GetBlueprintTestHub(IBlueprintModel blueprint);

		/// <summary>
		/// Runs all available integrity tests for the current blueprints.<br/>
		/// This will change the <see cref="TestState"/> and all available <see cref="TestReports"/> will be cleared.
		/// </summary>
		/// <remarks>
		/// Running tests will be canceled in case there are any.
		/// </remarks>
		void RunTests();
	}
}
