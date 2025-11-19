using System;
using System.Reflection;
using Core.Blueprints.Editor.Serialization;
using Unity.Core.Editor.Windows;
using UnityEngine.UIElements;

namespace Core.Blueprints.Editor.ResolveMenu.Components.Field
{
	/// <inheritdoc cref="IInvalidFieldView"/>>
	public class InvalidFieldView : BaseView, IInvalidFieldView, IDisposable
	{
		/// <inheritdoc />
		public string Name
		{
			set => fieldNameLabel.text = value;
		}

		/// <inheritdoc />
		public IResolveOptionsView<FieldResolvingMethod, FieldInfo> ResolveOptionsView => resolveOptionsView;
		private readonly ResolveOptionsView<FieldResolvingMethod, FieldInfo> resolveOptionsView;

		private readonly Label fieldNameLabel;

		/// <inheritdoc />
		public InvalidFieldView(VisualElement root) : base(root)
		{
			fieldNameLabel = Root.Q<Label>("FieldNameLabel");

			resolveOptionsView =
				new ResolveOptionsView<FieldResolvingMethod, FieldInfo>(
					Root.Q<VisualElement>("ResolveOptions"),
					FieldResolvingMethod.ChangeField,
					info => info != null ? info.Name : string.Empty);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			resolveOptionsView.Dispose();
		}
	}
}
