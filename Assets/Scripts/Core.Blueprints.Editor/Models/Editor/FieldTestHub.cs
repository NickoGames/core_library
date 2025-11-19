using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.Editor
{
	/// <inheritdoc />
	public class FieldTestHub : IFieldTestHub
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
		public IEnumerable<IFieldTestFailResult> FailResults => failResults;
		private readonly List<IFieldTestFailResult> failResults = new();
		private readonly IFieldModel observedField;
		private readonly IAsyncTestSession testSession;

		public FieldTestHub(IFieldModel observedField, IAsyncTestSession testSession)
		{
			this.observedField = observedField;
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
		}

		private void LoadTestState(IAsyncTestSession testSession)
		{
			foreach (IBlueprintModel blueprint in testSession.BlueprintsWithoutFailedTests)
			{
				if (blueprint == observedField.OwningComponent.Owner)
				{
					TestState = TestState.TestsSucceed;
					return;
				}
			}

			foreach (IBlueprintTestReport testReport in testSession.TestReports)
			{
				if (testReport.TestedBlueprint == observedField.OwningComponent.Owner)
				{
					if (testReport.TryGetComponentTestReport(
						    observedField.OwningComponent,
						    out IComponentTestReport componentTestReport))
					{
						if (componentTestReport.TryGetFieldTestReport(
							    observedField,
							    out IFieldTestReport fieldTestReport))
						{
							failResults.AddRange(fieldTestReport.FailResults);
							TestState = TestState.TestsFailed;
							return;
						}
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
			if (blueprint != observedField.OwningComponent.Owner)
			{
				return;
			}

			TestState = TestState.TestsSucceed;
		}

		private void BlueprintTestsFailed(IBlueprintTestReport testReport)
		{
			if (testReport.TestedBlueprint != observedField.OwningComponent.Owner)
			{
				return;
			}

			if (testReport.TryGetComponentTestReport(
				    observedField.OwningComponent,
				    out IComponentTestReport componentTestReport))
			{
				if (componentTestReport.TryGetFieldTestReport(observedField, out IFieldTestReport fieldTestReport))
				{
					failResults.AddRange(fieldTestReport.FailResults);
					TestState = TestState.TestsFailed;
					return;
				}
			}

			TestState = TestState.TestsSucceed;
		}
	}
}
