using System;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Hierarchy
{
	/// <inheritdoc cref="IEntryView"/>
	public class EntryView : IEntryView, IDisposable
	{
		/// <inheritdoc />
		public IEvent OnClick => onClick;
		private readonly MultiRegisterEvent onClick = new();

		/// <inheritdoc />
		public string Name
		{
			set { nameLabel.text = value; }
		}

		/// <inheritdoc />
		public bool IsSelected
		{
			set
			{
				backgroundElement.ClearClassList();
				backgroundElement.AddToClassList(value ? "HierarchyEntrySelected" : "HierarchyEntry");
			}
		}

		/// <inheritdoc />
		public bool IsVisible
		{
			set { Root.style.display = new StyleEnum<DisplayStyle>(value ? DisplayStyle.Flex : DisplayStyle.None); }
		}

		/// <inheritdoc />
		public VisualElement Root { get; }

		private readonly Label nameLabel;
		private readonly VisualElement backgroundElement;

		public EntryView(VisualElement root)
		{
			Root = root;

			nameLabel = root.Q<Label>("NameLabel");

			backgroundElement = root.Q<VisualElement>("BackgroundElement");
			backgroundElement.RegisterCallback<ClickEvent>(MouseUp);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			backgroundElement.UnregisterCallback<ClickEvent>(MouseUp);
		}

		private void MouseUp(ClickEvent evt)
		{
			if (evt.button == 0)
			{
				onClick.Invoke();
			}
		}
	}
}
