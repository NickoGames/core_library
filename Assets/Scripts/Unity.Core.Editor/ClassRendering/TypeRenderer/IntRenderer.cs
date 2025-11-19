using UnityEditor.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class IntRenderer : BaseTypeRenderer<int, IntegerField>
	{
		/// <inheritdoc />
		public IntRenderer(string label, int value) : base(label, value) { }

		/// <inheritdoc />
		protected override IntegerField CreateUiElement() => new IntegerField(Label);

		/// <inheritdoc />
		protected override int GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(int value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(int value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
