using System;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.Localization.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="LocaKey"/>s.<br/>
	/// </summary>
	public class LocaKeyConverter : JsonConverter<LocaKey>
	{
		private const string InvalidMarker = "Invalid";

		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, LocaKey value, JsonSerializer serializer)
		{
			if (value == LocaKey.Invalid)
			{
				writer.WriteValue(InvalidMarker);
				return;
			}

			writer.WriteValue(value.StringValue);
		}

		/// <inheritdoc />
		public override LocaKey ReadJson(
			JsonReader reader,
			Type objectType,
			LocaKey locaKey,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String)
			{
				throw new JsonSerializationException(
					$"Unable to deserialize into {nameof(LocaKey)}. Expected string but got {reader.Value}.");
			}

			string value = (string)reader.Value;
			return value == InvalidMarker ? LocaKey.Invalid : new LocaKey(value);
		}

		/// <inheritdoc />
		protected override LocaKey DefaultValue => new LocaKey();
	}
}
