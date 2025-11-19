using System;
using Core.Events;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	public abstract class TimeSpanRendererBase<TTimeSpan> : BaseTypeRenderer<TTimeSpan>, IFoldableRenderer
		where TTimeSpan : IComparable<TTimeSpan>, IEquatable<TTimeSpan>
	{
		/// <inheritdoc />
		public IEvent<bool> OnFoldingCached => onFoldingChanged;
		private readonly MultiRegisterEvent<bool> onFoldingChanged = new();

		/// <inheritdoc />
		public override VisualElement VisualElement => foldout;
		private readonly Foldout foldout;

		/// <inheritdoc />
		public bool IsFolded => !foldout.value;

		private readonly IntegerField daysField;
		private readonly IntegerField hoursField;
		private readonly IntegerField minutesField;
		private readonly IntegerField secondsField;
		private readonly IntegerField millisecondsField;

		/// <inheritdoc />
		protected TimeSpanRendererBase(string label, TTimeSpan value) : base(label, value)
		{
			foldout = new Foldout
			{
				text = label,
				focusable = false
			};

			foldout.SetValueWithoutNotify(false);
			foldout.RegisterValueChangedCallback(FoldingChanged);
			foldout.RegisterCallback<FocusOutEvent>(HandleFocusChanged);

			daysField = new IntegerField("Days");
			hoursField = new IntegerField("Hours");
			minutesField = new IntegerField("Minutes");
			secondsField = new IntegerField("Seconds");
			millisecondsField = new IntegerField("Milliseconds");

			UpdateFields(value);

			daysField.RegisterValueChangedCallback(HandleValueChanged);
			hoursField.RegisterValueChangedCallback(HandleValueChanged);
			minutesField.RegisterValueChangedCallback(HandleValueChanged);
			secondsField.RegisterValueChangedCallback(HandleValueChanged);
			millisecondsField.RegisterValueChangedCallback(HandleValueChanged);

			foldout.Add(daysField);
			foldout.Add(hoursField);
			foldout.Add(minutesField);
			foldout.Add(secondsField);
			foldout.Add(millisecondsField);
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			foldout.UnregisterCallback<FocusOutEvent>(HandleFocusChanged);
			foldout.UnregisterValueChangedCallback(FoldingChanged);

			daysField.UnregisterValueChangedCallback(HandleValueChanged);
			hoursField.UnregisterValueChangedCallback(HandleValueChanged);
			minutesField.UnregisterValueChangedCallback(HandleValueChanged);
			secondsField.UnregisterValueChangedCallback(HandleValueChanged);
			millisecondsField.UnregisterValueChangedCallback(HandleValueChanged);
		}

		private void HandleValueChanged(ChangeEvent<int> evt)
		{
			RenderedObject = CreateTimeSpan(
				daysField.value,
				hoursField.value,
				minutesField.value,
				secondsField.value,
				millisecondsField.value);

			onValueEdited.Invoke(RenderedObject);
		}

		protected abstract TTimeSpan CreateTimeSpan(int days, int hours, int minutes, int seconds, int milliseconds);

		private void HandleFocusChanged(FocusOutEvent evt)
		{
			UpdateFields(RenderedObject);
		}

		private void UpdateFields(TTimeSpan value)
		{
			daysField.SetValueWithoutNotify(GetDays(value));
			hoursField.SetValueWithoutNotify(GetHours(value));
			minutesField.SetValueWithoutNotify(GetMinutes(value));
			secondsField.SetValueWithoutNotify(GetSeconds(value));
			millisecondsField.SetValueWithoutNotify(GetMilliseconds(value));
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			RenderedObject = (TTimeSpan)value;
			UpdateFields(RenderedObject);
		}

		/// <inheritdoc />
		public void SetFolding(bool unfolded)
		{
			foldout.value = unfolded;
		}

		protected abstract int GetDays(TTimeSpan timeSpan);
		protected abstract int GetHours(TTimeSpan timeSpan);
		protected abstract int GetMinutes(TTimeSpan timeSpan);
		protected abstract int GetSeconds(TTimeSpan timeSpan);
		protected abstract int GetMilliseconds(TTimeSpan timeSpan);

		private void FoldingChanged(ChangeEvent<bool> evt)
		{
			onFoldingChanged.Invoke(evt.newValue);
		}
	}
}
