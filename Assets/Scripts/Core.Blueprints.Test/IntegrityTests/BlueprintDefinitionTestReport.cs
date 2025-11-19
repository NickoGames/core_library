using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc />
	internal class BlueprintDefinitionTestReport : IBlueprintDefinitionTestReport
	{
		/// <inheritdoc />
		public InheritanceBlueprintDefinition TestedBlueprint { get; }

		/// <inheritdoc />
		public IEnumerable<IBlueprintDefinitionFailResult> FailResults { get; }

		private readonly Dictionary<IComponentDefinition, ComponentTestReport> componentReportsByComponent = new();

		public BlueprintDefinitionTestReport(
			InheritanceBlueprintDefinition blueprint,
			IEnumerable<IBlueprintDefinitionFailResult> failResults)
		{
			TestedBlueprint = blueprint;
			FailResults = failResults;

			CreateComponentTestResults();
		}

		private void CreateComponentTestResults()
		{
			Dictionary<IComponentDefinition, List<IComponentDefinitionFailResult>>
				failResultsByComponent = new();

			foreach (IBlueprintDefinitionFailResult testResult in FailResults)
			{
				if (testResult is IComponentDefinitionFailResult componentFailResult)
				{
					if (!failResultsByComponent.ContainsKey(componentFailResult.Component))
					{
						failResultsByComponent.Add(
							componentFailResult.Component,
							new List<IComponentDefinitionFailResult>());
					}

					failResultsByComponent[componentFailResult.Component].Add(componentFailResult);
				}
			}

			foreach (IComponentDefinition component in failResultsByComponent.Keys)
			{
				componentReportsByComponent.Add(
					component,
					new ComponentTestReport(TestedBlueprint, component, failResultsByComponent[component]));
			}
		}

		/// <inheritdoc />
		public bool TryGetComponentTestReport(IComponentDefinition component, out IComponentTestReport testReport)
		{
			if (componentReportsByComponent.TryGetValue(component, out ComponentTestReport componentTestReport))
			{
				testReport = componentTestReport;
				return true;
			}

			testReport = null;
			return false;
		}
	}
}
