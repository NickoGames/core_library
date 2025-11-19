using System.Reflection;
using Core.Disposing;
using Core.Events;
using Unity.Core.Editor.ClassRendering.FieldRenderer;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.ClassRendering.TypeRenderer
{
	/// <summary>
	/// Takes care of rendering a field with a class type.
	/// </summary>
	public class ClassRenderer : BaseTypeRenderer, IFoldableRenderer
	{
		/// <inheritdoc />
		public IEvent<bool> OnFoldingCached => onFoldingChanged;
		private readonly MultiRegisterEvent<bool> onFoldingChanged = new();

		/// <inheritdoc />
		public override VisualElement VisualElement => foldout;
		private readonly Foldout foldout;

		/// <inheritdoc />
		public override string ValueAsString => TargetObject.ToString();

		/// <inheritdoc />
		public bool IsFolded => !foldout.value;

		public object TargetObject { get; private set; }

		/// <summary>
		/// Sets the label of the foldout.
		/// </summary>
		public string Label
		{
			set => foldout.text = value;
		}

		/// <summary>
		/// The renderer of the member of the class.
		/// </summary>
		public BaseFieldRenderer[] MemberRenderer => memberRenderer.ToArray();

		private readonly RendererProvider rendererProvider;
		private readonly DisposableList<BaseFieldRenderer> memberRenderer;

		public ClassRenderer(string label, object targetObject, RendererProvider rendererProvider)
		{
			TargetObject = targetObject;
			this.rendererProvider = rendererProvider;

			memberRenderer = new DisposableList<BaseFieldRenderer>();
			foldout = new Foldout
			{
				text = label,
			};
			foldout.SetValueWithoutNotify(false);
			foldout.RegisterValueChangedCallback(FoldingChanged);

			CreateFields();
		}

		/// <inheritdoc />
		public override void Dispose()
		{
			foldout.UnregisterValueChangedCallback(FoldingChanged);
			memberRenderer.Dispose();
		}

		/// <inheritdoc />
		public override void OverrideValue(object value)
		{
			TargetObject = value;

			foreach (BaseFieldRenderer renderer in memberRenderer)
			{
				renderer.Dispose();
			}
			memberRenderer.Clear();
			foldout.Clear();

			CreateFields();
		}

		/// <inheritdoc />
		public void SetFolding(bool unfolded)
		{
			foldout.value = !unfolded;
		}

		private void CreateFields()
		{
			FieldInfo[] fields = TargetObject.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

			foreach (FieldInfo field in fields)
			{
				if (rendererProvider.TryCreateFieldRenderer(field, TargetObject, out BaseFieldRenderer fieldRenderer))
				{
					foldout.Add(fieldRenderer.FieldElement);
					memberRenderer.Add(fieldRenderer);

					fieldRenderer.OnFieldEdited.Register(ValueEdited);
				}
				else
				{
					foldout.Add(new Label($"Type {field.FieldType.Name} of field {field.Name} is not supported."));
				}
			}
		}

		private void ValueEdited()
		{
			onValueEdited.Invoke(TargetObject);
		}

		private void FoldingChanged(ChangeEvent<bool> evt)
		{
			onFoldingChanged.Invoke(evt.newValue);
		}
	}
}
