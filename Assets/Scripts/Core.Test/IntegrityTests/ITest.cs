namespace Core.Test.IntegrityTests
{
	/// <summary>
	/// The base interface for all integrity tests.<br/>
	/// Each test should only take care of one specific kind of data that should be tested.
	/// </summary>
	/// <typeparam name="TTarget">The type of the target that should be tested.</typeparam>
	/// <typeparam name="TContext">The context of the target to test. This could e.g. be a collection of other targets that the tested one has dependencies to.</typeparam>
	/// <typeparam name="TFailResult">The fail result in case the test failed.</typeparam>
	public interface ITest<in TTarget, in TContext, TFailResult>
		where TFailResult : IFailResult<TTarget>
	{
		/// <summary>
		/// Determines whether the test can run on the specific target.
		/// </summary>
		/// <returns>True if the test can run.</returns>
		/// <remarks>
		/// Targets that cannot be tested anyways can be excluded during this method.<br/>
		/// This can be used to avoid heavy calculations in the <see cref="Run"/> method.<br/>
		/// But always keep in mind that you should not do any heavy calculations in here that you might need to repeat in the <see cref="Run"/> method in case the target can be tested.
		/// </remarks>
		bool CanRun(TTarget target, TContext context);

		/// <summary>
		/// Runs the test on the given <see cref="target"/> and with the given <see cref="context"/>.
		/// </summary>
		/// <param name="target">The target to run the test on.</param>
		/// <param name="context">The context of the target.</param>
		/// <param name="failResult">The result in case the test failed.</param>
		/// <returns>True in case the test failed and the <see cref="failResult"/> is set.</returns>
		/// <remarks>
		/// There is no need to provide a detailed result if the test succeed. Therefore there is only the <see cref="failResult"/> provided.
		/// </remarks>
		bool Run(TTarget target, TContext context, out TFailResult failResult);
	}
}
