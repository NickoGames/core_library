using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	/// <summary>
	/// Takes care of rendering fields of the type <see cref="List{TItem}" />.
	/// </summary>
	public class ListFieldRenderer<TElement> : IndexBasedCollectionRenderer<TElement>
	{
		/// <inheritdoc />
		protected override int CollectionSize
		{
			get { return SourceValueAsList.Count; }
		}

		private IList TargetValueAsList
		{
			get
			{
				if (targetValueAsList != null)
				{
					return targetValueAsList;
				}

				LoadValuesFromField();
				return targetValueAsList;
			}
		}
		private IList targetValueAsList;

		private IList SourceValueAsList
		{
			get
			{
				if (sourceValueAsList != null)
				{
					return sourceValueAsList;
				}

				LoadValuesFromField();
				return sourceValueAsList;
			}
		}
		private IList sourceValueAsList;

		public ListFieldRenderer(FieldInfo fieldInfo, object targetObject, RendererProvider rendererProvider) : base(
			fieldInfo,
			targetObject,
			rendererProvider) { }

		public ListFieldRenderer(FieldInfo fieldInfo, object targetObject, object sourceObject, RendererProvider rendererProvider) : base(
			fieldInfo,
			targetObject,
			sourceObject,
			rendererProvider)
		{ }

		/// <inheritdoc />
		protected override object GetValueAt(int index)
		{
			return SourceValueAsList[index];
		}

		/// <inheritdoc />
		protected override void SetValueAt(int index, object newValue)
		{
			TargetValueAsList[index] = newValue;
		}

		/// <inheritdoc />
		protected override void AdjustCollectionSize(int newSize)
		{
			if (newSize > SourceValueAsList.Count)
			{
				for (int i = SourceValueAsList.Count; i < newSize; i++)
				{
					TargetValueAsList.Add(CreateItemInstance());
				}
			}
			else if (newSize < SourceValueAsList.Count)
			{
				int dif = SourceValueAsList.Count - newSize;
				for (int i = 0; i < dif; i++)
				{
					TargetValueAsList.RemoveAt(TargetValueAsList.Count - 1);
				}
			}
		}

		/// <inheritdoc />
		protected override void LoadValuesFromField()
		{
			targetValueAsList = (IList)FieldInfo.GetValue(TargetObject);
			if (targetValueAsList is null)
			{
				targetValueAsList = (IList)Activator.CreateInstance(FieldInfo.FieldType);
				FieldInfo.SetValue(TargetObject, targetValueAsList);
			}

			sourceValueAsList = (IList)FieldInfo.GetValue(SourceObject);
			if (sourceValueAsList is null)
			{
				sourceValueAsList = (IList)Activator.CreateInstance(FieldInfo.FieldType);
				FieldInfo.SetValue(SourceObject, sourceValueAsList);
			}
		}

		/// <inheritdoc />
		protected override void DeleteItemAt(int index)
		{
			TargetValueAsList.RemoveAt(index);
		}

		/// <inheritdoc />
		protected override void SwitchItemPosition(int indexA, int indexB)
		{
			(TargetValueAsList[indexB], TargetValueAsList[indexA]) = (TargetValueAsList[indexA], TargetValueAsList[indexB]);
		}
	}
}
