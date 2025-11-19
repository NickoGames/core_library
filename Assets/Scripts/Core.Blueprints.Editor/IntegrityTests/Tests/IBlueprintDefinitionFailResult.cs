using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// <see cref="IFailResult{TTarget}"/> for all kinds of <see cref="BaseBlueprintTest"/>s
	/// </summary>
	public interface IBlueprintTestFailResult : IFailResult<IBlueprintModel> { }
}
