using System;
using System.Collections.Generic;
using Core.Dependency;
using NUnit.Framework;

namespace Core.Test.Dependency
{
	public class DependencyContainerTest
	{
		[Test]
		public void Can_Inject_Bindings_Into_Existing_Object()
		{
			var testDependency = new TestDependency();
			var anotherTestDependency = new AnotherTestDependency();

			var simpleTestClass = new SimpleTestClass();

			var dependencyContainer = new DependencyContainer();

			Assert.Throws<InvalidOperationException>(() => dependencyContainer.Inject(simpleTestClass));

			dependencyContainer.Bind<TestDependency>().To(testDependency);
			dependencyContainer.Bind<AnotherTestDependency>().To(anotherTestDependency);

			dependencyContainer.Inject(simpleTestClass);

			Assert.AreEqual(simpleTestClass.TestDependency, testDependency);
			Assert.AreEqual(simpleTestClass.AnotherTestDependency, anotherTestDependency);
		}
		
		[Test]
		public void Can_Inject_Arguments_Into_Existing_Object()
		{
			var simpleTestClass = new SimpleTestClass();
			var testDependency = new TestDependency();
			var anotherTestDependency = new AnotherTestDependency();

			var dependencyContainer = new DependencyContainer();

			dependencyContainer.Inject(simpleTestClass, testDependency, anotherTestDependency);
			dependencyContainer.Inject(simpleTestClass, anotherTestDependency, this, testDependency);

			Assert.AreEqual(simpleTestClass.TestDependency, testDependency);
			Assert.AreEqual(simpleTestClass.AnotherTestDependency, anotherTestDependency);
			Assert.Throws<InvalidOperationException>(
				() => dependencyContainer.Inject(simpleTestClass, testDependency));
		}

		[Test]
		public void Can_Inject_Bindings_Recursively_Of_Existing_Object()
		{
			var dependencyContainer = new DependencyContainer();
			dependencyContainer.Bind<CallCounter>().To(new CallCounter());

			var nestingTestClass = new NestingTestClass();

			dependencyContainer.Inject(nestingTestClass);

			Assert.AreEqual(1, nestingTestClass.ConstructCallIndex);
			Assert.AreEqual(2, nestingTestClass.nestedClasses[0].ConstructCallIndex);
			Assert.AreEqual(3, nestingTestClass.nestedClasses[1].ConstructCallIndex);
		}

		[Test]
		public void Can_Inject_And_Run_Multiple_Methods_Hierarchically_Of_Existing_Object()
		{
			var testDependency = new TestDependency();
			var anotherTestDependency = new AnotherTestDependency();

			var dependencyContainer = new DependencyContainer();
			dependencyContainer.Bind<TestDependency>().To(testDependency);
			dependencyContainer.Bind<AnotherTestDependency>().To(anotherTestDependency);

			var callCounter = new CallCounter();

			var inheritedTestClass = new InheritedTestClass(callCounter);

			dependencyContainer.Inject(inheritedTestClass);
			
			Assert.AreEqual(inheritedTestClass.TestDependency, testDependency);
			Assert.AreEqual(inheritedTestClass.AnotherTestDependency, anotherTestDependency);

			Assert.AreEqual(1, inheritedTestClass.BaseConstructCallIndex);
			Assert.AreEqual(2, inheritedTestClass.InheritedConstructCallIndex);
		}

		[Test]
		public void Can_Create_New_Object()
		{
			var dependencyContainer = new DependencyContainer();

			var constructorTestClass = dependencyContainer.Create<EmptyConstructorTestClass>();

			Assert.NotNull(constructorTestClass);
		}

		[Test]
		public void Can_Inject_Bindings_When_Creating_New_Object()
		{
			var testDependency = new TestDependency();
			var anotherTestDependency = new AnotherTestDependency();

			var dependencyContainer = new DependencyContainer();
			dependencyContainer.Bind<TestDependency>().To(testDependency);
			dependencyContainer.Bind<AnotherTestDependency>().To(anotherTestDependency);

			var constructorTestClass = dependencyContainer.Create<ConstructorTestClass>();

			Assert.AreEqual(constructorTestClass.TestDependency, testDependency);
			Assert.AreEqual(constructorTestClass.AnotherTestDependency, anotherTestDependency);
		}

		[Test]
		public void Can_Create_Lazy_Bindings()
		{
			var dependencyContainer = new DependencyContainer();
			dependencyContainer.Bind<TestDependency>().To<TestDependency>();
			dependencyContainer.Bind<AnotherTestDependency>().To<AnotherTestDependency>();

			var constructorTestClass = dependencyContainer.Create<ConstructorTestClass>();

			Assert.NotNull(constructorTestClass.TestDependency);
			Assert.NotNull(constructorTestClass.AnotherTestDependency);

			var testDependency = dependencyContainer.Resolve<TestDependency>();

			// only one copy, no matter how often a dependency is resolved.
			Assert.AreEqual(constructorTestClass.TestDependency, testDependency);
		}

		[Test]
		public void Can_Resolve_Multiple_Bindings_To_A_Single_Instance()
		{
			var container = new DependencyContainer();

			var instance = new MultiInheritanceTestClass();

			container.Bind<ITestInterface1, ITestInterface2>().To(instance);

			Assert.IsFalse(container.TryResolve<MultiInheritanceTestClass>(out _));
			Assert.IsTrue(container.TryResolve(out ITestInterface1 interface1));
			Assert.IsTrue(container.TryResolve(out ITestInterface2 interface2));

			Assert.AreEqual(interface1, instance);
			Assert.AreEqual(interface2, instance);
		}

		[Test]
		public void Can_Resolve_Multiple_Bindings_To_A_Lazy_Instance()
		{
			var container = new DependencyContainer();

			container.Bind<ITestInterface1, ITestInterface2>().To<MultiInheritanceTestClass>();

			Assert.IsFalse(container.TryResolve<MultiInheritanceTestClass>(out _));
			Assert.IsTrue(container.TryResolve(out ITestInterface1 interface1));
			Assert.IsTrue(container.TryResolve(out ITestInterface2 interface2));

			Assert.AreEqual(interface1, interface2);
		}

		[Test]
		public void Can_Resolve_Bindings_From_Parent_Container_But_Not_From_Child_Containers()
		{
			var parentContainer = new DependencyContainer();
			parentContainer.Bind<TestDependency>().To<TestDependency>();

			var childContainer = parentContainer.CreateChildContainer();
			childContainer.Bind<AnotherTestDependency>().To<AnotherTestDependency>();

			Assert.IsTrue(parentContainer.TryResolve<TestDependency>(out _));
			Assert.IsFalse(parentContainer.TryResolve<AnotherTestDependency>(out _));

			Assert.IsTrue(childContainer.TryResolve<TestDependency>(out _));
			Assert.IsTrue(childContainer.TryResolve<AnotherTestDependency>(out _));
		}

		[Test]
		public void Can_Resolve_Bindings_To_A_Creator_Function()
		{
			var parentContainer = new DependencyContainer();
			parentContainer.Bind<TestDependency>().To(CreateTestDependency);
			parentContainer.Bind<ITestInterface1, ITestInterface2>().To(CreateMultiInheritanceTestClass);
			
			Assert.IsTrue(parentContainer.TryResolve<TestDependency>(out var testInstance1));
			Assert.IsTrue(parentContainer.TryResolve<TestDependency>(out var testInstance2));

			Assert.AreEqual(testInstance1, testInstance2);
			
			Assert.IsTrue(parentContainer.TryResolve<ITestInterface1>(out var testInterface1));
			Assert.IsTrue(parentContainer.TryResolve<ITestInterface2>(out var testInterface2));

			Assert.AreEqual(testInterface1, testInterface2);
		}

		[Test]
		public void Can_Inject_Out_Parameters_Into_Children()
		{
			var outTestClass = new OutTestClass();

			var dependencyContainer = new DependencyContainer();

			dependencyContainer.Inject(outTestClass);

			Assert.AreEqual(outTestClass.OutClass, outTestClass.Child.OutDependency);

			// The OutClass has not been added to the parent DependencyContainer
			Assert.Throws(typeof(InvalidOperationException), () => dependencyContainer.Resolve<OutClass>());
		}

		private class SimpleTestClass
		{
			public TestDependency TestDependency;
			public AnotherTestDependency AnotherTestDependency;

			[Construct]
			public void Construct(TestDependency testDependency, AnotherTestDependency anotherTestDependency)
			{
				TestDependency = testDependency;
				AnotherTestDependency = anotherTestDependency;
			}
		}

		private class NestingTestClass
		{
			public readonly List<NestedTestClass> nestedClasses = new List<NestedTestClass>
				{new NestedTestClass(), new NestedTestClass()};

			public int ConstructCallIndex { get; private set; }

			[Construct]
			private IList<NestedTestClass> Construct(CallCounter callCounter)
			{
				ConstructCallIndex = callCounter.Next;

				return nestedClasses;
			}
		}

		private class NestedTestClass
		{
			public int ConstructCallIndex { get; private set; }

			[Construct]
			private void Construct(CallCounter callCounter)
			{
				ConstructCallIndex = callCounter.Next;
			}
		}

		private abstract class BaseTestClass
		{
			public int BaseConstructCallIndex { get; private set; }

			public CallCounter CallCounter { get; }
			public TestDependency TestDependency;

			protected BaseTestClass(CallCounter callCounter)
			{
				CallCounter = callCounter;
			}

			[Construct]
			public void BaseConstruct(TestDependency testDependency, AnotherTestDependency anotherTestDependency)
			{
				BaseConstructCallIndex = CallCounter.Next;

				TestDependency = testDependency;
			}
		}

		private class InheritedTestClass : BaseTestClass
		{
			public int InheritedConstructCallIndex { get; private set; }

			public AnotherTestDependency AnotherTestDependency;

			public InheritedTestClass(CallCounter callCounter) : base(callCounter) { }

			[Construct]
			public void InheritedConstruct(AnotherTestDependency anotherTestDependency)
			{
				InheritedConstructCallIndex = CallCounter.Next;

				AnotherTestDependency = anotherTestDependency;
			}
		}

		private class OutTestClass
		{
			public OutClass OutClass { get; } = new OutClass();

			public ChildTestClass Child { get; } = new ChildTestClass();

			[Construct]
			public ChildTestClass Construct(out OutClass outClass)
			{
				outClass = OutClass;

				return Child;
			}

			public class ChildTestClass
			{
				public OutClass OutDependency { get; private set; }

				[Construct]
				public void Construct(OutClass outClass)
				{
					OutDependency = outClass;
				}
			}
		}

		private class OutClass { }

		private interface ITestInterface1 { }

		private interface ITestInterface2 { }

		private class MultiInheritanceTestClass : ITestInterface1, ITestInterface2 { }

		private static MultiInheritanceTestClass CreateMultiInheritanceTestClass() => new MultiInheritanceTestClass();

		private class TestDependency { }

		private static TestDependency CreateTestDependency() => new TestDependency();

		private class AnotherTestDependency { }

		private class CallCounter
		{
			public int Next => ++numCalls;
			private int numCalls;
		}

		private class EmptyConstructorTestClass { }

		private class ConstructorTestClass
		{
			public readonly TestDependency TestDependency;
			public readonly AnotherTestDependency AnotherTestDependency;

			public ConstructorTestClass(TestDependency testDependency, AnotherTestDependency anotherTestDependency)
			{
				TestDependency = testDependency;
				AnotherTestDependency = anotherTestDependency;
			}
		}
	}
}
