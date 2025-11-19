using System;
using System.Reflection;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	public class ArrayBaseFieldRenderer<TElement> : IndexBasedCollectionRenderer<TElement>
	{
		/// <inheritdoc />
		protected override int CollectionSize
		{
			get { return ValueAsArray.Length; }
		}

		private Array ValueAsArray
		{
			get
			{
				if (valueAsArray != null)
				{
					return valueAsArray;
				}

				LoadValuesFromField();
				return valueAsArray;
			}
		}

		private Array valueAsArray;

		public ArrayBaseFieldRenderer(FieldInfo fieldInfo, object targetObject, RendererProvider rendererProvider) : base(
			fieldInfo,
			targetObject,
			rendererProvider) { }

		public ArrayBaseFieldRenderer(FieldInfo fieldInfo, object targetObject, object sourceObject, RendererProvider rendererProvider) : base(
			fieldInfo,
			targetObject,
			sourceObject,
			rendererProvider)
		{ }

		/// <inheritdoc />
		protected override object GetValueAt(int index)
		{
			return ValueAsArray.GetValue(index);
		}

		/// <inheritdoc />
		protected override void SetValueAt(int index, object newValue)
		{
			ValueAsArray.SetValue(newValue, index);
		}

		/// <inheritdoc />
		protected override void AdjustCollectionSize(int newSize)
		{
			var newArray = Array.CreateInstance(ItemType, newSize);
			for (int i = 0; i < newArray.Length; i++)
			{
				if (i <= ValueAsArray.Length - 1)
				{
					newArray.SetValue(ValueAsArray.GetValue(i), i);
					continue;
				}

				newArray.SetValue(CreateItemInstance(), i);
			}

			valueAsArray = newArray;
			FieldInfo.SetValue(TargetObject, newArray);
		}

		/// <inheritdoc />
		protected override void LoadValuesFromField()
		{
			var value = (Array)FieldInfo.GetValue(SourceObject);
			if (value is null)
			{
				value = Array.Empty<TElement>();
				FieldInfo.SetValue(TargetObject, value);
			}

			valueAsArray = value;
		}

		/// <inheritdoc />
		protected override void DeleteItemAt(int index)
		{
			var newArray = Array.CreateInstance(ItemType, valueAsArray.Length - 1);
			for (int i = 0; i < newArray.Length; i++)
			{
				if (i == index)
				{
					continue;
				}
				
				newArray.SetValue(ValueAsArray.GetValue(i), i > index? i-1 : i);
			}

			valueAsArray = newArray;
			FieldInfo.SetValue(TargetObject, newArray);
		}

		/// <inheritdoc />
		protected override void SwitchItemPosition(int indexA, int indexB)
		{
			object valueAtB = valueAsArray.GetValue(indexB);
			valueAsArray.SetValue(ValueAsArray.GetValue(indexA), indexB);
			valueAsArray.SetValue(valueAtB, indexA);
		}
	}
}
