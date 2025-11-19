using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Core.Dirty;

namespace Core.Blueprints.Editor.Models
{
	/// <inheritdoc cref="IComponentModel"/>
	public class ComponentModel : DirtyableObject<ComponentModel>, IComponentModel
	{
		// TODO: this should not be exposed!
		/// <inheritdoc />
		public IComponentDefinition Definition => component;

		/// <inheritdoc />
		public Type DefinitionType => component.GetType();

		public string ComponentName => GetComponentName(component);

		/// <inheritdoc />
		public IBlueprintModel Owner { get; }

		/// <inheritdoc />
		public IEnumerable<IFieldModel> Fields => fieldModelsByField.Values;

		/// <inheritdoc />
		public int FieldCount => fieldModelsByField.Count;

		/// <inheritdoc />
		public IComponentModel[] InheritanceChain => LoadInheritanceChain();

		/// <inheritdoc />
		public bool IsInherited => InheritanceChain.Length > 0;

		private readonly IComponentDefinition component;
		private readonly Dictionary<FieldInfo, FieldModel> fieldModelsByField = new();
		private readonly HashSet<FieldInfo> setFields;

		public ComponentModel(
			IComponentDefinition component,
			HashSet<FieldInfo> setFields,
			IBlueprintModel owner)
		{
			this.component = component;
			this.setFields = setFields;
			Owner = owner;

			CreateFieldModels();
		}

		/// <inheritdoc />
		public bool TryGetField(FieldInfo fieldInfo, out IFieldModel field)
		{
			if (fieldModelsByField.TryGetValue(fieldInfo, out FieldModel fieldModel))
			{
				field = fieldModel;
				return true;
			}

			field = null;
			return false;
		}

		private void CreateFieldModels()
		{
			foreach (FieldInfo fieldInfo in component.GetType().GetFields())
			{
				var model = new FieldModel(fieldInfo, component, this, setFields);
				fieldModelsByField.Add(fieldInfo, model);
				AddDirtyChild(model);
			}
		}

		private IComponentModel[] LoadInheritanceChain()
		{
			// TODO: find a better way.
			var result = new List<IComponentModel>();
			IBlueprintModel parent = Owner.GetParent();

			while (parent != null)
			{
				if (parent.TryGetComponent(DefinitionType, out IComponentModel parentComponent))
				{
					result.Add(parentComponent);
				}

				parent = parent.GetParent();
			}

			return result.ToArray();
		}

		public static string GetComponentName(IComponentDefinition componentDefinition)
		{
			return ExtractComponentName(componentDefinition.GetType());
		}

		public static string ExtractComponentName(Type componentDefinitionType)
		{
			return Regex.Replace(componentDefinitionType.Name, "([a-z])([A-Z])", "$1 $2").Replace("Definition", "");
		}
	}
}
