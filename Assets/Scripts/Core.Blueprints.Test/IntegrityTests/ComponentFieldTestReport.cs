using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <inheritdoc />
	internal class ComponentFieldTestReport : IComponentFieldTestReport
	{
		/// <inheritdoc />
		public InheritanceBlueprintDefinition TestedBlueprint { get; }
		/// <inheritdoc />
		public IComponentDefinition TestedComponent { get; }
		/// <inheritdoc />
		public FieldInfo TestedField { get; }

		/// <inheritdoc />
		public IEnumerable<IComponentDefinitionFieldFailResult> FailResults { get; }

		public ComponentFieldTestReport(
			InheritanceBlueprintDefinition testedBlueprint,
			IComponentDefinition testedComponent,
			FieldInfo testedField,
			IEnumerable<IComponentDefinitionFieldFailResult> failResults)
		{
			TestedBlueprint = testedBlueprint;
			TestedComponent = testedComponent;
			TestedField = testedField;
			FailResults = failResults;
		}
	}
}
