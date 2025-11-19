using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <inheritdoc />
	public class ComponentTestFailResult : IComponentTestFailResult
	{
		/// <inheritdoc />
		public string TestName { get; }

		/// <inheritdoc />
		public IBlueprintModel Target { get; }

		/// <inheritdoc />
		public IComponentModel Component { get; }

		/// <inheritdoc />
		public string Message { get; }

		/// <inheritdoc />
		public string Details { get; }

		/// <inheritdoc />
		public IFixMethod[] Fixes { get; }

		public ComponentTestFailResult(
			string testName,
			IComponentModel component,
			IBlueprintModel target,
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
