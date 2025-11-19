using System;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.ECS.States.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="EcsStateId"/>s.
	/// </summary>
	public class EcsStateIdConverter : JsonConverter<EcsStateId>
	{
		private const string InvalidMarker = "Invalid";

		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, EcsStateId value, JsonSerializer serializer)
		{
			if (value == EcsStateId.Invalid)
			{
				writer.WriteValue(InvalidMarker);
				return;
			}

			writer.WriteValue(value.StringValue);
		}

		/// <inheritdoc />
		public override EcsStateId ReadJson(
			JsonReader reader,
			Type objectType,
			EcsStateId ecsStateId,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String)
			{
				throw new JsonSerializationException(
					$"Unable to deserialize into {nameof(ecsStateId)}. Expected string but got {reader.Value}.");
			}

			string value = (string)reader.Value;
			return value == InvalidMarker ? EcsStateId.Invalid : new EcsStateId(value);
		}

		/// <inheritdoc />
		protected override EcsStateId DefaultValue => new EcsStateId();

		protected virtual string GetBlueprintName(EcsStateId id)
		{
			return string.Empty;
		}
	}
}
