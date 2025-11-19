using System;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Core.Blueprints.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="BlueprintId"/>s.<br/>
	/// This converter allows its implementations to provide the name of the blueprint in order to improve the readability of the serialized id.<br/>
	/// You need to override the <see cref="GetBlueprintName"/> method to provide the name during serialization.
	/// </summary>
	/// <remarks>
	/// The blueprint name will be ignored when deserializing the id.<br/>
	/// Deserialization always works, no matter if the id was serialized with a name or not.
	/// </remarks>
	public class BlueprintIdConverter : JsonConverter<BlueprintId>
	{
		private const string BlueprintFormat = "({0}) {1}";
		private const string SplitCharacter = ") ";

		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, BlueprintId value, JsonSerializer serializer)
		{
			if (value == BlueprintId.Invalid)
			{
				writer.WriteValue(nameof(BlueprintId.Invalid));
				return;
			}

			string name = GetBlueprintName(value);
			if (string.IsNullOrEmpty(name))
			{
				writer.WriteValue(value.StringValue);
				return;
			}

			string formattedValue = string.Format(BlueprintFormat, name, value.StringValue);
			writer.WriteValue(formattedValue);
		}

		/// <inheritdoc />
		public override BlueprintId ReadJson(
			JsonReader reader,
			Type objectType,
			BlueprintId BlueprintId,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String)
			{
				throw new JsonSerializationException(
					$"Unable to deserialize into {nameof(BlueprintId)}. Expected string but got {reader.Value}.");
			}

			string value = (string)reader.Value;
			string[] deformattedValue = value.Split(SplitCharacter);

			if (deformattedValue.Length == 2) { }
			string idValue = deformattedValue.Length == 1 ? deformattedValue[0] : deformattedValue[1];
			return idValue == nameof(BlueprintId.Invalid) ? BlueprintId.Invalid : new BlueprintId(idValue);
		}

		/// <inheritdoc />
		protected override BlueprintId DefaultValue => new BlueprintId();

		protected virtual string GetBlueprintName(BlueprintId id)
		{
			return string.Empty;
		}
	}
}
