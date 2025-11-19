using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Core.Blueprints.Attributes;
using Core.Dirty;
using Core.Events;
using Core.Extensions;
using UnityEngine.AddressableAssets;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IFieldModel"/>
	public class FieldModel : DirtyableObject<FieldModel>, IFieldModel
	{
		/// <inheritdoc />
		public IEvent OnValueReset => onReset;
		private readonly MultiRegisterEvent onReset = new();

		/// <inheritdoc />
		public IEvent<object> OnValueChanged => onValueChanged;
		private readonly MultiRegisterEvent<object> onValueChanged = new();

		/// <inheritdoc />
		public FieldInfo FieldInfo { get; }

		/// <inheritdoc />
		public Type FieldType => FieldInfo.FieldType;

		/// <inheritdoc />
		public IComponentModel OwningComponent { get; }

		/// <inheritdoc />
		public IComponentModel CurrentValueOwner =>
			IsEdited ? OwningComponent :
			TryGetComponentWithInheritedValue(out IComponentModel valueOwningComponent) ? valueOwningComponent :
			OwningComponent;

		/// <inheritdoc />
		public IComponentModel ComponentWithInheritedValue =>
			TryGetComponentWithInheritedValue(out IComponentModel valueOwningComponent) ? valueOwningComponent : null;

		/// <inheritdoc />
		public bool IsEdited
		{
			get { return setFields.Contains(FieldInfo); }
			set
			{
				if (!value)
				{
					setFields.Remove(FieldInfo);
				}
				else if (!setFields.Contains(FieldInfo))
				{
					setFields.Add(FieldInfo);
				}

				IsDirty = true;
			}
		}

		/// <inheritdoc />
		public bool CanInheritValue => TryGetComponentWithInheritedValue(out IComponentModel valueOwner);

		/// <inheritdoc />
		public string Tooltip => FieldInfo.GetCustomAttribute<DefinitionFieldTooltip>()?.Tooltip;

		private readonly IComponentDefinition componentDefinition;
		private readonly HashSet<FieldInfo> setFields;

		public FieldModel(
			FieldInfo fieldInfo,
			IComponentDefinition componentDefinition,
			IComponentModel owningComponent,
			HashSet<FieldInfo> setFields)
		{
			FieldInfo = fieldInfo;
			OwningComponent = owningComponent;
			this.componentDefinition = componentDefinition;
			this.setFields = setFields;

			if (!IsEdited)
			{
				SetToParentOrDefaultValue();
			}
		}

		/// <inheritdoc />
		public void ResetValue()
		{
			SetToParentOrDefaultValue();
			setFields.Remove(FieldInfo);

			onReset.Invoke();
			IsDirty = true;
		}

		/// <inheritdoc />
		public void RefreshValue()
		{
			if (IsEdited)
			{
				return;
			}

			SetToParentOrDefaultValue();
		}

		/// <inheritdoc />
		public object CalculateValue()
		{
			if (IsEdited)
			{
				return FieldInfo.GetValue(componentDefinition);
			}

			if (TryGetComponentWithInheritedValue(out IComponentModel parentComponent)
			    && parentComponent.TryGetField(FieldInfo, out IFieldModel parentFieldModel))
			{
				return parentFieldModel.CalculateValue();
			}

			return CreateDefaultValue();
		}

		/// <inheritdoc />
		public void SetValue(object value)
		{
			FieldInfo.SetValue(componentDefinition, value);
			IsEdited = true;

			onValueChanged.Invoke(value);
		}

		/// <inheritdoc />
		public void WriteValueToParentComponent(IComponentModel parentComponent)
		{
			if (!parentComponent.TryGetField(FieldInfo, out IFieldModel parentFieldModel))
			{
				throw new ArgumentException($"Parent component has no field with name {FieldInfo.Name}.");
			}

			object currentValue = FieldInfo.GetValue(componentDefinition);
			parentFieldModel.SetValue(currentValue);

			SetToDefaultValue();
			setFields.Remove(FieldInfo);

			IsDirty = true;
		}

		private void SetToParentOrDefaultValue()
		{
			if (TryGetComponentWithInheritedValue(out IComponentModel parentComponent)
			    && parentComponent.TryGetField(FieldInfo, out IFieldModel parentFieldModel))
			{
				object parentValue = parentFieldModel.CalculateValue();
				object deepCopy = parentValue.CreateDeepCopy();

				FieldInfo.SetValue(componentDefinition, deepCopy);
				return;
			}

			SetToDefaultValue();
		}

		private void SetToDefaultValue()
		{
			object defaultValue = CreateDefaultValue();
			FieldInfo.SetValue(componentDefinition, defaultValue);
		}

		private object CreateDefaultValue()
		{
			if (FieldType == typeof(string))
			{
				return string.Empty;
			}
			if (IsAssetReferenceType())
			{
				// we need to use the FormatterService here because AssetReference implementations often do not have a default constructor.
				return FormatterServices.GetUninitializedObject(FieldInfo.FieldType);
			}

			if (FieldType.IsArray)
			{
				return Array.CreateInstance(FieldType.GetElementType(), 0);
			}
			return Activator.CreateInstance(FieldInfo.FieldType);
		}

		private bool IsAssetReferenceType()
		{
			return FieldType.IsSubclassOf(typeof(AssetReference))
			       || (FieldType.IsArray && FieldType.GetElementType().IsSubclassOf(typeof(AssetReference)))
			       || (FieldType.IsGenericType
			           && FieldType.IsSubclassOf(typeof(List<>))
			           && FieldType.GetGenericArguments()[0].IsSubclassOf(typeof(AssetReference)));
		}

		private bool TryGetComponentWithInheritedValue(out IComponentModel componentWithInheritedValue)
		{
			foreach (IComponentModel inheritedComponent in OwningComponent.InheritanceChain)
			{
				foreach (IFieldModel field in inheritedComponent.Fields)
				{
					if (field.FieldInfo == FieldInfo && field.IsEdited)
					{
						componentWithInheritedValue = inheritedComponent;
						return true;
					}
				}
			}

			componentWithInheritedValue = null;
			return false;
		}
	}
}
