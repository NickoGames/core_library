using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Test.IntegrityTests.Tests;

namespace Core.Blueprints.Test.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IComponentDefinitionFieldFailResult"/> of a tested field of a <see cref="IComponentDefinition"/>.
	/// </summary>
	public interface IComponentFieldTestReport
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
		/// The field of the <see cref="TestedComponent"/> that was tested.
		/// </summary>
		FieldInfo TestedField { get; }

		/// <summary>
		/// All <see cref="IComponentDefinitionFieldFailResult"/> for the <see cref="TestedField"/>.
		/// </summary>
		IEnumerable<IComponentDefinitionFieldFailResult> FailResults { get; }
	}
}
