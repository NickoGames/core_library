using System.Collections.Generic;
using System.Linq;
using Core.Localization;
using TMPro;
using Unity.Core.Localization;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Text = UnityEngine.UI.Text;

namespace Unity.Core.Editor.Localization
{
	/// <summary>
	/// Select and edit the used localization.
	/// </summary>
	/// <seealso cref="LocalizationSettingsProvider"/>
	[CustomEditor(typeof(TextLocalizer))]
	public class TextLocalizer_Inspector : UnityEditor.Editor
	{
		[MenuItem("GameObject/UI/Text Localizer", false, 0)]
		private static void AddComponent()
		{
			Selection.activeGameObject.AddComponent<TextLocalizer>();
		}

		protected SerializedProperty locaKeyProperty;

		protected TextLocalizer localizerComponent;

		private VisualElement root;
		private VisualTreeAsset visualTree;
		private ToolbarSearchField locaKeySearchField;
		private Toggle enableLocaEditingToggle;
		private VisualElement localizedPreviewRoot;
		private TextField localizedTextField;
		private ScrollView locaKeyScrollView;
		private Button newLocaKeyButton;

		protected void OnEnable()
		{
			root = new VisualElement();
			visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Unity.Core.Editor/Localization/TextLocalizer_Inspector.uxml");

			locaKeyProperty = serializedObject.FindProperty("locaKey");

			localizerComponent = (TextLocalizer) target;

			LocalizationBuilder.OnChange.Register(UpdateGUI);
		}

		private void OnDisable()
		{
			LocalizationBuilder.OnChange.Unregister(UpdateGUI);
		}

		/// <inheritdoc />
		public override VisualElement CreateInspectorGUI()
		{
			root.Clear();
			visualTree.CloneTree(root);

			newLocaKeyButton = root.Q<Button>("NewLocaKeyButton");
			newLocaKeyButton.clicked += OnNewLocaKeyButtonClicked;

			locaKeySearchField = root.Q<ToolbarSearchField>("LocaKeySearchField");
			locaKeySearchField.RegisterValueChangedCallback(OnLocaKeySearchFieldChanged);

			enableLocaEditingToggle = root.Q<Toggle>("EnableLocaEditingToggle");
			enableLocaEditingToggle.RegisterValueChangedCallback(OnEnableLocaEditingToggleChanged);

			localizedPreviewRoot = root.Q<VisualElement>("LocalizationPreviewRoot");

			localizedTextField = root.Q<TextField>("LocalizationPreviewTextField");
			localizedTextField.RegisterValueChangedCallback(OnLocalizationPreviewTextFieldChanged);

			locaKeyScrollView = root.Q<ScrollView>("LocaKeyScrollView");

			UpdateGUI();

			return root;
		}

		private void OnLocalizationPreviewTextFieldChanged(ChangeEvent<string> evt)
		{
			string newText = evt.newValue;

			LocaKey locaKey = string.IsNullOrEmpty(locaKeySearchField.value)? LocaKey.Invalid : new LocaKey(locaKeySearchField.value);

			LocalizationBuilder.UpdateLocalizedText(locaKey, newText);

			UpdateTextComponents();
		}

		private void OnEnableLocaEditingToggleChanged(ChangeEvent<bool> evt)
		{
			localizedTextField.SetEnabled(evt.newValue);
		}

		private void OnLocaKeySearchFieldChanged(ChangeEvent<string> evt)
		{
			locaKeyProperty.stringValue = locaKeySearchField.value;
			EditorUtility.SetDirty(target);
			serializedObject.ApplyModifiedProperties();

			UpdateGUI();
		}

		public void OnNewLocaKeyButtonClicked()
		{
			LocalizationBuilder.AddLocaKey(string.IsNullOrEmpty(locaKeySearchField.value)? LocaKey.Invalid : new LocaKey(locaKeySearchField.value));

			UpdateGUI();
		}

		private void UpdateGUI()
		{
			ILocalizationLanguage language = LocalizationBuilder.DefaultLanguage;

			locaKeyScrollView.contentContainer.Clear();

			locaKeySearchField.value = locaKeyProperty.stringValue;

			string searchValue = locaKeySearchField.value.ToLower();
			List<ILocalizationEntry> filteredEntries =
				language.Entries.Where(entry => entry.Key.ToString().ToLower().Contains(searchValue)).ToList();

			localizedTextField.SetEnabled(enableLocaEditingToggle.value);

			LocaKey locaKey = string.IsNullOrEmpty(locaKeySearchField.value)? LocaKey.Invalid : new LocaKey(locaKeySearchField.value);
			if (filteredEntries.Count == 1 && filteredEntries[0].Key == locaKey)
			{
				// perfect match
				locaKeyScrollView.visible = false;
				localizedPreviewRoot.visible = true;

				localizedTextField.value = filteredEntries[0].Text;

				newLocaKeyButton.SetEnabled(false);
			}
			else
			{
				locaKeyScrollView.visible = true;
				foreach (ILocalizationEntry entry in filteredEntries)
				{
					Button button = new Button(() => OnLocaKeySelected(entry.Key));
					button.text = entry.Key.ToString();

					locaKeyScrollView.contentContainer.Add(button);
				}

				localizedPreviewRoot.visible = false;
				localizedTextField.value = string.Empty;
				localizedTextField.SetEnabled(false);

				newLocaKeyButton.SetEnabled(true);
			}
		}

		private void UpdateTextComponents()
		{
			string newText = localizedTextField.value;

			TMP_Text tmpComponent = localizerComponent.gameObject.GetComponent<TMP_Text>();
			if (tmpComponent != null)
			{
				tmpComponent.text = newText;
			}

			Text textComponent = localizerComponent.gameObject.GetComponent<Text>();
			if (textComponent != null)
			{
				textComponent.text = newText;
			}
		}

		private void OnLocaKeySelected(LocaKey key)
		{
			locaKeyProperty.stringValue = key.ToString();
			EditorUtility.SetDirty(target);
			serializedObject.ApplyModifiedProperties();

			UpdateGUI();
		}

	}
}
