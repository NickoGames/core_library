using System;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Simple fix method that applies the fix immediately to the data.<br/>
	/// The value will be written directly to the fields of the component.
	/// </summary>
	/// <typeparam name="TComponentDefinition">The type of the component that will be fixed.</typeparam>
	/// <remarks>
	/// This fix assumes that the process of changing the component does not fail.. Please use the <see cref="InteractiveComponentFixMethod{TComponentDefinition}"/> if you need to handle errors as well.
	/// </remarks>
	public class AutomaticComponentFixMethod<TComponentDefinition> : IComponentFixMethod<TComponentDefinition>
		where TComponentDefinition : IComponentDefinition
	{
		/// <inheritdoc cref="IFixMethod.Caption"/>>
		public string Caption { get; }

		/// <inheritdoc cref="IFixMethod.Details"/>>
		public string Details { get; }

		internal Action<TComponentDefinition> FixMethod { get; }

		public AutomaticComponentFixMethod(string caption, string details, Action<TComponentDefinition> fixMethod)
		{
			Caption = caption;
			Details = details;
			FixMethod = fixMethod;
		}
	}
}
