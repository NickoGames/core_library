namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// Fail result for all kinds of <see cref="ComponentTest{TComponent}"/>s.
	/// </summary>
	public interface IComponentDefinitionFailResult : IBlueprintDefinitionFailResult
	{
		/// <summary>
		/// The <see cref="IComponentDefinition"/> that has been tested.
		/// </summary>
		IComponentDefinition Component { get; }
	}
}
