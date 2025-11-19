using System;
using System.Collections.Generic;
using Core.Events;
using Unity.Core.Editor.Popups;
using Unity.Core.Editor.Windows;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.ResolveMenu.Components
{
	/// <inheritdoc cref="IResolveOptionsView{TMethod,TResolveValue}"/>>
	public class ResolveOptionsView<TMethod, TResolveType>
		: BaseView, IResolveOptionsView<TMethod, TResolveType>, IDisposable
		where TMethod : Enum
	{
		/// <inheritdoc />
		public IEvent<TMethod> OnResolveMethodChanged => onResolveMethodChanged;
		private readonly MultiRegisterEvent<TMethod> onResolveMethodChanged = new();

		/// <inheritdoc />
		public IEvent<TResolveType> OnSelectedResolveValueChanged => onResolveTargetChanged;
		private readonly MultiRegisterEvent<TResolveType> onResolveTargetChanged = new();

		/// <inheritdoc />
		public TMethod SelectedResolveMethod
		{
			get => selectedResolveMethod;
			set
			{
				selectedResolveMethod = value;
				onResolveMethodChanged.Invoke(value);
			}
		}
		private TMethod selectedResolveMethod;

		/// <inheritdoc />
		public TResolveType[] ResolveValues { get; set; }

		/// <inheritdoc />
		public TResolveType SelectedResolveValue
		{
			get => selectedResolveValue;
			set
			{
				selectedResolveValue = value;
				onResolveTargetChanged.Invoke(value);
			}
		}
		private TResolveType selectedResolveValue;

		/// <inheritdoc />
		public bool CanSelectValue
		{
			set { openSelectionButton.SetEnabled(value); }
		}

		private readonly EnumField methodEnumField;
		private readonly TextField valueTextField;
		private readonly Button openSelectionButton;

		private readonly Func<TResolveType, string> nameSelectionFunc;

		/// <inheritdoc />
		public ResolveOptionsView(
			VisualElement root,
			TMethod initValue,
			Func<TResolveType, string> nameSelectionFunc) : base(root)
		{
			this.nameSelectionFunc = nameSelectionFunc;

			methodEnumField = Root.Q<EnumField>("MethodEnumField");
			methodEnumField.Init(initValue);
			methodEnumField.RegisterValueChangedCallback(ResolveMethodChanged);

			valueTextField = Root.Q<TextField>("ValueTextField");

			openSelectionButton = Root.Q<Button>("OpenSelectionButton");
			openSelectionButton.clicked += OpenSelection;
		}

		/// <inheritdoc />
		public void Dispose()
		{
			methodEnumField.UnregisterValueChangedCallback(ResolveMethodChanged);
			openSelectionButton.clicked -= OpenSelection;
		}

		/// <inheritdoc />
		public void OverrideSelectedResolveMethod(TMethod method)
		{
			selectedResolveMethod = method;
			methodEnumField.SetValueWithoutNotify(method);
		}

		/// <inheritdoc />
		public void OverrideSelectedResolveValue(TResolveType resolveValue)
		{
			selectedResolveValue = resolveValue;
			valueTextField.SetValueWithoutNotify(nameSelectionFunc(resolveValue));
		}

		private void ResolveMethodChanged(ChangeEvent<Enum> evt)
		{
			SelectedResolveMethod = (TMethod)evt.newValue;
		}

		private void OpenSelection()
		{
			var searchItems = new List<SearchItem>();
			foreach (TResolveType resolveValue in ResolveValues)
			{
				searchItems.Add(
					new SearchItem(
						nameSelectionFunc(resolveValue),
						() =>
						{
							SelectedResolveValue = resolveValue;
							valueTextField.value = nameSelectionFunc(resolveValue);
						}));
			}

			EditorPopupProvider.CreateSearchPopup(
				new SearchPopupConfiguration
				{
					MouseAlignment = PopupMouseAlignment.BottomLeft,
					Items = searchItems.ToArray(),
				});
		}
	}
}
