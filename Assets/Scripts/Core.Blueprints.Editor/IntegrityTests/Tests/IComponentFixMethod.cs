using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// <see cref="IFixMethod"/> for the <see cref="ComponentTest{TComponentDefinition,TReadOnlyComponent}"/>.<br/>
	/// This interface insures that only specific fixes can be done by the <see cref="ComponentTest{TComponentDefinition,TReadOnlyComponent}"/> implementations.
	/// </summary>
	public interface IComponentFixMethod<TComponentDefinition>
		where TComponentDefinition : IComponentDefinition
	{
		/// <inheritdoc cref="IFixMethod"/>>
		string Caption { get; }

		/// <inheritdoc cref="IFixMethod"/>>
		string Details { get; }
	}
}
