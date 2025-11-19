using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <summary>
	/// Provides information about tests running on a specific <see cref="IComponentDefinition"/>.
	/// </summary>
	public interface IComponentTestObserver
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
		IEvent<IEnumerable<IComponentDefinitionFailResult>> OnTestsFailed { get; }

		/// <summary>
		/// The current state of the tests running for the <see cref="IComponentDefinition"/>.
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// The current <see cref="IComponentDefinitionFailResult"/> of the lasts time tests were run for the <see cref="IComponentDefinition"/>.
		/// </summary>
		IEnumerable<IComponentDefinitionFailResult> FailResults { get; }

		/// <summary>
		/// Creates a new <see cref="IComponentFieldTestObserver"/> for the given <see cref="FieldInfo"/>.<br/>
		/// This observer will take care of providing information about tests that run for the given <see cref="field"/>.
		/// </summary>
		IComponentFieldTestObserver GetComponentFieldObserver(FieldInfo field);
	}
}
