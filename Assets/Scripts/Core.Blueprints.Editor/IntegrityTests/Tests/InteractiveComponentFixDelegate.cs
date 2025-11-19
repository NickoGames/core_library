using System;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Delegate for an <see cref="InteractiveComponentFixMethod{TComponentDefinition}"/> which provides types callbacks.
	/// </summary>
	/// <typeparam name="TComponentDefinition">The type of the component that will be fixed.</typeparam>
	/// <param name="onSucceed"></param>
	/// <param name="onFail"></param>
	public delegate void InteractiveComponentFixDelegate<in TComponentDefinition>(
		TComponentDefinition component,
		Action onSucceed,
		Action onFail)
		where TComponentDefinition : IComponentDefinition;
}
