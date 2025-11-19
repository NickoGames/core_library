using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <inheritdoc />
	internal class BlueprintTestReport : IBlueprintTestReport
	{
		/// <inheritdoc />
		public IBlueprintModel TestedBlueprint { get; }

		/// <inheritdoc />
		public IEnumerable<IBlueprintTestFailResult> FailResults { get; }

		private readonly Dictionary<IComponentModel, ComponentTestReport> componentReportsByComponent = new();

		public BlueprintTestReport(
			IBlueprintModel blueprint,
			IEnumerable<IBlueprintTestFailResult> failResults)
		{
			TestedBlueprint = blueprint;
			FailResults = failResults;

			CreateComponentTestResults();
		}

		private void CreateComponentTestResults()
		{
			Dictionary<IComponentModel, List<IComponentTestFailResult>>
				failResultsByComponent = new();

			foreach (IBlueprintTestFailResult testResult in FailResults)
			{
				if (testResult is IComponentTestFailResult componentFailResult)
				{
					if (!failResultsByComponent.ContainsKey(componentFailResult.Component))
					{
						failResultsByComponent.Add(
							componentFailResult.Component,
							new List<IComponentTestFailResult>());
					}

					failResultsByComponent[componentFailResult.Component].Add(componentFailResult);
				}
			}

			foreach (IComponentModel component in failResultsByComponent.Keys)
			{
				componentReportsByComponent.Add(
					component,
					new ComponentTestReport(TestedBlueprint, component, failResultsByComponent[component]));
			}
		}

		/// <inheritdoc />
		public bool TryGetComponentTestReport(IComponentModel component, out IComponentTestReport testReport)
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
