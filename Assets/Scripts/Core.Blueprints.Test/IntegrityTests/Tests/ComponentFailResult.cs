using Core.Blueprints.Inheritance;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <inheritdoc />
	public class ComponentDefinitionFailResult : IComponentDefinitionFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public InheritanceBlueprintDefinition Target { get; }

		/// <inheritdoc />
		public IComponentDefinition Component { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public ComponentDefinitionFailResult(
			string testName,
			IComponentDefinition component,
			InheritanceBlueprintDefinition target,
			string message,
			string details,
			params IFixMethod[] fixes)
		{
			TestName = testName;
			Target = target;
			Component = component;
			Message = message;
			Details = details;
			Fixes = fixes;
		}
	}
}
