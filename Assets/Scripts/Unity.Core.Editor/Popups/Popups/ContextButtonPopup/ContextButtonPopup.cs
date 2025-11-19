using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IContextButtonPopup"/>
	internal class ContextButtonPopup : BaseEditorPopup<ContextButtonPopupConfiguration>, IContextButtonPopup
	{
		private Button[] uiButtons;
		private ContextButton[] contextButtons;

		private readonly Dictionary<Button, ContextButton> contextButtonsByUiButtons =
			new Dictionary<Button, ContextButton>();
		private readonly Dictionary<Button, Action<PointerEnterEvent>> foldoutActionsByUiButtons =
			new Dictionary<Button, Action<PointerEnterEvent>>();

		private ScrollView buttonList;
		private bool isInChildPopup;
		private IContextButtonPopup currentChildPopup;

		/// <inheritdoc />
		protected override void OnFocusLost()
		{
			if (!isInChildPopup)
			{
				base.OnFocusLost();
			}
		}

		/// <inheritdoc />
		protected override void OnGUICreated()
		{
			var popupTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Unity.Core.Editor/Popups/UXML/Context_Button_Popup.uxml");
			popupTemplate.CloneTree(Root);

			buttonList = Root.Q<ScrollView>("button_root");

			SetButtons(Configuration.Buttons);
		}

		/// <inheritdoc />
		public override void TryClose()
		{
			currentChildPopup?.TryClose();
			base.TryClose();
		}

		/// <inheritdoc />
		protected override void OnBeforeDestroyed()
		{
			foreach (Button button in uiButtons)
			{
				if (foldoutActionsByUiButtons.TryGetValue(button, out Action<PointerEnterEvent> foldoutAction))
				{
					button.UnregisterCallback<PointerEnterEvent>(foldoutAction.Invoke);
				}
				else
				{
					button.clicked -= contextButtonsByUiButtons[button].Callback;
					button.clicked -= Close;
					button.UnregisterCallback<PointerEnterEvent>(HandleNormalButtonPointerEnter);
				}
			}
		}

		public void SetButtons(ContextButton[] buttons)
		{
			uiButtons = new Button[buttons.Length];
			contextButtons = buttons;

			var buttonTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Unity.Core.Editor/Popups/UXML/Context_Button_Popup_Item.uxml");

			for (int i = 0; i < buttons.Length; i++)
			{
				TemplateContainer buttonItem = buttonTemplate.CloneTree();
				var button = buttonItem.Q<Button>("button");
				button.SetEnabled(buttons[i].Enabled);

				button.text = buttons[i].Caption;
				var foldoutIcon = button.Q<VisualElement>("foldout_icon");

				if (buttons[i].Enabled && buttons[i].ChildButtons != null && buttons[i].ChildButtons.Length > 0)
				{
					int index = i;
					Action<PointerEnterEvent> foldoutAction =
						pointerEnterEvent => { HandleButtonPointerEnter(index); };

					foldoutActionsByUiButtons.Add(button, foldoutAction);
					button.RegisterCallback<PointerEnterEvent>(foldoutAction.Invoke);
					foldoutIcon.visible = true;
				}
				else
				{
					button.clicked += buttons[i].Callback;
					button.clicked += Close;
					button.RegisterCallback<PointerEnterEvent>(HandleNormalButtonPointerEnter);
					foldoutIcon.visible = false;
				}

				uiButtons[i] = button;
				contextButtonsByUiButtons.Add(button, buttons[i]);
				buttonList.Add(buttonItem);
			}
		}

		private void HandleButtonPointerEnter(int index)
		{
			if (currentChildPopup != null)
			{
				currentChildPopup.OnClosed.Unregister(Close);
				currentChildPopup.TryClose();

				isInChildPopup = false;
				currentChildPopup = null;
				return;
			}

			isInChildPopup = true;
			Vector2 popupPosition = GUIUtility.GUIToScreenPoint(uiButtons[index].worldBound.max);
			popupPosition.y -= 22f;

			EditorPopupProvider
				.CreateContextButtonPopup(
					new ContextButtonPopupConfiguration
					{
						Position = popupPosition,
						Width = 300,
						Buttons = contextButtons[index].ChildButtons
					},
					popup =>
					{
						currentChildPopup = popup;
						popup.OnClosed.Register(Close);
					});
		}

		private void HandleNormalButtonPointerEnter(PointerEnterEvent evt)
		{
			if (currentChildPopup != null)
			{
				currentChildPopup.OnClosed.Unregister(Close);
				currentChildPopup.TryClose();

				isInChildPopup = false;
				currentChildPopup = null;
			}
		}
	}
}
