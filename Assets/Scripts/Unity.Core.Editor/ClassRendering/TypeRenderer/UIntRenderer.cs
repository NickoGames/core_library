using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class UIntRenderer : BaseTypeRenderer<uint, IntegerField>
	{
		/// <inheritdoc />
		public UIntRenderer(string label, uint value) : base(label, value) { }

		/// <inheritdoc />
		protected override IntegerField CreateUiElement() => new IntegerField(Label);

		/// <inheritdoc />
		protected override uint GetValue()
		{
			return (uint) genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(uint value)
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
		protected override void SetValueWithoutNotify(uint value)
		{
			genericVisualElement.SetValueWithoutNotify((int) value);
		}
	}
}
