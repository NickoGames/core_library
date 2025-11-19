using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry;
using Core.Blueprints.Editor.TestPopup.Models;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry
{
	public class FailResultEntryPresenter : BasePresenter<IFailResultModel, IFailResultEntryView>, IDisposable
	{
		private readonly Dictionary<IFixMethodModel, FixEntryPresenter> fixPresenterByModel = new();

		/// <inheritdoc />
		public FailResultEntryPresenter(IFailResultModel model, IFailResultEntryView view) : base(model, view)
		{
			View.TestName = Model.TestName;
			View.Message = Model.Message;
			View.Details = Model.Details;

			View.FixSelectionVisible = Model.HasFixMethods;
			View.FixHeaderCaption = Model.HasFixMethods ? "Fixes" : "No Fixes";

			CreateFixEntries();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foreach (IFixMethodModel fixMethod in fixPresenterByModel.Keys)
			{
				View.DestroyFixEntryView(fixMethod);
				fixPresenterByModel[fixMethod].Dispose();
			}
		}

		private void CreateFixEntries()
		{
			foreach (IFixMethodModel fixMethod in Model.FixMethods)
			{
				IFixEntryView view = View.CreateFixEntryView(fixMethod);
				var presenter = new FixEntryPresenter(fixMethod, view);

				fixPresenterByModel.Add(fixMethod, presenter);
			}
		}
	}
}
