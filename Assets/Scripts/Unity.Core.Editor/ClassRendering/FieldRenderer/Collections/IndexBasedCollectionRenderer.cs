using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Core.Events;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	/// <summary>
	/// <see cref="IFieldRenderer"/> to for rendering index based collections.
	/// </summary>
	public abstract class IndexBasedCollectionRenderer<TItem> : BaseFieldRenderer, IFoldableRenderer
	{
		/// <inheritdoc />
		public IEvent<bool> OnFoldingCached => onFoldingChanged;
		private readonly MultiRegisterEvent<bool> onFoldingChanged = new();

		/// <inheritdoc />
		public override VisualElement FieldElement => foldout;
		protected RendererProvider RendererProvider { get; }

		/// <summary>
		/// Type of the collection items.
		/// </summary>
		protected Type ItemType => typeof(TItem);
		protected abstract int CollectionSize { get; }

		/// <summary>
		/// Current size of the collection.
		/// </summary>
		private const int maxDisplayedItems = 20;

		/// <inheritdoc />
		public bool IsFolded => foldout.value;

		private readonly Foldout foldout;
		private readonly VisualElement itemRoot;
		private readonly CollectionHeader collectionHeader;
		private readonly CollectionBottom collectionBottom;
		private readonly Dictionary<int, CollectionItem> items = new();

		private int indexMultiplier;
		private readonly Dictionary<int, bool> foldingCache = new();

		protected IndexBasedCollectionRenderer(
			FieldInfo fieldInfo,
			object targetObject,
			RendererProvider rendererProvider) : this(fieldInfo, targetObject, targetObject, rendererProvider) { }

		protected IndexBasedCollectionRenderer(
			FieldInfo fieldInfo,
			object targetObject,
			object sourceObject,
			RendererProvider rendererProvider) : base(fieldInfo, targetObject, sourceObject)
		{
			RendererProvider = rendererProvider;
			itemRoot = CreateRoot();

			foldout = new Foldout
			{
				text = fieldInfo.Name,
				focusable = false,
			};
			foldout.SetValueWithoutNotify(false);
			foldout.RegisterValueChangedCallback(FoldingChanged);

			collectionHeader = new CollectionHeader(CollectionSize);
			collectionHeader.OnToggleMode.Register(ToggleDisplayMode);
			collectionHeader.OnToggleFolding.Register(ToggleFolding);
			collectionHeader.OnSizeChanged.Register(SetCollectionSize);

			collectionBottom = new CollectionBottom();
			collectionBottom.OnGoBackward.Register(GoBackward);
			collectionBottom.OnGoForward.Register(GoForward);

			foldout.Add(collectionHeader.Root);
			foldout.Add(itemRoot);
			foldout.Add(collectionBottom.Root);

			RefreshList();
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			ClearList();

			foldout.UnregisterValueChangedCallback(FoldingChanged);

			collectionHeader.OnToggleMode.Unregister(ToggleDisplayMode);
			collectionHeader.OnToggleFolding.Unregister(ToggleFolding);
			collectionHeader.OnSizeChanged.Unregister(SetCollectionSize);

			collectionBottom.OnGoBackward.Unregister(GoBackward);
			collectionBottom.OnGoForward.Unregister(GoForward);

			collectionHeader.Dispose();
			collectionBottom.Dispose();
		}

		/// <inheritdoc />
		public void SetFolding(bool unfolded)
		{
			foldout.value = unfolded;
		}

		private VisualElement CreateRoot()
		{
			return new VisualElement();
		}

#region BaseFieldRenderer
		/// <inheritdoc />
		public override void UpdateVisuals()
		{
			LoadValuesFromField();
			RefreshList();
			collectionHeader.SetSize(CollectionSize, true);
		}

		/// <inheritdoc />
		public override void SetSourceObject(object sourceObject)
		{
			if (SourceObject == sourceObject)
			{
				return;
			}

			base.SetSourceObject(sourceObject);
			LoadValuesFromField();
			RefreshList();
		}
#endregion

#region Abstract Methods
		/// <summary>
		/// Gets the item value at a certain index.
		/// </summary>
		/// <param name="index">Index of the item.</param>
		/// <returns>The value at the given index.</returns>
		protected abstract object GetValueAt(int index);

		/// <summary>
		/// Sets the item value at a certain index.
		/// </summary>
		/// <param name="index">Index of the item.</param>
		/// <param name="newValue">Value to set.</param>
		protected abstract void SetValueAt(int index, object newValue);

		/// <summary>
		/// Adjusts the size of the collection.
		/// </summary>
		/// <param name="newSize">New size of the collection.</param>
		protected abstract void AdjustCollectionSize(int newSize);

		/// <summary>
		/// Reloads the current value from the rendered field.
		/// </summary>
		protected abstract void LoadValuesFromField();

		/// <summary>
		/// Deletes the value at the given index.
		/// </summary>
		protected abstract void DeleteItemAt(int index);

		/// <summary>
		/// Switches the items of two indices.
		/// </summary>
		protected abstract void SwitchItemPosition(int indexA, int indexB);

		/// <summary>
		/// Creates a new instance of the item.
		/// </summary>
		/// <remarks>
		/// This method can be used for all types of items, even without a default constructor.
		/// </remarks>
		protected TItem CreateItemInstance()
		{
			if (ItemType == typeof(string))
			{
				return default;
			}

			try
			{
				return Activator.CreateInstance<TItem>();
			}
			catch
			{
				return (TItem)FormatterServices.GetUninitializedObject(ItemType);
			}
		}
#endregion

		private void RefreshList()
		{
			int startIndex = indexMultiplier * maxDisplayedItems;
			int endIndex = startIndex + maxDisplayedItems;

			for (int index = startIndex; index < endIndex; index++)
			{
				if (index > CollectionSize - 1)
				{
					if (items.ContainsKey(index))
					{
						DestroyListItemAt(index);
						foldingCache.Remove(index);
					}
					continue;
				}

				object value = GetValueAt(index);
				if (!items.ContainsKey(index))
				{
					CreateListItemAt(index, value);
				}
				else if (!items[index].Value.Equals(value))
				{
					DestroyListItemAt(index);
					CreateListItemAt(index, value);
				}

				if (foldingCache.TryGetValue(index, out bool cachedFolding))
				{
					items[index].SetFolding(cachedFolding);
					foldingCache.Remove(index);
				}

				CollectionItem item = items[index];
				item.SetMoveUpButtonVisible(collectionHeader.IsAdvancedMode);
				item.SetMoveUpButtonEnabled(index != CollectionSize - 1);

				item.SetDeleteButtonVisible(collectionHeader.IsAdvancedMode);

				item.SetMoveDownButtonVisible(collectionHeader.IsAdvancedMode);
				item.SetMoveDownButtonEnabled(index != 0);
			}

			bool hasFoldable = false;
			foreach (int index in items.Keys.ToArray())
			{
				if (items[index].IsFoldable)
				{
					hasFoldable = true;
				}

				if (index < startIndex || index >= endIndex)
				{
					DestroyListItemAt(index);
					foldingCache.Remove(index);
				}
			}

			collectionHeader.SetFoldingButtonVisible(hasFoldable);
			collectionHeader.SetSize(CollectionSize, false);

			collectionBottom.SetVisible(CollectionSize > maxDisplayedItems);
			collectionBottom.SetSection(
				Math.Clamp(startIndex + 1, 0, CollectionSize),
				Math.Clamp(startIndex + maxDisplayedItems, 0, CollectionSize),
				CollectionSize);
		}

		private void CreateListItemAt(int index, object value)
		{
			if (RendererProvider.TryCreateTypeRenderer(
				    $"Element {index}",
				    value,
				    ItemType,
				    out BaseTypeRenderer typeRenderer))
			{
				var item = new CollectionItem(index, value, typeRenderer);

				item.OnValueChanged.Register(ItemValueChanged);
				item.OnMoveItemUp.Register(MoveItemUp);
				item.OnDeleteItem.Register(DeleteItem);
				item.OnMoveItemDown.Register(MoveItemDown);

				item.SetMoveUpButtonVisible(collectionHeader.IsAdvancedMode);
				item.SetMoveUpButtonEnabled(index != CollectionSize - 1);

				item.SetDeleteButtonVisible(collectionHeader.IsAdvancedMode);

				item.SetMoveDownButtonVisible(collectionHeader.IsAdvancedMode);
				item.SetMoveDownButtonEnabled(index != 0);

				items.Add(index, item);

				int displayedIndex = ConvertToDisplayedIndex(index);
				itemRoot.Insert(displayedIndex, item.Root);
			}
			else
			{
				int displayedIndex = ConvertToDisplayedIndex(index);
				itemRoot.Insert(displayedIndex, new Label($"Type {ItemType} is not supported."));
			}
		}

		private void DestroyListItemAt(int index)
		{
			items[index].Dispose();
			items[index].OnValueChanged.Unregister(ItemValueChanged);
			items[index].OnMoveItemUp.Unregister(MoveItemUp);
			items[index].OnDeleteItem.Unregister(DeleteItem);
			items[index].OnMoveItemDown.Unregister(MoveItemDown);

			itemRoot.Remove(items[index].Root);
			items.Remove(index);
		}

		private void ClearList()
		{
			foreach (CollectionItem item in items.Values)
			{
				item.OnValueChanged.Unregister(ItemValueChanged);
				item.Dispose();
			}

			items.Clear();
			itemRoot.Clear();
		}

		private void ToggleDisplayMode(bool isAdvanced)
		{
			foreach (CollectionItem collectionItem in items.Values)
			{
				collectionItem.SetMoveUpButtonVisible(collectionHeader.IsAdvancedMode);
				collectionItem.SetMoveUpButtonEnabled(collectionItem.Index != CollectionSize - 1);

				collectionItem.SetDeleteButtonVisible(collectionHeader.IsAdvancedMode);

				collectionItem.SetMoveDownButtonVisible(collectionHeader.IsAdvancedMode);
				collectionItem.SetMoveDownButtonEnabled(collectionItem.Index != 0);
			}
		}

		private void ToggleFolding(bool folded)
		{
			foreach (CollectionItem collectionItem in items.Values)
			{
				collectionItem.SetFolding(folded);
			}
		}

		private void SetCollectionSize(int newSize)
		{
			if (newSize == CollectionSize)
			{
				return;
			}

			if (newSize < 0)
			{
				collectionHeader.SetSize(CollectionSize, true);
				return;
			}

			AdjustCollectionSize(newSize);

			indexMultiplier = 0;
			RefreshList();

			onFieldEdited.Invoke();
		}

		private void MoveItemUp(int index)
		{
			int lowerIndex = index;
			int upperIndex = index + 1;

			SwitchItemPosition(lowerIndex, upperIndex);

			if (items.TryGetValue(lowerIndex, out CollectionItem lowerItem) && !foldingCache.ContainsKey(upperIndex))
			{
				foldingCache.Add(upperIndex, lowerItem.IsFolded);
			}
			if (items.TryGetValue(upperIndex, out CollectionItem upperItem) && !foldingCache.ContainsKey(lowerIndex))
			{
				foldingCache.Add(lowerIndex, upperItem.IsFolded);
			}

			RefreshList();
			onFieldEdited.Invoke();
		}

		private void DeleteItem(int index)
		{
			DeleteItemAt(index);

			if (items.Count == 1)
			{
				indexMultiplier = Math.Clamp(indexMultiplier - 1, 0, int.MaxValue);
			}

			int startIndex = indexMultiplier * maxDisplayedItems;
			int endIndex = startIndex + maxDisplayedItems;

			for (int i = index + 1; i < endIndex; i++)
			{
				if (index < 0 || index > CollectionSize - 1)
				{
					continue;
				}

				if (!foldingCache.ContainsKey(i - 1) && items.TryGetValue(i, out CollectionItem item))
				{
					foldingCache.Add(i - 1, item.IsFolded);
				}
			}

			RefreshList();
			onFieldEdited.Invoke();
		}

		private void MoveItemDown(int index)
		{
			int lowerIndex = index - 1;
			int upperIndex = index;

			SwitchItemPosition(lowerIndex, upperIndex);

			if (items.TryGetValue(lowerIndex, out CollectionItem lowerItem) && !foldingCache.ContainsKey(upperIndex))
			{
				foldingCache.Add(upperIndex, lowerItem.IsFolded);
			}
			if (items.TryGetValue(upperIndex, out CollectionItem upperItem) && !foldingCache.ContainsKey(lowerIndex))
			{
				foldingCache.Add(lowerIndex, upperItem.IsFolded);
			}

			RefreshList();
			onFieldEdited.Invoke();
		}

		private void GoForward()
		{
			int maxMultiplier = Math.Clamp(CollectionSize / maxDisplayedItems, 0, int.MaxValue);
			indexMultiplier = Math.Clamp(indexMultiplier + 1, 0, maxMultiplier);

			if (indexMultiplier * maxDisplayedItems == CollectionSize)
			{
				indexMultiplier--;
			}

			RefreshList();
		}

		private void GoBackward()
		{
			indexMultiplier = Math.Clamp(indexMultiplier - 1, 0, int.MaxValue);
			RefreshList();
		}

		private void ItemValueChanged(int index, object newValue)
		{
			SetValueAt(index, newValue);
			RefreshList();
			onFieldEdited.Invoke();
		}

		private int ConvertToDisplayedIndex(int collectionIndex)
		{
			return collectionIndex - indexMultiplier * maxDisplayedItems;
		}

		private void FoldingChanged(ChangeEvent<bool> evt)
		{
			onFoldingChanged.Invoke(evt.newValue);
		}
	}
}
