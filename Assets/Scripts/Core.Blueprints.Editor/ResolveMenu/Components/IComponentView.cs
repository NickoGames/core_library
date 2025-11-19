using System;
using Core.Blueprints.Editor.ResolveMenu.Components.Field;
using Core.Blueprints.Editor.Serialization;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	public interface IComponentView
	{
		/// <summary>
		/// The available <see cref="IResolveOptionsView{TMethod,TResolveType}"/> for the component.
		/// </summary>
		IResolveOptionsView<ComponentResolvingMethod, Type> ResolveOptionsView { get; }

		/// <summary>
		/// Should the <see cref="ResolveOptionsView"/> be displayed or not.
		/// </summary>
		bool CanResolveComponent { set; }

		/// <summary>
		/// The name of the component to display.
		/// </summary>
		string Name { set; }

		/// <summary>
		/// The information to display for the component resolving.
		/// </summary>
		string ResolveComponentInfo { set; }

		/// <summary>
		/// The information to display for the field resolving.
		/// </summary>
		string ResolveFieldInfo { set; }

		/// <summary>
		/// Creates a new unique <see cref="IInvalidFieldView"/> in the component list.
		/// </summary>
		IInvalidFieldView CreateFieldView();

		/// <summary>
		/// Destroys the given <see cref="view"/> and removes it from the list.
		/// </summary>
		void DestroyFieldView(IInvalidFieldView view);
	}
}
