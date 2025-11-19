using System;
using System.Reflection;
using Core.Serialization.Json;
using Newtonsoft.Json;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Unity.Core.Serialization
{
	/// <summary>
	/// Capable of serializing and deserializing <see cref="FolderPath"/>s.
	/// </summary>
	public class FolderPathConverter : JsonConverter<FolderPath>
	{
		private const string InvalidMarker = "";

		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, FolderPath value, JsonSerializer serializer)
		{
			var pathField = typeof(FolderPath).GetField("stringPath", BindingFlags.Instance | BindingFlags.NonPublic);
			object stringValue = pathField.GetValue(value);

			writer.WriteValue(stringValue);
		}

		/// <inheritdoc />
		public override FolderPath ReadJson(
			JsonReader reader,
			Type objectType,
			FolderPath folderPath,
			JsonSerializer serializer)
		{
			if (reader.TokenType != JsonToken.String)
			{
				return new FolderPath(string.Empty);
			}

			string value = reader.Value.ToString();
			return new FolderPath(value);
		}

		/// <inheritdoc />
		protected override FolderPath DefaultValue => new FolderPath();
	}
}
