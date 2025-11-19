using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.Events;
using Unity.Core.Editor.Events;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <inheritdoc cref="IAsyncTestSession"/>>
	public class AsyncTestSession : IAsyncTestSession, IDisposable
	{
		/// <inheritdoc />
		public IEvent<TestSessionState> OnStateChanged => onStateChanged;
		private readonly MultiRegisterEvent<TestSessionState> onStateChanged = new();

		/// <inheritdoc />
		public IEvent<IBlueprintTestReport> OnBlueprintTestsFinished => onBlueprintTestsFinished;
		private readonly MultiRegisterEvent<IBlueprintTestReport> onBlueprintTestsFinished = new();

		/// <inheritdoc />
		public IEvent<IBlueprintModel> OnAllTestsForBlueprintSucceed => onAllTestsForBlueprintSucceed;
		private readonly MultiRegisterEvent<IBlueprintModel> onAllTestsForBlueprintSucceed = new();

		/// <inheritdoc />
		public IEvent<float> OnProgressChanged => onProgressChanged;
		private MultiRegisterEvent<float> onProgressChanged = new();

		/// <inheritdoc />
		public int TotalTestAmount { get; private set; }

		/// <inheritdoc />
		public int RunTestsAmount { get; private set; }

		/// <inheritdoc />
		public int FailedTestsAmount { get; private set; }

		/// <inheritdoc />
		public float Progress => RunTestsAmount / (float)TotalTestAmount;

		/// <inheritdoc />
		public TestSessionState State
		{
			get => state;
			set
			{
				state = value;
				onStateChanged.Invoke(state);
			}
		}

		/// <inheritdoc />
		public IEnumerable<IBlueprintTestReport> TestReports => testReports;
		private readonly List<IBlueprintTestReport> testReports = new();

		/// <inheritdoc />
		public IEnumerable<IBlueprintModel> BlueprintsWithoutFailedTests => blueprintsWithoutFailedTests;
		private readonly List<IBlueprintModel> blueprintsWithoutFailedTests = new();

		private TestSessionState state = TestSessionState.Initial;

		private readonly Dictionary<IBlueprintModel, List<IBlueprintTest>> testsByBlueprint = new();
		private readonly IEnumerable<IBlueprintTest> availableTests;
		private readonly BlueprintCatalogModel context;
		private readonly IEditorEventHub eventHub;
		private readonly Stopwatch stopWatch = new();
		private readonly TimeSpan timePerFrame;

		private IBlueprintModel[] blueprints;
		private int currentBlueprintIndex;
		private int currentTestIndex;
		private List<IBlueprintTestFailResult> currentFailResults = new();

		/// <param name="availableTests">All available tests.</param>
		/// <param name="context">The context to use when running the tests.</param>
		/// <param name="eventHub">The eventhub to use for updating the tests.</param>
		/// <param name="timePerFrame">The duration to use for running the tests per frame.</param>
		public AsyncTestSession(
			IEnumerable<IBlueprintTest> availableTests,
			BlueprintCatalogModel context,
			IEditorEventHub eventHub,
			TimeSpan timePerFrame)
		{
			this.availableTests = availableTests;
			this.context = context;
			this.eventHub = eventHub;
			this.timePerFrame = timePerFrame;

			eventHub.Update.Register(EditorUpdate);

			currentBlueprintIndex = 0;
			currentTestIndex = 0;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			eventHub.Update.Unregister(EditorUpdate);
		}

		/// <inheritdoc />
		public void StartTests(IEnumerable<IBlueprintModel> blueprints)
		{
			this.blueprints = blueprints.ToArray();
			LoadTestsPerBlueprint();

			testReports.Clear();
			blueprintsWithoutFailedTests.Clear();

			currentBlueprintIndex = 0;
			currentTestIndex = 0;
			RunTestsAmount = 0;
			FailedTestsAmount = 0;

			State = TestSessionState.Running;
		}

		private void LoadTestsPerBlueprint()
		{
			testsByBlueprint.Clear();
			TotalTestAmount = 0;

			foreach (IBlueprintModel blueprint in blueprints)
			{
				foreach (IBlueprintTest test in availableTests)
				{
					if (test.CanRun(blueprint, context))
					{
						if (!testsByBlueprint.ContainsKey(blueprint))
						{
							testsByBlueprint.Add(blueprint, new List<IBlueprintTest>());
						}

						testsByBlueprint[blueprint].Add(test);
						TotalTestAmount++;
					}
				}
			}
		}

		/// <inheritdoc />
		public void Pause()
		{
			State = TestSessionState.Paused;
		}

		/// <inheritdoc />
		public void Continue()
		{
			State = TestSessionState.Running;
		}

		private void EditorUpdate()
		{
			if (State == TestSessionState.Running)
			{
				RunTests();
			}
		}

		private void RunTests()
		{
			stopWatch.Restart();

			while (stopWatch.ElapsedMilliseconds < timePerFrame.Milliseconds)
			{
				IBlueprintModel currentBlueprint = blueprints[currentBlueprintIndex];
				onProgressChanged.Invoke(Progress);

				if (CallTestsForForBlueprintRun(currentBlueprint))
				{
					if (currentFailResults.Count > 0)
					{
						GenerateTestReport(currentBlueprint);
					}
					else
					{
						blueprintsWithoutFailedTests.Add(currentBlueprint);
						onAllTestsForBlueprintSucceed.Invoke(currentBlueprint);
					}

					currentTestIndex = 0;
					currentFailResults.Clear();
					currentBlueprintIndex++;

					if (AllBlueprintsTested())
					{
						State = TestSessionState.Finished;
						break;
					}
				}

				if (testsByBlueprint[currentBlueprint][currentTestIndex]
				    .Run(currentBlueprint, context, out IBlueprintTestFailResult failResult))
				{
					currentFailResults.Add(failResult);
					FailedTestsAmount++;
				}

				RunTestsAmount++;
				currentTestIndex++;
			}
		}

		private bool CallTestsForForBlueprintRun(IBlueprintModel currentBlueprint)
		{
			return currentTestIndex == testsByBlueprint[currentBlueprint].Count;
		}

		private void GenerateTestReport(IBlueprintModel currentBlueprint)
		{
			var report = new BlueprintTestReport(currentBlueprint, currentFailResults.ToArray());
			testReports.Add(report);
			onBlueprintTestsFinished.Invoke(report);
		}

		private bool AllBlueprintsTested()
		{
			return currentBlueprintIndex == blueprints.Length;
		}
	}
}
