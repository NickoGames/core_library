using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <inheritdoc />
	internal class FieldTestReport : IFieldTestReport
	{
		/// <inheritdoc />
		public IBlueprintModel TestedBlueprint { get; }

		/// <inheritdoc />
		public IComponentModel TestedComponent { get; }

		/// <inheritdoc />
		public IFieldModel TestedField { get; }

		/// <inheritdoc />
		public IEnumerable<IFieldTestFailResult> FailResults { get; }

		public FieldTestReport(
			IBlueprintModel testedBlueprint,
			IComponentModel testedComponent,
			IFieldModel testedField,
			IEnumerable<IFieldTestFailResult> failResults)
		{
			TestedBlueprint = testedBlueprint;
			TestedComponent = testedComponent;
			TestedField = testedField;
			FailResults = failResults;
		}
	}
}
