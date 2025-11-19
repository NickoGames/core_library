using UnityEditor.UIElements;
using UnityEngine;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class Vector2IntRenderer : BaseTypeRenderer<Vector2Int, Vector2IntField>
	{
		/// <inheritdoc />
		public Vector2IntRenderer(string label, Vector2Int value) : base(label, value) { }

		/// <inheritdoc />
		protected override Vector2IntField CreateUiElement() => new Vector2IntField(Label);

		/// <inheritdoc />
		protected override Vector2Int GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(Vector2Int value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(Vector2Int value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
