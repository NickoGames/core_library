using System;
using System.Collections.Generic;
using Core.Blueprints.Editor.TestPopup.FailResultEntry.FixEntry;
using Core.Blueprints.Editor.TestPopup.Models;
using Unity.Core.Editor.Windows;
using UnityEditor;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.TestPopup.FailResultEntry
{
	/// <inheritdoc cref="IFailResultEntryView"/>>
	public class FailResultEntryView : BaseView, IFailResultEntryView, IDisposable
	{
		/// <inheritdoc />
		public string TestName
		{
			get => testNameLabel.text;
			set { testNameLabel.text = $"Test: {value}"; }
		}

		/// <inheritdoc />
		public string Message
		{
			get => mainFoldout.text;
			set { mainFoldout.text = value; }
		}

		/// <inheritdoc />
		public string Details
		{
			get => detailsLabel.text;
			set { detailsLabel.text = value; }
		}

		/// <inheritdoc />
		public string FixHeaderCaption
		{
			set => fixesHeaderLabel.text = value;
		}

		/// <inheritdoc />
		public bool FixSelectionVisible
		{
			set
			{
				fixEntryScrollView.style.display =
					new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None);
			}
		}

		private readonly Foldout mainFoldout;
		private readonly Label testNameLabel;
		private readonly Label detailsLabel;
		private readonly Label fixesHeaderLabel;
		private readonly ScrollView fixEntryScrollView;

		private readonly VisualTreeAsset fixEntryTemplate;
		private readonly Dictionary<IFixMethodModel, FixEntryView> entryViewsByModel = new();

		/// <inheritdoc />
		public FailResultEntryView(VisualElement root) : base(root)
		{
			testNameLabel = Root.Q<Label>("TestNameLabel");
			detailsLabel = Root.Q<Label>("DetailsLabel");
			fixesHeaderLabel = Root.Q<Label>("FixesHeaderLabel");
			mainFoldout = Root.Q<Foldout>("MainFoldout");

			fixEntryScrollView = Root.Q<ScrollView>("FixEntryScrollView");

			fixEntryTemplate = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
				"Assets/Scripts/Core.Blueprints.Editor/UXML/IntegrityTestPopup/FixEntry.uxml");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			foreach (FixEntryView entryView in entryViewsByModel.Values)
			{
				entryView.Dispose();
			}
		}

		/// <inheritdoc />
		public IFixEntryView CreateFixEntryView(IFixMethodModel model)
		{
			TemplateContainer template = fixEntryTemplate.CloneTree();
			var entryView = new FixEntryView(template);

			fixEntryScrollView.Add(entryView.Root);
			entryViewsByModel.Add(model, entryView);

			return entryView;
		}

		/// <inheritdoc />
		public void DestroyFixEntryView(IFixMethodModel model)
		{
			fixEntryScrollView.Remove(entryViewsByModel[model].Root);

			entryViewsByModel[model].Dispose();
			entryViewsByModel.Remove(model);
		}
	}
}
