using System.Reflection;
using Core.Events;
using Unity.Core.Editor.ClassRendering;
using Unity.Core.Editor.ClassRendering.FieldRenderer;
using UnityEngine.UIElements;

namespace Unity.Core.Editor.Test.TypeRenderer
{
	/// <summary>
	/// Takes care of displaying an object with all its public fields.
	/// </summary>
	public class ObjectRenderer
	{
		public object RenderedObject { get; }
		private readonly RendererProvider rendererProvider;
		public readonly GroupBox container;

		/// <summary>
		/// Will be called when a new <see cref="IFieldRenderer"/> for a field was created.
		/// </summary>
		public IMultiRegisterEvent<IFieldRenderer> OnFieldRendererCreated => onFieldRendererCreated;
		private readonly MultiRegisterEvent<IFieldRenderer> onFieldRendererCreated;

		public ObjectRenderer(object objectToRender, RendererProvider rendererProvider)
		{
			this.RenderedObject = objectToRender;
			this.rendererProvider = rendererProvider;
			onFieldRendererCreated = new MultiRegisterEvent<IFieldRenderer>();
			container = new GroupBox();
		}

		/// <summary>
		/// Renders the provided object.
		/// </summary>
		public void RenderObject()
		{
			container.Clear();
			container.Add(new Label($"{RenderedObject}"));

			CreateFields();
		}

		private void CreateFields()
		{
			FieldInfo[] fields = RenderedObject.GetType().GetFields();
			foreach (FieldInfo field in fields)
			{
				if (rendererProvider.TryCreateFieldRenderer(
					field,
					RenderedObject,
					out BaseFieldRenderer fieldRenderer))
				{
					container.Add(fieldRenderer.FieldElement);
					onFieldRendererCreated.Invoke(fieldRenderer);
				}
				else
				{
					container.Add(new Label($"{field.Name}: unhandled type {field.FieldType.Name}"));
				}
			}
		}
	}
}