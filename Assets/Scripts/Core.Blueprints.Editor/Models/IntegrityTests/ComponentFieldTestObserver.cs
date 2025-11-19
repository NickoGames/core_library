using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Test.IntegrityTests;
using Core.Blueprints.Test.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.Models.IntegrityTests
{
	/// <inheritdoc />
	public class ComponentFieldTestObserver : IComponentFieldTestObserver
	{
		/// <inheritdoc />
		public IEvent OnTestsStarted => onTestsStarted;
		private readonly MultiRegisterEvent onTestsStarted = new();

		/// <inheritdoc />
		public IEvent OnAllTestsSucceed => onAllTestsSucceed;
		private readonly MultiRegisterEvent onAllTestsSucceed = new();

		/// <inheritdoc />
		public IEvent<IEnumerable<IComponentDefinitionFieldFailResult>> OnTestsFailed => onTestsFailed;
		private readonly MultiRegisterEvent<IEnumerable<IComponentDefinitionFieldFailResult>> onTestsFailed = new();

		/// <inheritdoc />
		public TestState TestState { get; private set; }

		/// <inheritdoc />
		public IEnumerable<IComponentDefinitionFieldFailResult> FailResults
		{
			get
			{
				return currentReport == null
					       ? Enumerable.Empty<IComponentDefinitionFieldFailResult>()
					       : currentReport.FailResults;
			}
		}

		private IComponentFieldTestReport currentReport;

		public ComponentFieldTestObserver()
		{
			TestState = TestState.NoTests;
		}

		public void SetTestsRunning()
		{
			TestState = TestState.TestsRunning;
			onTestsStarted.Invoke();
		}

		public void SetTestReport(IComponentFieldTestReport report)
		{
			currentReport = report;

			TestState = TestState.TestsFailed;
			onTestsFailed.Invoke(report.FailResults);
		}

		public void SetAllTestsSucceed()
		{
			currentReport = null;
			TestState = TestState.TestsSucceed;
			onAllTestsSucceed.Invoke();
		}
	}
}
