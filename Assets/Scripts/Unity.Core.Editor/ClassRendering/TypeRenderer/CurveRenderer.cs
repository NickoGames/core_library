using UnityEditor.UIElements;
using UnityEngine;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public class CurveRenderer : BaseTypeRenderer<AnimationCurve, CurveField>
	{
		/// <inheritdoc />
		public CurveRenderer(string label, AnimationCurve value) : base(label, value) { }

		/// <inheritdoc />
		protected override CurveField CreateUiElement() => new CurveField(Label);

		/// <inheritdoc />
		protected override AnimationCurve GetValue()
		{
			return genericVisualElement.value;
		}

		/// <inheritdoc />
		protected override void SetValue(AnimationCurve value)
		{
			genericVisualElement.value = value;
		}

		/// <inheritdoc />
		protected override void SetValueWithoutNotify(AnimationCurve value)
		{
			genericVisualElement.SetValueWithoutNotify(value);
		}
	}
}
