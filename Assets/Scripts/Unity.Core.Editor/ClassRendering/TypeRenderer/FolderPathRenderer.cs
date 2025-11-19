using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	/// <summary>
	/// <see cref="BaseTypeRenderer"/> for the <see cref="FolderPath"/>.<br/>
	/// The folder can be selected using <see cref="EditorUtility.OpenFolderPanel"/>.
	/// </summary>
	public class FolderPathRenderer : BaseTypeRenderer<FolderPath>
	{
		/// <inheritdoc />
		public sealed override VisualElement VisualElement { get; }

		/// <inheritdoc />
		public override string ValueAsString => RenderedObject.TryGetPath(out string path) ? path : string.Empty;

		private readonly TextField valueField;
		private readonly Button selectButton;

		/// <inheritdoc />
		public FolderPathRenderer(string label, FolderPath value) : base(label, value)
		{
			VisualElement = new VisualElement();
			VisualElement.style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);

			valueField = CreateValueField(label, value);
			selectButton = CreateSelectButton();

			VisualElement.Add(valueField);
			VisualElement.Add(selectButton);
		}

		private TextField CreateValueField(string label, FolderPath value)
		{
			var textField = new TextField(label);

			textField.style.flexGrow = new StyleFloat(1);
			textField.style.flexShrink = new StyleFloat(1);

			textField.Children().Last().SetEnabled(false);
			textField.value = value.IsValid ? value.GetPath() : "none";

			return textField;
		}

		private Button CreateSelectButton()
		{
			var button = new Button();

			button.text = "Select";
			button.style.width = 70;
			button.clicked += OpenPathSelection;

			return button;
		}

		private void OpenPathSelection()
		{
			string currentFolder = Path.Combine(Application.dataPath, valueField.text);
			currentFolder = currentFolder.Replace(@"\", "/");

			string newPath = EditorUtility.OpenFolderPanel("Select folder", currentFolder, null);

			if (!ValidatePath(newPath, out string validatedPath))
			{
				EditorUtility.DisplayDialog(
					"Invalid path",
					"The selected path is invalid. \nCheck the selected path type.",
					"Ok");
				return;
			}

			OverrideValue(new FolderPath(validatedPath));
			onValueEdited.Invoke(RenderedObject);
		}

		private bool ValidatePath(string path, out string validatedPath)
		{
			if (!Directory.Exists(path))
			{
				validatedPath = string.Empty;
				return false;
			}

			var valueUri = new Uri(path);
			var assetsUri = new Uri(Application.dataPath);

			validatedPath = assetsUri.MakeRelativeUri(valueUri).ToString();
			return true;
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			RenderedObject = (FolderPath)value;
			valueField.value = RenderedObject.TryGetPath(out string path) ? path : "none";
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			selectButton.clicked -= OpenPathSelection;
		}
	}
}
