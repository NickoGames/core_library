using System.Reflection;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer
{
	/// <summary>
	/// Takes care of rendering simple fields such as numeric values or strings.
	/// </summary>
	public class SimpleFieldRenderer : BaseFieldRenderer
	{
		/// <inheritdoc />
		public override VisualElement FieldElement { get; }

		/// <summary>
		/// The renderer of the field.
		/// </summary>
        public BaseTypeRenderer TypeRenderer => typeRenderer;
		private readonly BaseTypeRenderer typeRenderer;

		public SimpleFieldRenderer(FieldInfo fieldInfo, object targetObject, RendererProvider rendererProvider) : this(
			fieldInfo,
			targetObject,
			targetObject,
			rendererProvider) { }

		public SimpleFieldRenderer(
			FieldInfo fieldInfo,
			object targetObject,
			object sourceObject,
			RendererProvider rendererProvider) : base(fieldInfo, targetObject, sourceObject)
		{
			if (rendererProvider.TryCreateTypeRenderer(
				fieldInfo.Name,
				fieldInfo.GetValue(sourceObject),
				fieldInfo.FieldType,
				out typeRenderer))
			{
				FieldElement = typeRenderer.VisualElement;
				typeRenderer.OnValueChanged.Register(OnValueChange);
			}
			else
			{
				FieldElement = new Label($"Type {fieldInfo.FieldType} is not supported.");
			}
		}

		private void OnValueChange(object newValue)
		{
			FieldInfo.SetValue(TargetObject, newValue);
			onFieldEdited.Invoke();
		}

		/// <inheritdoc />
		public override void UpdateVisuals()
		{
			typeRenderer.OverrideValue(FieldInfo.GetValue(SourceObject));
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			typeRenderer.OnValueChanged.Unregister(OnValueChange);
			typeRenderer.Dispose();
		}
	}
}
