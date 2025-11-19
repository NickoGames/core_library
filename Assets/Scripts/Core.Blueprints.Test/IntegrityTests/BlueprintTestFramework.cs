using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Test.IntegrityTests;
using Unity.Core.Editor.Events;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Integrity Test framework for <see cref="InheritanceBlueprintDefinition"/>s.
	/// </summary>
	public sealed class BlueprintTestFramework
		: TestFramework<
			InheritanceBlueprintDefinition,
			IBlueprintTestContext,
			BlueprintDefinitionTest,
			IBlueprintDefinitionFailResult>
	{
		private readonly List<AsyncTestHandle> testHandles = new();
		private readonly Stopwatch stopWatch = new Stopwatch();
		private readonly IEditorEventHub eventHub;

		public BlueprintTestFramework(IEditorEventHub eventHub, params Assembly[] testAssemblies) : base(testAssemblies)
		{
			this.eventHub = eventHub;
			eventHub.Update.Register(EditorUpdate);
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			eventHub.Update.Unregister(EditorUpdate);
		}

		/// <summary>
		/// Runs all tests for the given collection of <see cref="InheritanceBlueprintDefinition"/>.
		/// </summary>
		public ITestReport RunTests(IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			stopWatch.Restart();

			var context = new BlueprintTestContext(blueprints);
			Dictionary<InheritanceBlueprintDefinition, IEnumerable<IBlueprintDefinitionFailResult>> testResults =
				RunAllTests(
					context.AllBlueprints,
					context);

			long duration = stopWatch.ElapsedMilliseconds;
			stopWatch.Stop();

			return new TestReport(testResults, duration);
		}

		/// <summary>
		/// Runs all tests for the given <see cref="InheritanceBlueprintDefinition"/>.
		/// </summary>
		/// <returns>True in case any tests failed.</returns>
		public bool RunTests(
			InheritanceBlueprintDefinition blueprint,
			IEnumerable<InheritanceBlueprintDefinition> allBlueprints,
			out IBlueprintDefinitionTestReport report)
		{
			stopWatch.Restart();

			var context = new BlueprintTestContext(allBlueprints);
			if (RunAllTests(
				    blueprint,
				    context,
				    out IEnumerable<IBlueprintDefinitionFailResult> testResults))
			{
				stopWatch.Stop();
				long duration = stopWatch.ElapsedMilliseconds;

				report = new BlueprintDefinitionTestReport(blueprint, testResults);
				return true;
			}

			report = null;
			return false;
		}

		/// <summary>
		/// Runs all tests for the given collection of <see cref="InheritanceBlueprintDefinition"/> asynchronously.
		/// </summary>
		/// <remarks>
		/// The order in which the tests are executed is based on the order of the <see cref="InheritanceBlueprintDefinition"/> in the <see cref="blueprints"/>.
		/// </remarks>
		public IAsyncTestHandle RunTestsAsync(
			IEnumerable<InheritanceBlueprintDefinition> blueprints,
			long millisecondsPerTick)
		{
			InheritanceBlueprintDefinition[] blueprintsArray = blueprints.ToArray();
			var context = new BlueprintTestContext(blueprintsArray);
			var testsByBlueprint = new Dictionary<InheritanceBlueprintDefinition, BlueprintDefinitionTest[]>();

			foreach (InheritanceBlueprintDefinition blueprint in blueprintsArray)
			{
				BlueprintDefinitionTest[] tests = GetTestsForTarget(blueprint, context).ToArray();
				testsByBlueprint.Add(blueprint, tests);
			}

			var testHandle = new AsyncTestHandle(blueprintsArray, testsByBlueprint, context, millisecondsPerTick);
			testHandles.Add(testHandle);
			return testHandle;
		}

		private void EditorUpdate()
		{
			for (int i = testHandles.Count - 1; i >= 0; i--)
			{
				AsyncTestHandle testHandle = testHandles[i];
				if (testHandle.IsCanceled || testHandle.AllTestsFinished)
				{
					testHandle.Dispose();
					testHandles.RemoveAt(i);
					continue;
				}

				testHandle.Tick();
			}
		}
	}
}
