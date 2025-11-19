using System.Linq;
using Core.Blueprints;
using Core.ECS.Systems;
using Core.Events;
using Core.Logging;
using NUnit.Framework;
using ILogger = Core.Logging.ILogger;

namespace Core.ECS.Test
{
	public class BlueprintBasedEcsTest
	{
		[Test]
		public void System_Registration_Supports_Dependency_Injection()
		{
			var ecs = new TestEcs(new BlueprintCatalog(Enumerable.Empty<BlueprintDefinition>()));

			ecs.RegisterSystem<EmptySystem>();

			ecs.RegisterSystem<DependingSystem>();

			var dependingSystem = ecs.GetSystem<DependingSystem>();

			Assert.NotNull(dependingSystem.emptySystem);
		}

		private class DependingSystem : ISystem
		{
			public readonly EmptySystem emptySystem;

			public DependingSystem(EmptySystem emptySystem)
			{
				this.emptySystem = emptySystem;
			}
		}

		private class EmptySystem : ISystem { }

		private class TestEcs : BlueprintBasedEcs<TestEcs, int>
		{
			/// <inheritdoc />
			public TestEcs(BlueprintCatalog blueprintCatalog) : base(
				blueprintCatalog,
				new DummyEventSender(),
				new DummyLogger()) { }

			private uint lastEntityId;

			protected override EntityId CreateNewId()
			{
				return new EntityId(++lastEntityId);
			}
		}

		private class DummyEventSender : IEventSender
		{
			/// <inheritdoc />
			public void Emit<TEvent>(TEvent typedEvent) { }
		}

		private class DummyLogger : ILogger
		{
			/// <inheritdoc />
			public ILogChannel Debug { get; }
			/// <inheritdoc />
			public ILogChannel Info { get; }
			/// <inheritdoc />
			public ILogChannel Warning { get; }
			/// <inheritdoc />
			public ILogChannel Error { get; }
			/// <inheritdoc />
			public ILogChannel Exception { get; }
		}
	}
}
