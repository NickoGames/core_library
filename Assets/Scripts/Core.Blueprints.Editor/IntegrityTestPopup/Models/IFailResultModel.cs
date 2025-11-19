using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <summary>
	/// Model of a <see cref="IBlueprintTestFailResult"/>
	/// </summary>
	public interface IFailResultModel
	{
		/// <summary>
		/// Will be called in case an <see cref="IFixMethodModel"/> was und and succeed.
		/// </summary>
		IEvent OnFixSucceed { get; }

		/// <summary>
		/// Will be called in case an <see cref="IFixMethodModel"/> was und and failed.
		/// </summary>
		IEvent OnFixFailed { get; }

		/// <summary>
		/// The name of the test that was run.
		/// </summary>
		string TestName { get; }

		/// <summary>
		/// The message of the fail result.
		/// </summary>
		string Message { get; }

		/// <summary>
		/// The details about the fail result.
		/// </summary>
		string Details { get; }

		/// <summary>
		/// True in case there are any <see cref="FixMethods"/> available.
		/// </summary>
		bool HasFixMethods { get; }

		/// <summary>
		/// The available <see cref="IFixMethodModel"/> for the fail result.
		/// </summary>
		IEnumerable<IFixMethodModel> FixMethods { get; }
	}
}
