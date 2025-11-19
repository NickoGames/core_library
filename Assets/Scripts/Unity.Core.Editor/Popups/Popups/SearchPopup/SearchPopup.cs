using System;
using System.Collections.Generic;
using Core.Events;
using NUnit.Framework.Constraints;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="ISearchPopup"/>>
	internal class SearchPopup : BaseEditorPopup<SearchPopupConfiguration>, ISearchPopup
	{
		private const string buttonTemplatePath =
			"Assets/Scripts/Unity.Core.Editor/Popups/UXML/Search_Popup_Item.uxml";
		private const string popupTemplatePath =
			"Assets/Scripts/Unity.Core.Editor/Popups/UXML/Search_Popup.uxml";

		private Label captionLabel;
		private ToolbarSearchField itemSearchField;
		private Button returnButton;
		private ScrollView itemScrollView;

		private VisualTreeAsset buttonTemplate;
		private SearchItem[] previousItems;
		private SearchItem[] currentItems;
		private Entry[] entries;

		private List<SearchItem> displayedChildren = new();

		/// <inheritdoc />
		protected override void OnGUICreated()
		{
			var popupTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(popupTemplatePath);
			popupTemplate.CloneTree(Root);
			buttonTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(buttonTemplatePath);

			captionLabel = Root.Q<Label>("CaptionLabel");
			itemSearchField = Root.Q<ToolbarSearchField>("ItemSearchField");
			returnButton = Root.Q<Button>("ReturnButton");
			returnButton.clicked += Return;

			itemScrollView = Root.Q<ScrollView>("ItemScrollView");

			itemSearchField.RegisterValueChangedCallback(SearchValueChanged);
			itemSearchField.Focus();

			captionLabel.text = Configuration.Caption;

			currentItems = Configuration.Items;
			SetItems(Configuration.Items, false);
		}

		/// <inheritdoc />
		protected override void OnBeforeDestroyed()
		{
			ClearItems();
			returnButton.clicked -= Return;
			itemSearchField.UnregisterValueChangedCallback(SearchValueChanged);
		}

		private void SetItems(SearchItem[] items, bool enableReturnButton)
		{
			previousItems = currentItems;
			currentItems = items;

			ClearItems();
			entries = new Entry[items.Length];

			for (int i = 0; i < items.Length; i++)
			{
				TemplateContainer buttonItem = buttonTemplate.CloneTree();
				var entry = new Entry(items[i], buttonItem);
				entry.OnClicked.Register(TryClose);
				entry.OnOpenChildren.Register(OpenChildren);

				entries[i] = entry;
				itemScrollView.Add(entry.Root);
			}

			returnButton.style.display =
				new StyleEnum<DisplayStyle>(enableReturnButton ? DisplayStyle.Flex : DisplayStyle.None);
		}

		private void ClearItems()
		{
			if (entries is null)
			{
				return;
			}

			foreach (Entry entry in entries)
			{
				entry.OnClicked.Unregister(TryClose);
				entry.OnOpenChildren.Unregister(OpenChildren);

				itemScrollView.Remove(entry.Root);
				entry.Dispose();
			}
		}

		private void OpenChildren(SearchItem searchItem)
		{
			returnButton.text = searchItem.Caption;
			displayedChildren.Add(searchItem);
			SetItems(searchItem.ChildItems, true);
		}

		private void Return()
		{
			if (displayedChildren.Count == 1)
			{
				SetItems(Configuration.Items, false);
				displayedChildren.Clear();
				return;
			}

			SearchItem previousItem = displayedChildren[^2];
			returnButton.text = previousItem.Caption;
			SetItems(previousItem.ChildItems, true);
            displayedChildren.RemoveAt(displayedChildren.Count - 1);
		}

		private void SearchValueChanged(ChangeEvent<string> evt)
		{
			foreach (Entry entry in entries)
			{
				if (string.IsNullOrEmpty(evt.newValue))
				{
					entry.Visible = true;
				}

				entry.Visible = entry.Caption.ToUpper().Contains(evt.newValue.ToUpper());
			}
		}

		private class Entry : IDisposable
		{
			public IEvent OnClicked => onClicked;
			private readonly MultiRegisterEvent onClicked = new();

			public IEvent<SearchItem> OnOpenChildren => onOpenChildren;
			private readonly MultiRegisterEvent<SearchItem> onOpenChildren = new();

			public string Caption { get; }

			public VisualElement Root { get; }

			public bool Visible
			{
				set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
			}

			private readonly Button selectButton;
			private readonly Button openChildrenButton;
			private readonly SearchItem item;

			public Entry(SearchItem item, VisualElement root)
			{
				this.item = item;
				Caption = item.Caption;
				Root = root;

				Root.SetEnabled(item.Enabled);

				selectButton = root.Q<Button>("SelectButton");
				selectButton.text = item.Caption;
				selectButton.clicked += Clicked;
				selectButton.SetEnabled(item.ChildItems.Length == 0);

				openChildrenButton = root.Q<Button>("OpenChildrenButton");
				openChildrenButton.style.display = new StyleEnum<DisplayStyle>(
					item.ChildItems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None);
				openChildrenButton.clicked += OpenChildren;
			}

			/// <inheritdoc />
			public void Dispose()
			{
				selectButton.clicked -= Clicked;
				openChildrenButton.clicked -= OpenChildren;
			}

			private void Clicked()
			{
				item.Callback?.Invoke();
				onClicked.Invoke();
			}

			private void OpenChildren()
			{
				onOpenChildren.Invoke(item);
			}
		}
	}
}
