using System;
using System.Collections.Generic;
using System.Diagnostics;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc cref="IAsyncTestHandle"/>
	internal class AsyncTestHandle : IAsyncTestHandle, IDisposable
	{
		/// <inheritdoc />
		public IEvent<IBlueprintDefinitionTestReport> OnBlueprintTestsFinished => onBlueprintTestsFinished;
		private readonly MultiRegisterEvent<IBlueprintDefinitionTestReport> onBlueprintTestsFinished = new();

		/// <inheritdoc />
		public IEvent<InheritanceBlueprintDefinition> OnAllTestsForBlueprintSucceed => onAllTestsForBlueprintSucceed;
		private readonly MultiRegisterEvent<InheritanceBlueprintDefinition> onAllTestsForBlueprintSucceed = new();

		/// <inheritdoc />
		public IEvent OnAllTestsFinished => onAllTestsFinished;
		private readonly MultiRegisterEvent onAllTestsFinished = new();

		/// <inheritdoc />
		public IEvent<float> OnProgressChanged => onProgressChanged;
		private MultiRegisterEvent<float> onProgressChanged = new();

		/// <inheritdoc />
		public int TestsToRun { get; }

		/// <inheritdoc />
		public int TestsRun { get; private set; }

		/// <inheritdoc />
		public int TestsFailed { get; private set; }

		/// <inheritdoc />
		public float Progress => TestsRun / (float)TestsToRun;

		/// <inheritdoc />
		public bool AllTestsFinished { get; private set; }

		/// <summary>
		/// True if the handle was canceled.
		/// </summary>
		internal bool IsCanceled { get; private set; }

		private readonly InheritanceBlueprintDefinition[] blueprints;
		private readonly Dictionary<InheritanceBlueprintDefinition, BlueprintDefinitionTest[]> testsByBlueprint;
		private readonly IBlueprintTestContext context;

		private readonly Stopwatch stopWatch = new();
		private readonly long millisecondsPerTick;

		private int currentBlueprintIndex;
		private int currentTestIndex;
		private List<IBlueprintDefinitionFailResult> currentFailResults;

		/// <param name="blueprints">The the order in which the tests for the blueprints should be executed.</param>
		/// <param name="testsByBlueprint">The tests to run for each blueprint.</param>
		/// <param name="context">The context to use when running the tests.</param>
		/// <param name="millisecondsPerTick">The duration to use for running the tests per invocation of the <see cref="Tick"/> method.</param>
		public AsyncTestHandle(
			InheritanceBlueprintDefinition[] blueprints,
			Dictionary<InheritanceBlueprintDefinition, BlueprintDefinitionTest[]> testsByBlueprint,
			IBlueprintTestContext context,
			long millisecondsPerTick)
		{
			this.blueprints = blueprints;
			this.testsByBlueprint = testsByBlueprint;
			this.context = context;
			this.millisecondsPerTick = millisecondsPerTick;

			currentBlueprintIndex = 0;
			currentTestIndex = 0;
			currentFailResults = new List<IBlueprintDefinitionFailResult>();

			foreach (BlueprintDefinitionTest[] testCollection in testsByBlueprint.Values)
			{
				TestsToRun += testCollection.Length;
			}
		}

		/// <inheritdoc />
		public void Dispose() { }

		/// <inheritdoc />
		public void Cancel()
		{
			IsCanceled = true;
		}

		/// <summary>
		/// Executes the given tests until the total duration in milliseconds was reached.
		/// </summary>
		/// <exception cref="ArgumentException">In case the handle has been canceled.</exception>
		internal void Tick()
		{
			if (AllTestsFinished)
			{
				return;
			}

			if (IsCanceled)
			{
				throw new ArgumentException($"The {nameof(AsyncTestHandle)} was already disposed.");
			}

			RunTestsForCurrentBlueprint();
		}

		private void RunTestsForCurrentBlueprint()
		{
			stopWatch.Restart();

			InheritanceBlueprintDefinition currentBlueprint = blueprints[currentBlueprintIndex];
			for (int i = currentTestIndex; i < testsByBlueprint[currentBlueprint].Length; i++)
			{
				if (testsByBlueprint[currentBlueprint][currentTestIndex]
				    .Run(currentBlueprint, context, out IBlueprintDefinitionFailResult failResult))
				{
					currentFailResults.Add(failResult);
					TestsFailed++;
				}

				TestsRun++;
				currentTestIndex++;

				if (stopWatch.ElapsedMilliseconds >= millisecondsPerTick)
				{
					onProgressChanged.Invoke(Progress);
					return;
				}
			}

			if (currentFailResults.Count > 0)
			{
				var report = new BlueprintDefinitionTestReport(currentBlueprint, currentFailResults.ToArray());
				onBlueprintTestsFinished.Invoke(report);
			}
			else
			{
				onAllTestsForBlueprintSucceed.Invoke(currentBlueprint);
			}

			currentBlueprintIndex++;

			if (currentBlueprintIndex < blueprints.Length)
			{
				currentTestIndex = 0;
				currentFailResults.Clear();
				RunTestsForCurrentBlueprint();
			}
			else
			{
				AllTestsFinished = true;
				onAllTestsFinished.Invoke();
			}
		}
	}
}
