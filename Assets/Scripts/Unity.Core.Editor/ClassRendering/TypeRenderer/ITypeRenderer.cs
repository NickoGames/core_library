using Core.Events;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	/// <summary>
	/// Takes care of rendering an specific object.
	/// </summary>
	public interface ITypeRenderer
	{
		/// <summary>
		/// Will be called when the object changed.
		/// </summary>
		IMultiRegisterEvent<object> OnValueChanged { get; }
		
		/// <summary>
		/// The visual element representing the object.
		/// </summary>
		VisualElement VisualElement { get; }

        /// <summary>
        /// The displayed value as a string.
        /// </summary>
		string ValueAsString { get; }

		/// <summary>
		/// Sets the value of the visual element.
		/// </summary>
		/// <param name="value">Value to set.</param>
		void OverrideValue(object value);
	}
}
