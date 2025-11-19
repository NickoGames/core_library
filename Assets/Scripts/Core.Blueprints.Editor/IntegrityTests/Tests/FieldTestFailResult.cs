using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <inheritdoc />
	public class FieldTestFailResult : IFieldTestFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public IBlueprintModel Target { get; }

		/// <inheritdoc />
		public IFieldModel Field { get; }

		/// <inheritdoc />
		public IComponentModel Component { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public FieldTestFailResult(
			string testName,
			IFieldModel field,
			IComponentModel component,
			IBlueprintModel target,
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
