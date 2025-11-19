using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <summary>
	/// Provides information about tests running on a specific <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public interface IBlueprintTestObserver
	{
		/// <summary>
		/// Will be called when new tests were started.
		/// </summary>
		IEvent OnTestsStarted { get; }

		/// <summary>
		/// Will be called when all tests succeed.
		/// </summary>
		IEvent OnAllTestsSucceed { get; }

		/// <summary>
		/// Will be called when any tests failed.
		/// </summary>
		IEvent<IEnumerable<IBlueprintDefinitionFailResult>> OnTestsFailed { get; }

		/// <summary>
		/// The current state of the tests running for the <see cref="InheritanceBlueprintDefinition"/>.
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// The current <see cref="IBlueprintDefinitionFailResult"/> of the lasts time tests were run for the <see cref="InheritanceBlueprintDefinition"/>.
		/// </summary>
		IEnumerable<IBlueprintDefinitionFailResult> FailResults { get; }

		/// <summary>
		/// Creates a new <see cref="IComponentTestObserver"/> for the given <see cref="IComponentDefinition"/>.<br/>
		/// This observer will take care of providing information about tests that run for the given <see cref="component"/>.
		/// </summary>
		IComponentTestObserver GetComponentObserver(IComponentDefinition component);

		/// <summary>
		/// Removes the the <see cref="IComponentTestObserver"/> for of the given <see cref="component"/>.<br/>
		/// The observer wont be updated anymore.
		/// </summary>
		void RemoveComponentObserver(IComponentDefinition component);
	}
}
