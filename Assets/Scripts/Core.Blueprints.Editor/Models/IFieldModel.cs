using System;
using System.Reflection;
using Core.Events;
using Unity.Core.Editor.ClassRendering;

namespace Core.Blueprints.Editor.Models
{
	/// <summary>
	/// The model for <see cref="FieldInfo"/>s of a <see cref="IComponentModel"/>.
	/// </summary>
	public interface IFieldModel
	{
		/// <summary>
		/// Will be called when the value of the field was reset.
		/// </summary>
		IEvent OnValueReset { get; }

		/// <summary>
		/// Will be called when <see cref="SetValue"/> method was called and the value changed.
		/// </summary>
		IEvent<object> OnValueChanged { get; }

		/// <summary>
		/// The field of the model.
		/// </summary>
		FieldInfo FieldInfo { get; }

		/// <summary>
		/// The type of the <see cref="FieldInfo"/>.
		/// </summary>
		Type FieldType { get; }

		/// <summary>
		/// The component owning the field.
		/// </summary>
		IComponentModel OwningComponent { get; }

		/// <summary>
		/// The component owning the current value of the field.
		/// </summary>
		/// <remarks>
		/// This can be the <see cref="OwningComponent"/> or the <see cref="ComponentWithInheritedValue"/>, depending on whether the field was edited or not.
		/// </remarks>>
		IComponentModel CurrentValueOwner { get; }

		/// <summary>
		/// The component from which the value can be inherited.
		/// </summary>
		/// <remarks>
		/// This can be null if there is no <see cref="IComponentModel"/> to inherit the value from.
		/// </remarks>
		IComponentModel ComponentWithInheritedValue { get; }

		/// <summary>
		/// True if the field was edited for the <see cref="OwningComponent"/>.
		/// </summary>
		bool IsEdited { get; set; }

		/// <summary>
		/// True if there is a <see cref="IComponentModel"/> to inherit a value from.
		/// </summary>
		bool CanInheritValue { get; }

		/// <summary>
		/// The tooltip of the field.
		/// </summary>
		string Tooltip { get; }

		/// <summary>
		/// Writes the value to the given parent component.
		/// </summary>
		/// <remarks>
		/// This will reset the value of this component.
		/// </remarks>
		void WriteValueToParentComponent(IComponentModel parentComponent);

		/// <summary>
		/// Resets the value of the field either to the inherited one from the <see cref="ComponentWithInheritedValue"/> or to the default value of the type.
		/// </summary>
		void ResetValue();

		/// <summary>
		/// Sets the value of the field to the default or inherited value.
		/// </summary>

		// TODO: This is just a fix for the index exceptions of collections (see description below)
		// If the type is a collection, the size in the field to inherit from can change during the editing. 
		// In that case, when editing a child field, the indices are out of sync (the inherited value in the field is a deep copy created when creating the model).
		// We need to find a way to automatically refresh the value when the field to inherit from was edited.
		void RefreshValue();

		/// <summary>
		/// Calculates the current value of the field.<br/>
		/// If the field <see cref="IsEdited"/>, the value will come from the <see cref="OwningComponent"/><br/>
		/// If not, the value will come from the <see cref="OwningComponent"/>.
		/// </summary>
		object CalculateValue();

		/// <summary>
		/// Sets the value of the field.<br/>
		/// The value will be written to the <see cref="OwningComponent"/> and therefore <see cref="IsEdited"/> will be true.
		/// </summary>
		void SetValue(object value);
	}
}
