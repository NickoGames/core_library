using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Runs a collection of <see cref="BlueprintDefinitionTest"/> asynchronously.<br/>
	/// The tests still run on the main thread and therefore the event of the handle can be used to directly apply changes using the unity library.<br/>
	/// </summary>
	public interface IAsyncTestHandle
	{
		/// <summary>
		/// Will be called in case tests for a certain <see cref="InheritanceBlueprintDefinition"/> failed.
		/// </summary>
		IEvent<IBlueprintDefinitionTestReport> OnBlueprintTestsFinished { get; }

		/// <summary>
		/// Will be called in case all tests of a certain <see cref="InheritanceBlueprintDefinition"/> succeed.
		/// </summary>
		/// <remarks>
		/// In that case, there wont be any <see cref="IBlueprintDefinitionTestReport"/>.
		/// </remarks>
		IEvent<InheritanceBlueprintDefinition> OnAllTestsForBlueprintSucceed { get; }

		/// <summary>
		/// Will be called every time the progress of the tests changed.<br/>
		/// The provided parameter is the relative progress between 0(mind) and 1(max).
		/// </summary>
		IEvent<float> OnProgressChanged { get; }

		/// <summary>
		/// Will be called right after all tests for all <see cref="InheritanceBlueprintDefinition"/> finished.
		/// </summary>
		IEvent OnAllTestsFinished { get; }

		/// <summary>
		/// The total amount of <see cref="BlueprintDefinitionTest"/> to run.
		/// </summary>
		int TestsToRun { get; }

		/// <summary>
		/// The total amount of <see cref="BlueprintDefinitionTest"/> that already run.
		/// </summary>
		int TestsRun { get; }

		/// <summary>
		/// The total amount of <see cref="BlueprintDefinitionTest"/> that already failed.
		/// </summary>
		int TestsFailed { get; }

		/// <summary>
		/// The relative progress between 0(min) and 1(max).
		/// </summary>
		float Progress { get; }

		/// <summary>
		/// True in case all tests finished.
		/// </summary>
		bool AllTestsFinished { get; }

		/// <summary>
		/// Stops the execution of the remaining tests.
		/// </summary>
		/// <remarks>
		/// No event will be called.
		/// </remarks>
		void Cancel();
	}
}
