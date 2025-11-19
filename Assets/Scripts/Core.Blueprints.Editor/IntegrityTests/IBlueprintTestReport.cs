using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Contains information about the <see cref="IBlueprintTestFailResult"/> of the tested <see cref="IBlueprintModel"/>.
	/// </summary>
	public interface IBlueprintTestReport
	{
		/// <summary>
		/// The <see cref="IBlueprintModel"/> that has been tested.
		/// </summary>
		IBlueprintModel TestedBlueprint { get; }

		/// <summary>
		/// All <see cref="IBlueprintTestFailResult"/> for the <see cref="TestedBlueprint"/>.
		/// </summary>
		/// <returns>
		/// This does also contain the results for the components and fields of the <see cref="TestedBlueprint"/>.
		/// </returns>
		IEnumerable<IBlueprintTestFailResult> FailResults { get; }

		/// <summary>
		/// Tries to get the <see cref="IComponentTestReport"/> of the given component of the <see cref="TestedBlueprint"/>.
		/// </summary>
		/// <returns>True in case there was a <see cref="IComponentTestReport"/>.</returns>
		/// <remarks>
		/// There wont be an <see cref="IComponentTestReport"/> in case the <see cref="component"/> has no failed test or was not tested at all.
		/// </remarks>
		bool TryGetComponentTestReport(IComponentModel component, out IComponentTestReport testReport);
	}
}
