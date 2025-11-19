using System;
using System.Collections.Generic;
using Core.Serialization;
using NUnit.Framework;
using Core.Serialization.Json;
using Newtonsoft.Json;

namespace Core.Test.Serialization.Json
{
	public class JsonSerializerTest
	{
		[Test]
		public void Member_Type_Field_Only_Includes_Fields()
		{
			var configuration = new JsonSerializerConfiguration
			{
				MemberTypeSerialization = MemberTypeSerialization.Fields
			};
			var serializer = new Core.Serialization.Json.JsonSerializer(configuration);

			string expected = "{\"StringField\":\"ExampleValue\"}";

			var testClass = new SimpleTestClass
			{
				StringField = "ExampleValue",
				StringProperty = "ExampleValue",
			};
			string serialized = serializer.Serialize(testClass);

			Assert.AreEqual(true, serialized.Contains("StringField"));
			Assert.AreEqual(false, serialized.Contains("StringProperty"));
		}

		[Test]
		public void Member_Type_Property_Only_Includes_Properties()
		{
			var configuration = new JsonSerializerConfiguration
			{
				MemberTypeSerialization = MemberTypeSerialization.Properties
			};
			var serializer = new Core.Serialization.Json.JsonSerializer(configuration);

			var testClass = new SimpleTestClass
			{
				StringField = "ExampleValue",
				StringProperty = "ExampleValue",
			};
			string serialized = serializer.Serialize(testClass);

			Assert.AreEqual(true, serialized.Contains("StringProperty"));
			Assert.AreEqual(false, serialized.Contains("StringField"));
		}

		[Test]
		public void Ignored_Types_Are_Ignored()
		{
			var configuration = new JsonSerializerConfiguration
			{
				MemberTypeSerialization = MemberTypeSerialization.Fields,
				IgnoreTypes = new HashSet<Type>
				{
					typeof(int)
				}
			};
			var serializer = new Core.Serialization.Json.JsonSerializer(configuration);

			var testClass = new SimpleTestClass2
			{
				StringField = "ExampleValue",
				IntField = 12,
			};
			string serialized = serializer.Serialize(testClass);

			Assert.AreEqual(false, serialized.Contains("IntField"));
		}

		[Test]
		public void Json_Converter_Can_Be_Used_For_Serialization()
		{
			var configuration = new JsonSerializerConfiguration
			{
				MemberTypeSerialization = MemberTypeSerialization.Fields,
				Converters = new List<JsonConverter>
				{
					new SimpleTestStructConverter()
				}
			};
			var serializer = new Core.Serialization.Json.JsonSerializer(configuration);

			string expected = "\"ExampleValue\"";

			var testStruct = new SimpleTestStruct("ExampleValue");
			string serialized = serializer.Serialize(testStruct);

			Assert.AreEqual(expected, serialized);
		}

		[Test]
		public void Json_Converter_Can_Be_Used_For_Deserialization()
		{
			var configuration = new JsonSerializerConfiguration
			{
				MemberTypeSerialization = MemberTypeSerialization.Fields,
				Converters = new List<JsonConverter>
				{
					new SimpleTestStructConverter()
				}
			};
			var serializer = new Core.Serialization.Json.JsonSerializer(configuration);

			string serialized = "\"ExampleValue\"";
			var testStruct = serializer.Deserialize<SimpleTestStruct>(serialized);

			Assert.AreEqual("ExampleValue", testStruct.Value);
		}

		//

		private class SimpleTestClass
		{
			public string StringField;
			public string StringProperty { get; set; }
		}

		//

		private class SimpleTestClass2
		{
			public string StringField;
			public int IntField;
		}

		//

		private struct SimpleTestStruct
		{
			public string Value;

			public SimpleTestStruct(string value)
			{
				Value = value;
			}
		}

		public class SimpleTestStructConverter : JsonConverter
		{
			/// <inheritdoc />
			public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
			{
				writer.WriteValue(((SimpleTestStruct)value).Value);
			}

			/// <inheritdoc />
			public override object ReadJson(
				JsonReader reader,
				Type objectType,
				object existingValue,
				Newtonsoft.Json.JsonSerializer serializer)
			{
				if (objectType == typeof(SimpleTestStruct))
				{
					return new SimpleTestStruct(reader.Value.ToString());
				}

				return null;
			}

			/// <inheritdoc />
			public override bool CanConvert(Type objectType)
			{
				return objectType == typeof(SimpleTestStruct);
			}
		}
	}
}
