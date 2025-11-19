using UnityEditor.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class LongRenderer : BaseTypeRenderer<long, LongField>
	{
		/// <inheritdoc />
		public LongRenderer(string label, long value) : base(label, value) { }

		protected override LongField CreateUiElement() => new LongField(Label);

		/// <inheritdoc />
		protected override long GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(long value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(long value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
