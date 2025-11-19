using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IComponentDefinitionFailResult"/> of a tested <see cref="IComponentDefinition"/>.
	/// </summary>
	public interface IComponentTestReport
	{
		/// <summary>
		/// The <see cref="InheritanceBlueprintDefinition"/> that was tested.
		/// </summary>
		InheritanceBlueprintDefinition TestedBlueprint { get; }

		/// <summary>
		/// The <see cref="IComponentDefinition"/> that was tested.
		/// </summary>
		IComponentDefinition TestedComponent { get; }

		/// <summary>
		/// All <see cref="IComponentDefinitionFailResult"/> for the <see cref="TestedComponent"/>.
		/// </summary>
		/// <returns>
		/// This does also contain the results for the fields of the <see cref="TestedBlueprint"/>.
		/// </returns>
		IEnumerable<IComponentDefinitionFailResult> FailResults { get; }

		/// <summary>
		/// Tries to get the <see cref="IComponentFieldTestReport"/> of the given field of the <see cref="TestedComponent"/>.
		/// </summary>
		/// <returns>True in case there was a <see cref="IComponentFieldTestReport"/>.</returns>
		/// <remarks>
		/// There wont be an <see cref="IComponentFieldTestReport"/> in case the <see cref="fieldInfo"/> has no failed test or was not tested at all.
		/// </remarks>
		bool TryGetFieldTestReport(FieldInfo fieldInfo, out IComponentFieldTestReport testReport);
	}
}
