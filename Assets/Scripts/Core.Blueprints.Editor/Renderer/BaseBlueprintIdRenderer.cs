using System;
using System.Collections.Generic;
using System.Linq;
using Core.Blueprints.Editor.Models;
using Core.Blueprints.Inheritance;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using Unity.Core.Editor.Popups;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.Renderer
{
	/// <summary>
	/// <see cref="BaseTypeRenderer"/> for the <see cref="BlueprintId"/>.<br/>
	/// The renderer allows to select one of the existing <see cref="InheritanceBlueprintDefinition"/>s.
	/// </summary>
	/// <remarks>
	/// This base renderer does NOT display the value by default from the constructor.<br/>
	/// In order to support DI, the value has to be displayed by the implementing class right after the dependencies have been injected.
	/// </remarks>
	public abstract class BaseBlueprintIdRenderer : BaseTypeRenderer<BlueprintId>
	{
		/// <inheritdoc />
		public sealed override VisualElement VisualElement { get; }

		/// <inheritdoc />
		public override string ValueAsString =>
			TryGetBlueprintName(RenderedObject, out string blueprintName)
				? blueprintName
				: nameof(BlueprintId.Invalid);

		/// <summary>
		/// Filter to use when searching the available blueprints.
		/// </summary>
		public BlueprintSearchFilter SearchFilter { get; set; } = BlueprintSearchFilter.All;

		private readonly ObjectField blueprintObjectField;
		private readonly Button selectButton;
		private readonly Button createButton;

		/// <inheritdoc />
		protected BaseBlueprintIdRenderer(string label, BlueprintId value) : base(label, value)
		{
			VisualElement = blueprintObjectField = CreateValueField(label, value);

			selectButton = CreateButton("Select", 70, OpenBlueprintSelection);
			createButton = CreateButton("Create", 70, OpenBlueprintCreation);

			VisualElement.Add(selectButton);
			VisualElement.Add(createButton);
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			createButton.clicked -= OpenBlueprintCreation;
			selectButton.clicked -= OpenBlueprintSelection;
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			RenderedObject = (BlueprintId)value;

			blueprintObjectField.value = Blueprint.Create(
				TryGetBlueprintName(RenderedObject, out string blueprintName) ? blueprintName : "None");
		}

		/// <summary>
		/// Returns all available blueprints that can be selected.
		/// </summary>
		/// <param name="searchFilter"><see cref="BlueprintSearchFilter"/></param>
		/// <returns>Filtered blueprints</returns>
		protected abstract IEnumerable<IBlueprintModel> GetAvailableBlueprints(BlueprintSearchFilter searchFilter);

		private ObjectField CreateValueField(string label, BlueprintId value)
		{
			var objectField = new ObjectField(label);

			objectField.style.flexShrink = new StyleFloat(1);
			objectField.style.flexGrow = new StyleFloat(1);

			objectField.Children().Last().SetEnabled(false);
			objectField.value = Blueprint.Create("None");

			return objectField;
		}

		private void OpenBlueprintSelection()
		{
			List<SearchItem> searchItems = new()
			{
				new SearchItem(
					"None",
					() =>
					{
						RenderedObject = BlueprintId.Invalid;
						blueprintObjectField.value = Blueprint.Create("None");
						onValueEdited.Invoke(RenderedObject);
					})
			};

			IEnumerable<IBlueprintModel> availableBlueprints = GetAvailableBlueprints(SearchFilter);
			foreach (IBlueprintModel blueprint in availableBlueprints)
			{
				string displayedName = CreateBlueprintName(blueprint);

				searchItems.Add(
					new SearchItem(
						displayedName,
						() =>
						{
							RenderedObject = blueprint.Id;
							blueprintObjectField.value = Blueprint.Create(displayedName);
							onValueEdited.Invoke(RenderedObject);
						}));
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Select Blueprint",
					Width = 200,
					Height = 300,
					MouseAlignment = PopupMouseAlignment.Left,
					Items = searchItems.ToArray()
				});
		}

		private bool TryGetBlueprintName(BlueprintId id, out string blueprintName)
		{
			IEnumerable<IBlueprintModel> availableBlueprints = GetAvailableBlueprints(SearchFilter);
			foreach (IBlueprintModel blueprint in availableBlueprints)
			{
				if (blueprint.Id == id)
				{
					blueprintName = CreateBlueprintName(blueprint);
					return true;
				}
			}

			blueprintName = null;
			return false;
		}

		private void OpenBlueprintCreation()
		{
			var creationData = new BlueprintCreationData();
			OpenBlueprintTypeSelection(creationData);
		}

		private void OpenBlueprintTypeSelection(BlueprintCreationData creationData)
		{
			var buttonCreateNew = new ContextButton(
				"Normal",
				() =>
				{
					creationData.type = BlueprintType.Full;
					OpenBlueprintParentSelection(creationData);
				});

			var buttonCreateVariant = new ContextButton(
				"Variant",
				() =>
				{
					creationData.type = BlueprintType.Variant;
					OpenBlueprintParentSelection(creationData);
				});

			EditorPopupProvider.CreateContextButtonPopup(
				new ContextButtonPopupConfiguration
				{
					MouseAlignment = PopupMouseAlignment.BottomRight,
					Buttons = new[]
					{
						buttonCreateNew,
						buttonCreateVariant
					},
				});
		}

		private void OpenBlueprintParentSelection(BlueprintCreationData creationData)
		{
			List<SearchItem> searchItems = new();

			if (creationData.type != BlueprintType.Variant)
			{
				var noneItem = new SearchItem(
					"None",
					() =>
					{
						creationData.parent = null;
						OpenBlueprintNameSelection(creationData);
					});

				searchItems.Add(noneItem);
			}

			IEnumerable<IBlueprintModel> availableBlueprints =
				GetAvailableBlueprints(BlueprintSearchFilter.FullChildren);

			foreach (IBlueprintModel blueprint in availableBlueprints)
			{
				string displayedName = CreateBlueprintName(blueprint);

				searchItems.Add(
					new SearchItem(
						displayedName,
						() =>
						{
							creationData.parent = blueprint;
							OpenBlueprintNameSelection(creationData);
						}));
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					Caption = "Parent",
					Width = 300,
					Height = 200,
					MouseAlignment = PopupMouseAlignment.BottomRight,
					Items = searchItems.ToArray()
				});
		}

		private void OpenBlueprintNameSelection(BlueprintCreationData creationData)
		{
			EditorPopupProvider.CreateStringInputPopup(
				new StringInputPopupConfiguration
				{
					Caption = "Name",
					InputValidator = inputString => ValidateBlueprintName(creationData, inputString),
					Width = 300,
					Height = 75,
					MouseAlignment = PopupMouseAlignment.BottomRight
				},
				stringInputPopup =>
				{
					stringInputPopup.OnConfirm.Register(
						name =>
						{
							creationData.name = name;
							CreateNewBlueprint(creationData);
						});
				});
		}

		protected abstract void CreateNewBlueprint(BlueprintCreationData blueprintCreationData);

		private bool ValidateBlueprintName(BlueprintCreationData creationData, string name)
		{
			IEnumerable<IBlueprintModel> allBlueprints = GetAvailableBlueprints(BlueprintSearchFilter.All);

			if (creationData.type == BlueprintType.Full)
			{
				foreach (IBlueprintModel blueprint in allBlueprints)
				{
					if (blueprint.Name == name)
					{
						return false;
					}
				}

				return true;
			}

			foreach (IBlueprintModel blueprint in allBlueprints)
			{
				if (blueprint.Id != creationData.parent.Id)
				{
					continue;
				}

				var newVariantId = new VariantId(name);
				return !blueprint.HasVariantWithId(newVariantId);
			}

			return false;
		}

		private static string CreateBlueprintName(IBlueprintModel blueprintModel)
		{
			return blueprintModel.VariantId == VariantId.Invalid
				       ? blueprintModel.Name
				       : $"{blueprintModel.Name} [{blueprintModel.VariantId.StringValue}]";
		}

		private static Button CreateButton(string label, float width, Action clicked)
		{
			var button = new Button();

			button.text = label;
			button.style.width = width;
			button.clicked += clicked;

			return button;
		}

		/// <summary>
		/// This is just a fake class to display in the object field.
		/// </summary>
		private class Blueprint : ScriptableObject
		{
			public static Blueprint Create(string name)
			{
				var instance = CreateInstance<Blueprint>();
				instance.name = name;
				return instance;
			}
		}

		/// <summary>
		/// Data package used to carry information during blueprint creation process.
		/// </summary>
		protected struct BlueprintCreationData
		{
			public BlueprintType type;
			public IBlueprintModel parent;
			public string name;
		}

		/// <summary>
		/// Defines type of blueprint that should be created.
		/// </summary>
		protected enum BlueprintType
		{
			Full = 1,
			Variant = 2,
		}
	}
}
