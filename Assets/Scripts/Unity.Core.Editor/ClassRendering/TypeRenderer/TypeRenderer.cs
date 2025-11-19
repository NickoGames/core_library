using System;
using Core.Events;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	/// <summary>
	/// Disposable <see cref="ITypeRenderer"/>.
	/// </summary>
	public abstract class BaseTypeRenderer : ITypeRenderer, IDisposable
	{
		/// <inheritdoc />
		public IMultiRegisterEvent<object> OnValueChanged => onValueEdited;
		protected readonly MultiRegisterEvent<object> onValueEdited = new MultiRegisterEvent<object>();

		/// <inheritdoc />
		public abstract VisualElement VisualElement { get; }

		/// <inheritdoc />
		public abstract string ValueAsString { get; }

        /// <inheritdoc />
		public abstract void OverrideValue(object value);

		/// <inheritdoc />
		public abstract void Dispose();
	}

	/// <summary>
	/// Generic <see cref="BaseTypeRenderer"/>. 
	/// </summary>
	/// <typeparam name="TValue">Type of the object to render.</typeparam>
	public abstract class BaseTypeRenderer<TValue> : BaseTypeRenderer
	{
		/// <summary>
		/// The rendered object.
		/// </summary>
		public TValue RenderedObject { get; protected set; }

        /// <inheritdoc />
        public override string ValueAsString => RenderedObject == null ? string.Empty : RenderedObject.ToString();

		protected string Label { get; }

		protected BaseTypeRenderer(string label, TValue value)
		{
			Label = label;
			RenderedObject = value;
		}
	}

	/// <summary>
	/// Generic <see cref="BaseTypeRenderer"/> with a specified <see cref="VisualElement"/> to render the value.
	/// </summary>
	/// <typeparam name="TValue">Type of the object to render.</typeparam>
	/// <typeparam name="TElement">Visual element to render the object.</typeparam>
	public abstract class BaseTypeRenderer<TValue, TElement> : BaseTypeRenderer<TValue>
		where TElement : VisualElement
	{
		/// <inheritdoc />
		public override VisualElement VisualElement => genericVisualElement;

        /// <inheritdoc />
		public override string ValueAsString => lastValue == null ? string.Empty : lastValue.ToString();

		protected TElement genericVisualElement;
		private TValue lastValue;

		protected BaseTypeRenderer(string label, TValue value) : base(label, value)
		{
			genericVisualElement = CreateUiElement();
			genericVisualElement.RegisterCallback<FocusOutEvent>(OnFocusOut);

			lastValue = value;
			SetValue(value);
		}

		protected virtual void OnFocusOut(FocusOutEvent evt)
		{
			TValue curValue = GetValue();
			if (lastValue != null &&
				lastValue.Equals(curValue))
			{
				return;
			}

			lastValue = curValue;
			onValueEdited.Invoke(GetValue());
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			lastValue = (TValue)value;
			SetValueWithoutNotify(lastValue);
		}

		/// <summary>
		/// Creates the requires UiElement to render the object.
		/// </summary>
		/// <returns></returns>
		protected abstract TElement CreateUiElement();

		protected abstract TValue GetValue();

		protected abstract void SetValue(TValue value);

		protected abstract void SetValueWithoutNotify(TValue value);

		/// <inheritdoc />
		public override void Dispose()
		{
			genericVisualElement.UnregisterCallback<FocusOutEvent>(OnFocusOut);
		}
	}
}
