using System;
using Core.Blueprints.Editor.TestPopup.Models;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry
{
	public class FixEntryPresenter : BasePresenter<IFixMethodModel, IFixEntryView>, IDisposable
	{
		/// <inheritdoc />
		public FixEntryPresenter(IFixMethodModel model, IFixEntryView view) : base(model, view)
		{
			Model.OnSucceed.Register(FixSucceed);
			Model.OnFailed.Register(FixFailed);

			View.OnRun.Register(RunFix);

			View.Caption = Model.Caption;
			View.Details = Model.Details;
			View.FixStat = Model.State;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnSucceed.Unregister(FixSucceed);
			Model.OnFailed.Unregister(FixFailed);

			View.OnRun.Unregister(RunFix);
		}

		private void RunFix()
		{
			if (Model.State != FixState.NotRun)
			{
				return;
			}

			Model.Run();
		}

		private void FixSucceed()
		{
			View.FixStat = FixState.Succeed;
		}

		private void FixFailed()
		{
			View.FixStat = FixState.Failed;
		}
	}
}
