using System;

namespace Core.TestFramework
{
	/// <summary>
	/// Provides the functionality to fix the tested data of the <see cref="IFailResult{TTarget}.Target"/>.
	/// </summary>
	public interface IFixMethod
	{
		/// <summary>
		/// Description of what will be done in the fix.
		/// </summary>
		string Caption { get; }

		/// <summary>
		/// More details on what will actually be done when applying the fix.
		/// </summary>
		string Details { get; }

		/// <summary>
		/// Runs the fix on the <see cref="IFailResult{TTarget}.Target"/>.
		/// </summary>
		/// <param name="onSucceed">Will be called when the fix was successful.</param>
		/// <param name="onFailed">Will be called when the fix was failed.</param>
		/// <returns>
		/// True in case the fix was successful.
		/// </returns>
		void Run(Action onSucceed, Action onFailed);
	}
}
