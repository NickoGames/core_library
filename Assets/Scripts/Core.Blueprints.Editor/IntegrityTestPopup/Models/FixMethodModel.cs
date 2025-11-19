using System;
using Core.Events;
using Core.TestFramework;

namespace Core.Blueprints.Editor.TestPopup.Models
{
	/// <inheritdoc cref="IFixMethodModel"/>>
	public class FixMethodModel : IFixMethodModel, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnFailed => onFailed;
		private readonly MultiRegisterEvent onFailed = new();

		/// <inheritdoc />
		public IEvent OnSucceed => onSucceed;
		private readonly MultiRegisterEvent onSucceed = new();

		/// <inheritdoc />
		public string Caption => fixMethod.Caption;

		/// <inheritdoc />
		public string Details => fixMethod.Details;

		/// <inheritdoc />
		public FixState State { get; private set; }

		private readonly IFixMethod fixMethod;

		public FixMethodModel(IFixMethod fixMethod)
		{
			this.fixMethod = fixMethod;
		}

		/// <inheritdoc />
		public void Dispose() { }

		/// <inheritdoc />
		public void Run()
		{
			fixMethod.Run(Succeed, Failed);
		}

		private void Succeed()
		{
			State = FixState.Succeed;
			onSucceed.Invoke();
		}

		private void Failed()
		{
			State = FixState.Failed;
			onFailed.Invoke();
		}
	}
}
