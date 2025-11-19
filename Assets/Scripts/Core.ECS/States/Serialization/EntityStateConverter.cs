using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints;
using Core.ECS;
using Core.ECS.States;
using Core.Logging;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Assets.Scripts.Core.ECS.States.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="EntityState"/>s.
	/// </summary>
	public class EntityStateConverter : JsonConverter<EntityState>
	{
		private const string entityIdIdentifier = nameof(EntityState.entityId);
		private const string blueprintIdIdentifier = nameof(EntityState.blueprintId);
		private const string componentsIdentifier = nameof(EntityState.components);
		private const string componentTypeIdentifier = "$type";

		private readonly ILogger logger;
		private readonly Dictionary<string, Type> componentStateTypesByName;


		/// <summary>
		/// The converter needs the <see cref="Assembly"/>s containing the <see cref="IComponentState"/> because only the name of their <see cref="Type"/> will be saved.<br/>
		/// Therefore the <see cref="Type"/> needs to be searched in the <see cref="Assembly"/>s when deserializing.
		/// </summary>
		public EntityStateConverter(ILogger logger, params Assembly[] stateAssemblies)
		{
			this.logger = logger;
			componentStateTypesByName = LoadComponentStateTypes(stateAssemblies);
		}

		private Dictionary<string, Type> LoadComponentStateTypes(IEnumerable<Assembly> definitionAssemblies)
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

					if (typeof(IComponentState).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface)
					{
						result.Add(type.Name, type);
					}
				}
			}

			return result;
		}

#region Write
		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, EntityState value, JsonSerializer serializer)
		{
			writer.WriteStartObject();
			WriteState(writer, serializer, value);
			writer.WriteEndObject();
		}

		private static void WriteState(
			JsonWriter writer,
			JsonSerializer serializer,
			EntityState value)
		{
			WriteHeaderValues(writer, serializer, value);
			WriteComponents(writer, serializer, value);
		}

		private static void WriteHeaderValues(JsonWriter writer, JsonSerializer serializer, EntityState value)
		{
			writer.WritePropertyName(entityIdIdentifier);
			serializer.Serialize(writer, value.entityId);

			writer.WritePropertyName(blueprintIdIdentifier);
			serializer.Serialize(writer, value.blueprintId);
		}

		private static void WriteComponents(JsonWriter writer, JsonSerializer serializer, EntityState value)
		{
			writer.WritePropertyName(componentsIdentifier);
			writer.WriteStartArray();
			foreach (IComponentState componentDefinition in value.components)
			{
				WriteComponent(writer, serializer, componentDefinition);
			}
			writer.WriteEndArray();
		}

		private static void WriteComponent(JsonWriter writer, JsonSerializer serializer, IComponentState componentState)
		{
			writer.WriteStartObject();

			writer.WritePropertyName(componentTypeIdentifier);
			writer.WriteValue(componentState.GetType().Name);

			foreach (FieldInfo fieldInfo in componentState.GetType().GetFields())
			{
				object value = fieldInfo.GetValue(componentState);
				if (IsDefault(value))
				{
					continue;
				}

				writer.WritePropertyName(fieldInfo.Name);
				serializer.Serialize(writer, value);
			}

			writer.WriteEndObject();
		}

		private static bool IsDefault(object value)
		{
			if (value is null)
			{
				return true;
			}

			Type type = value.GetType();
			return type.IsValueType && value.Equals(Activator.CreateInstance(type));
		}
#endregion

#region Read
		/// <inheritdoc />
		public override EntityState ReadJson(
			JsonReader reader,
			Type objectType,
			EntityState existingValue,
			JsonSerializer serializer)
		{
			var result = new EntityState();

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
					case entityIdIdentifier:
						reader.Read();
						result.entityId = serializer.Deserialize<EntityId>(reader);
						break;
					case blueprintIdIdentifier:
						reader.Read();
						result.blueprintId = serializer.Deserialize<BlueprintId>(reader);
						break;
					case componentsIdentifier:
						ReadComponentsTo(reader, serializer, result);
						break;
				}
			}

			return result;
		}

		private void ReadComponentsTo(JsonReader reader, JsonSerializer serializer, EntityState result)
		{
			// skip start tokens
			reader.Read();
			reader.Read();

			// "]" = no components
			if (reader.TokenType == JsonToken.EndArray)
			{
				result.components = new List<IComponentState>();
				return;
			}

			var componentList = new List<IComponentState>();
			while (reader.Read())
			{
				if (reader.TokenType == JsonToken.EndArray)
				{
					break;
				}

				if (TryReadComponentDefinition(reader, serializer, out IComponentState componentDefinition))
				{
					componentList.Add(componentDefinition);
				}
			}

			result.components = componentList;
		}

		private bool TryReadComponentDefinition(
			JsonReader reader,
			JsonSerializer serializer,
			out IComponentState componentDefinition)
		{
			if (reader.TokenType != JsonToken.PropertyName)
			{
				reader.Read();
			}

			// skip type property name
			if (reader.Value.ToString() != componentTypeIdentifier)
			{
				logger.Warning?.Log(
					$"Deserializing into {nameof(EntityState)} requires the type as first json property but got {reader.Value}.");
				
				ReadTillEndOfObject(reader);
				componentDefinition = null;
				return false;
			}
			reader.Read();

			string typeName = reader.Value.ToString();
			if (!componentStateTypesByName.TryGetValue(typeName, out Type stateType))
			{
				logger.Warning?.Log(
					$"Unable to find {nameof(IComponentState)} implementation of type {typeName}. Component will be skipped.");

				ReadTillEndOfObject(reader);
				componentDefinition = null;
				return false;
			}
			var state = (IComponentState)Activator.CreateInstance(stateType);

			// read until end "{"
			while (reader.Read() && reader.TokenType != JsonToken.EndObject)
			{
				string propertyName = reader.Value.ToString();
				FieldInfo fieldInfo = stateType.GetField(propertyName);
				if (fieldInfo is null)
				{
					logger.Warning?.Log(
						$"Unable to deserialize field {propertyName} of definition {typeName}. The field does not exist.");
					continue;
				}

				reader.Read();
				object deserializedValue = serializer.Deserialize(reader, fieldInfo.FieldType);
				fieldInfo.SetValue(state, deserializedValue);
			}

			componentDefinition = state;
			return true;
		}

		private void ReadTillEndOfObject(JsonReader reader)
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
#endregion

		/// <inheritdoc />
		protected override EntityState DefaultValue => new EntityState();
	}
}
