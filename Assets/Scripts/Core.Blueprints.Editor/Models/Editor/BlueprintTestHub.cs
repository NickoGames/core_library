using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <inheritdoc />
	public class BlueprintTestHub : IBlueprintTestHub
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
		public IEnumerable<IBlueprintTestFailResult> FailResults => failResults;
		private readonly List<IBlueprintTestFailResult> failResults = new();

		private readonly Dictionary<IComponentModel, ComponentTestHub> componentTestHubsByComponent = new();
		private readonly IBlueprintModel observedBlueprint;
		private readonly IAsyncTestSession testSession;

		public BlueprintTestHub(IBlueprintModel observedBlueprint, IAsyncTestSession testSession)
		{
			this.observedBlueprint = observedBlueprint;
			this.testSession = testSession;

			observedBlueprint.OnComponentDeleted.Register(ComponentDeleted);

			testSession.OnStateChanged.Register(SessionStateChanged);
			testSession.OnAllTestsForBlueprintSucceed.Register(BlueprintTestsSucceed);
			testSession.OnBlueprintTestsFinished.Register(BlueprintTestsFailed);

			LoadTestState(testSession);
		}

		public void Clear()
		{
			observedBlueprint.OnComponentDeleted.Unregister(ComponentDeleted);

			testSession.OnStateChanged.Unregister(SessionStateChanged);
			testSession.OnAllTestsForBlueprintSucceed.Unregister(BlueprintTestsSucceed);
			testSession.OnBlueprintTestsFinished.Unregister(BlueprintTestsFailed);

			foreach (ComponentTestHub componentTestHub in componentTestHubsByComponent.Values)
			{
				componentTestHub.Clear();
			}
			componentTestHubsByComponent.Clear();
		}

		/// <inheritdoc />
		public IComponentTestHub GetComponentTestHub(IComponentModel component)
		{
			if (componentTestHubsByComponent.TryGetValue(component, out ComponentTestHub componentTestHub))
			{
				return componentTestHub;
			}

			var newTestHub = new ComponentTestHub(component, testSession);
			componentTestHubsByComponent.Add(component, newTestHub);
			return newTestHub;
		}

		private void LoadTestState(IAsyncTestSession testSession)
		{
			foreach (IBlueprintModel blueprint in testSession.BlueprintsWithoutFailedTests)
			{
				if (blueprint == observedBlueprint)
				{
					TestState = TestState.TestsSucceed;
					return;
				}
				BlueprintTestsSucceed(observedBlueprint);
			}

			foreach (IBlueprintTestReport testReport in testSession.TestReports)
			{
				if (testReport.TestedBlueprint == observedBlueprint)
				{
					TestState = TestState.TestsFailed;
					failResults.AddRange(testReport.FailResults);
					return;
				}
			}

			TestState = TestState.NoTests;
		}

		private void ComponentDeleted(IComponentModel component)
		{
			if (componentTestHubsByComponent.TryGetValue(component, out ComponentTestHub componentTestHub))
			{
				componentTestHub.Clear();
				componentTestHubsByComponent.Remove(component);
			}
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
			if (blueprint == observedBlueprint)
			{
				TestState = TestState.TestsSucceed;
			}
		}

		private void BlueprintTestsFailed(IBlueprintTestReport testReport)
		{
			if (testReport.TestedBlueprint == observedBlueprint)
			{
				failResults.AddRange(testReport.FailResults);
				TestState = TestState.TestsFailed;
			}
		}
	}
}
