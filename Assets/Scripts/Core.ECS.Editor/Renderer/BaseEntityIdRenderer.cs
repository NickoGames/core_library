using System.Collections.Generic;
using System.Linq;
using Core.ECS.Editor.Models;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using Unity.Core.Editor.Popups;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.ECS.Editor.Renderer
{
	/// <summary>
	/// <see cref="BaseTypeRenderer"/> for the <see cref="EntityId"/>.<br/>
	/// The renderer allows to select one of the existing <see cref="IEntityStateModel"/>s.
	/// </summary>
	/// <remarks>
	/// This base renderer does NOT display the value by default from the constructor.<br/>
	/// In order to support DI, the value has to be displayed by the implementing class right after the dependencies have been injected.
	/// </remarks>
	public abstract class BaseEntityIdRenderer : BaseTypeRenderer<EntityId>
	{
		/// <inheritdoc />
		public sealed override VisualElement VisualElement { get; }

		protected abstract IEnumerable<IEntityStateModel> Entities { get; }

		private readonly ObjectField blueprintObjectField;
		private readonly Button selectButton;

		/// <inheritdoc />
		protected BaseEntityIdRenderer(string label, EntityId value) : base(label, value)
		{
			VisualElement = blueprintObjectField = CreateValueField(label, value);

			selectButton = CreateSelectButton();
			VisualElement.Add(selectButton);
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			selectButton.clicked -= OpenBlueprintSelection;
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			RenderedObject = (EntityId)value;

			blueprintObjectField.value = Entity.Create(
				TryGetEntityName(RenderedObject, out string blueprintName) ? blueprintName : "None");
		}

		private ObjectField CreateValueField(string label, EntityId value)
		{
			var objectField = new ObjectField(label);

			objectField.style.flexGrow = new StyleFloat(1);
			objectField.style.flexShrink = new StyleFloat(1);

			objectField.Children().Last().SetEnabled(false);
			objectField.value = Entity.Create("None");

			return objectField;
		}

		private Button CreateSelectButton()
		{
			var button = new Button();

			button.text = "Select";
			button.style.width = 70;
			button.clicked += OpenBlueprintSelection;

			return button;
		}

		private void OpenBlueprintSelection()
		{
			List<SearchItem> searchItems = new();

			searchItems.Add(
				new SearchItem(
					"None",
					() =>
					{
						RenderedObject = EntityId.Invalid;
						blueprintObjectField.value = Entity.Create("None");
						onValueEdited.Invoke(RenderedObject);
					}));

			foreach (IEntityStateModel entityState in Entities)
			{
				string displayedName = entityState.Name;

				searchItems.Add(
					new SearchItem(
						displayedName,
						() =>
						{
							RenderedObject = entityState.Id;
							blueprintObjectField.value = Entity.Create(displayedName);
							onValueEdited.Invoke(RenderedObject);
						}));
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Entity",
					Width = 200,
					Height = 300,
					MouseAlignment = PopupMouseAlignment.Left,
					Items = searchItems.ToArray()
				});
		}

		private bool TryGetEntityName(EntityId id, out string entityName)
		{
			foreach (IEntityStateModel entityState in Entities)
			{
				if (entityState.Id == id)
				{
					entityName = entityState.Name;
					return true;
				}
			}

			entityName = null;
			return false;
		}

		/// <summary>
		/// This is just a fake class to display in the object field.
		/// </summary>
		private class Entity : ScriptableObject
		{
			public static Entity Create(string name)
			{
				var instance = CreateInstance<Entity>();
				instance.name = name;
				return instance;
			}
		}
	}
}
