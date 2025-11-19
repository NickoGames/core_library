using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Core.Dependency;
using Unity.Core.Editor.ClassRendering.FieldRenderer;
using Unity.Core.Editor.ClassRendering.FieldRenderer.Collections;
using Unity.Core.Editor.ClassRendering.TypeRenderer;
using UnityEngine.AddressableAssets;

namespace Unity.Core.Editor.ClassRendering
{
	/// <summary>
	/// Creates <see cref="IFieldRenderer" /> to display fields and <see cref="ITypeRenderer" /> to display objects.
	/// </summary>
	public class RendererProvider
	{
		private readonly IDependencyResolver dependencyResolver;
		private readonly Dictionary<Type, Type> fieldRendererTypeByFieldType = new();

		/// <param name="additionalAssemblies">Assemblies to scan for <see cref="ITypeRenderer" /> implementations.</param>
		public RendererProvider(IDependencyResolver dependencyResolver, params Assembly[] additionalAssemblies)
		{
			this.dependencyResolver = dependencyResolver;
			var assemblies = new Assembly[additionalAssemblies.Length + 1];
			assemblies[0] = typeof(RendererProvider).Assembly;
			Array.Copy(additionalAssemblies, 0, assemblies, 1, additionalAssemblies.Length);

			IEnumerable<Type> rendererTypesInAssemblies = assemblies.SelectMany(assembly => assembly.GetTypes())
			                                                        .Where(x => !x.IsAbstract && !x.IsInterface)
			                                                        .Where(IsSimpleTypeRenderer);

			foreach (Type rendererType in rendererTypesInAssemblies)
			{
				Type renderedType = GetRenderedType(rendererType);

				if (renderedType != null && !fieldRendererTypeByFieldType.ContainsKey(renderedType))
				{
					fieldRendererTypeByFieldType.Add(renderedType, rendererType);
				}
			}
		}
		
		/// <summary>
		///     Tries to create a new <see cref="IFieldRenderer" /> for the provided field.
		/// </summary>
		/// <param name="field">Field to create the renderer for.</param>
		/// <param name="targetObject">Object owning the field.</param>
		/// <param name="renderer">The created renderer for the field.</param>
		/// <returns>True if a renderer was created.</returns>
		public bool TryCreateFieldRenderer(
			FieldInfo field,
			object targetObject,
			out BaseFieldRenderer renderer)
		{
			return TryCreateFieldRenderer(field, targetObject, targetObject, out renderer);
		}

		/// <summary>
		///     Tries to create a new <see cref="IFieldRenderer" /> for the provided field.
		/// </summary>
		/// <param name="field">Field to create the renderer for.</param>
		/// <param name="targetObject">Object to write the values into.</param>
		/// <param name="sourceObject">Object to read the values from.</param>
		/// <param name="renderer">The created renderer for the field.</param>
		/// <returns>True if a renderer was created.</returns>
		public bool TryCreateFieldRenderer(
			FieldInfo field,
			object targetObject,
			object sourceObject,
			out BaseFieldRenderer renderer)
		{
			Type type = field.FieldType;

			if (type.IsArray)
			{
				Type rendererType = typeof(ArrayBaseFieldRenderer<>);
				Type elementType = type.GetElementType();
				Type constructedType = rendererType.MakeGenericType(elementType);

				renderer = (BaseFieldRenderer)Activator.CreateInstance(
					constructedType,
					field,
					targetObject,
					sourceObject,
					this);
				return true;
			}

			if (type.IsGenericType)
			{
				if (type.GetGenericTypeDefinition() == typeof(List<>))
				{
					Type rendererType = typeof(ListFieldRenderer<>);
					Type elementType = type.GetGenericArguments()[0];
					Type constructedType = rendererType.MakeGenericType(elementType);

					renderer = (BaseFieldRenderer)Activator.CreateInstance(
						constructedType,
						field,
						targetObject,
						sourceObject,
						this);
					return true;
				}
			}

			renderer = new SimpleFieldRenderer(field, targetObject, sourceObject, this);
			return true;
		}

		/// <summary>
		/// Tries to create a new <see cref="ITypeRenderer" /> for the given object.
		/// </summary>
		/// <param name="label">Label to display in the renderer.</param>
		/// <param name="value">Value to display in the renderer.</param>
		/// <param name="type">Type of the value to renderer.</param>
		/// <param name="baseTypeRenderer">The created type renderer for the object.</param>
		/// <returns>True if a renderer was created.</returns>
		public bool TryCreateTypeRenderer(string label, object value, Type type, out BaseTypeRenderer baseTypeRenderer)
		{
			// TODO: The DependencyResolver.Inject method has to be used because
			// TODO: value types are not supported in the Create method. This should be changed.
			if (type.IsSubclassOf(typeof(AssetReference)))
			{
				baseTypeRenderer = new AssetReferenceRenderer(label, (AssetReference)value);
				dependencyResolver.Inject(baseTypeRenderer);
				return true;
			}

			if (type.IsEnum)
			{
				baseTypeRenderer = type.GetCustomAttributes(typeof(FlagsAttribute), true).Any()
					                   ? new EnumFlagRenderer(label, (Enum)value)
					                   : new EnumRenderer(label, (Enum)value);

				dependencyResolver.Inject(baseTypeRenderer);
				return true;
			}

			if (fieldRendererTypeByFieldType.TryGetValue(
				    type,
				    out Type fieldRendererType))
			{
				baseTypeRenderer = (BaseTypeRenderer)Activator.CreateInstance(fieldRendererType, label, value);
				dependencyResolver.Inject(baseTypeRenderer);
				return true;
			}

			if (type.IsClass || type.IsValueType && !type.IsPrimitive)
			{
				baseTypeRenderer = new ClassRenderer(label, value, this);
				dependencyResolver.Inject(baseTypeRenderer);
				return true;
			}

			baseTypeRenderer = null;
			return false;
		}

		private bool IsSimpleTypeRenderer(Type type)
		{
			Type simpleFieldRendererType = typeof(BaseTypeRenderer<>);
			if (type.IsGenericType && type.GetGenericTypeDefinition() == simpleFieldRendererType)
			{
				return true;
			}

			return type.BaseType != null && IsSimpleTypeRenderer(type.BaseType);
		}

		private Type GetRenderedType(Type type)
		{
			Type simpleFieldRendererType = typeof(BaseTypeRenderer<>);
			if (type.IsGenericType && type.GetGenericTypeDefinition() == simpleFieldRendererType)
			{
				return type.GetGenericArguments()[0];
			}

			if (type.BaseType != null)
			{
				return GetRenderedType(type.BaseType);
			}

			return null;
		}
	}
}
