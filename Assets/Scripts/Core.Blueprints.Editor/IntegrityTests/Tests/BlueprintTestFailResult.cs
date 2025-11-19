using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// <see cref="IBlueprintTestFailResult"/> for all kinds of <see cref="BaseBlueprintTest"/>.
	/// </summary>
	public class BlueprintTestFailResult : IBlueprintTestFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public IBlueprintModel Target { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public BlueprintTestFailResult(
			string testName,
			IBlueprintModel target,
			string message,
			string details,
			params IFixMethod[] fixes)
		{
			TestName = testName;
			Target = target;
			Message = message;
			Details = details;
			Fixes = fixes;
		}
	}
}
