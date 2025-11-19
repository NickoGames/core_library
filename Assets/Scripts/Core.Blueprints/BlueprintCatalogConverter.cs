using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Core.Blueprints.Inheritance;

namespace Core.Blueprints
{
	/// <summary>
	/// Takes care of converting the <see cref="InheritanceBlueprintDefinition"/> into <see cref="BlueprintDefinition"/> or <see cref="BlueprintCatalog"/>.
	/// </summary>
	/// <remarks>
	/// The conversion is necessary to apply the inheritance in the <see cref="InheritanceBlueprintDefinition"/>.
	/// </remarks>
	public static class BlueprintCatalogConverter
	{
		private static readonly Dictionary<BlueprintId, InheritanceBlueprintDefinition> inheritanceBlueprintsById =
			new Dictionary<BlueprintId, InheritanceBlueprintDefinition>();

		/// <summary>
		/// Converts the given <see cref="InheritanceBlueprintDefinition"/> into the final <see cref="BlueprintCatalog"/>.
		/// </summary>
		public static BlueprintCatalog Convert(IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			LoadCache(blueprints);

			var blueprintDefinitions = new List<BlueprintDefinition>();
			foreach (InheritanceBlueprintDefinition blueprint in blueprints)
			{
				BlueprintDefinition blueprintDefinition = ConvertBlueprint(blueprint);
				blueprintDefinitions.Add(blueprintDefinition);
			}

			return new BlueprintCatalog(blueprintDefinitions);
		}

		/// <summary>
		/// Converts the <see cref="InheritanceBlueprintDefinition"/> for the given Id into a <see cref="BlueprintDefinition"/>.
		/// </summary>
		public static BlueprintDefinition Convert(
			BlueprintId blueprintToConvert,
			IEnumerable<InheritanceBlueprintDefinition> blueprints)
		{
			InheritanceBlueprintDefinition targetBlueprint = LoadCacheAndSearch(blueprintToConvert, blueprints);
			return ConvertBlueprint(targetBlueprint);
		}

		private static void LoadCache(IEnumerable<InheritanceBlueprintDefinition> inheritanceBlueprints)
		{
			inheritanceBlueprintsById.Clear();

			foreach (InheritanceBlueprintDefinition blueprint in inheritanceBlueprints)
			{
				inheritanceBlueprintsById.Add(blueprint.definition.id, blueprint);
			}
		}

		private static InheritanceBlueprintDefinition LoadCacheAndSearch(
			BlueprintId blueprint,
			IEnumerable<InheritanceBlueprintDefinition> inheritanceBlueprints)
		{
			inheritanceBlueprintsById.Clear();
			InheritanceBlueprintDefinition result = null;

			foreach (InheritanceBlueprintDefinition currentBlueprint in inheritanceBlueprints)
			{
				if (currentBlueprint.definition.id == blueprint)
				{
					result = currentBlueprint;
				}

				inheritanceBlueprintsById.Add(currentBlueprint.definition.id, currentBlueprint);
			}

			return result;
		}

		private static BlueprintDefinition ConvertBlueprint(InheritanceBlueprintDefinition blueprint)
		{
			return new BlueprintDefinition
			{
				id = blueprint.definition.id,
				parentId = blueprint.definition.parentId,
				variantId = blueprint.definition.variantId,
				name = blueprint.definition.name,
				components = CreateComponentDefinitions(blueprint),
			};
		}

		private static IComponentDefinition[] CreateComponentDefinitions(InheritanceBlueprintDefinition blueprint)
		{
			var result = new IComponentDefinition[blueprint.definition.components.Length];
			for (int i = 0; i < blueprint.definition.components.Length; i++)
			{
				result[i] = CreateComponentDefinition(blueprint, blueprint.definition.components[i].GetType());
			}

			return result;
		}

		private static IComponentDefinition CreateComponentDefinition(
			InheritanceBlueprintDefinition blueprint,
			Type definitionType)
		{
			var result = (IComponentDefinition)Activator.CreateInstance(definitionType);

			foreach (FieldInfo fieldInfo in definitionType.GetFields())
			{
				if (TrySearchComponentWithSetField(
					blueprint,
					definitionType,
					fieldInfo,
					out IComponentDefinition componentWithEditedField))
				{
					object value = fieldInfo.GetValue(componentWithEditedField);
					fieldInfo.SetValue(result, value);
					continue;
				}

				object defaultValue = CreateDefaultValue(fieldInfo.FieldType);
				fieldInfo.SetValue(result, defaultValue);
			}

			return result;
		}

		private static bool TrySearchComponentWithSetField(
			InheritanceBlueprintDefinition blueprint,
			Type definitionType,
			FieldInfo fieldInfo,
			out IComponentDefinition componentWithEditedField)
		{
			if (blueprint.setFields.Contains(fieldInfo))
			{
				if (TryGetComponent(
					definitionType,
					blueprint,
					out IComponentDefinition parentComponent))
				{
					componentWithEditedField = parentComponent;
					return true;
				}

				componentWithEditedField = null;
				return false;
			}

			if (blueprint.definition.parentId == BlueprintId.Invalid)
			{
				componentWithEditedField = null;
				return false;
			}

			InheritanceBlueprintDefinition parent = inheritanceBlueprintsById[blueprint.definition.parentId];
			return TrySearchComponentWithSetField(parent, definitionType, fieldInfo, out componentWithEditedField);
		}

		private static bool TryGetComponent(
			Type definitionType,
			InheritanceBlueprintDefinition blueprint,
			out IComponentDefinition componentDefinition)
		{
			foreach (IComponentDefinition curComponentDefinition in blueprint.definition.components)
			{
				if (curComponentDefinition.GetType() == definitionType)
				{
					componentDefinition = curComponentDefinition;
					return true;
				}
			}

			componentDefinition = null;
			return false;
		}

		private static object CreateDefaultValue(Type type)
		{
			if (type == typeof(string))
			{
				return string.Empty;
			}

			if (type.IsArray)
			{
				return Array.CreateInstance(type.GetElementType(), 0);
			}

			try
			{
				return Activator.CreateInstance(type);
			}
			catch
			{
				return FormatterServices.GetUninitializedObject(type);
			}
		}
	}
}
