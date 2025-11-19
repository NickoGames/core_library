using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.Cache;
using Core.Blueprints.Editor.IntegrityTests.Tests;
using Core.Blueprints.Editor.Models.Editor;
using Core.Blueprints.Editor.TestPopup;
using Core.Events;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Hierarchy.Entry
{
	/// <inheritdoc cref="IEntryView"/>
	public class EntryView : BaseView, IEntryView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnSelected => onSelected;
		private readonly MultiRegisterEvent onSelected = new();

		/// <inheritdoc />
		public IEvent OpenContextMenu => openContextMenu;
		private readonly MultiRegisterEvent openContextMenu = new();

		/// <inheritdoc />
		public IEvent OnOpenTestPopup => onOpenTestPopup;
		private readonly MultiRegisterEvent onOpenTestPopup = new();

		/// <inheritdoc />
		public VisualElement ChildRoot => childrenFoldout;

		/// <inheritdoc />
		public string BlueprintName
		{
			set { selectButton.text = value; }
		}

		/// <inheritdoc />
		public bool IsUnfolded
		{
			get => childrenFoldout.value;
			set
			{
				childrenFoldout.value = value;
				foldingCache.IsUnfolded = value;
			}
		}

		/// <inheritdoc />
		public bool IsSelected
		{
			set
			{
				backgroundHighlightElement.ClearClassList();
				backgroundHighlightElement.AddToClassList(
					value ? "background_highlight_selected" : "background_highlight");

				// This is required in order for the key inputs to work
				// I don't know why though...
				if (isChild)
				{
					Root.Focus();
				}
			}
		}

		/// <inheritdoc />
		public bool IsHovered
		{
			set
			{
				backgroundHighlightElement.ClearClassList();
				backgroundHighlightElement.AddToClassList(
					value ? "background_highlight_hovered" : "background_highlight");
			}
		}

		/// <inheritdoc />
		public bool IsChild
		{
			set
			{
				// this needs to be done in order for the foldout margin to fit its parent
				// otherwise the folding icon will be on the very left and eh content has 2x margin...
				childrenFoldout.style.marginLeft = new StyleLength(value ? 15f : 0f);
				childrenFoldout.contentContainer.style.marginLeft = new StyleLength(value ? 0f : 15f);
				isChild = value;
			}
		}

		/// <inheritdoc />
		public bool Foldable
		{
			set
			{
				childrenFoldout.visible = value;
				foldingButton.SetEnabled(value);
			}
		}

		/// <inheritdoc />
		public bool IsVisible
		{
			set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
		}

		/// <inheritdoc />
		public TestState TestState
		{
			set
			{
				warningButton.EnableInClassList("warning_button_enabled", value == TestState.TestsFailed);
				warningButton.EnableInClassList("warning_button_disabled", value == TestState.NoTests);
				warningButton.EnableInClassList("warning_button_loading", value == TestState.TestsRunning);
				warningButton.EnableInClassList("warning_button_checkmark", value == TestState.TestsSucceed);
			}
		}

		private readonly Button selectButton;
		private readonly Foldout childrenFoldout;
		private readonly Button foldingButton;
		private readonly Button warningButton;
		private readonly VisualElement backgroundHighlightElement;
		private readonly IFoldingCache foldingCache;

		private bool isChild;

		public EntryView(VisualElement root, IFoldingCache foldingCache) : base(root)
		{
			this.foldingCache = foldingCache;

			selectButton = Root.Q<Button>("SelectButton");
			selectButton.clicked += onSelected.Invoke;
			selectButton.RegisterCallback<ContextClickEvent>(OpenContextClicked);

			childrenFoldout = Root.Q<Foldout>("ChildrenFoldout");

			foldingButton = Root.Q<Button>("FoldingButton");
			foldingButton.clicked += ToggleFolding;

			warningButton = Root.Q<Button>("WarningButton");
			warningButton.clicked += onOpenTestPopup.Invoke;

			backgroundHighlightElement = Root.Q<VisualElement>("BackgroundHighlightElement");
			IsUnfolded = foldingCache.IsUnfolded;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			selectButton.clicked -= onSelected.Invoke;
			selectButton.UnregisterCallback<ContextClickEvent>(OpenContextClicked);
			foldingButton.clicked -= ToggleFolding;
			warningButton.clicked -= onOpenTestPopup.Invoke;
		}

		/// <inheritdoc />
		public void OpenTestPopup(
			IEnumerable<IBlueprintTestFailResult> failResults,
			Action<IDefaultPopup> onPopupOpened)
		{
			IntegrityTestPopup.Open(failResults, onPopupOpened);
		}

		private void OpenContextClicked(ContextClickEvent evt)
		{
			openContextMenu.Invoke();
		}

		private void ToggleFolding()
		{
			childrenFoldout.value = !childrenFoldout.value;
			foldingCache.IsUnfolded = childrenFoldout.value;
		}
	}
}
