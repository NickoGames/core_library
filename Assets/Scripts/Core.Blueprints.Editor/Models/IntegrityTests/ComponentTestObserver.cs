using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Core.Blueprints.Test.IntegrityTests;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <inheritdoc />
	public class ComponentTestObserver : IComponentTestObserver
	{
		/// <inheritdoc />
		public IEvent OnTestsStarted => onTestsStarted;
		private readonly MultiRegisterEvent onTestsStarted = new();

		/// <inheritdoc />
		public IEvent OnAllTestsSucceed => onAllTestsSucceed;
		private readonly MultiRegisterEvent onAllTestsSucceed = new();

		/// <inheritdoc />
		public IEvent<IEnumerable<IComponentDefinitionFailResult>> OnTestsFailed => onTestsFailed;
		private readonly MultiRegisterEvent<IEnumerable<IComponentDefinitionFailResult>> onTestsFailed = new();

		/// <inheritdoc />
		public TestState TestState { get; private set; }

		/// <inheritdoc />
		public IEnumerable<IComponentDefinitionFailResult> FailResults
		{
			get
			{
				return currentReport == null
					       ? Enumerable.Empty<IComponentDefinitionFailResult>()
					       : currentReport.FailResults;
			}
		}

		private readonly Dictionary<FieldInfo, ComponentFieldTestObserver> fieldObserverByField = new();

		private IComponentTestReport currentReport;

		public ComponentTestObserver()
		{
			TestState = TestState.NoTests;
		}

		/// <inheritdoc />
		public IComponentFieldTestObserver GetComponentFieldObserver(FieldInfo field)
		{
			var observer = new ComponentFieldTestObserver();
			fieldObserverByField.Add(field, observer);

			return observer;
		}

		public void SetTestsRunning()
		{
			TestState = TestState.TestsRunning;
			onTestsStarted.Invoke();

			foreach (ComponentFieldTestObserver observer in fieldObserverByField.Values)
			{
				observer.SetTestsRunning();
			}
		}

		public void SetTestReport(IComponentTestReport report)
		{
			currentReport = report;

			TestState = TestState.TestsFailed;
			onTestsFailed.Invoke(report.FailResults);

			foreach (FieldInfo fieldInfo in fieldObserverByField.Keys)
			{
				if (report.TryGetFieldTestReport(fieldInfo, out IComponentFieldTestReport fieldTestReport))
				{
					fieldObserverByField[fieldInfo].SetTestReport(fieldTestReport);
					continue;
				}

				fieldObserverByField[fieldInfo].SetAllTestsSucceed();
			}
		}

		public void SetAllTestsSucceed()
		{
			currentReport = null;
			TestState = TestState.TestsSucceed;

			foreach (ComponentFieldTestObserver fieldTestObserver in fieldObserverByField.Values)
			{
				fieldTestObserver.SetAllTestsSucceed();
			}

			onAllTestsSucceed.Invoke();
		}
	}
}
