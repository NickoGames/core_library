using System.Reflection;
using Core.Events;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer
{
	/// <summary>
	/// Takes care of rendering a specific field of an object.
	/// </summary>
	public interface IFieldRenderer
	{
		/// <summary>
		/// Will be called when the field has been edited.
		/// </summary>
		IMultiRegisterEvent OnFieldEdited { get; }

		/// <summary>
		/// The rendered field.
		/// </summary>
		FieldInfo FieldInfo { get; }

		/// <summary>
		/// The object which the value are written into.
		/// </summary>
		object TargetObject { get; }

		/// <summary>
		/// The object which the value are read from.
		/// </summary>
		object SourceObject { get; }

		/// <summary>
		/// The visual element displaying the field.
		/// </summary>
		VisualElement FieldElement { get; }

		/// <summary>
		/// Updates the visual element with the value of the field.
		/// </summary>
		/// <remarks>
		///	This should be done in case the value of the field was edited.
		/// </remarks>
		void UpdateVisuals();

		/// <summary>
		/// Sets the <see cref="TargetObject"/>.
		/// </summary>
		/// <param name="targetObject">The new target object.</param>
		void SetTargetObject(object targetObject);

		/// <summary>
		/// Sets the <see cref="SourceObject"/>.
		/// </summary>
		/// <param name="sourceObject">The new source object.</param>
		void SetSourceObject(object sourceObject);
	}
}
