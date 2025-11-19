using System;
using System.Reflection;
using Core.Events;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer
{
	/// <summary>
	/// Disposable <see cref="IFieldRenderer"/>.
	/// </summary>
	public abstract class BaseFieldRenderer : IFieldRenderer, IDisposable
	{
		/// <inheritdoc />
		public IMultiRegisterEvent OnFieldEdited => onFieldEdited;
		protected MultiRegisterEvent onFieldEdited = new MultiRegisterEvent();

		/// <inheritdoc />
		public FieldInfo FieldInfo { get; }

		/// <inheritdoc />
		public object TargetObject { get; private set; }

		/// <inheritdoc />
		public object SourceObject { get; private set; }

		/// <inheritdoc />
		public abstract VisualElement FieldElement { get; }

		protected BaseFieldRenderer(FieldInfo fieldInfo, object targetObject, object sourceObject)
		{
			FieldInfo = fieldInfo;
			TargetObject = targetObject;
			SourceObject = sourceObject;
		}

		/// <inheritdoc />
		public abstract void UpdateVisuals();

		/// <inheritdoc />
		public virtual void SetTargetObject(object targetObject)
		{
			TargetObject = targetObject;
		}

		/// <inheritdoc />
		public virtual void SetSourceObject(object sourceObject)
		{
			SourceObject = sourceObject;
		}

		/// <inheritdoc />
		public abstract void Dispose();
	}
}
