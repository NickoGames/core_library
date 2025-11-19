using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Core.Blueprints.Editor
{
	/// <summary>
	/// Provides all <see cref="IComponentDefinition"/> implementations from a variable amount of <see cref="Assembly"/>s.<br/>
	/// These implementations are meant to be separated by the <see cref="CategoryName"/> in the <see cref="BlueprintEditorWindow{TModel,TWindow}"/>.
	/// </summary>
	public sealed class ComponentDefinitionSource
	{
		public string CategoryName { get; }
		public Assembly[] ComponentDefinitionAssemblies { get; }

		private readonly HashSet<Type> componentTypes;

		/// <param name="categoryName">The name oft the category of components provided by the source.</param>
		/// <param name="componentDefinitionAssemblies">The assemblies containing the <see cref="IComponentDefinition"/> implementations.</param>
		public ComponentDefinitionSource(string categoryName, params Assembly[] componentDefinitionAssemblies)
		{
			CategoryName = categoryName;
			ComponentDefinitionAssemblies = componentDefinitionAssemblies;

			componentTypes = LoadComponentTypes(componentDefinitionAssemblies);
		}

		private HashSet<Type> LoadComponentTypes(Assembly[] assemblies)
		{
			var types = new HashSet<Type>();
			var loadedAssemblies = new HashSet<Assembly>();

			foreach (Assembly assembly in assemblies)
			{
				if (loadedAssemblies.Contains(assembly))
				{
					continue;
				}

				loadedAssemblies.Add(assembly);

				foreach (Type type in assembly.GetTypes())
				{
					if (typeof(IComponentDefinition).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
					{
						types.Add(type);
					}
				}
			}

			return types;
		}

		/// <summary>
		/// Gets all valid implementations of <see cref="IComponentDefinition"/> defined in the assemblies.<br/>
		/// Valid means that these implementations are no interfaces or abstract classes.
		/// </summary>
		public Type[] GetComponentDefinitionTypes()
		{
			return componentTypes.ToArray();
		}

		/// <summary>
		/// Returns true if the given type of <see cref="IComponentDefinition"/> is available in the source.
		/// </summary>
		/// <param name="componentType">Needs to be the type of a <see cref="IComponentDefinition"/> implementation.</param>
		public bool HasComponentDefinitionOfType(Type componentType)
		{
			return componentTypes.Contains(componentType);
		}
	}
}
