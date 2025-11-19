using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IFieldTestFailResult"/> of a tested <see cref="IFieldModel"/> of a <see cref="IComponentModel"/>.
	/// </summary>
	public interface IFieldTestReport
	{
		/// <summary>
		/// The <see cref="IBlueprintModel"/> that has been tested.
		/// </summary>
		IBlueprintModel TestedBlueprint { get; }

		/// <summary>
		/// The <see cref="IComponentDefinition"/> that the <see cref="TestedField"/> belongs to.
		/// </summary>
		IComponentModel TestedComponent { get; }

		/// <summary>
		/// The field of the <see cref="TestedComponent"/> that was tested.
		/// </summary>
		IFieldModel TestedField { get; }

		/// <summary>
		/// All <see cref="IFieldTestFailResult"/> for the <see cref="TestedField"/>.
		/// </summary>
		IEnumerable<IFieldTestFailResult> FailResults { get; }
	}
}
