using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Events;
using Core.TestFramework;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <inheritdoc cref="IFailResultModel"/>>
	public class FailResultModel : IFailResultModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnFixSucceed => onFixSucceed;
		private readonly MultiRegisterEvent onFixSucceed = new();

		/// <inheritdoc />
		public IEvent OnFixFailed => onFixFailed;
		private readonly MultiRegisterEvent onFixFailed = new();

		/// <inheritdoc />
		public string TestName => failResult.TestName;

		/// <inheritdoc />
		public string Message => failResult.Message;

		/// <inheritdoc />
		public string Details => failResult.Details;

		/// <inheritdoc />
		public bool HasFixMethods => fixMethods.Count > 0;

		/// <inheritdoc />
		public IEnumerable<IFixMethodModel> FixMethods => fixMethods;
		private readonly List<FixMethodModel> fixMethods = new();

		private readonly IBlueprintTestFailResult failResult;

		public FailResultModel(IBlueprintTestFailResult failResult)
		{
			this.failResult = failResult;

			foreach (IFixMethod fixMethod in failResult.Fixes)
			{
				var model = new FixMethodModel(fixMethod);
				model.OnSucceed.Register(onFixSucceed.Invoke);
				model.OnFailed.Register(onFixFailed.Invoke);

				fixMethods.Add(model);
			}
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foreach (FixMethodModel fixMethod in fixMethods)
			{
				fixMethod.OnSucceed.Unregister(onFixSucceed.Invoke);
				fixMethod.OnFailed.Unregister(onFixFailed.Invoke);

				fixMethod.Dispose();
			}
		}
	}
}
