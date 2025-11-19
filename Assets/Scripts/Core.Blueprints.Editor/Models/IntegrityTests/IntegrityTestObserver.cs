using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <inheritdoc />
	public class IntegrityTestObserver : IIntegrityTestObserver
	{
		/// <inheritdoc />
		public IEvent OnTestsStarted => onTestsStarted;
		private MultiRegisterEvent onTestsStarted = new();

		/// <inheritdoc />
		public IEvent<float> OnProgressChanged => onProgressChanged;
		private MultiRegisterEvent<float> onProgressChanged = new();

		/// <inheritdoc />
		public IEvent OnAllTestsFinished => onAllTestsFinished;
		private MultiRegisterEvent onAllTestsFinished = new();

		/// <inheritdoc />
		public float Progress => testHandle?.Progress ?? 0;

		/// <inheritdoc />
		public int TestsFailed => testHandle?.TestsFailed ?? 0;

		private readonly BlueprintTestFramework testFramework;
		private readonly Dictionary<InheritanceBlueprintDefinition, BlueprintTestObserver> observerByBlueprint = new();

		private IAsyncTestHandle testHandle;

		public IntegrityTestObserver(BlueprintTestFramework testFramework)
		{
			this.testFramework = testFramework;
		}

		/// <inheritdoc />
		public void RunTests(IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			CancelCurrentHandle();

			testHandle = testFramework.RunTestsAsync(blueprints, 10);

			testHandle.OnBlueprintTestsFinished.Register(OnBlueprintTestsFailed);
			testHandle.OnAllTestsForBlueprintSucceed.Register(OnBlueprintTestsSucceed);
			testHandle.OnProgressChanged.Register(onProgressChanged.Invoke);
			testHandle.OnAllTestsFinished.Register(onAllTestsFinished.Invoke);

			foreach (BlueprintTestObserver blueprintObserver in observerByBlueprint.Values)
			{
				blueprintObserver.SetTestsRunning();
			}

			onTestsStarted.Invoke();
		}

		private void CancelCurrentHandle()
		{
			if (testHandle == null)
			{
				return;
			}

			testHandle.Cancel();
			testHandle.OnBlueprintTestsFinished.Unregister(OnBlueprintTestsFailed);
			testHandle.OnAllTestsForBlueprintSucceed.Unregister(OnBlueprintTestsSucceed);
			testHandle.OnProgressChanged.Unregister(onProgressChanged.Invoke);
			testHandle.OnAllTestsFinished.Unregister(onAllTestsFinished.Invoke);
		}

		/// <inheritdoc />
		public IBlueprintTestObserver GetBlueprintTestObserver(InheritanceBlueprintDefinition blueprint)
		{
			var observer = new BlueprintTestObserver();
			observerByBlueprint.Add(blueprint, observer);

			return observer;
		}

		/// <inheritdoc />
		public void RemoveBlueprintTestObserver(InheritanceBlueprintDefinition blueprint)
		{
			observerByBlueprint.Remove(blueprint);
		}

		private void OnBlueprintTestsFailed(IBlueprintDefinitionTestReport report)
		{
			if (observerByBlueprint.TryGetValue(report.TestedBlueprint, out BlueprintTestObserver blueprintObserver))
			{
				blueprintObserver.SetTestReport(report);
			}
		}

		private void OnBlueprintTestsSucceed(InheritanceBlueprintDefinition blueprint)
		{
			if (observerByBlueprint.TryGetValue(blueprint, out BlueprintTestObserver blueprintObserver))
			{
				blueprintObserver.SetAllTestsSucceed();
			}
		}
	}
}
