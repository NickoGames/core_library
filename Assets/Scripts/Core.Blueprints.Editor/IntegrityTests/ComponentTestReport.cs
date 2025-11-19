using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <inheritdoc />
	internal class ComponentTestReport : IComponentTestReport
	{
		/// <inheritdoc />
		public IBlueprintModel TestedBlueprint { get; }

		/// <inheritdoc />
		public IComponentModel TestedComponent { get; }

		/// <inheritdoc />
		public IEnumerable<IComponentTestFailResult> FailResults { get; }

		private readonly Dictionary<IFieldModel, FieldTestReport> fieldReportsByField = new();

		public ComponentTestReport(
			IBlueprintModel testedBlueprint,
			IComponentModel testedComponent,
			IEnumerable<IComponentTestFailResult> failResults)
		{
			TestedBlueprint = testedBlueprint;
			TestedComponent = testedComponent;
			FailResults = failResults;

			CreateFieldReports();
		}

		private void CreateFieldReports()
		{
			Dictionary<IFieldModel, List<IFieldTestFailResult>> failResultsByField = new();

			foreach (IComponentTestFailResult failResult in FailResults)
			{
				if (failResult is IFieldTestFailResult fieldFailResult)
				{
					if (!failResultsByField.ContainsKey(fieldFailResult.Field))
					{
						failResultsByField.Add(fieldFailResult.Field, new List<IFieldTestFailResult>());
					}

					failResultsByField[fieldFailResult.Field].Add(fieldFailResult);
				}
			}

			foreach (IFieldModel field in failResultsByField.Keys)
			{
				fieldReportsByField.Add(
					field,
					new FieldTestReport(TestedBlueprint, TestedComponent, field, failResultsByField[field]));
			}
		}

		/// <inheritdoc />
		public bool TryGetFieldTestReport(
			IFieldModel field,
			out IFieldTestReport testReport)
		{
			if (fieldReportsByField.TryGetValue(field, out FieldTestReport fieldTestReport))
			{
				testReport = fieldTestReport;
				return true;
			}

			testReport = null;
			return false;
		}
	}
}
