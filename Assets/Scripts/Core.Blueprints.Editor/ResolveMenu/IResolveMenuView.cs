using Core.Blueprints.Editor.ResolveMenu.Components;
using Core.Events;

namespace Core.Blueprints.Editor.ResolveMenu
{
	public interface IResolveMenuView
	{
		IEvent OnApplyResolve { get; }

		bool IsOpen { set; }

		string InfoCaption { set; }

		IComponentView CreateComponentView();

		void DestroyComponentView(IComponentView view);
	}
}
