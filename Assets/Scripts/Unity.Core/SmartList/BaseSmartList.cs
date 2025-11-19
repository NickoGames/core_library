using System;
using System.Collections.Generic;
using Core.Events;
using Unity.Core.View;
using UnityEngine;

namespace Unity.Core.SmartList
{
	/// <summary>
	/// A list <see cref="Component"/> for the Unity legacy UI which displays an amount of n items using a fixed amount of <see cref="ISmartListItem"/>s.<br/>
	/// The amount of <see cref="ISmartListItem"/>s depends on the size of the <see cref="Viewport"/>.
	/// </summary>
	[ExecuteAlways]
	public abstract class BaseSmartList : GameObjectView
	{
		/// <summary>
		/// Will be called when a <see cref="ISmartListItem"/> needs to be binded.
		/// </summary>
		public ISingleRegisterEvent<ISmartListItem, int> BindItem => bindItem;
		private readonly SingleRegisterEvent<ISmartListItem, int> bindItem = new();

		/// <summary>
		/// Will be called when a <see cref="ISmartListItem"/> needs to be unbinded.
		/// </summary>
		public ISingleRegisterEvent<ISmartListItem, int> UnbindItem => unbindItem;
		private readonly SingleRegisterEvent<ISmartListItem, int> unbindItem = new();

		// settings
		[SerializeField]
		[Tooltip("The RectTransform which will contain the items.")]
		private RectTransform viewport;
		[SerializeField]
		[Tooltip("The Prefab of the items to create.")]
		private SmartListItemReference itemPrefab;
		[SerializeField]
		[Tooltip("The size of the items.")]
		private float itemSize = 20;
		[SerializeField]
		[Tooltip("The spacing between the items.")]
		private float itemSpacing = 0;

		// debug information
		[Space(5)]
		[SerializeField]
		private List<ISmartListItem> items = new();
		[SerializeField]
		private List<ViewHandle> itemViewHandles = new();

		[Space(5)]
		[SerializeField]
		[Tooltip("The amount of items to be displayed at one time.")]
		private int displayableItemCount;

		[SerializeField]
		[Tooltip("The total spacing between all items.")]
		private float totalSpacing;
		[SerializeField]
		[Tooltip("The spacing between the actually displayed items.")]
		private float displayedSpacing;

		[Space(5)]
		[SerializeField]
		[Tooltip("The total amount of items in the displayed list.")]
		private int maxItemCount;
		[SerializeField]
		[Tooltip("The max possible scrolling value.")]
		private float maxScrollValue;
		[SerializeField]
		[Tooltip("The max possible index of the displayed items to start with.")]
		private int maxStartIndex;

		[Space(5)]
		[SerializeField]
		[Tooltip("The current start index of the displayed items.")]
		private int startIndex;
		[SerializeField]
		[Tooltip("The currently scrolled value.")]
		private float currentScrollValue;
		[SerializeField]
		[Tooltip("The last cached length of the viewport.")]
		private float lastViewportLength;

		private int itemAmount;

		/// <summary>
		/// The prefab to uses for the items in the list.
		/// </summary>
		/// <remarks>
		/// Settings the prefab will refresh the list automatically.
		/// </remarks>
		public SmartListItemReference ItemPrefab
		{
			get => itemPrefab;
			set
			{
				itemPrefab = value;
				RefreshList();
			}
		}

		/// <summary>
		/// The <see cref="RectTransform"/> containing the items of the list.
		/// </summary>
		public RectTransform Viewport => viewport;

		/// <inheritdoc />
		protected override void OnDispose()
		{
			ClearItems();
		}

#region List Display
		/// <summary>
		/// Displays given amount of items.
		/// </summary>
		/// <remarks>
		/// The list will always begin with the item at index 0.
		/// </remarks>
		public void DisplayAmount(int itemAmount)
		{
			this.itemAmount = itemAmount;
			RefreshList();
		}

		/// <summary>
		/// Clears all items in the list.
		/// </summary>
		public void Clear()
		{
			ClearItems();
			itemAmount = 0;
		}

		private void RefreshList()
		{
			ClearItems();

			startIndex = 0;
			currentScrollValue = 0;
			lastViewportLength = ViewportLength;

			maxItemCount = itemAmount;
			totalSpacing = (maxItemCount - 1) * itemSpacing;

			int itemCount = Mathf.CeilToInt(ViewportLength / itemSize) + 1;
			itemCount = Mathf.Clamp(itemCount, 0, maxItemCount);

			displayableItemCount = itemCount - 1;
			displayedSpacing = itemCount * itemSpacing;
			maxScrollValue = (maxItemCount - ViewportLength / itemSize) * itemSize + totalSpacing;
			maxStartIndex = maxItemCount - itemCount;

			for (int i = 0; i < itemCount; i++)
			{
				int index = i;
				ViewHandle viewHandle = RequestView(
					itemPrefab,
					newItem =>
					{
						MoveItemToPositionAt(newItem.RectTransform, index);
						newItem.RectTransform.localScale = new Vector3(1, 1, 1);

						items.Add(newItem);
						bindItem.Invoke(newItem, index);
					},
					viewport);

				itemViewHandles.Add(viewHandle);
			}
		}

		private void MoveItemToPositionAt(RectTransform item, int index)
		{
			InitializePivotAndAnchors(item);
			SetItemPosition(item, index * -itemSize - index * itemSpacing);
		}

		private void ClearItems()
		{
			for (int i = items.Count - 1; i >= 0; i--)
			{
				unbindItem.Invoke(items[i], i);
				items.RemoveAt(i);
			}

			foreach (ViewHandle itemViewHandle in itemViewHandles)
			{
				itemViewHandle.Dispose();
			}

			itemViewHandles.Clear();
		}
#endregion

#region Scrolling
		/// <summary>
		/// Scrolls the list with the given value.
		/// </summary>
		/// <remarks>
		/// A value greater than 0 will scroll to the end of the list.<br/>
		/// A value less than 0 will scroll to the beginning of the list.
		/// </remarks>
		protected void ScrollList(float scrollValue)
		{
			if (!CanScroll())
			{
				return;
			}

			float newScrollValue = Mathf.Clamp(currentScrollValue + scrollValue, 0, maxScrollValue);
			float scrollDelta = newScrollValue - currentScrollValue;

			// scroll up
			if (scrollDelta > 0)
			{
				int itemsToSwap = 0;
				for (int i = 0; i < items.Count; i++)
				{
					ISmartListItem item = items[i];
					float itemPosition = GetItemPosition(item.RectTransform);
					itemPosition += scrollDelta;
					SetItemPosition(item.RectTransform, itemPosition);

					if (CheckItemsBounds(item))
					{
						itemsToSwap++;
					}
				}

				for (int i = 0; i < itemsToSwap; i++)
				{
					items.Add(items[0]);
					items.RemoveAt(0);
				}
			}
			else
			{
				int itemsToSwap = 0;
				for (int i = items.Count - 1; i >= 0; i--)
				{
					ISmartListItem item = items[i];
					float itemPosition = GetItemPosition(item.RectTransform);
					itemPosition += scrollDelta;
					SetItemPosition(item.RectTransform, itemPosition);

					if (CheckItemsBounds(item))
					{
						itemsToSwap++;
					}
				}

				for (int i = 0; i < itemsToSwap; i++)
				{
					items.Insert(0, items[^1]);
					items.RemoveAt(items.Count - 1);
				}
			}

			currentScrollValue = newScrollValue;
		}

		private bool CanScroll()
		{
			return items.Count * itemSize + displayedSpacing > ViewportLength;
		}

		private bool CheckItemsBounds(ISmartListItem item)
		{
			float itemPosition = GetItemPosition(item.RectTransform);
			float minItemPosition = -(displayableItemCount * itemSize + displayedSpacing);
			float maxItemSize = itemSize;

			if (itemPosition > maxItemSize)
			{
				float itemDelta = Mathf.Abs(itemPosition - itemSize);

				item.RectTransform.SetAsLastSibling();
				SetItemPosition(item.RectTransform, -(displayableItemCount * itemSize - itemDelta + displayedSpacing));

				startIndex++;
				if (startIndex <= maxStartIndex)
				{
					unbindItem.Invoke(item, startIndex - 1);
					int newIndex = displayableItemCount + startIndex;
					bindItem.Invoke(item, newIndex);
				}

				return true;
			}
			if (itemPosition < minItemPosition)
			{
				float itemDelta = Mathf.Abs(itemPosition - minItemPosition);

				item.RectTransform.SetAsFirstSibling();
				SetItemPosition(item.RectTransform, itemSize - itemDelta);

				startIndex--;
				if (startIndex >= 0)
				{
					unbindItem.Invoke(item, items.Count + startIndex);
					bindItem.Invoke(item, startIndex);
				}

				return true;
			}

			return false;
		}
#endregion

#region Item Validation
		private void Update()
		{
			if (itemAmount > 0
			    && Mathf.Abs(ViewportLength - lastViewportLength) >= 0.01f)
			{
				RefreshList();
			}

			if (viewport != null)
			{
				for (int i = 0; i < viewport.childCount; i++)
				{
					var item = (RectTransform)viewport.GetChild(i);
					ValidateItemDeltaSize(item, itemSize);

					if (!Application.isPlaying)
					{
						InitializePivotAndAnchors(item);
						SetItemPosition(item, i * -itemSize - i * itemSpacing);
					}
				}
			}
		}
#endregion

#region Abstract Member
		/// <summary>
		/// The length of the <see cref="Viewport"/> is the direction the list will scroll to.
		/// </summary>
		protected abstract float ViewportLength { get; }

		/// <summary>
		/// Sets the pivot and anchors of the item to the beginning and center of the <see cref="Viewport"/>.
		/// </summary>
		/// <param name="item"></param>
		protected abstract void InitializePivotAndAnchors(RectTransform item);

		/// <summary>
		/// Sets the size of the item in the direction of the <see cref="ViewportLength"/>.
		/// </summary>
		protected abstract void ValidateItemDeltaSize(RectTransform item, float size);

		/// <summary>
		/// Gets the position of the item on the direction of the <see cref="ViewportLength"/>.
		/// </summary>
		protected abstract float GetItemPosition(RectTransform item);

		/// <summary>
		/// Sets the position of the item on the direction of the <see cref="ViewportLength"/>.
		/// </summary>
		protected abstract void SetItemPosition(RectTransform item, float position);
#endregion
	}
}
