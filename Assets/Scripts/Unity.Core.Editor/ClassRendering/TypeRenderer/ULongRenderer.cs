using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class ULongRenderer : BaseTypeRenderer<ulong, LongField>
	{
		/// <inheritdoc />
		public ULongRenderer(string label, ulong value) : base(label, value) { }

		/// <inheritdoc />
		protected override LongField CreateUiElement() => new LongField(Label);

		/// <inheritdoc />
		protected override ulong GetValue()
		{
			return (ulong) genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(ulong value)
		{
			genericVisualElement.value = (int)value;
		}

		protected override void OnFocusOut(FocusOutEvent evt)
		{
			if (genericVisualElement.value < 0)
			{
				genericVisualElement.value = 0;
				return;
			}

			base.OnFocusOut(evt);
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(ulong value)
		{
			genericVisualElement.SetValueWithoutNotify((long) value);
		}
	}
}
