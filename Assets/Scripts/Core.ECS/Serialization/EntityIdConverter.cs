using System;
using System.Reflection;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.ECS.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="EntityId"/>s.
	/// </summary>
	public class EntityIdConverter : JsonConverter<EntityId>
	{
		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, EntityId value, JsonSerializer serializer)
		{
			if (value == EntityId.Invalid)
			{
				writer.WriteValue(nameof(EntityId.Invalid));
				return;
			}

			writer.WriteValue(value.UIntValue);
		}

		/// <inheritdoc />
		public override EntityId ReadJson(
			JsonReader reader,
			Type objectType,
			EntityId existingEntityId,
			JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.String)
			{
				string stringValue = (string)reader.Value;
				if (stringValue == nameof(EntityId.Invalid))
				{
					return EntityId.Invalid;
				}
			}

			if (reader.TokenType != JsonToken.Integer)
			{
				throw new JsonSerializationException(
					$"Unable to deserialize into {nameof(EntityId)}. Expected Integer but got {reader.TokenType}.");
			}

			return new EntityId((uint)(long)reader.Value);
		}

		/// <inheritdoc />
		protected override EntityId DefaultValue => new EntityId();
	}
}
