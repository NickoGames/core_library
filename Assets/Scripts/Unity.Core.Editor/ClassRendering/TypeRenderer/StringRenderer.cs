using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class StringRenderer : BaseTypeRenderer<string, TextField>
	{
		/// <inheritdoc />
		public StringRenderer(string label, string value) : base(label, value) { }

		/// <inheritdoc />
		protected override TextField CreateUiElement() => new TextField(Label);

		/// <inheritdoc />
		protected override string GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(string value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(string value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
