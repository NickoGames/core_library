using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <inheritdoc />
	public class ComponentTestHub : IComponentTestHub
	{
		/// <inheritdoc />
		public IEvent<TestState> OnTestStateChanged => onTestStateChanged;
		private readonly MultiRegisterEvent<TestState> onTestStateChanged = new();

		/// <inheritdoc />
		public TestState TestState
		{
			get => testState;
			set
			{
				testState = value;
				onTestStateChanged.Invoke(testState);
			}
		}
		private TestState testState;

		/// <inheritdoc />
		public IEnumerable<IComponentTestFailResult> FailResults => failResults;
		private readonly List<IComponentTestFailResult> failResults = new();

		private readonly Dictionary<IFieldModel, FieldTestHub> fieldTestHubsByField = new();
		private readonly IComponentModel observedComponent;
		private readonly IAsyncTestSession testSession;

		public ComponentTestHub(IComponentModel observedComponent, IAsyncTestSession testSession)
		{
			this.observedComponent = observedComponent;
			this.testSession = testSession;

			testSession.OnStateChanged.Register(SessionStateChanged);
			testSession.OnAllTestsForBlueprintSucceed.Register(BlueprintTestsSucceed);
			testSession.OnBlueprintTestsFinished.Register(BlueprintTestsFailed);

			LoadTestState(testSession);
		}

		public void Clear()
		{
			testSession.OnStateChanged.Unregister(SessionStateChanged);
			testSession.OnAllTestsForBlueprintSucceed.Unregister(BlueprintTestsSucceed);
			testSession.OnBlueprintTestsFinished.Unregister(BlueprintTestsFailed);

			foreach (FieldTestHub fieldTestHub in fieldTestHubsByField.Values)
			{
				fieldTestHub.Clear();
			}

			fieldTestHubsByField.Clear();
		}

		/// <inheritdoc />
		public IFieldTestHub GetFieldTestHub(IFieldModel field)
		{
			if (fieldTestHubsByField.TryGetValue(field, out FieldTestHub fieldTestHub))
			{
				return fieldTestHub;
			}

			var newTestHub = new FieldTestHub(field, testSession);
			fieldTestHubsByField.Add(field, newTestHub);
			return newTestHub;
		}

		private void LoadTestState(IAsyncTestSession testSession)
		{
			foreach (IBlueprintModel blueprint in testSession.BlueprintsWithoutFailedTests)
			{
				if (blueprint == observedComponent.Owner)
				{
					TestState = TestState.TestsSucceed;
					return;
				}
			}

			foreach (IBlueprintTestReport testReport in testSession.TestReports)
			{
				if (testReport.TestedBlueprint == observedComponent.Owner)
				{
					if (testReport.TryGetComponentTestReport(
						    observedComponent,
						    out IComponentTestReport componentTestReport))
					{
						failResults.AddRange(componentTestReport.FailResults);
						TestState = TestState.TestsFailed;
						return;
					}

					TestState = TestState.TestsSucceed;
					return;
				}
			}

			TestState = TestState.NoTests;
		}

		private void SessionStateChanged(TestSessionState state)
		{
			if (state == TestSessionState.Running)
			{
				TestState = TestState.TestsRunning;
				failResults.Clear();
			}
		}

		private void BlueprintTestsSucceed(IBlueprintModel blueprint)
		{
			if (blueprint == observedComponent.Owner)
			{
				TestState = TestState.TestsSucceed;
			}
		}

		private void BlueprintTestsFailed(IBlueprintTestReport testReport)
		{
			if (testReport.TestedBlueprint == observedComponent.Owner)
			{
				if (testReport.TryGetComponentTestReport(
					    observedComponent,
					    out IComponentTestReport componentTestReport))
				{
					failResults.AddRange(componentTestReport.FailResults);
					TestState = TestState.TestsFailed;
					return;
				}

				failResults.Clear();
				TestState = TestState.TestsSucceed;
			}
		}
	}
}
