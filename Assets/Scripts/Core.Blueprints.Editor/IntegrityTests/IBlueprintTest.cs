using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests
{
	/// <summary>
	/// Interface for all <see cref="ITest{TTarget,TContext,TFailResult}"/> that can run on an <see cref="IBlueprintModel"/>.
	/// </summary>
	public interface IBlueprintTest : ITest<IBlueprintModel, BlueprintCatalogModel, IBlueprintTestFailResult> { }
}
