using System.Collections.Generic;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IBlueprintDefinitionFailResult"/> of the tested <see cref="InheritanceBlueprintDefinition"/>.
	/// </summary>
	public interface IBlueprintDefinitionTestReport
	{
		/// <summary>
		/// The <see cref="InheritanceBlueprintDefinition"/> that was tested.
		/// </summary>
		InheritanceBlueprintDefinition TestedBlueprint { get; }

		/// <summary>
		/// All <see cref="IBlueprintDefinitionFailResult"/> for the <see cref="TestedBlueprint"/>.
		/// </summary>
		/// <returns>
		/// This does also contain the results for the components and fields of the <see cref="TestedBlueprint"/>.
		/// </returns>
		IEnumerable<IBlueprintDefinitionFailResult> FailResults { get; }

		/// <summary>
		/// Tries to get the <see cref="IComponentTestReport"/> of the given component of the <see cref="TestedBlueprint"/>.
		/// </summary>
		/// <returns>True in case there was a <see cref="IComponentTestReport"/>.</returns>
		/// <remarks>
		/// There wont be an <see cref="IComponentTestReport"/> in case the <see cref="component"/> has no failed test or was not tested at all.
		/// </remarks>
		bool TryGetComponentTestReport(IComponentDefinition component, out IComponentTestReport testReport);
	}
}
