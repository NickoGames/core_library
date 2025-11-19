using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc />
	internal class ComponentTestReport : IComponentTestReport
	{
		/// <inheritdoc />
		public InheritanceBlueprintDefinition TestedBlueprint { get; }
		/// <inheritdoc />
		public IComponentDefinition TestedComponent { get; }

		/// <inheritdoc />
		public IEnumerable<IComponentDefinitionFailResult> FailResults { get; }

		private readonly Dictionary<FieldInfo, ComponentFieldTestReport> fieldReportsByField = new();

		public ComponentTestReport(
			InheritanceBlueprintDefinition testedBlueprint,
			IComponentDefinition testedComponent,
			IEnumerable<IComponentDefinitionFailResult> failResults)
		{
			TestedBlueprint = testedBlueprint;
			TestedComponent = testedComponent;
			FailResults = failResults;

			CreateFieldReports();
		}

		private void CreateFieldReports()
		{
			Dictionary<FieldInfo, List<IComponentDefinitionFieldFailResult>> failResultsByField = new();

			foreach (IComponentDefinitionFailResult failResult in FailResults)
			{
				if (failResult is IComponentDefinitionFieldFailResult fieldFailResult)
				{
					if (!failResultsByField.ContainsKey(fieldFailResult.Field))
					{
						failResultsByField.Add(fieldFailResult.Field, new List<IComponentDefinitionFieldFailResult>());
					}

					failResultsByField[fieldFailResult.Field].Add(fieldFailResult);
				}
			}

			foreach (FieldInfo field in failResultsByField.Keys)
			{
				fieldReportsByField.Add(
					field,
					new ComponentFieldTestReport(TestedBlueprint, TestedComponent, field, failResultsByField[field]));
			}
		}

		/// <inheritdoc />
		public bool TryGetFieldTestReport(
			FieldInfo fieldInfo,
			out IComponentFieldTestReport testReport)
		{
			if (fieldReportsByField.TryGetValue(fieldInfo, out ComponentFieldTestReport fieldTestReport))
			{
				testReport = fieldTestReport;
				return true;
			}

			testReport = null;
			return false;
		}
	}
}
