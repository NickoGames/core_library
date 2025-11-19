using Core.ECS.Editor.Hierarchy;
using Core.ECS.Editor.Inspector;
using Core.Events;
using UnityEngine.UIElements;

namespace Core.ECS.Editor
{
	/// <inheritdoc />
	public class EcsEditorView : IEcsEditorView
	{
		/// <inheritdoc />
		public IEvent OnOpenStateSelection => onOpenStateSelection;
		private readonly MultiRegisterEvent onOpenStateSelection = new();

		/// <inheritdoc />
		public IEvent<string> OnStateNameChanged => onStateNameChanged;
		private readonly MultiRegisterEvent<string> onStateNameChanged = new();

		/// <inheritdoc />
		public IEvent OnCreateState => onCreateState;
		private readonly MultiRegisterEvent onCreateState = new();

		/// <inheritdoc />
		public IEvent OnDeleteState => onDeleteState;
		private readonly MultiRegisterEvent onDeleteState = new();

		/// <inheritdoc />
		public IEvent OnReload => onReload;
		private readonly MultiRegisterEvent onReload = new();

		/// <inheritdoc />
		public IEvent<bool> OnShowHiddenFieldsChanged => onShowHiddenFieldsChanged;
		private readonly MultiRegisterEvent<bool> onShowHiddenFieldsChanged = new();

		/// <inheritdoc />
		public string SelectedEcsStateName
		{
			set { selectStateTextField.SetValueWithoutNotify(value); }
		}

		/// <inheritdoc />
		public bool SetNameInputEnabled
		{
			set { selectStateTextField.SetEnabled(value); }
		}

		/// <inheritdoc />
		public bool SetCreateButtonEnabled
		{
			set { createStateButton.SetEnabled(value); }
		}

		/// <inheritdoc />
		public bool SetDeleteButtonEnabled
		{
			set { deleteStateButton.SetEnabled(value); }
		}

		/// <inheritdoc />
		public VisualElement Root { get; }

		/// <inheritdoc />
		public IHierarchyView HierarchyView => hierarchyView;
		private HierarchyView hierarchyView;

		/// <inheritdoc />
		public IInspectorView InspectorView => inspectorView;

		private InspectorView inspectorView;

		private readonly TextField selectStateTextField;

		private readonly Button openStateSelectionButton;
		private readonly Button createStateButton;
		private readonly Button deleteStateButton;
		private readonly Button reloadButton;

		private readonly Toggle showHiddenFieldsToggle;

		private readonly VisualElement toolbarExtensionElement;

		public EcsEditorView(VisualElement root)
		{
			this.Root = root;

			hierarchyView = CreateHierarchyView();
			inspectorView = CreateInspectorView();

			selectStateTextField = root.Q<TextField>("SelectedStateTextField");
			selectStateTextField.RegisterCallback<FocusOutEvent>(StateNameChanged);

			openStateSelectionButton = root.Q<Button>("OpenStateSelectionButton");
			openStateSelectionButton.clicked += onOpenStateSelection.Invoke;

			createStateButton = root.Q<Button>("CreateStateButton");
			createStateButton.clicked += onCreateState.Invoke;

			deleteStateButton = root.Q<Button>("DeleteStateButton");
			deleteStateButton.clicked += onDeleteState.Invoke;

			reloadButton = root.Q<Button>("ReloadButton");
			reloadButton.clicked += onReload.Invoke;

			showHiddenFieldsToggle = root.Q<Toggle>("ShowHiddenFields");
			showHiddenFieldsToggle.RegisterValueChangedCallback(ShowHiddenFieldsValueChanged);

			toolbarExtensionElement = root.Q<VisualElement>("ToolbarExtensionElement");
		}

		/// <inheritdoc />
		public void Dispose()
		{
			selectStateTextField.UnregisterCallback<FocusOutEvent>(StateNameChanged);
			openStateSelectionButton.clicked -= onOpenStateSelection.Invoke;
			createStateButton.clicked -= onCreateState.Invoke;
			deleteStateButton.clicked -= onDeleteState.Invoke;
			reloadButton.clicked -= onReload.Invoke;
			showHiddenFieldsToggle.UnregisterValueChangedCallback(ShowHiddenFieldsValueChanged);

			hierarchyView.Dispose();
			inspectorView.Dispose();
		}

		/// <inheritdoc />
		public void AddHeaderElement(VisualElement element)
		{
			toolbarExtensionElement.Add(element);
		}

		/// <inheritdoc />
		public void RemoveHeaderElement(VisualElement element)
		{
			toolbarExtensionElement.Remove(element);
		}

		private HierarchyView CreateHierarchyView()
		{
			var inspectorRoot = Root.Q<VisualElement>("HierarchyPanel");
			return new HierarchyView(inspectorRoot);
		}

		public InspectorView CreateInspectorView()
		{
			var inspectorRoot = Root.Q<VisualElement>("InspectorPanel");
			return new InspectorView(inspectorRoot);
		}

		private void StateNameChanged(FocusOutEvent evt)
		{
			onStateNameChanged.Invoke(selectStateTextField.value);
		}

		private void ShowHiddenFieldsValueChanged(ChangeEvent<bool> evt)
		{
			onShowHiddenFieldsChanged.Invoke(evt.newValue);
		}
	}
}
