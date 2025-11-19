using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <summary>
	/// Provides access to the information about integrity tests that run for a specific <see cref="IBlueprintModel"/>.<br/>
	/// </summary>
	/// <remarks>
	/// The hub is valid until the target <see cref="IBlueprintModel"/> was deleted.<br/>
	/// After that it wont update anymore.
	/// </remarks>
	public interface IBlueprintTestHub
	{
		/// <summary>
		/// Will be called every time the <see cref="TestState"/> changed.
		/// </summary>
		IEvent<TestState> OnTestStateChanged { get; }

		/// <summary>
		/// The current state of the tests running for the blueprint.
		/// </summary>
		TestState TestState { get; }

		/// <summary>
		/// The current available <see cref="IBlueprintTestFailResult"/> for the blueprint.<br/>
		/// The Enumerable will be empty in case there are no fail results.
		/// </summary>
		IEnumerable<IBlueprintTestFailResult> FailResults { get; }

		/// <summary>
		/// Gets a <see cref="IComponentTestHub"/> that is responsible for the given <see cref="IComponentModel"/>.
		/// </summary>
		/// <remarks>
		/// The <see cref="IComponentTestHub"/> does not need to be disposed.
		/// </remarks>
		IComponentTestHub GetComponentTestHub(IComponentModel component);
	}
}
