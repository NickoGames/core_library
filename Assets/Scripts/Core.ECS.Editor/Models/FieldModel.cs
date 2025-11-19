using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Dirty;
using Core.ECS.Attributes;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.ClassRendering.FieldRenderer;

namespace Core.ECS.Editor.Models
{
	/// <inheritdoc cref="IFieldModel"/>>
	public class FieldModel : DirtyableObject<FieldModel>, IFieldModel
	{
		/// <inheritdoc />
		public IEvent<bool> OnIsVisibleChanged => onIsVisibleChanged;
		private MultiRegisterEvent<bool> onIsVisibleChanged = new();

		/// <inheritdoc />
		public Type FieldType => FieldInfo.FieldType;

		/// <inheritdoc />
		public FieldInfo FieldInfo { get; }

		/// <inheritdoc />
		public IComponentStateModel OwningComponent { get; }

		/// <inheritdoc />
		public RendererProvider RendererProvider { get; }

		/// <inheritdoc />
		public string Tooltip => FieldInfo.GetCustomAttribute<StateFieldTooltip>()?.Tooltip;

		/// <inheritdoc />
		public bool IsVisible => FieldInfo.GetCustomAttribute<HideFieldInEditor>() == null;

		private readonly List<BaseFieldRenderer> registeredRenderer = new();

		public FieldModel(FieldInfo fieldInfo, IComponentStateModel owningComponent, RendererProvider rendererProvider)
		{
			FieldInfo = fieldInfo;
			OwningComponent = owningComponent;
			RendererProvider = rendererProvider;
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			foreach (BaseFieldRenderer renderer in registeredRenderer)
			{
				renderer.OnFieldEdited.Unregister(ValueEdited);
			}

			registeredRenderer.Clear();
		}

		/// <inheritdoc />
		public void RegisterRenderer(BaseFieldRenderer renderer)
		{
			for (int i = 0; i < registeredRenderer.Count; i++)
			{
				if (registeredRenderer[i] == renderer)
				{
					throw new ArgumentException("The renderer is already registered!");
				}
			}

			renderer.OnFieldEdited.Register(ValueEdited);
			registeredRenderer.Add(renderer);
		}

		/// <inheritdoc />
		public void UnregisterRenderer(BaseFieldRenderer renderer)
		{
			for (int i = 0; i < registeredRenderer.Count; i++)
			{
				if (registeredRenderer[i] == renderer)
				{
					registeredRenderer[i].OnFieldEdited.Unregister(ValueEdited);
					registeredRenderer.RemoveAt(i);
					break;
				}
			}
		}

		private void ValueEdited()
		{
			foreach (BaseFieldRenderer renderer in registeredRenderer)
			{
				renderer.UpdateVisuals();
			}

			IsDirty = true;
		}
	}
}
