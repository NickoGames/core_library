using System;
using System.Linq;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Editor.ResolveMenu.Components;
using Core.Disposing;
using Unity.Core.Editor.Windows;

namespace Core.Blueprints.Editor.ResolveMenu
{
	public class ResolveMenuPresenter : BasePresenter<IBlueprintCatalogModel, IResolveMenuView>, IDisposable
	{
		private readonly DisposableList<InvalidComponentPresenter> invalidComponentPresenters = new();
		private readonly DisposableList<MissingComponentPresenter> missingComponentPresenters = new();

		/// <inheritdoc />
		public ResolveMenuPresenter(IBlueprintCatalogModel model, IResolveMenuView view) : base(model, view)
		{
			Model.OnDataReloaded.Register(ReloadComponentList);
			View.OnApplyResolve.Register(ApplyResolve);

			ReloadComponentList();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			Model.OnDataReloaded.Unregister(ReloadComponentList);
			View.OnApplyResolve.Unregister(ApplyResolve);

			ClearComponentList();
		}

		private void ApplyResolve()
		{
			Model.Resolve();
		}

		private void ReloadComponentList()
		{
			ClearComponentList();

			if (!Model.MissingComponents.Any() && !Model.InvalidComponents.Any())
			{
				View.IsOpen = false;
				return;
			}

			View.IsOpen = true;

			foreach (IInvalidComponentModel invalidComponent in Model.InvalidComponents)
			{
				IComponentView view = View.CreateComponentView();
				var presenter = new InvalidComponentPresenter(invalidComponent, view);

				invalidComponentPresenters.Add(presenter);
			}

			foreach (IMissingComponentModel missingComponent in Model.MissingComponents)
			{
				IComponentView view = View.CreateComponentView();
				var presenter = new MissingComponentPresenter(missingComponent, view);

				missingComponentPresenters.Add(presenter);
			}

			View.InfoCaption = "Invalid components were found when loading the blueprints:\n"
			                   + "\n"
			                   + $"   {missingComponentPresenters.Count} component(s) with an invalid type\n"
			                   + $"   {invalidComponentPresenters.Count} component(s) with missing fields\n"
			                   + "\n"
			                   + "You have to resolve these components before you can edit the blueprints!";
		}

		private void ClearComponentList()
		{
			foreach (InvalidComponentPresenter componentPresenter in invalidComponentPresenters)
			{
				View.DestroyComponentView(componentPresenter.View);
			}
			invalidComponentPresenters.Dispose();

			foreach (MissingComponentPresenter componentPresenter in missingComponentPresenters)
			{
				View.DestroyComponentView(componentPresenter.View);
			}
			missingComponentPresenters.Dispose();
		}
	}
}
