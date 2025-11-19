using System;
using Core.Events;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	/// <summary>
	/// Header of the <see cref="IndexBasedCollectionRenderer{TItem}"/> to display the size of the collection as well as the toggle for the display mode.
	/// </summary>
	internal class CollectionHeader : IDisposable
	{
		/// <summary>
		/// Will be called when the size of the collection has changed.
		/// </summary>
		public IEvent<int> OnSizeChanged => onSizeChanged;
		private MultiRegisterEvent<int> onSizeChanged = new();

		/// <summary>
		/// Will be called when the display mode was toggled.
		/// </summary>
		public IEvent<bool> OnToggleMode => onToggleMode;
		private MultiRegisterEvent<bool> onToggleMode = new();

		/// <summary>
		/// Will be called when the display mode was toggled.
		/// </summary>
		public IEvent<bool> OnToggleFolding => onToggleFolding;
		private MultiRegisterEvent<bool> onToggleFolding = new ();

		public VisualElement Root { get; }
		public bool IsAdvancedMode { get; private set; }
		public bool IsFolded { get; private set; } = true;

		private readonly IntegerField sizeField;
		private readonly Button toggleModeButton;
		private readonly Button toggleFoldingButton;

		public CollectionHeader(int startSize)
		{
			Root = CreateRoot();

			sizeField = CreateSizeField(startSize);
			sizeField.RegisterCallback<FocusOutEvent>(OnSizeFocusOut);
			Root.Add(sizeField);
			
			toggleFoldingButton = CreateToggleFoldingButton();
			Root.Add(toggleFoldingButton);

			toggleModeButton = CreateToggleModeButton();
			Root.Add(toggleModeButton);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			sizeField.UnregisterCallback<FocusOutEvent>(OnSizeFocusOut);
			toggleModeButton.clicked -= ToggleListMode;
			toggleFoldingButton.clicked -= ToggleFolding;
		}

		/// <summary>
		/// Sets the displayed size of the collection.
		/// </summary>
		/// <param name="size">The size to display.</param>
		/// <param name="callEvent">Should the <see cref="onToggleMode"/> event be called?</param>
		public void SetSize(int size, bool callEvent)
		{
			if (callEvent)
			{
				sizeField.value = size;
			}
			else
			{
				sizeField.SetValueWithoutNotify(size);
			}
		}

		public void SetFoldingButtonVisible(bool visible)
		{
			toggleFoldingButton.style.display = new StyleEnum<DisplayStyle>(visible? DisplayStyle.Flex : DisplayStyle.None);
		}

		private VisualElement CreateRoot()
		{
			return new VisualElement
			{
				style =
				{
					flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row),
					flexGrow = new StyleFloat(1),
					flexShrink = new StyleFloat(1),
					justifyContent = new StyleEnum<Justify>(Justify.SpaceBetween),
					paddingBottom = new StyleLength(5)
				}
			};
		}

		private IntegerField CreateSizeField(int startSize)
		{
			var result = new IntegerField("Size")
			{
				value = startSize,
				style =
				{
					flexGrow = new StyleFloat(1)
				}
			};

			result.RegisterCallback<FocusOutEvent>(OnSizeFocusOut);

			return result;
		}

		private Button CreateToggleModeButton()
		{
			return new Button(ToggleListMode)
			{
				text = "Simple",
				style =
				{
					minWidth = new StyleLength(70)
				}
			};
		}

		private Button CreateToggleFoldingButton()
		{
			return new Button(ToggleFolding)
			{
				text = "Unfold",
				style =
				{
					minWidth = new StyleLength(70)
				}
			};
		}

		private void ToggleListMode()
		{
			IsAdvancedMode = !IsAdvancedMode;
			toggleModeButton.text = IsAdvancedMode ? "Advanced" : "Simple";

			onToggleMode.Invoke(IsAdvancedMode);
		}

		private void ToggleFolding()
		{
			IsFolded = !IsFolded;

			toggleFoldingButton.text = IsFolded ? "Unfold" : "Fold";
			onToggleFolding.Invoke(IsFolded);
		}

		private void OnSizeFocusOut(FocusOutEvent evt)
		{
			onSizeChanged.Invoke(sizeField.value);
		}
	}
}
