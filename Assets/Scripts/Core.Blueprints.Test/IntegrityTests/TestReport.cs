using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc />
	internal class TestReport : ITestReport
	{
		/// <inheritdoc />
		public bool AllTestsSucceed { get; }

		/// <inheritdoc />
		public long Duration { get; }

		/// <inheritdoc />
		public int FailedTestAmount { get; }

		/// <inheritdoc />
		public IEnumerable<IBlueprintDefinitionTestReport> BlueprintTestReports =>
			blueprintTestReportsByBlueprint.Values;

		private readonly Dictionary<InheritanceBlueprintDefinition, BlueprintDefinitionTestReport>
			blueprintTestReportsByBlueprint =
				new();

		public TestReport(
			Dictionary<InheritanceBlueprintDefinition, IEnumerable<IBlueprintDefinitionFailResult>> resultsByBlueprint,
			long duration)
		{
			Duration = duration;
			FailedTestAmount = resultsByBlueprint.Count;

			AllTestsSucceed = true;
			foreach (InheritanceBlueprintDefinition blueprint in resultsByBlueprint.Keys)
			{
				var blueprintTestReport = new BlueprintDefinitionTestReport(blueprint, resultsByBlueprint[blueprint]);
				blueprintTestReportsByBlueprint.Add(
					blueprint,
					blueprintTestReport);

				AllTestsSucceed = false;
			}
		}

		/// <inheritdoc />
		public IBlueprintDefinitionTestReport GetBlueprintTestReport(InheritanceBlueprintDefinition blueprint)
		{
			return blueprintTestReportsByBlueprint[blueprint];
		}

		/// <inheritdoc />
		public bool TryGetBlueprintTestReport(
			InheritanceBlueprintDefinition blueprint,
			out IBlueprintDefinitionTestReport blueprintDefinitionTestReport)
		{
			if (blueprintTestReportsByBlueprint.TryGetValue(blueprint, out BlueprintDefinitionTestReport report))
			{
				blueprintDefinitionTestReport = report;
				return true;
			}

			blueprintDefinitionTestReport = null;
			return false;
		}
	}
}
