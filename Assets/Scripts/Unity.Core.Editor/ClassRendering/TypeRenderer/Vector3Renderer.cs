using UnityEditor.UIElements;
using UnityEngine;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class Vector3Renderer : BaseTypeRenderer<Vector3, Vector3Field>
	{
		/// <inheritdoc />
		public Vector3Renderer(string label, Vector3 value) : base(label, value) { }

		/// <inheritdoc />
		protected override Vector3Field CreateUiElement() => new Vector3Field(Label);

		/// <inheritdoc />
		protected override Vector3 GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(Vector3 value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(Vector3 value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
