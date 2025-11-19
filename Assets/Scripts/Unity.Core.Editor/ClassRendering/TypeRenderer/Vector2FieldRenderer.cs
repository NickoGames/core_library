using UnityEditor.UIElements;
using UnityEngine;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class Vector2Renderer : BaseTypeRenderer<Vector2, Vector2Field>
	{
		/// <inheritdoc />
		public Vector2Renderer(string label, Vector2 value) : base(label, value) { }

		/// <inheritdoc />
		protected override Vector2Field CreateUiElement() => new Vector2Field(Label);

		/// <inheritdoc />
		protected override Vector2 GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(Vector2 value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(Vector2 value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
