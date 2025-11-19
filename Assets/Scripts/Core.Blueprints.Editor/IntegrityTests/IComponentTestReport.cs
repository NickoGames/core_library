using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IComponentTestFailResult"/> of a tested <see cref="IComponentModel"/>.
	/// </summary>
	public interface IComponentTestReport
	{
		/// <summary>
		/// The <see cref="IBlueprintModel"/> that was tested.
		/// </summary>
		IBlueprintModel TestedBlueprint { get; }

		/// <summary>
		/// The <see cref="IComponentDefinition"/> that has been tested.
		/// </summary>
		IComponentModel TestedComponent { get; }

		/// <summary>
		/// All <see cref="IComponentTestFailResult"/> for the <see cref="TestedComponent"/>.
		/// </summary>
		/// <returns>
		/// This does also contain the results for the <see cref="IFieldModel"/> of the <see cref="TestedComponent"/>.
		/// </returns>
		IEnumerable<IComponentTestFailResult> FailResults { get; }

		/// <summary>
		/// Tries to get the <see cref="IFieldTestReport"/> of the given field of the <see cref="TestedComponent"/>.
		/// </summary>
		/// <returns>True in case there was a <see cref="IFieldTestReport"/>.</returns>
		/// <remarks>
		/// There wont be an <see cref="IFieldTestReport"/> in case the <see cref="field"/> has no failed test or was not tested at all.
		/// </remarks>
		bool TryGetFieldTestReport(IFieldModel field, out IFieldTestReport testReport);
	}
}
