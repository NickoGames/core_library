using System;
using System.Reflection;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.Blueprints.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="VariantId"/>s.
	/// </summary>
	public class VariantIdConverter : JsonConverter<VariantId>
	{
		private static readonly FieldInfo _idField = typeof(VariantId).GetField(
			"id",
			BindingFlags.Instance | BindingFlags.NonPublic);

		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, VariantId value, JsonSerializer serializer)
		{
			object intValue = _idField.GetValue(value);
			writer.WriteValue(intValue);
		}

		/// <inheritdoc />
		public override VariantId ReadJson(
			JsonReader reader,
			Type objectType,
			VariantId existingVariantId,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String)
			{
				throw new JsonSerializationException(
					$"Unable to deserialize into {nameof(VariantId)}. Expected string but got {reader.Value}.");
			}

			return new VariantId((string)reader.Value);
		}

		/// <inheritdoc />
		protected override VariantId DefaultValue => new VariantId();
	}
}
