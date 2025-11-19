using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Inheritance.Serialization;
using Core.ECS;
using JsonSerializer = Core.Serialization.Json.JsonSerializer;

namespace Core.Blueprints.Test
{
    public class InheritanceBlueprintConverterTests
    {
	    [Test]
	    public static void Converter_Serializes_Definition_Fields()
	    {
			JsonSerializer serializer = CreateSerializer();

			var blueprint = new InheritanceBlueprintDefinition
		    {
			    definition = new BlueprintDefinition
			    {
				    id = new BlueprintId("1"),
				    parentId = new BlueprintId("2"),
				    variantId = new VariantId("3"),
				    components = Array.Empty<IComponentDefinition>(),
			    },
                setFields = new HashSet<FieldInfo>()
		    };

		    string serialized = serializer.Serialize(blueprint);

		    Assert.AreEqual(true, serialized.Contains("id"));
		    Assert.AreEqual(true, serialized.Contains("parentId"));
		    Assert.AreEqual(true, serialized.Contains("variantId"));
		    Assert.AreEqual(true, serialized.Contains("components"));
		    Assert.AreEqual(false, serialized.Contains("setFields"));
        }

	    [Test]
	    public static void Converter_Deserializes_Definition_Fields()
	    {
			JsonSerializer serializer = CreateSerializer();

			var blueprintId = new BlueprintId("1");
		    var parentId = new BlueprintId("2");
		    var variantId = new VariantId("3");

		    var blueprint = new InheritanceBlueprintDefinition
		    {
			    definition = new BlueprintDefinition
			    {
				    id = blueprintId,
				    parentId = parentId,
				    variantId = variantId,
				    components = Array.Empty<IComponentDefinition>(),
			    },
			    setFields = new HashSet<FieldInfo>()
		    };

		    string serialized = serializer.Serialize(blueprint);
		    var deserialized = serializer.Deserialize<InheritanceBlueprintDefinition>(serialized);

		    Assert.AreEqual(blueprintId, deserialized.definition.id);
		    Assert.AreEqual(parentId, deserialized.definition.parentId);
		    Assert.AreEqual(variantId, deserialized.definition.variantId);
		    Assert.AreEqual(0, deserialized.definition.components.Length);
	    }

		[Test]
        public static void Converter_Only_Serializes_Set_Fields()
        {
            JsonSerializer serializer = CreateSerializer();

			var blueprint = new InheritanceBlueprintDefinition
            {
                definition = new BlueprintDefinition
                {
                    id = new BlueprintId("1"),
                    parentId = new BlueprintId("2"),
                    variantId = new VariantId("3"),
                    components = new IComponentDefinition[]
                    {
                        new ExampleEntityComponentDefinition()
                    }
                },
                setFields = new HashSet<FieldInfo>
                {
                    typeof(ExampleEntityComponentDefinition).GetField(nameof(ExampleEntityComponentDefinition.intField))
                }
            };

            string serialized = serializer.Serialize(blueprint);

            Assert.AreEqual(true, serialized.Contains("intField"));
            Assert.AreEqual(false, serialized.Contains("stringField"));
        }

        [Test]
        public static void Converter_Deserializes_Saved_Fields()
        {
			JsonSerializer serializer = CreateSerializer();

			var blueprint = new InheritanceBlueprintDefinition
            {
	            definition = new BlueprintDefinition
	            {
		            id = new BlueprintId("1"),
		            parentId = new BlueprintId("2"),
		            variantId = new VariantId("3"),
		            components = new IComponentDefinition[]
		            {
			            new ExampleEntityComponentDefinition
			            {
				            intField = 12,
				            stringArrayField = new[]
				            {
					            "value 1",
					            "value 2"
				            }
			            }
                    }
	            },
	            setFields = new HashSet<FieldInfo>
	            {
		            typeof(ExampleEntityComponentDefinition).GetField(
			            nameof(ExampleEntityComponentDefinition.intField)),
		            typeof(ExampleEntityComponentDefinition).GetField(
			            nameof(ExampleEntityComponentDefinition.stringArrayField))
	            }
            };

            string serialized = serializer.Serialize(blueprint);
            var deserialized = serializer.Deserialize<InheritanceBlueprintDefinition>(serialized);
            var deserializedComponent = (ExampleEntityComponentDefinition)deserialized.definition.components[0];

            Assert.AreEqual(12, deserializedComponent.intField);

            Assert.AreEqual(2, deserializedComponent.stringArrayField.Length);
            Assert.AreEqual("value 1", deserializedComponent.stringArrayField[0]);
            Assert.AreEqual("value 2", deserializedComponent.stringArrayField[1]);

            Assert.AreEqual(null, deserializedComponent.stringField);
        }


        private static JsonSerializer CreateSerializer()
        {
	        return new JsonSerializer(
		        new List<Assembly>
		        {
			        typeof(HashCode).Assembly,
			        typeof(Blueprint).Assembly,
			        typeof(EntityId).Assembly,
		        }
		        ,
		        new List<Newtonsoft.Json.JsonConverter>
		        {
					new InheritanceBlueprintConverter(new TestLogger(), typeof(InheritanceBlueprintConverterTests).Assembly)
				});
		}

        public interface IExampleEntityComponentDefinition : IComponentDefinition
        { }

        public class ExampleEntityComponentDefinition : IExampleEntityComponentDefinition
        {
            public string stringField;
            public string[] stringArrayField;
            public int intField;

            /// <inheritdoc />
            public Type ReadOnlyType => typeof(IExampleEntityComponentDefinition);
        }
    }
}
