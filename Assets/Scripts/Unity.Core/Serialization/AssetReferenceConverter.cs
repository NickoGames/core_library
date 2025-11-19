using System;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;
using UnityEngine.AddressableAssets;

namespace Unity.Core.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing all implementations of the <see cref="AssetReference"/>.
	/// </summary>
	public class AssetReferenceConverter : JsonConverter
	{
		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			var asstReference = (AssetReference)value;
			string guid = asstReference.AssetGUID;
			writer.WriteValue(guid);
		}

		/// <inheritdoc />
		public override object ReadJson(
			JsonReader reader,
			Type objectType,
			object existingValue,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String &&
			    reader.TokenType != JsonToken.Null)
			{
				throw new JsonException($"Expected {nameof(JsonToken.String)} but got {reader.TokenType}.");
			}

			string guid = (string)reader.Value;
			return Activator.CreateInstance(objectType, guid);
		}

		/// <inheritdoc />
		public override bool CanConvert(Type objectType)
		{
			return objectType.IsSubclassOf(typeof(AssetReference));
		}
	}
}
