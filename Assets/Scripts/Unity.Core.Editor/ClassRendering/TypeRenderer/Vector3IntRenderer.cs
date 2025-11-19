using UnityEditor.UIElements;
using UnityEngine;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class Vector3IntRenderer : BaseTypeRenderer<Vector3Int, Vector3IntField>
	{
		/// <inheritdoc />
		public Vector3IntRenderer(string label, Vector3Int value) : base(label, value) { }

		/// <inheritdoc />
		protected override Vector3IntField CreateUiElement() => new Vector3IntField(Label);

		/// <inheritdoc />
		protected override Vector3Int GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(Vector3Int value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(Vector3Int value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
