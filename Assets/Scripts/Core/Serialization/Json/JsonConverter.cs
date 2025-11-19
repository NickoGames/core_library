using System;
using Newtonsoft.Json;

namespace Core.Serialization.Json
{
	/// <summary>
	/// Typed version of Newtonsoft's <see cref="JsonConverter"/>.<br/>
	/// Also takes care of proper default value handling;
	/// </summary>
	public abstract class JsonConverter<TType> : JsonConverter
	{
		/// <inheritdoc />
		public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
		{
			WriteJson(writer, (TType)value, serializer);
		}

		/// <inheritdoc cref="WriteJson(JsonWriter,object,Newtonsoft.Json.JsonSerializer)"/>
		public abstract void WriteJson(JsonWriter writer, TType value, Newtonsoft.Json.JsonSerializer serializer);

		/// <inheritdoc />
		public override object ReadJson(
			JsonReader reader,
			Type objectType,
			object existingValue,
			Newtonsoft.Json.JsonSerializer serializer)
		{
			return ReadJson(reader, objectType, existingValue != null ? (TType)existingValue : DefaultValue, serializer);
		}

		/// <inheritdoc cref="ReadJson(JsonReader,Type,object,Newtonsoft.Json.JsonSerializer)"/>
		public abstract TType ReadJson(
			JsonReader reader,
			Type objectType,
			TType existingValue,
			Newtonsoft.Json.JsonSerializer serializer);

		/// <inheritdoc />
		public override bool CanConvert(Type objectType)
		{
			return objectType == typeof(TType);
		}

		/// <summary>
		/// The default value that shall be used if no data is read.
		/// </summary>
		protected abstract TType DefaultValue { get; }
	}
}
