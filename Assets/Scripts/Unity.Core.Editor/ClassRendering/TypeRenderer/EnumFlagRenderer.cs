using System;
using UnityEditor.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class EnumFlagRenderer : BaseTypeRenderer<Enum, EnumFlagsField>
	{
		/// <inheritdoc />
		public EnumFlagRenderer(string label, Enum value) : base(label, value) { }

		protected override EnumFlagsField CreateUiElement() => new(Label, RenderedObject);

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
