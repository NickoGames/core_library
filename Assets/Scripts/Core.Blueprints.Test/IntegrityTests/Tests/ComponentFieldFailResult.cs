using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <inheritdoc />
	public class ComponentDefinitionFieldFailResult : IComponentDefinitionFieldFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public InheritanceBlueprintDefinition Target { get; }

		/// <inheritdoc />
		public FieldInfo Field { get; }

		/// <inheritdoc />
		public IComponentDefinition Component { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public ComponentDefinitionFieldFailResult(
			string testName,
			FieldInfo field,
			IComponentDefinition component,
			InheritanceBlueprintDefinition target,
			string message,
			string details,
			params IFixMethod[] fixes)
		{
			TestName = testName;
			Target = target;
			Field = field;
			Component = component;
			Message = message;
			Details = details;
			Fixes = fixes;
		}
	}
}
