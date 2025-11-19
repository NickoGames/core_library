using System;
using System.Reflection;
using Core.ECS.States;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.ClassRendering.FieldRenderer;

namespace Core.ECS.Editor.Models
{
	/// <summary>
	/// Model of <see cref="FieldInfo"/> of an <see cref="IComponentState"/>.
	/// </summary>
	public interface IFieldModel
	{
		/// <summary>
		/// Will be called when <see cref="IsVisible"/> changed.
		/// </summary>
		IEvent<bool> OnIsVisibleChanged { get; }

		/// <summary>
		/// Type of the field.
		/// </summary>
		Type FieldType { get; }

		/// <summary>
		/// The <see cref="FieldInfo"/> of the model.
		/// </summary>
		FieldInfo FieldInfo { get; }

		/// <summary>
		/// Component owning the field.
		/// </summary>
		IComponentStateModel OwningComponent { get; }

		/// <summary>
		/// The <see cref="RendererProvider"/> to use when creating the render for the field.
		/// </summary>
		RendererProvider RendererProvider { get; }

		/// <summary>
		/// Tooltip of the field.
		/// </summary>
		string Tooltip { get; }

		/// <summary>
		/// Is the field visible in the inspector?
		/// </summary>
		bool IsVisible { get; }

		/// <summary>
		/// Registers a new <see cref="BaseFieldRenderer"/> which renders the value of the field.
		/// </summary>
		void RegisterRenderer(BaseFieldRenderer renderer);

		/// <summary>
		/// Unregisters the <see cref="BaseFieldRenderer"/>.
		/// </summary>
		void UnregisterRenderer(BaseFieldRenderer renderer);
	}
}
