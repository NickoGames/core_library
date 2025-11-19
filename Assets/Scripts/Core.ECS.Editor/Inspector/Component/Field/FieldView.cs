using System;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Inspector.Component.Field
{
	/// <inheritdoc cref="IFieldView"/>
	public class FieldView : IFieldView, IDisposable
	{
		/// <inheritdoc />
		public VisualElement RendererElement
		{
			private get => fieldElement;
			set { fieldElement.Add(value); }
		}

		/// <inheritdoc />
		public string Tooltip
		{
			set { SetTooltipRecursively(RendererElement, value); }
		}

		/// <inheritdoc />
		public bool IsVisible
		{
			set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
		}

		/// <inheritdoc />
		public VisualElement Root { get; }

		private readonly VisualElement fieldElement;

		public FieldView(VisualElement root)
		{
			Root = root;

			fieldElement = Root.Q<VisualElement>("FieldElement");
		}

		/// <inheritdoc />
		public void Dispose() { }

		private void SetTooltipRecursively(VisualElement parent, string tooltip)
		{
			parent.tooltip = tooltip;
			foreach (VisualElement child in parent.Children())
			{
				SetTooltipRecursively(child, tooltip);
			}
		}
	}
}
