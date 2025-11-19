using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Interactive fix method that uses callbacks to fix the data.<br/>
	/// The value will be written directly to the fields of the component.<br/>
	/// You can use GUI or other interactive methods to get the value and handle errors using the error callback.
	/// </summary>
	/// <typeparam name="TComponentDefinition">The type of the component that will be fixed.</typeparam>
	/// <remarks>
	/// In case you just want to update component without interactive inputs or error handling, please use the <see cref="AutomaticComponentFixMethod{TComponentDefinition}"/>.
	/// </remarks>
	public class InteractiveComponentFixMethod<TComponentDefinition> : IComponentFixMethod<TComponentDefinition>
		where TComponentDefinition : IComponentDefinition
	{
		/// <inheritdoc cref="IFixMethod.Caption"/>>
		public string Caption { get; }

		/// <inheritdoc cref="IFixMethod.Details"/>>
		public string Details { get; }

		public InteractiveComponentFixDelegate<TComponentDefinition> FixDelegate { get; }

		public InteractiveComponentFixMethod(
			string caption,
			string details,
			InteractiveComponentFixDelegate<TComponentDefinition> fixDelegate)
		{
			Caption = caption;
			Details = details;
			FixDelegate = fixDelegate;
		}
	}
}
