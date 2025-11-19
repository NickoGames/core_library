using Core.Events;
using UnityEditor;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Popups
{
	/// <inheritdoc cref="IStringInputPopup"/>>
	internal class StringInputPopup : BaseEditorPopup<StringInputPopupConfiguration>, IStringInputPopup
	{
		/// <inheritdoc />
		public IEvent<string> OnConfirm => onConfirm;
		private readonly MultiRegisterEvent<string> onConfirm = new();

		/// <inheritdoc />
		public IEvent OnAbort => onAbort;
		private readonly MultiRegisterEvent onAbort = new();

		private const string popupTemplatePath =
			"Assets/Scripts/Unity.Core.Editor/Popups/UXML/String_Input_Popup.uxml";

		private Label captionLabel;
		private TextField textField;
		private Button confirmButton;
		private Button abortButton;

		/// <inheritdoc />
		protected override void OnGUICreated()
		{
			var popupTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(popupTemplatePath);
			popupTemplate.CloneTree(Root);

			captionLabel = Root.Q<Label>("caption_label");

			textField = Root.Q<TextField>("input_field");

			confirmButton = Root.Q<Button>("confirm_button");
			confirmButton.clicked += Confirm;

			abortButton = Root.Q<Button>("abort_button");
			abortButton.clicked += Abort;

			captionLabel.text = Configuration.Caption;
			textField.SetValueWithoutNotify(Configuration.InitialValue);
		}

		/// <inheritdoc />
		protected override void OnBeforeDestroyed()
		{
			confirmButton.clicked -= Confirm;
			abortButton.clicked -= Abort;
		}

		private void Confirm()
		{
			if (Configuration.InputValidator != null
			    && !Configuration.InputValidator(textField.value))
			{
				return;
			}

			onConfirm.Invoke(textField.value);
			TryClose();
		}

		private void Abort()
		{
			onAbort.Invoke();
			TryClose();
		}
	}
}
