using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class BoolRenderer : BaseTypeRenderer<bool, Toggle>
	{
		/// <inheritdoc />
		public BoolRenderer(string label, bool value) : base(label, value) { }

		protected override Toggle CreateUiElement() => new Toggle(Label);

		/// <inheritdoc />
		protected override bool GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(bool value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(bool value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
