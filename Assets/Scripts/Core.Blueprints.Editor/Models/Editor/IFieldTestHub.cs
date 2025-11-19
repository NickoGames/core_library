using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <summary>
	/// Provides access to the information about integrity tests that run for a specific <see cref="IFieldModel"/>.<br/>
	/// </summary>
	/// <remarks>
	/// The hub is valid until the target <see cref="IFieldModel"/> was deleted.<br/>
	/// After that it wont update anymore.
	/// </remarks>
	public interface IFieldTestHub
	{
		/// <summary>
		/// Will be called every time the <see cref="TestState"/> changed.
		/// </summary>
		IEvent<TestState> OnTestStateChanged { get; }

		/// <summary>
		/// The current state of the tests running for the field.
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// The current available <see cref="IFieldTestFailResult"/> for the field.<br/>
		/// The Enumerable will be empty in case there are no fail results.
		/// </summary>
		IEnumerable<IFieldTestFailResult> FailResults { get; }
	}
}
