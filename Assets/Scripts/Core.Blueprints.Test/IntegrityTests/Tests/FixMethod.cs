using System;
using Core.Test.IntegrityTests;

namespace Core.Blueprints.Test.IntegrityTests.Tests
{
	/// <inheritdoc />
	public class FixMethod : IFixMethod
	{
		/// <inheritdoc />
		public string Caption { get; }

		/// <inheritdoc />
		public string Details { get; }

		private readonly FixDelegate fixDelegate;

		public FixMethod(string caption, string details, FixDelegate fixDelegate)
		{
			this.fixDelegate = fixDelegate;
			Caption = caption;
			Details = details;
		}

		/// <inheritdoc />
		public void Run(Action onSucceed, Action onFailed)
		{ 
			fixDelegate.Invoke(onSucceed, onFailed);
		}
	}
}
