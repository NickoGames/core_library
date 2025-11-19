using System;
using UnityEditor.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class EnumRenderer : BaseTypeRenderer<Enum, EnumField>
	{
		/// <inheritdoc />
		public EnumRenderer(string label, Enum value) : base(label, value) { }

		protected override EnumField CreateUiElement() => new(Label, RenderedObject);

		/// <inheritdoc />
		protected override Enum GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(Enum value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(Enum value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
