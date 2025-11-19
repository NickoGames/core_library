using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Logging;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.Blueprints.Inheritance.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="InheritanceBlueprintDefinition"/>s.
	/// </summary>
	public class InheritanceBlueprintConverter : JsonConverter<InheritanceBlueprintDefinition>
	{
		private const string blueprintIdIdentifier = nameof(BlueprintDefinition.id);
		private const string blueprintParentIdIdentifier = nameof(BlueprintDefinition.parentId);
		private const string blueprintVariantIdIdentifier = nameof(BlueprintDefinition.variantId);
		private const string blueprintNameIdentifier = nameof(BlueprintDefinition.name);
		private const string blueprintComponentsIdentifier = nameof(BlueprintDefinition.components);
		private const string componentTypeIdentifier = "$type";

		protected ILogger Logger { get; }

		private readonly Dictionary<string, Type> componentDefinitionTypesByName;

		/// <summary>
		/// The converter needs the <see cref="Assembly"/>s containing the <see cref="IComponentDefinition"/> because only the name of their <see cref="Type"/> will be saved.<br/>
		/// Therefore the <see cref="Type"/> needs to be searched in the <see cref="Assembly"/>s when deserializing.
		/// </summary>
		public InheritanceBlueprintConverter(
			ILogger logger,
			params Assembly[] definitionAssemblies)
		{
			Logger = logger;
			componentDefinitionTypesByName = LoadComponentDefinitionTypes(definitionAssemblies);
		}

		private Dictionary<string, Type> LoadComponentDefinitionTypes(IEnumerable<Assembly> definitionAssemblies)
		{
			var result = new Dictionary<string, Type>();

			foreach (Assembly assembly in definitionAssemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (result.ContainsKey(type.Name))
					{
						continue;
					}

					if (typeof(IComponentDefinition).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
					{
						result.Add(type.Name, type);
					}
				}
			}

			return result;
		}

#region Write
		/// <inheritdoc />
		public override bool CanWrite => true;

		/// <inheritdoc />
		public sealed override void WriteJson(
			JsonWriter writer,
			InheritanceBlueprintDefinition value,
			JsonSerializer serializer)
		{
			writer.WriteStartObject();
			WriteDefinition(writer, serializer, value);
			writer.WriteEndObject();
		}

		private static void WriteDefinition(
			JsonWriter writer,
			JsonSerializer serializer,
			InheritanceBlueprintDefinition value)
		{
			WriteHeaderValues(writer, serializer, value);
			WriteComponents(writer, serializer, value);
		}

		private static void WriteHeaderValues(
			JsonWriter writer,
			JsonSerializer serializer,
			InheritanceBlueprintDefinition value)
		{
			writer.WritePropertyName(blueprintIdIdentifier);
			serializer.Serialize(writer, value.definition.id);

			if (value.definition.parentId != BlueprintId.Invalid)
			{
				writer.WritePropertyName(blueprintParentIdIdentifier);
				serializer.Serialize(writer, value.definition.parentId);
			}

			if (value.definition.variantId != VariantId.Invalid)
			{
				writer.WritePropertyName(blueprintVariantIdIdentifier);
				writer.WriteValue(value.definition.variantId.StringValue);
			}

			writer.WritePropertyName(blueprintNameIdentifier);
			writer.WriteValue(value.definition.name);
		}

		private static void WriteComponents(
			JsonWriter writer,
			JsonSerializer serializer,
			InheritanceBlueprintDefinition value)
		{
			writer.WritePropertyName(blueprintComponentsIdentifier);
			writer.WriteStartArray();
			foreach (IComponentDefinition componentDefinition in value.definition.components)
			{
				WriteComponent(writer, serializer, componentDefinition, value.setFields);
			}
			writer.WriteEndArray();
		}

		private static void WriteComponent(
			JsonWriter writer,
			JsonSerializer serializer,
			IComponentDefinition componentDefinition,
			HashSet<FieldInfo> setFields)
		{
			writer.WriteStartObject();

			writer.WritePropertyName(componentTypeIdentifier);
			writer.WriteValue(componentDefinition.GetType().Name);

			foreach (FieldInfo fieldInfo in componentDefinition.GetType().GetFields())
			{
				if (setFields != null && !setFields.Contains(fieldInfo))
				{
					continue;
				}

				writer.WritePropertyName(fieldInfo.Name);
				serializer.Serialize(writer, fieldInfo.GetValue(componentDefinition));
			}

			writer.WriteEndObject();
		}
#endregion

#region Read
		/// <inheritdoc />
		public override bool CanRead => true;

		/// <inheritdoc />
		public sealed override InheritanceBlueprintDefinition ReadJson(
			JsonReader reader,
			Type objectType,
			InheritanceBlueprintDefinition existingValue,
			JsonSerializer serializer)
		{
			return ReadDefinition(reader, serializer);
		}

		private InheritanceBlueprintDefinition ReadDefinition(JsonReader reader, JsonSerializer serializer)
		{
			var result = new InheritanceBlueprintDefinition
			{
				definition = new BlueprintDefinition(),
				setFields = new HashSet<FieldInfo>()
			};

			while (reader.Read())
			{
				// stop reading if the end of the object was reached
				// this is important when deserializing field or collections
				if (reader.TokenType == JsonToken.EndObject)
				{
					break;
				}

				if (reader.Value == null)
				{
					continue;
				}

				switch (reader.Value.ToString())
				{
					case blueprintIdIdentifier:
						reader.Read();
						result.definition.id = serializer.Deserialize<BlueprintId>(reader);
						break;
					case blueprintParentIdIdentifier:
						reader.Read();
						result.definition.parentId = serializer.Deserialize<BlueprintId>(reader);
						break;
					case blueprintVariantIdIdentifier:
						string serializedVariantId = reader.ReadAsString();
						result.definition.variantId = new VariantId(serializedVariantId);
						break;
					case blueprintNameIdentifier:
						result.definition.name = reader.ReadAsString();
						break;
					case blueprintComponentsIdentifier:
						IComponentDefinition[] components = ReadComponents(reader, serializer, result.setFields);
						result.definition.components = components;
						break;
				}
			}

			return result;
		}

		private IComponentDefinition[] ReadComponents(
			JsonReader reader,
			JsonSerializer serializer,
			HashSet<FieldInfo> setFields)
		{
			// skip start tokens
			reader.Read();
			reader.Read();

			// "]" = no components
			if (reader.TokenType == JsonToken.EndArray)
			{
				return Array.Empty<IComponentDefinition>();
			}

			var componentList = new List<IComponentDefinition>();
			while (reader.Read() && reader.TokenType != JsonToken.EndArray)
			{
				if (TryReadComponent(
					    reader,
					    serializer,
					    setFields,
					    out IComponentDefinition componentDefinition))
				{
					componentList.Add(componentDefinition);
				}
			}

			return componentList.ToArray();
		}

		private bool TryReadComponent(
			JsonReader reader,
			JsonSerializer serializer,
			HashSet<FieldInfo> setFields,
			out IComponentDefinition component)
		{
			if (reader.TokenType != JsonToken.PropertyName)
			{
				reader.Read();
			}

			if (reader.Value.ToString() != componentTypeIdentifier)
			{
				Logger.Error?.Log(
					$"Deserializing into {nameof(InheritanceBlueprintDefinition)} requires the type as first json property but got {reader.Value}.");

				ReadTillEndOfObject(reader);
				component = null;
				return false;
			}
			reader.Read();

			if (!TryReadComponentType(reader, serializer, out Type definitionType))
			{
				component = null;
				return false;
			}

			ReadComponent(reader, serializer, definitionType, setFields, out component);
			return true;
		}

		private bool TryReadComponentType(
			JsonReader reader,
			JsonSerializer serializer,
			out Type componentType)
		{
			string typeName = reader.Value.ToString();
			if (!componentDefinitionTypesByName.TryGetValue(typeName, out componentType))
			{
				return TryResolveMissingComponentType(reader, serializer, typeName, out componentType);
			}

			return true;
		}

		private void ReadComponent(
			JsonReader reader,
			JsonSerializer serializer,
			Type definitionType,
			HashSet<FieldInfo> setFields,
			out IComponentDefinition component)
		{
			component = (IComponentDefinition)Activator.CreateInstance(definitionType);

			// read until the component end: "}"
			while (reader.Read() && reader.TokenType != JsonToken.EndObject)
			{
				string fieldName = reader.Value.ToString();
				FieldInfo fieldInfo = definitionType.GetField(fieldName);

				if (fieldInfo is null
				    && !TryResolveMissingField(reader, serializer, definitionType, fieldName, out fieldInfo))
				{
					continue;
				}

				setFields.Add(fieldInfo);

				try
				{
					reader.Read();
					object deserializedValue = serializer.Deserialize(reader, fieldInfo.FieldType);
					fieldInfo.SetValue(component, deserializedValue);
				}
				catch (Exception e)
				{
					Logger.Warning?.Log($"Exception when deserializing value of field {fieldName}: {e.Message}");
				}
			}
		}
#endregion

		/// <summary>
		/// Resolves a missing <see cref="Type"/> of an <see cref="IComponentDefinition"/> that could not be found in any of the provides assemblies.<br/>
		/// If the type could be resolved, serialized fields will be loaded to the new type.
		/// </summary>
		/// <param name="reader">The current <see cref="JsonReader"/>.</param>
		/// <param name="serializer">The current <see cref="JsonSerializer"/>.</param>
		/// <param name="componentName">The serialized name of the component that could not be found.</param>
		/// <param name="resolvedComponentType">The resolved type.</param>
		/// <remarks>
		/// If you override this method you are responsible for reading the <see cref="reader"/> until the end of the component in case you are unable to resolve its type.<br/>
		/// You can for example use the <see cref="ReadTillEndOfObject"/> method for that.<br/>
		/// You can take a look at the definition of this method if you need to know how this works.
		/// </remarks>
		protected virtual bool TryResolveMissingComponentType(
			JsonReader reader,
			JsonSerializer serializer,
			string componentName,
			out Type resolvedComponentType)
		{
			Logger.Error?.Log(
				$"Unable to find {nameof(IComponentDefinition)} of type {componentName}. The component won't be deserialized.");
			ReadTillEndOfObject(reader);

			resolvedComponentType = null;
			return false;
		}

		/// <summary>
		/// Resolves a missing <see cref="FieldInfo"/> of an <see cref="IComponentDefinition"/> that could not be found in its <see cref="Type"/>.<br/>
		/// If the field could be resolved, the value will be deserialized into the new field.
		/// </summary>
		/// <param name="reader">The current <see cref="JsonReader"/>.</param>
		/// <param name="serializer">The current <see cref="JsonSerializer"/>.</param>
		/// <param name="componentType">The <see cref="Type"/> of the <see cref="IComponentDefinition"/> that the field belongs to.</param>
		/// <param name="fieldName">The serialized name of the field that could not be found.</param>
		/// <param name="resolvedFieldInfo">The resolved field.</param>
		/// <remarks>
		/// If you override this method you are responsible for reading the value of the field in case you are unable to resolve the field.<br/>
		/// You can for example use the <see cref="JsonSerializer.Deserialize(JsonReader)"/> method for that.<br/>
		/// You can take a look at the definition of this method if you need to know how this works.
		/// </remarks>
		protected virtual bool TryResolveMissingField(
			JsonReader reader,
			JsonSerializer serializer,
			Type componentType,
			string fieldName,
			out FieldInfo resolvedFieldInfo)
		{
			Logger.Error?.Log(
				$"Unable to find field {fieldName} in {nameof(IComponentDefinition)} type {componentType.Name}. The field wont be deserialized.");

			// this will no deserialize the value of the field but since the field does not exist the value wont be used.
			reader.Read();
			serializer.Deserialize(reader);

			resolvedFieldInfo = null;
			return false;
		}

		/// <summary>
		/// Reads tge given <see cref="JsonReader"/> until the end of the current object was reached.<br/>
		/// The data will be discarded.
		/// </summary>
		protected void ReadTillEndOfObject(JsonReader reader)
		{
			int targetDepth = reader.Depth - 1;
			while (reader.Read())
			{
				if (reader.TokenType == JsonToken.EndObject
				    && reader.Depth == targetDepth)
				{
					break;
				}
			}
		}

		/// <inheritdoc />
		protected sealed override InheritanceBlueprintDefinition DefaultValue => new InheritanceBlueprintDefinition();
	}
}
