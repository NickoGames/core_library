using System;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Simple fix method that applies the fix immediately to the data.<br/>
	/// The value will be written directly to the field of the component.
	/// </summary>
	/// <typeparam name="TFieldValue">The type of the value to write in the field.</typeparam>
	/// <remarks>
	/// This fix assumes that the process of creating the <see cref="TFieldValue"/> cannot fail. Please use the <see cref="InteractiveFieldFix{TFieldValue}"/> if you need to handle errors as well.
	/// </remarks>
	public class AutomaticFieldFix<TFieldValue> : IFieldFixMethod
	{
		/// <inheritdoc />
		public string Caption { get; }

		/// <inheritdoc />
		public string Details { get; }

		internal Func<TFieldValue> FixMethod { get; }

		public AutomaticFieldFix(string caption, string details, Func<TFieldValue> fixMethod)
		{
			Caption = caption;
			Details = details;

			FixMethod = fixMethod;
		}

		public AutomaticFieldFix(string caption, string details, TFieldValue overrideValue)
		{
			Caption = caption;
			Details = details;

			FixMethod = () => overrideValue;
		}
	}
}
