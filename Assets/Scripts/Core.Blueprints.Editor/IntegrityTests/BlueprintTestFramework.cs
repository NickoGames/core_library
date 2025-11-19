using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Inheritance;
using Unity.Core.Editor.Events;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Integrity Test framework for <see cref="InheritanceBlueprintDefinition"/>s.
	/// </summary>
	public sealed class BlueprintTestFramework
		: TestFramework<
			IBlueprintModel,
			BlueprintCatalogModel,
			IBlueprintTest,
			IBlueprintTestFailResult>
	{
		private readonly IEditorEventHub eventHub;
		private readonly Dictionary<IAsyncTestSession, AsyncTestSession> testSessionsByInterface = new();
		private readonly TimeSpan asyncTestDuration;

		public BlueprintTestFramework(
			BlueprintCatalogModel context,
			IEditorEventHub eventHub,
			IBlueprintTestFrameWorkSettings settings,
			params Assembly[] testAssemblies) : base(context, testAssemblies)
		{
			this.eventHub = eventHub;
			asyncTestDuration = settings.IntegrityTestDuration;
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			foreach (AsyncTestSession testSession in testSessionsByInterface.Values)
			{
				testSession.Dispose();
			}

			testSessionsByInterface.Clear();
		}

		/// <summary>
		/// Runs all available tests for the given collection of <see cref="blueprints"/> synchronously.
		/// </summary>
		public IDictionary<IBlueprintModel, IBlueprintTestReport> RunTests(IEnumerable<IBlueprintModel> blueprints)
		{
			Dictionary<IBlueprintModel, IEnumerable<IBlueprintTestFailResult>> testResults =
				RunAllTests(blueprints);

			return testResults.ToDictionary(
				entry => entry.Key,
				entry => (IBlueprintTestReport)new BlueprintTestReport(entry.Key, entry.Value));
		}

		/// <summary>
		/// Runs all tests for the given <see cref="blueprint"/> synchronously.
		/// </summary>
		/// <returns>True in case any tests failed.</returns>
		public IBlueprintTestReport RunTests(IBlueprintModel blueprint)
		{
			IEnumerable<IBlueprintTestFailResult> failResults = RunAllTests(blueprint);

			return new BlueprintTestReport(blueprint, failResults);
		}

		/// <summary>
		/// Creates a new <see cref="IAsyncTestSession"/> that can be used to run tests asynchronously.<br/>.
		/// </summary>
		public IAsyncTestSession CreateAsyncTestSession()
		{
			IEnumerable<IBlueprintTest> tests = GetAllTests();
			var session = new AsyncTestSession(tests, Context, eventHub, asyncTestDuration);
			testSessionsByInterface.Add(session, session);

			return session;
		}

		/// <summary>
		/// Destroy the async test session.<br/>
		/// The session wont be able to run tests anymore.
		/// </summary>
		public void DestroyAsyncTestSession(IAsyncTestSession session)
		{
			testSessionsByInterface[session].Dispose();
			testSessionsByInterface.Remove(session);
		}
	}
}
