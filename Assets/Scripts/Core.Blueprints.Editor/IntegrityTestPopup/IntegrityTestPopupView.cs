using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.TestPopup.FailResultEntry;
using Core.Events;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.TestPopup
{
	/// <inheritdoc cref="IIntegrityTestPopupView"/>>
	public class IntegrityTestPopupView : BaseView, IIntegrityTestPopupView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnSelectNextBlueprint => onSelectNextBlueprint;
		private readonly MultiRegisterEvent onSelectNextBlueprint = new();

		/// <inheritdoc />
		public IEvent OnSelectPreviousBlueprint => onSelectPreviousBlueprint;
		private readonly MultiRegisterEvent onSelectPreviousBlueprint = new();

		/// <inheritdoc />
		public IMultiRegisterEvent<KeyCode> OnKeyPressed => onKeyPressed;
		private readonly MultiRegisterEvent<KeyCode> onKeyPressed = new MultiRegisterEvent<KeyCode>();

		/// <inheritdoc />
		public string BlueprintName
		{
			set => blueprintNameLabel.text = value;
		}

		/// <inheritdoc />
		public int FailedTestAmount
		{
			set => failedTestsAmountLabel.text = value.ToString();
		}

		/// <inheritdoc />
		public int AvailableFixesAmount
		{
			set => availableFixesAmountLabel.text = value.ToString();
		}

		/// <inheritdoc />
		public int FixesRunAmount
		{
			set => runFixesAmountLabel.text = value.ToString();
		}

		/// <inheritdoc />
		public int FailedFixesAmount
		{
			set => failedFixAmountLabel.text = value.ToString();
		}

		/// <inheritdoc />
		public bool CanSelectNextBlueprint
		{
			set
			{
				selectNextBlueprintButton.pickingMode = value ? PickingMode.Position : PickingMode.Ignore;
				selectNextBlueprintButton.SetEnabled(value);
			}
		}

		/// <inheritdoc />
		public bool CanSelectPreviousPrevious
		{
			set
			{
				selectPreviousBlueprintButton.pickingMode = value ? PickingMode.Position : PickingMode.Ignore;
				selectPreviousBlueprintButton.SetEnabled(value);
			}
		}

		private readonly Label blueprintNameLabel;
		private readonly Button selectNextBlueprintButton;
		private readonly Button selectPreviousBlueprintButton;

		private readonly ScrollView testEntryScrollView;

		private readonly Label failedTestsAmountLabel;
		private readonly Label availableFixesAmountLabel;
		private readonly Label runFixesAmountLabel;
		private readonly Label failedFixAmountLabel;

		private readonly VisualTreeAsset testEntryTemplate;
		private readonly Dictionary<IFailResultEntryView, FailResultEntryView> entryViewsByInterface = new();

		private readonly VisualElement windowRoot;

		/// <inheritdoc />
		public IntegrityTestPopupView(VisualElement root) : base(root)
		{
			if (root.parent == null)
			{
				windowRoot = root;
			}
			else
			{
				VisualElement parent = root.parent;
				while (true)
				{
					if (parent.parent == null)
					{
						windowRoot = parent;
						break;
					}
					parent = parent.parent;
				}
			}
			windowRoot.RegisterCallback<KeyDownEvent>(KeyPressed);

			blueprintNameLabel = root.Q<Label>("BlueprintNameLabel");

			selectNextBlueprintButton = root.Q<Button>("SelectNextBlueprintButton");
			selectNextBlueprintButton.clicked += onSelectNextBlueprint.Invoke;

			selectPreviousBlueprintButton = root.Q<Button>("SelectPreviousBlueprintButton");
			selectPreviousBlueprintButton.clicked += onSelectPreviousBlueprint.Invoke;

			testEntryScrollView = root.Q<ScrollView>("TestEntryScrollView");

			failedTestsAmountLabel = root.Q<Label>("FailedTestsAmountLabel");
			availableFixesAmountLabel = root.Q<Label>("AvailableFixesAmountLabel");
			runFixesAmountLabel = root.Q<Label>("RunFixesAmountLabel");
			failedFixAmountLabel = root.Q<Label>("FailedFixAmountLabel");

			testEntryTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/IntegrityTestPopup/FailResultEntry.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			windowRoot.UnregisterCallback<KeyDownEvent>(KeyPressed);

			selectNextBlueprintButton.clicked -= onSelectNextBlueprint.Invoke;
			selectPreviousBlueprintButton.clicked -= onSelectPreviousBlueprint.Invoke;

			foreach (FailResultEntryView entryView in entryViewsByInterface.Values)
			{
				entryView.Dispose();
			}
		}

		/// <inheritdoc />
		public IFailResultEntryView CreateTestEntryView()
		{
			TemplateContainer template = testEntryTemplate.CloneTree();
			var entryView = new FailResultEntryView(template);

			testEntryScrollView.Add(entryView.Root);
			entryViewsByInterface.Add(entryView, entryView);

			return entryView;
		}

		/// <inheritdoc />
		public void DestroyTestEntryView(IFailResultEntryView view)
		{
			testEntryScrollView.Remove(entryViewsByInterface[view].Root);

			entryViewsByInterface[view].Dispose();
			entryViewsByInterface.Remove(view);
		}

		private void KeyPressed(KeyDownEvent evt)
		{
			onKeyPressed.Invoke(evt.keyCode);
		}
	}
}
