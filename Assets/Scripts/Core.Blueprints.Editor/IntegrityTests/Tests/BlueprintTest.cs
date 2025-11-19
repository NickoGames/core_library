using Core.Blueprints.Editor.Models;
using Core.TestFramework;

namespace Core.Blueprints.Editor.IntegrityTests.Tests
{
	/// <summary>
	/// Base class for all tests that tes the <see cref="IBlueprintModel"/> directly.
	/// </summary>
	public abstract class BlueprintTest : BaseBlueprintTest
	{
		/// <inheritdoc />
		protected sealed override bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out IBlueprintTestFailResult failResult)
		{
			if (RunInternal(target, context, out FailDetails failDetails))
			{
				failResult = new BlueprintTestFailResult(
					GetType().Name,
					target,
					failDetails.Message,
					failDetails.Details);
				return true;
			}

			failResult = null;
			return false;
		}

		/// <inheritdoc cref="BaseBlueprintTest.CanRun"/>
		protected abstract bool RunInternal(
			IBlueprintModel target,
			IBlueprintCatalog context,
			out FailDetails failDetails);

		/// <summary>
		/// Information about a failed <see cref="BlueprintTest"/>.<br/>
		/// This class only contains the specific information about the failed test. 
		/// </summary>
		protected struct FailDetails
		{
			/// <inheritdoc cref="IFailResult{TTarget}.Message"/>>
			public string Message { get; }

			/// <inheritdoc cref="IFailResult{TTarget}.Details"/>>
			public string Details { get; }

			public FailDetails(string message, string details)
			{
				Message = message;
				Details = details;
			}

			/// <summary>
			/// Default value in case the test did not fail.
			/// </summary>
			public static FailDetails None => new FailDetails();
		}
	}
}
