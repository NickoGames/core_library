using UnityEngine;
using UnityEngine.EventSystems;

namespace Unity.Core.SmartList
{
	/// <summary>
	/// Vertical implementation of the <see cref="BaseSmartList"/>.<br/>
	/// This list can be scrolled and dragged.
	/// </summary>
	[AddComponentMenu("UI/Vertical Smart List")]
	public class VerticalSmartList : BaseSmartList, IDragHandler, IScrollHandler
	{
		[SerializeField]
		[Tooltip("Automatically scale the width of the items to the width of the viewport.")]
		private bool controlItemWidth = false;
		[SerializeField]
		[Range(0, 10f)]
		private float dragSensitivity = 1;
		[SerializeField]
		[Range(0, 30f)]
		private float scrollSensitivity = 8;

		/// <inheritdoc />
		protected override float ViewportLength => Viewport.rect.height;

		/// <inheritdoc />
		protected override void ValidateItemDeltaSize(RectTransform item, float size)
		{
			item.sizeDelta = new Vector2(controlItemWidth ? Viewport.rect.width : item.sizeDelta.x, size);
		}

		/// <inheritdoc />
		protected override void InitializePivotAndAnchors(RectTransform item)
		{
			item.pivot = new Vector2(0.5f, 1);
			item.anchorMin = new Vector2(0.5f, 1);
			item.anchorMax = new Vector2(0.5f, 1);
		}

		/// <inheritdoc />
		protected override float GetItemPosition(RectTransform item)
		{
			return item.anchoredPosition.y;
		}

		/// <inheritdoc />
		protected override void SetItemPosition(RectTransform item, float position)
		{
			item.anchoredPosition = new Vector2(0, position);
		}

		/// <inheritdoc />
		public void OnDrag(PointerEventData eventData)
		{
			ScrollList(eventData.delta.y * dragSensitivity);
		}

		/// <inheritdoc />
		public void OnScroll(PointerEventData eventData)
		{
			ScrollList(-(eventData.scrollDelta.y * scrollSensitivity));
		}
	}
}
