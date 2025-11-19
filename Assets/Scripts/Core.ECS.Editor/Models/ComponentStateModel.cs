using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Dirty;
using Core.ECS.States;
using Unity.Core.Editor.ClassRendering;

namespace Core.ECS.Editor.Models
{
	/// <inheritdoc cref="IComponentStateModel"/>
	public class ComponentStateModel : DirtyableObject<ComponentStateModel>, IComponentStateModel
	{
		/// <inheritdoc />
		public Type ComponentStateType => componentState.GetType();

		/// <inheritdoc />
		public string Name => ComponentStateType.Name.Replace("State", "");

		/// <inheritdoc />
		public IComponentState ComponentState => componentState;

		/// <inheritdoc />
		public bool IsUnfolded { get; set; }

		/// <inheritdoc />
		public IEnumerable<IFieldModel> Fields => fields;
		private readonly List<FieldModel> fields = new();

		/// <inheritdoc />
		public int FieldCount => fields.Count;

		private readonly IComponentState componentState;
		private readonly RendererProvider rendererProvider;

		public ComponentStateModel(IComponentState componentState, RendererProvider rendererProvider)
		{
			this.componentState = componentState;
			this.rendererProvider = rendererProvider;

			LoadFieldModels();
		}

		/// <inheritdoc />
		protected override void OnDispose()
		{
			foreach (FieldModel field in fields)
			{
				field.Dispose();
			}
		}

		private void LoadFieldModels()
		{
			foreach (FieldInfo fieldInfo in componentState.GetType().GetFields())
			{
				var newModel = new FieldModel(fieldInfo, this, rendererProvider);
				fields.Add(newModel);

				AddDirtyChild(newModel);
			}
		}
	}
}
