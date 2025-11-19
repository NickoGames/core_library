using System;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Delegate for an <see cref="InteractiveFieldFix{TFieldValue}"/> which provides types callbacks.
	/// </summary>
	/// <typeparam name="TFieldValue">The type of the value to write in the field.</typeparam>
	public delegate void InteractiveFieldFixDelegate<out TFieldValue>(Action<TFieldValue> onSucceed, Action onFail);
}
