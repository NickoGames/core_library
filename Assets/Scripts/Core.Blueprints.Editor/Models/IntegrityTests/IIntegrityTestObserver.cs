using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <summary>
	/// Takes care of running the integrity tests for <see cref="InheritanceBlueprintDefinition"/>.<br/>
	/// This observer is link between the <see cref="Models"/> of the editor and the <see cref="BlueprintTestFramework"/>.<br/>
	/// </summary>
	public interface IIntegrityTestObserver
	{
		/// <summary>
		/// Will be called when new tests were started using the <see cref="RunTests"/> method.
		/// </summary>
		IEvent OnTestsStarted { get; }

		/// <summary>
		/// Will be called when th progress of the running tests changed.
		/// </summary>
		IEvent<float> OnProgressChanged { get; }

		/// <summary>
		/// Will be called when all tests changed.
		/// </summary>
		IEvent OnAllTestsFinished { get; }

		/// <summary>
		/// The current progress of the running tests between 0(mind) and 1(max).
		/// </summary>
		float Progress { get; }

		/// <summary>
		/// The total amount of tests that failed.
		/// </summary>
		int TestsFailed { get; }

		/// <summary>
		/// Runs all available tests for the given <see cref="blueprints"/>.
		/// </summary>
		/// <remarks>
		/// This will invoke the <see cref="OnTestsStarted"/> event.
		/// </remarks>
		void RunTests(IEnumerable<InheritanceBlueprintDefinition> blueprints);

		/// <summary>
		/// Creates a new <see cref="IBlueprintTestObserver"/> for the given <see cref="InheritanceBlueprintDefinition"/>.<br/>
		/// This observer will take care of providing information about tests that run for the given <see cref="blueprint"/>.
		/// </summary>
		IBlueprintTestObserver GetBlueprintTestObserver(InheritanceBlueprintDefinition blueprint);

		/// <summary>
		/// Removes the the <see cref="IBlueprintTestObserver"/> for of the given <see cref="InheritanceBlueprintDefinition"/>.<br/>
		/// The observer wont be updated anymore.
		/// </summary>
		void RemoveBlueprintTestObserver(InheritanceBlueprintDefinition blueprint);
	}
}
