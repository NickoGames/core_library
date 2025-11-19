using System;
using System.Collections.Generic;
using System.Reflection;
using Core.Blueprints.Inheritance;
using Core.Blueprints.Inheritance.Serialization;
using NUnit.Framework;
using Core.Logging;
using Core.Serialization;
using ILogger = Core.Logging.ILogger;
using JsonSerializer = Core.Serialization.Json.JsonSerializer;

namespace Core.Blueprints.Test
{
    public class BlueprintCatalogConverterTests
    {
        [Test]
        public void FullConversion()
        {
            // serializer for the ecs 
            var serializer = new JsonSerializer(
                new[]
                {
                    typeof(BlueprintId).Assembly
                },
                new[]
                {
	                new InheritanceBlueprintConverter(new TestLogger(), GetType().Assembly),
                });

            // create a test collection of blueprints
            IEnumerable<InheritanceBlueprintDefinition> blueprints = CreateBlueprints();

            // serializes the catalog and creates the blueprint source
            // (in the editor they come from files or text assets)
            IEnumerable<string> serializedBlueprints = SerializeBlueprints(blueprints, serializer);
            TestBlueprintLoader blueprintLoader = new TestBlueprintLoader(serializedBlueprints, serializer);

            IEnumerable<InheritanceBlueprintDefinition> loadedBlueprints = blueprintLoader.LoadBlueprints();

            // converter to convert into the final blueprint catalog
            BlueprintCatalog convertedCatalog = BlueprintCatalogConverter.Convert(loadedBlueprints);

            bool foundBlueprint1 = convertedCatalog.TryGetBlueprint(new BlueprintId("Blueprint1"), out IBlueprint blueprint1);
            bool foundBlueprint2 = convertedCatalog.TryGetBlueprint(new BlueprintId("Blueprint2"), out IBlueprint blueprint2);

            // where the blueprint in the catalog?
            Assert.True(foundBlueprint1);
            Assert.True(foundBlueprint2);

            // are the names loaded properly?
            Assert.AreEqual(blueprint1.Name, "Blueprint1");
            Assert.AreEqual(blueprint2.Name, "Blueprint2");

            bool foundComponentOnBlueprint1 =
                blueprint1.TryGetComponent(out IProduceResourceDefinition componentOnBlueprint1);
            bool foundComponentOnBlueprint2 =
                blueprint2.TryGetComponent(out IConsumeEnergyDefinition componentOnBlueprint2);

            // do the blueprints have their component?
            Assert.True(foundComponentOnBlueprint1);
            Assert.True(foundComponentOnBlueprint2);

            // do the components have the values set in the blueprint? (set when creating the catalog in CreateBlueprints())
            Assert.AreEqual("Wood", componentOnBlueprint1.ResourceName);
            Assert.AreEqual(0, componentOnBlueprint1.ProductionSpeed);

            Assert.AreEqual(100, componentOnBlueprint2.ConsumeSpeed);
            Assert.AreEqual(Array.Empty<int>(), componentOnBlueprint2.SpecialSlotIds);

            // get child
            bool foundBlueprint2Child = convertedCatalog.TryGetBlueprint(new BlueprintId("Blueprint2.c1"), out IBlueprint blueprint2Child);
            Assert.True(foundBlueprint2Child);

            // inherited component
            bool foundComponentOnBlueprint2Child =
                blueprint2Child.TryGetComponent(out IConsumeEnergyDefinition componentOnBlueprint2Child);
            Assert.True(foundComponentOnBlueprint2Child);

            // inherited value "ConsumeSpeed" from parent
            Assert.AreEqual(componentOnBlueprint2.ConsumeSpeed, componentOnBlueprint2Child.ConsumeSpeed);

            // has its own override value "SpecialSlotIds" with 2 slots
            Assert.AreEqual(2, componentOnBlueprint2Child.SpecialSlotIds.Length);

            // get variant 
            bool foundVariantBlueprint1 = blueprint1.TryGetVariant(new VariantId("Blueprint1_Variant"), out IBlueprint blueprint1Variant);
            Assert.True(foundVariantBlueprint1);

            // inherited component
            bool foundComponentOnBlueprint1Variant =
                blueprint1Variant.TryGetComponent(out IProduceResourceDefinition componentOnBlueprint1Variant);
            Assert.True(foundComponentOnBlueprint1Variant);

            // has its own override value "ResourceName"
            Assert.AreEqual("Stone", componentOnBlueprint1Variant.ResourceName);

        }

        private IEnumerable<InheritanceBlueprintDefinition> CreateBlueprints()
        {
            var blueprint1 = new InheritanceBlueprintDefinition
            {
                definition = new BlueprintDefinition
                {
	                id = new BlueprintId("Blueprint1"),
	                name = "Blueprint1",
	                components = new IComponentDefinition[]
	                {
		                new ProduceResourceDefinition
		                {
			                resourceName = "Wood",
		                },
	                }
                },
                setFields = new HashSet<FieldInfo>
                {
	                typeof(ProduceResourceDefinition).GetField(nameof(ProduceResourceDefinition.resourceName))
                }
            };

            var blueprint1Variant = new InheritanceBlueprintDefinition
            {
	            definition = new BlueprintDefinition
	            {
                    id = new BlueprintId("Blueprint2.v1"),
	                parentId = blueprint1.definition.id,
	                variantId = new VariantId("Blueprint1_Variant"),
	                name = "Blueprint1 Variant",
	                components = new IComponentDefinition[]
	                {
		                new ProduceResourceDefinition
		                {
			                resourceName = "Stone",
		                },
                    }
	            },
                setFields = new HashSet<FieldInfo>
                {
	                typeof(ProduceResourceDefinition).GetField(nameof(ProduceResourceDefinition.resourceName))
                }
            };

            var blueprint2 = new InheritanceBlueprintDefinition
            {
	            definition = new BlueprintDefinition
	            {
                    id = new BlueprintId("Blueprint2"),
	                name = "Blueprint2",
	                components = new IComponentDefinition[]
	                {
		                new ConsumeEnergyDefinition
		                {
			                consumeSpeed = 100
		                },
		            }
                },
                setFields = new HashSet<FieldInfo>
                {
                    typeof(ConsumeEnergyDefinition).GetField(nameof(ConsumeEnergyDefinition.consumeSpeed))
                }
            };

            var blueprint2Child = new InheritanceBlueprintDefinition
            {
	            definition = new BlueprintDefinition
	            {
                    id = new BlueprintId("Blueprint2.c1"),
	                name = "Blueprint2 Child",
	                parentId = blueprint2.definition.id,
	                components = new IComponentDefinition[]
	                {
		                new ConsumeEnergyDefinition
		                {
			                specialSlotIds = new int[] { 0, 1 }
		                },
	                }
	            },
                setFields = new HashSet<FieldInfo>
                {
	                typeof(ConsumeEnergyDefinition).GetField(nameof(ConsumeEnergyDefinition.specialSlotIds))
                }
            };

            return new List<InheritanceBlueprintDefinition>
            {
	            blueprint1,
                blueprint1Variant,
                blueprint2,
                blueprint2Child
            };
        }

        private IEnumerable<string> SerializeBlueprints(IEnumerable<InheritanceBlueprintDefinition> blueprints, JsonSerializer serializer)
        {
            var result = new List<string>();

            foreach (InheritanceBlueprintDefinition blueprintDefinition in blueprints)
            {
                result.Add(serializer.Serialize(blueprintDefinition));
            }

            return result;
        }
    }

    public class TestLogger : ILogger
    {
        /// <inheritdoc />
        public ILogChannel Debug { get; } = new LogChannel(
            x => UnityEngine.Debug.Log(x),
            (x, y) => UnityEngine.Debug.LogFormat(x, y),
            x => UnityEngine.Debug.LogException(x));

        /// <inheritdoc />
        public ILogChannel Info { get; } = new LogChannel(
            x => UnityEngine.Debug.Log(x),
            (x, y) => UnityEngine.Debug.LogFormat(x, y),
            x => UnityEngine.Debug.LogException(x));

        /// <inheritdoc />
        public ILogChannel Warning { get; } = new LogChannel(
            x => UnityEngine.Debug.LogWarning(x),
            (x, y) => UnityEngine.Debug.LogWarningFormat(x, y),
            x => UnityEngine.Debug.LogException(x));

        /// <inheritdoc />
        public ILogChannel Error { get; } = new LogChannel(
            x => UnityEngine.Debug.LogError(x),
            (x, y) => UnityEngine.Debug.LogErrorFormat(x, y),
            x => UnityEngine.Debug.LogException(x));

        /// <inheritdoc />
        public ILogChannel Exception { get; } = new LogChannel(
            x => UnityEngine.Debug.LogError(x),
            (x, y) => UnityEngine.Debug.LogErrorFormat(x, y),
            x => UnityEngine.Debug.LogException(x));

    }

    public class TestBlueprintLoader : IInheritanceBlueprintLoader
    {
        private IEnumerable<string> serializedBlueprints;
        private readonly ISerializer serializer;

        public TestBlueprintLoader(IEnumerable<string> serializedBlueprints, ISerializer serializer)
        {
	        this.serializedBlueprints = serializedBlueprints;
	        this.serializer = serializer;
        }

        /// <inheritdoc />
        public IEnumerable<InheritanceBlueprintDefinition> LoadBlueprints()
        {
	        var result = new List<InheritanceBlueprintDefinition>();
	        foreach (string serializedBlueprint in serializedBlueprints)
	        {
		        result.Add(serializer.Deserialize<InheritanceBlueprintDefinition>(serializedBlueprint));

            }

	        return result;
        }
    }

    #region Testing Components
    public interface IProduceResourceDefinition : IComponentDefinition
    {
        int ProductionSpeed { get; }
        string ResourceName { get; }
        List<string> VillagerSlots { get; }
        int[] SpecialSlotIds { get; }
    }

    public class ProduceResourceDefinition : IProduceResourceDefinition
    {
        /// <inheritdoc />
        public Type ReadOnlyType => typeof(IProduceResourceDefinition);

        /// <inheritdoc />
        public int ProductionSpeed => productionSpeed;
        /// <inheritdoc />
        public string ResourceName => resourceName;
        /// <inheritdoc />
        public List<string> VillagerSlots => villagerSlots;
        /// <inheritdoc />
        public int[] SpecialSlotIds => specialSlotIds;

        public int productionSpeed;
        public string resourceName;
        public List<string> villagerSlots = new List<string>();
        private int[] specialSlotIds = Array.Empty<int>();
    }

    public interface IConsumeEnergyDefinition : IComponentDefinition
    {
        int ConsumeSpeed { get; }
        int[] SpecialSlotIds { get; }
    }

    public class ConsumeEnergyDefinition : IConsumeEnergyDefinition
    {
        /// <inheritdoc />
        public Type ReadOnlyType => typeof(IConsumeEnergyDefinition);

        /// <inheritdoc />
        public int ConsumeSpeed => consumeSpeed;
        /// <inheritdoc />
        public int[] SpecialSlotIds => specialSlotIds;

        public int consumeSpeed;
        public int[] specialSlotIds = Array.Empty<int>();
    }
    #endregion
}
