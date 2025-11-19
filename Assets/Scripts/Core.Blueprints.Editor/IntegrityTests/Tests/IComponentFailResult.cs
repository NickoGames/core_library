using Core.Blueprints.Editor.Models;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Fail result for all kinds of <see cref="ComponentTest{TComponent,TReadOnlyComponent}"/>s.
	/// </summary>
	public interface IComponentTestFailResult : IBlueprintTestFailResult
	{
		/// <summary>
		/// The <see cref="IComponentModel"/> that has been tested.
		/// </summary>
		IComponentModel Component { get; }
	}
}
