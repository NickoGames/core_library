using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Test.IntegrityTests;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <inheritdoc />
	public class BlueprintTestObserver : IBlueprintTestObserver
	{
		/// <inheritdoc />
		public IEvent OnTestsStarted => onTestsStarted;
		private readonly MultiRegisterEvent onTestsStarted = new();

		/// <inheritdoc />
		public IEvent OnAllTestsSucceed => onAllTestsSucceed;
		private readonly MultiRegisterEvent onAllTestsSucceed = new();

		/// <inheritdoc />
		public IEvent<IEnumerable<IBlueprintDefinitionFailResult>> OnTestsFailed => onTestsFailed;
		private readonly MultiRegisterEvent<IEnumerable<IBlueprintDefinitionFailResult>> onTestsFailed = new();

		/// <inheritdoc />
		public TestState TestState { get; private set; }

		/// <inheritdoc />
		public IEnumerable<IBlueprintDefinitionFailResult> FailResults
		{
			get
			{
				return currentReport == null
					       ? Enumerable.Empty<IBlueprintDefinitionFailResult>()
					       : currentReport.FailResults;
			}
		}

		private readonly Dictionary<IComponentDefinition, ComponentTestObserver> componentObserverByComponent = new();
		private IBlueprintDefinitionTestReport currentReport;

		public BlueprintTestObserver()
		{
			TestState = TestState.NoTests;
		}

		/// <inheritdoc />
		public IComponentTestObserver GetComponentObserver(IComponentDefinition component)
		{
			var componentTestObserver = new ComponentTestObserver();
			componentObserverByComponent.Add(component, componentTestObserver);

			return componentTestObserver;
		}

		/// <inheritdoc />
		public void RemoveComponentObserver(IComponentDefinition component)
		{
			componentObserverByComponent.Remove(component);
		}

		public void SetTestsRunning()
		{
			TestState = TestState.TestsRunning;
			onTestsStarted.Invoke();

			foreach (ComponentTestObserver componentTestObserver in componentObserverByComponent.Values)
			{
				componentTestObserver.SetTestsRunning();
			}
		}

		public void SetTestReport(IBlueprintDefinitionTestReport report)
		{
			currentReport = report;
			TestState = TestState.TestsFailed;

			foreach (IComponentDefinition component in componentObserverByComponent.Keys)
			{
				if (report.TryGetComponentTestReport(component, out IComponentTestReport componentTestReport))
				{
					componentObserverByComponent[component].SetTestReport(componentTestReport);
					continue;
				}

				componentObserverByComponent[component].SetAllTestsSucceed();
			}

			onTestsFailed.Invoke(report.FailResults);
		}

		public void SetAllTestsSucceed()
		{
			currentReport = null;
			TestState = TestState.TestsSucceed;

			foreach (ComponentTestObserver componentTestObserver in componentObserverByComponent.Values)
			{
				componentTestObserver.SetAllTestsSucceed();
			}

			onAllTestsSucceed.Invoke();
		}
	}
}
