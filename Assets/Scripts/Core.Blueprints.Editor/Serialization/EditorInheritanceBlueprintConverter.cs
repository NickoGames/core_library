using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance.Serialization;
using Newtonsoft.Json;
using ILogger = Core.Logging.ILogger;

namespace Core.Blueprints.Editor.Serialization
{
	/// <summary>
	/// Implementation of the <see cref="InheritanceBlueprintConverter"/> that provides information about missing components and fields <br/>
	/// and is capable of resolving these during the deserialization process.
	/// </summary>
	/// <remarks>
	/// Be aware that all <see cref="JsonConverter"/> are controlled by a Newtonsoft JsonSerializer.<br/>
	/// Therefore the converter is only aware of when a component or field is missing but does not know any bigger context of the (de)serialization.<br/>
	/// Therefore the information you get from the <see cref="GetInvalidComponents"/> and <see cref="GetMissingComponents"/> will be constantly updated.<br/>
	/// You might wanna use the <see cref="ClearMissingMemberInfo"/> method after these issues have been resolved.<br/>
	/// The same goes for the resolving information which can be cleared using the <see cref="ClearResolvingInfo"/>.
	/// </remarks>
	public class EditorInheritanceBlueprintConverter : InheritanceBlueprintConverter
	{
		private readonly Dictionary<string, ComponentResolvingInfo> componentResolvingByComponent = new();
		private readonly Dictionary<Type, Dictionary<string, FieldResolvingInfo>>
			fieldResolvingByNameByComponent = new();

		private readonly Dictionary<string, HashSet<string>> fieldNamesByMissingComponentName = new();
		private readonly Dictionary<Type, HashSet<string>> invalidFieldNamesByComponentType = new();

		/// <inheritdoc />
		public EditorInheritanceBlueprintConverter(
			ILogger logger,
			params Assembly[] definitionAssemblies) : base(logger, definitionAssemblies) { }

		/// <summary>
		/// Returns all <see cref="InvalidComponentInfo"/> about invalid components that have been detected during the deserialization.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearMissingMemberInfo"/> in case these issues have been resolved.
		/// </remarks>
		public IEnumerable<InvalidComponentInfo> GetInvalidComponents()
		{
			var result = new List<InvalidComponentInfo>();
			foreach (Type componentType in invalidFieldNamesByComponentType.Keys)
			{
				var invalidFields = new List<InvalidFieldInfo>();
				foreach (string invalidFieldName in invalidFieldNamesByComponentType[componentType])
				{
					invalidFields.Add(new InvalidFieldInfo(componentType, invalidFieldName));
				}

				result.Add(new InvalidComponentInfo(componentType, invalidFields));
			}

			return result;
		}

		/// <summary>
		/// Returns all <see cref="MissingComponentInfo"/> about missing components that have been detected during the deserialization.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearMissingMemberInfo"/> in case these issues have been resolved.
		/// </remarks>
		public IEnumerable<MissingComponentInfo> GetMissingComponents()
		{
			var result = new List<MissingComponentInfo>();
			foreach (string missingComponentName in fieldNamesByMissingComponentName.Keys)
			{
				result.Add(
					new MissingComponentInfo(
						missingComponentName,
						fieldNamesByMissingComponentName[missingComponentName]));
			}

			return result;
		}

		/// <summary>
		/// Clears all information about invalid or missing components.
		/// </summary>
		public void ClearMissingMemberInfo()
		{
			fieldNamesByMissingComponentName.Clear();
			invalidFieldNamesByComponentType.Clear();
		}

		/// <summary>
		/// Adds information on how to resolve a missing component.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearResolvingInfo"/> in case these issues have been resolved.
		/// </remarks>
		public void AddComponentResolving(ComponentResolvingInfo resolvingInfo)
		{
			componentResolvingByComponent.TryAdd(resolvingInfo.ComponentName, resolvingInfo);
		}

		/// <summary>
		/// Adds information on how to resolve a missing component.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearResolvingInfo"/> in case these issues have been resolved.
		/// </remarks>
		public void AddComponentResolving(IEnumerable<ComponentResolvingInfo> resolvingInfos)
		{
			foreach (ComponentResolvingInfo resolvingInfo in resolvingInfos)
			{
				AddComponentResolving(resolvingInfo);
			}
		}

		/// <summary>
		/// Adds information on how to resolve a missing field.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearResolvingInfo"/> in case these issues have been resolved.
		/// </remarks>
		public void AddFieldResolving(FieldResolvingInfo resolvingInfo)
		{
			if (!fieldResolvingByNameByComponent.ContainsKey(resolvingInfo.ComponentType))
			{
				fieldResolvingByNameByComponent.Add(
					resolvingInfo.ComponentType,
					new Dictionary<string, FieldResolvingInfo>());
			}

			fieldResolvingByNameByComponent[resolvingInfo.ComponentType].TryAdd(resolvingInfo.FieldName, resolvingInfo);
		}

		/// <summary>
		/// Adds information on how to resolve a missing field.
		/// </summary>
		/// <remarks>
		/// Use <see cref="ClearResolvingInfo"/> in case these issues have been resolved.
		/// </remarks>
		public void AddFieldResolving(IEnumerable<FieldResolvingInfo> resolvingInfos)
		{
			foreach (FieldResolvingInfo fieldResolvingInfo in resolvingInfos)
			{
				AddFieldResolving(fieldResolvingInfo);
			}
		}

		/// <summary>
		/// Clears all information about resolving missing components or fields.
		/// </summary>
		public void ClearResolvingInfo()
		{
			fieldNamesByMissingComponentName.Clear();
			invalidFieldNamesByComponentType.Clear();
		}

		/// <inheritdoc />
		protected override bool TryResolveMissingComponentType(
			JsonReader reader,
			JsonSerializer serializer,
			string componentName,
			out Type resolvedComponentType)
		{
			if (TryGetComponentResolvingInfo(
				    componentName,
				    out ComponentResolvingInfo resolvingInfo))
			{
				switch (resolvingInfo.Method)
				{
					case ComponentResolvingMethod.Delete:
						Logger.Info?.Log($"Missing component {componentName} has been deleted.");

						ReadTillEndOfObject(reader);

						resolvedComponentType = null;
						return false;

					case ComponentResolvingMethod.ChangeType:
						resolvedComponentType = resolvingInfo.NewType;

						Logger.Info?.Log(
							$"Missing component {componentName} has been exchanged with type {resolvedComponentType.Name}.");
						return true;
					default:
						throw new ArgumentOutOfRangeException();
				}
			}

			AddMissingComponent(componentName);

			while (reader.TokenType != JsonToken.EndObject && reader.Read())
			{
				if (reader.TokenType == JsonToken.PropertyName)
				{
					AddMissingComponentField(componentName, reader.Value.ToString());

					reader.Read();
					serializer.Deserialize(reader);
				}
			}

			Logger.Error?.Log(
				$"Unable to find {nameof(IComponentDefinition)} of type {componentName}. The component won't be deserialized.");

			resolvedComponentType = null;
			return false;
		}

		/// <inheritdoc />
		protected override bool TryResolveMissingField(
			JsonReader reader,
			JsonSerializer serializer,
			Type componentType,
			string fieldName,
			out FieldInfo fieldInfo)
		{
			if (TryGetFieldResolvingInfo(
				    componentType,
				    fieldName,
				    out FieldResolvingInfo fieldResolvingInfo))
			{
				switch (fieldResolvingInfo.Method)
				{
					case FieldResolvingMethod.Delete:
						Logger.Info?.Log(
							$"Missing field {fieldName} of component {componentType.Name} has been deleted.");

						reader.Read();
						serializer.Deserialize(reader);

						fieldInfo = null;
						return false;
					case FieldResolvingMethod.ChangeField:
						Logger.Info?.Log(
							$"Missing field {fieldName} of component {componentType.Name} has been exchanged with {fieldResolvingInfo.NewField.Name}.");

						fieldInfo = fieldResolvingInfo.NewField;
						return true;
					default:
						throw new ArgumentOutOfRangeException();
				}
			}

			AddInvalidField(componentType, fieldName);
			reader.Read();
			serializer.Deserialize(reader);

			Logger.Error?.Log(
				$"Unable to find field {fieldName} in {nameof(IComponentDefinition)} type {componentType.Name}. The field wont be deserialized.");

			fieldInfo = null;
			return false;
		}

#region Helper
		private bool TryGetComponentResolvingInfo(string componentName, out ComponentResolvingInfo resolvingInfo)
		{
			return componentResolvingByComponent.TryGetValue(componentName, out resolvingInfo);
		}

		private bool TryGetFieldResolvingInfo(
			Type componentType,
			string fieldName,
			out FieldResolvingInfo resolvingInfo)
		{
			if (fieldResolvingByNameByComponent.TryGetValue(
				    componentType,
				    out Dictionary<string, FieldResolvingInfo> fieldResolvingInfoByName))
			{
				return fieldResolvingInfoByName.TryGetValue(fieldName, out resolvingInfo);
			}

			resolvingInfo = default;
			return false;
		}

		private void AddMissingComponent(string componentName)
		{
			fieldNamesByMissingComponentName.TryAdd(componentName, new HashSet<string>());
		}

		private void AddMissingComponentField(string componentName, string fieldName)
		{
			if (!fieldNamesByMissingComponentName.ContainsKey(componentName))
			{
				fieldNamesByMissingComponentName.Add(componentName, new HashSet<string>());
			}

			fieldNamesByMissingComponentName[componentName].Add(fieldName);
		}

		private void AddInvalidField(Type componentType, string fieldName)
		{
			if (!invalidFieldNamesByComponentType.ContainsKey(componentType))
			{
				invalidFieldNamesByComponentType.Add(componentType, new HashSet<string>());
			}

			invalidFieldNamesByComponentType[componentType].Add(fieldName);
		}
#endregion
	}
}
