using Core.Blueprints.Inheritance;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <summary>
	/// <see cref="IBlueprintDefinitionFailResult"/> for all kinds of <see cref="BlueprintDefinitionTest"/>.
	/// </summary>
	public class BlueprintDefinitionFailResult : IBlueprintDefinitionFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public InheritanceBlueprintDefinition Target { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public BlueprintDefinitionFailResult(
			string testName,
			InheritanceBlueprintDefinition target,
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
