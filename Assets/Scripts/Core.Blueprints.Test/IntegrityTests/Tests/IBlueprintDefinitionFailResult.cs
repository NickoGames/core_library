using Core.Blueprints.Inheritance;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// <see cref="IFailResult{TTarget}"/> for all kinds of <see cref="BlueprintDefinitionTest"/>s
	/// </summary>
	public interface IBlueprintDefinitionFailResult : IFailResult<InheritanceBlueprintDefinition> { }
}
