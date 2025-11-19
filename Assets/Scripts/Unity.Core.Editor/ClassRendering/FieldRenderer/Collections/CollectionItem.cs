using System;
using Core.Events;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.FieldRenderer.Collections
{
	/// <summary>
	/// An item displayed in the <see cref="IndexBasedCollectionRenderer{TItem}"/>.
	/// </summary>
	internal class CollectionItem : IDisposable
	{
		/// <summary>
		/// Will be called when the displayed value changed.
		/// </summary>
		public IEvent<int, object> OnValueChanged => onValueChanged;
		private MultiRegisterEvent<int, object> onValueChanged = new MultiRegisterEvent<int, object>();

		/// <summary>
		/// Will be called when the item should be moved up.
		/// </summary>
		public IEvent<int> OnMoveItemUp => onMoveItemUp;
		private MultiRegisterEvent<int> onMoveItemUp = new MultiRegisterEvent<int>();

		/// <summary>
		/// Will be called when the item should be deleted.
		/// </summary>
		public IEvent<int> OnDeleteItem => onDeleteItem;
		private MultiRegisterEvent<int> onDeleteItem = new MultiRegisterEvent<int>();


		/// <summary>
		/// Will be called when the item should be moved down.
		/// </summary>
		public IEvent<int> OnMoveItemDown => onMoveItemDown;
		private MultiRegisterEvent<int> onMoveItemDown = new MultiRegisterEvent<int>();

		public VisualElement Root { get; }

		public int Index { get; }
		public object Value { get; }
		public bool IsFolded => renderer is IFoldableRenderer { IsFolded: true };
		public bool IsFoldable => renderer is IFoldableRenderer;

		private const int deleteButtonSize = 18;

		private readonly BaseTypeRenderer renderer;

		private readonly Button moveUpButton;
		private readonly Button deleteButton;
		private readonly Button moveDownButton;

		public CollectionItem(int index, object value, BaseTypeRenderer renderer)
		{
			Index = index;
			Value = value;
			this.renderer = renderer;
			this.renderer.VisualElement.style.flexGrow = new StyleFloat(1);
			this.renderer.OnValueChanged.Register(ValueChanged);

			Root = CreateRoot();
			Root.Add(renderer.VisualElement);

			moveDownButton = CreateMoveDownButton();
			Root.Add(moveDownButton);

			deleteButton = CreateDeleteButton();
			Root.Add(deleteButton);

			moveUpButton = CreateMoveUpButton();
			Root.Add(moveUpButton);

            UpdateLabelForClassRenderer();
        }

		/// <inheritdoc />
		public void Dispose()
		{
			renderer.OnValueChanged.Unregister(ValueChanged);

			moveUpButton.clicked -= MoveUp;
			deleteButton.clicked -= DeleteItem;
			moveDownButton.clicked -= MoveDown;

			renderer.Dispose();
		}

		public void SetMoveUpButtonVisible(bool visible)
		{
			moveUpButton.style.display =
				new StyleEnum<DisplayStyle>(visible ? DisplayStyle.Flex : DisplayStyle.None);
		}

		public void SetMoveUpButtonEnabled(bool enabled)
		{
			moveUpButton.SetEnabled(enabled);
		}

		public void SetDeleteButtonVisible(bool visible)
		{
			deleteButton.style.display =
				new StyleEnum<DisplayStyle>(visible ? DisplayStyle.Flex : DisplayStyle.None);
		}

		public void SetMoveDownButtonVisible(bool visible)
		{
			moveDownButton.style.display =
				new StyleEnum<DisplayStyle>(visible ? DisplayStyle.Flex : DisplayStyle.None);
		}

		public void SetMoveDownButtonEnabled(bool enabled)
		{
			moveDownButton.SetEnabled(enabled);
		}

		public void SetFolding(bool folded)
		{
			if (renderer is IFoldableRenderer asFoldable)
			{
				asFoldable.SetFolding(folded);
			}
		}

		private VisualElement CreateRoot()
		{
			return new VisualElement
			{
				style =
				{
					flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row),
					justifyContent = new StyleEnum<Justify>(Justify.SpaceBetween),
					alignItems = new StyleEnum<Align>(Align.FlexStart),
				}
			};
		}

		private Button CreateMoveUpButton()
		{
			return new Button(MoveUp)
			{
				text = ">",
				style =
				{
					minHeight = new StyleLength(deleteButtonSize),
					maxHeight = new StyleLength(deleteButtonSize),
					minWidth = new StyleLength(deleteButtonSize),
					maxWidth = new StyleLength(deleteButtonSize),
					paddingBottom = new StyleLength(1),
					paddingTop = new StyleLength(1),
					rotate = new StyleRotate(new Rotate(90)),
				}
			};
		}

		private Button CreateDeleteButton()
		{
			return new Button(DeleteItem)
			{
				text = "x",
				style =
				{
					minHeight = new StyleLength(deleteButtonSize),
					maxHeight = new StyleLength(deleteButtonSize),
					minWidth = new StyleLength(deleteButtonSize),
					maxWidth = new StyleLength(deleteButtonSize),
					paddingBottom = new StyleLength(1),
					paddingTop = new StyleLength(1)
				}
			};
		}

		private Button CreateMoveDownButton()
		{
			return new Button(MoveDown)
			{
				text = ">",
				style =
				{
					minHeight = new StyleLength(deleteButtonSize),
					maxHeight = new StyleLength(deleteButtonSize),
					minWidth = new StyleLength(deleteButtonSize),
					maxWidth = new StyleLength(deleteButtonSize),
					paddingBottom = new StyleLength(1),
					paddingTop = new StyleLength(1),
					rotate = new StyleRotate(new Rotate(-90)),
				}
			};
		}

		private void ValueChanged(object value)
		{
            UpdateLabelForClassRenderer();
			onValueChanged.Invoke(Index, value);
		}

		private void MoveUp()
		{
			onMoveItemUp.Invoke(Index);
		}

		private void DeleteItem()
		{
			onDeleteItem.Invoke(Index);
		}

		private void MoveDown()
		{
			onMoveItemDown.Invoke(Index);
		}

        private void UpdateLabelForClassRenderer()
        {
            if (renderer is not ClassRenderer asClassRenderer || asClassRenderer.MemberRenderer.Length <= 0)
            {
                return;
            }

            var firstMemberRenderer = asClassRenderer.MemberRenderer[0];
            if (firstMemberRenderer is SimpleFieldRenderer asSimpleFieldRenderer)
            {
                var firstMemberStringValue = asSimpleFieldRenderer.TypeRenderer.ValueAsString;

				if (string.IsNullOrEmpty(firstMemberStringValue))
                {
                    asClassRenderer.Label = $"Element {Index}";
				}
                else
                {
                    asClassRenderer.Label = firstMemberStringValue;
                }
            }
        }
    }
}
