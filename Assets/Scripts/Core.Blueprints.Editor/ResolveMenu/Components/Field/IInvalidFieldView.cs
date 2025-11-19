using System.Reflection;
using Core.Blueprints.Editor.Serialization;

namespace Core.Blueprints.Editor.ResolveMenu.Components.Field
{
	public interface IInvalidFieldView
	{
		/// <summary>
		/// The name of the field.
		/// </summary>
		string Name { set; }

		/// <summary>
		/// The available <see cref="IResolveOptionsView{TMethod,TResolveType}"/> for the field.
		/// </summary>
		IResolveOptionsView<FieldResolvingMethod, FieldInfo> ResolveOptionsView { get; }
	}
}
