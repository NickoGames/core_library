using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <summary>
	/// Provides information about tests running on a specific <see cref="FieldInfo"/>.
	/// </summary>
	public interface IComponentFieldTestObserver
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
		IEvent<IEnumerable<IComponentDefinitionFieldFailResult>> OnTestsFailed { get; }

		/// <summary>
		/// The current state of the tests running for the <see cref="FieldInfo"/>.
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// The current <see cref="IComponentDefinitionFieldFailResult"/> of the lasts time tests were run for the <see cref="FieldInfo"/>.
		/// </summary>
		IEnumerable<IComponentDefinitionFieldFailResult> FailResults { get; }
	}
}
