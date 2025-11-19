using System;
using System.Collections.Generic;
using System.Reflection;

namespace Core.Test.IntegrityTests
{
	/// <summary>
	/// Base class for all testing frameworks that run <see cref="ITest{TTarget,TContext,TFailResult}"/>s.<br/>
	/// This class automatically searches for all valid <see cref="TTest"/> implementations and takes care of creating and running the tests.
	/// </summary>
	/// <typeparam name="TTarget">Type of the targets that the tests will run on.</typeparam>
	/// <typeparam name="TContext">Type of the context of the targets.</typeparam>
	/// <typeparam name="TTest">Type of the tests that will be run.</typeparam>
	/// <typeparam name="TFailResult">Type of the fail result in case a test failed.</typeparam>
	/// <remarks>
	/// The instances of the <see cref="TTest"/> will be REUSED!<br/>
	/// You should NOT store any relevant data in the <see cref="TTest"/> implementations (e.g. for fixing the target).
	/// </remarks>
	public abstract class TestFramework<TTarget, TContext, TTest, TFailResult> : IDisposable
		where TTest : ITest<TTarget, TContext, TFailResult>
		where TFailResult : IFailResult<TTarget>
	{
		private readonly HashSet<Type> testTypes = new();
		private HashSet<TTest> testInstances;

		/// <param name="testAssemblies">The assemblies to search in for <see cref="TTest"/> implementations.</param>
		protected TestFramework(Assembly[] testAssemblies)
		{
			LoadTestTypes(testAssemblies);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			OnDispose();
		}

		/// <inheritdoc cref="IDisposable.Dispose"/>
		protected abstract void OnDispose();

		private void LoadTestTypes(Assembly[] assemblies)
		{
			Type testType = typeof(TTest);

			foreach (Assembly assembly in assemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (type.IsInterface || type.IsAbstract)
					{
						continue;
					}

					if (testType.IsInterface)
					{
						if (testType.IsAssignableFrom(type))
						{
							testTypes.Add(type);
						}
					}
					else
					{
						if (type.IsSubclassOf(testType))
						{
							testTypes.Add(type);
						}
					}
				}
			}
		}

		private IEnumerable<TTest> CreateTestInstances()
		{
			if (testInstances != null)
			{
				return testInstances;
			}

			testInstances = new HashSet<TTest>();
			foreach (Type testType in testTypes)
			{
				var testInstance = (TTest)Activator.CreateInstance(testType);
				testInstances.Add(testInstance);
			}

			return testInstances;
		}

		/// <summary>
		/// Gets all <see cref="TTest"/>s that can run for the given <see cref="target"/>.<br/>
		/// Tests where <see cref="ITest{TTarget,TContext,TFailResult}.CanRun"/> return false wont be included.
		/// </summary>
		/// <param name="target">Target to run the tests on.</param>
		/// <param name="context">Context of the target.</param>
		/// <returns>All <see cref="TTest"/>s that can run on the given <see cref="target"/>.</returns>
		protected IEnumerable<TTest> GetTestsForTarget(TTarget target, TContext context)
		{
			IEnumerable<TTest> tests = CreateTestInstances();

			var validTests = new List<TTest>();
			foreach (TTest test in tests)
			{
				if (test.CanRun(target, context))
				{
					validTests.Add(test);
				}
			}

			return validTests;
		}

		/// <summary>
		/// Runs all <see cref="TTest"/> implementations for all provided targets where <see cref="ITest{TTarget,TContext,TFailResult}.CanRun"/> was true.
		/// </summary>
		/// <param name="targets">Targets to run the tests on.</param>
		/// <param name="context">Context of the target.</param>
		/// <returns>All <see cref="TFailResult"/>s of the tests that were run for each <see cref="TTarget"/>.</returns>
		protected Dictionary<TTarget, IEnumerable<TFailResult>> RunAllTests(
			IEnumerable<TTarget> targets,
			TContext context)
		{
			var result = new Dictionary<TTarget, IEnumerable<TFailResult>>();
			foreach (TTarget target in targets)
			{
				if (RunAllTests(target, context, out IEnumerable<TFailResult> failResults))
				{
					result.Add(
						target,
						failResults);
				}
			}

			return result;
		}

		/// <summary>
		/// Runs all <see cref="TTest"/> implementations where <see cref="ITest{TTarget,TContext,TFailResult}.CanRun"/> was true.
		/// </summary>
		/// <param name="target">Target to run the tests on.</param>
		/// <param name="context">Context of the target.</param>
		/// <param name="failResults">All <see cref="TFailResult"/>s of the tests failed.</param>
		/// <returns>True in case there were any <see cref="TTest"/> that failed.</returns>
		protected bool RunAllTests(TTarget target, TContext context, out IEnumerable<TFailResult> failResults)
		{
			IEnumerable<TTest> tests = GetTestsForTarget(target, context);
			var results = new List<TFailResult>();

			foreach (TTest test in tests)
			{
				if (test.Run(target, context, out TFailResult failResult))
				{
					results.Add(failResult);
				}
			}

			if (results.Count > 0)
			{
				failResults = results;
				return true;
			}

			failResults = null;
			return false;
		}
	}
}
