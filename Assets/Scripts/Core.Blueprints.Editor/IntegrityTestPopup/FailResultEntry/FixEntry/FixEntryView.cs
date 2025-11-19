using System;
using Core.Events;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry
{
	/// <inheritdoc cref="IFixEntryView"/>>
	public class FixEntryView : BaseView, IFixEntryView, IDisposable
	{
		/// <inheritdoc />
		public string Caption
		{
			set => captionLabel.text = value;
		}
		/// <inheritdoc />
		public string Details
		{
			set => questionMarkElement.tooltip = value;
		}

		/// <inheritdoc />
		public IEvent OnRun => onRun;
		private readonly MultiRegisterEvent onRun = new();

		/// <inheritdoc />
		public FixState FixStat
		{
			set
			{
				runButton.style.display =
					new StyleEnum<DisplayStyle>(value == FixState.NotRun ? DisplayStyle.Flex : DisplayStyle.None);
				checkMarkElement.style.display =
					new StyleEnum<DisplayStyle>(value == FixState.Succeed ? DisplayStyle.Flex : DisplayStyle.None);
				warningElement.style.display =
					new StyleEnum<DisplayStyle>(value == FixState.Failed ? DisplayStyle.Flex : DisplayStyle.None);
			}
		}
		private readonly Label captionLabel;
		private readonly VisualElement questionMarkElement;
		private readonly Button runButton;
		private readonly VisualElement checkMarkElement;
		private readonly VisualElement warningElement;

		/// <inheritdoc />
		public FixEntryView(VisualElement root) : base(root)
		{
			captionLabel = Root.Q<Label>("CaptionLabel");

			questionMarkElement = Root.Q<VisualElement>("QuestionMarkElement");

			runButton = Root.Q<Button>("RunButton");
			runButton.clicked += onRun.Invoke;

			checkMarkElement = Root.Q<VisualElement>("CheckMarkElement");
			warningElement = Root.Q<VisualElement>("WarningElement");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			runButton.clicked -= onRun.Invoke;
		}
	}
}
