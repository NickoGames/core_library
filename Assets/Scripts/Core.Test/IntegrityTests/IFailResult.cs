namespace Core.Test.IntegrityTests
{
	/// <summary>
	/// Contains information about an <see cref="ITest{TTarget,TContext,TFailResult}"/> that has failed.
	/// </summary>
	/// <typeparam name="TTarget">The type of the tested target.</typeparam>
	public interface IFailResult<out TTarget>
	{
		/// <summary>
		/// The name of the <see cref="ITest{TTarget,TContext,TFailResult}"/>.
		/// </summary>
		string TestName { get; }

		/// <summary>
		/// The target that the rest was run on.
		/// </summary>
		TTarget Target { get; }

		/// <summary>
		/// The result message of the failed test.
		/// </summary>
		string Message { get; }

		/// <summary>
		/// More details about why and how the test failed.
		/// </summary>
		string Details { get; }

		/// <summary>
		/// Potential fixes that can be done.
		/// </summary>
		IFixMethod[] Fixes { get; }
	}
}
