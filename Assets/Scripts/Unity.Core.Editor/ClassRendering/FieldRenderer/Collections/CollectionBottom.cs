using System;
using Core.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	/// <summary>
	/// Bottom part of the <see cref="IndexBasedCollectionRenderer{TItem}"/> to show the currently range of displayed items.<br/>
	/// It also displays arrows to move forward or backward in the collection.
	/// </summary>
	internal class CollectionBottom : IDisposable
	{
		/// <summary>
		/// Will be called when the displayed list section should go forward.
		/// </summary>
		public IEvent OnGoForward => onGoForward;
		private MultiRegisterEvent onGoForward = new MultiRegisterEvent();

		/// <summary>
		/// Will be called when the displayed list section should go backward.
		/// </summary>
		public IEvent OnGoBackward => onGoBackward;
		private MultiRegisterEvent onGoBackward = new MultiRegisterEvent();

		public VisualElement Root { get; }

		private readonly Button forwardButton;
		private readonly Label sectionLabel;
		private readonly Button backwardButton;

		public CollectionBottom()
		{
			Root = CreateRoot();

			backwardButton = CreateBackwardButton();
			backwardButton.clicked += onGoBackward.Invoke;
			Root.Add(backwardButton);

			sectionLabel = new Label();
			sectionLabel.style.minWidth = new StyleLength(80);
			sectionLabel.style.unityTextAlign = new StyleEnum<TextAnchor>(TextAnchor.MiddleCenter);
			Root.Add(sectionLabel);

			forwardButton = CreateForwardButton();
			forwardButton.clicked += onGoForward.Invoke;
			Root.Add(forwardButton);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			forwardButton.clicked -= onGoForward.Invoke;
			backwardButton.clicked -= onGoBackward.Invoke;
		}

		/// <summary>
		/// Sets the displayed section in the format of (<see cref="startItem"/>-<see cref="lastItem"/>/<see cref="collectionSize"/>).
		/// </summary>
		public void SetSection(int startItem, int lastItem, int collectionSize)
		{
			sectionLabel.text = $"{startItem}-{lastItem}/{collectionSize}";
		}

		/// <summary>
		/// Sets the bottom to be visible or not.
		/// </summary>
		public void SetVisible(bool visible)
		{
			Root.style.display = new StyleEnum<DisplayStyle>(visible ? DisplayStyle.Flex : DisplayStyle.None);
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
					justifyContent = new StyleEnum<Justify>(Justify.FlexEnd),
					paddingTop = new StyleLength(5)
				}
			};
		}

		private Button CreateForwardButton()
		{
			return new Button
			{
				text = ">",
				style =
				{
					maxWidth = new StyleLength(20)
				}
			};
		}

		private Button CreateBackwardButton()
		{
			return new Button
			{
				text = "<",
				style =
				{
					maxWidth = new StyleLength(20)
				}
			};
		}
	}
}
