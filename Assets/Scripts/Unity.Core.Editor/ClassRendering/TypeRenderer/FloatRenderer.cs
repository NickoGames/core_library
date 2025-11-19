using UnityEditor.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class FloatRenderer : BaseTypeRenderer<float, FloatField>
	{
		/// <inheritdoc />
		public FloatRenderer(string label, float value) : base(label, value) { }

		/// <inheritdoc />
		protected override FloatField CreateUiElement() => new FloatField(Label);

		/// <inheritdoc />
		protected override float GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(float value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(float value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
