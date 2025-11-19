using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using Core.Localization;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using Unity.Core.Editor.Localization;
using Unity.Core.Editor.Popups;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Localization.Renderer
{
	public class LocaKeyRenderer : BaseTypeRenderer<LocaKey>
	{
		/// <inheritdoc />
		public sealed override VisualElement VisualElement { get; }

		/// <inheritdoc />
		public override string ValueAsString => RenderedObject.StringValue;

		private readonly ObjectField keyObjectField;
		private readonly TextField localizationTextField;
		private readonly Button selectButton;
		private readonly Button createButton;

		/// <inheritdoc />
		public LocaKeyRenderer(string label, LocaKey value) : base(label, value)
		{
			VisualElement = keyObjectField = CreateValueField(label, value);

			localizationTextField = CreateLocalizationTextField();
			VisualElement.Add(localizationTextField);

			selectButton = CreateSelectButton();
			VisualElement.Add(selectButton);

			createButton = CreateCreateButton();
			VisualElement.Add(createButton);

			UpdateLocalizationInput();
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			localizationTextField.UnregisterValueChangedCallback(UpdateLocalizationString);
			selectButton.clicked -= OpenLocaKeySelection;
			createButton.clicked -= CreateLocaKey;
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			RenderedObject = (LocaKey)value;
			keyObjectField.value =
				LocalizationKey.Create(RenderedObject == LocaKey.Invalid ? "None" : RenderedObject.StringValue);
			UpdateLocalizationInput();
		}

		private ObjectField CreateValueField(string label, LocaKey value)
		{
			var objectField = new ObjectField(label);

			objectField.style.flexGrow = new StyleFloat(1);
			objectField.style.flexShrink = new StyleFloat(1);

			objectField.Children().Last().SetEnabled(false);
			objectField.value = LocalizationKey.Create(value == LocaKey.Invalid ? "None" : value.StringValue);

			return objectField;
		}

		private TextField CreateLocalizationTextField()
		{
			var inputField = new TextField();

			//inputField.style.width = new StyleLength(200);
			inputField.style.minWidth = new StyleLength(100);
			inputField.style.flexGrow = new StyleFloat(1);
			inputField.RegisterValueChangedCallback(UpdateLocalizationString);

			return inputField;
		}

		private void UpdateLocalizationString(ChangeEvent<string> evt)
		{
			if (RenderedObject != LocaKey.Invalid)
			{
				LocalizationBuilder.UpdateLocalizedText(RenderedObject, evt.newValue);
			}
		}

		private Button CreateSelectButton()
		{
			var button = new Button();

			button.text = "Select";
			button.style.width = 70;
			button.clicked += OpenLocaKeySelection;

			return button;
		}

		private Button CreateCreateButton()
		{
			var button = new Button();

			button.text = "Create";
			button.style.width = 70;
			button.clicked += CreateLocaKey;

			return button;
		}

		private void OpenLocaKeySelection()
		{
			List<SearchItem> searchItems = new();

			searchItems.Add(
				new SearchItem(
					"None",
					true,
					() =>
					{
						RenderedObject = LocaKey.Invalid;
						keyObjectField.value = LocalizationKey.Create("None");

						UpdateLocalizationInput();
						onValueEdited.Invoke(RenderedObject);
					}));

			foreach (ILocalizationEntry locaEntry in LocalizationBuilder.DefaultLanguage.Entries)
			{
				searchItems.Add(
					new SearchItem(
						locaEntry.Key.StringValue,
						() =>
						{
							RenderedObject = locaEntry.Key;
							keyObjectField.value = LocalizationKey.Create(
								locaEntry.Key == LocaKey.Invalid ? "None" : locaEntry.Key.StringValue);

							UpdateLocalizationInput();
							onValueEdited.Invoke(RenderedObject);
						}));
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select LocaKey",
					Width = 200,
					Height = 300,
					MouseAlignment = PopupMouseAlignment.Left,
					Items = searchItems.ToArray()
				},
				popup => { });
		}

		private void CreateLocaKey()
		{
			EditorPopupProvider.CreateStringInputPopup(
				new StringInputPopupConfiguration
				{
					Caption = "Enter LocaKey",
					MouseAlignment = PopupMouseAlignment.Left
				},
				popup =>
				{
					popup.OnConfirm.Register(
						value =>
						{
							if (string.IsNullOrEmpty(value))
							{
								return;
							}

							var neyKew = new LocaKey(value);
							LocalizationBuilder.AddLocaKey(neyKew);

							RenderedObject = neyKew;
							keyObjectField.value = LocalizationKey.Create(
								neyKew == LocaKey.Invalid ? "None" : neyKew.StringValue);

							UpdateLocalizationInput();
							onValueEdited.Invoke(RenderedObject);
						});
				});
		}

		private void UpdateLocalizationInput()
		{
			foreach (ILocalizationEntry defaultLanguageEntry in LocalizationBuilder.DefaultLanguage.Entries)
			{
				if (defaultLanguageEntry.Key == RenderedObject)
				{
					localizationTextField.SetValueWithoutNotify(defaultLanguageEntry.Text);
					break;
				}
			}
			localizationTextField.style.display = new StyleEnum<DisplayStyle>(
				RenderedObject == LocaKey.Invalid ? DisplayStyle.None : DisplayStyle.Flex);
		}

		/// <summary>
		/// This is just a fake class to display in the object field.
		/// </summary>
		private class LocalizationKey : ScriptableObject
		{
			public static LocalizationKey Create(string name)
			{
				var instance = CreateInstance<LocalizationKey>();
				instance.name = name;
				return instance;
			}
		}
	}
}
