namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Interactive fix method that uses callbacks to fix the data.<br/>
	/// The value will be written directly to the field of the component.<br/>
	/// You can use GUI or other interactive methods to get the value and handle errors using the error callback.
	/// </summary>
	/// <typeparam name="TFieldValue">The type of value to write in the field.</typeparam>
	/// <remarks>
	/// In case you just want to update the value of the field without interactive inputs or error handling, please use the <see cref="AutomaticFieldFix{TFieldValue}"/>.
	/// </remarks>
	public class InteractiveFieldFix<TFieldValue> : IFieldFixMethod
	{
		public string Caption { get; }

		public string Details { get; }

		internal InteractiveFieldFixDelegate<TFieldValue> FixDelegate { get; }

		public InteractiveFieldFix(
			string caption,
			string details,
			InteractiveFieldFixDelegate<TFieldValue> fixDelegate)
		{
			Caption = caption;
			Details = details;
			FixDelegate = fixDelegate;
		}
	}
}
