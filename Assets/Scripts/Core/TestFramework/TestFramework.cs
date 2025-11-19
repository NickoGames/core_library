using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Core.TestFramework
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
		protected TContext Context { get; }
		private readonly HashSet<TTest> testInstances = new();

		/// <param name="context">The <see cref="TContext"/> to run the tests in.</param>
		/// <param name="testAssemblies">The assemblies to search in for <see cref="TTest"/> implementations.</param>
		protected TestFramework(TContext context, Assembly[] testAssemblies)
		{
			Context = context;
			CreateTestInstances(testAssemblies);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			OnDispose();
		}

		/// <inheritdoc cref="IDisposable.Dispose"/>
		protected abstract void OnDispose();

		private void CreateTestInstances(Assembly[] assemblies)
		{
			HashSet<Type> testTypes = new();

			foreach (Assembly assembly in assemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (type.IsInterface || type.IsAbstract)
					{
						continue;
					}

					if (typeof(TTest).IsAssignableFrom(type))
					{
						testTypes.Add(type);
					}
				}
			}

			foreach (Type testType in testTypes)
			{
				var testInstance = (TTest)Activator.CreateInstance(testType);
				testInstances.Add(testInstance);
			}
		}

		/// <summary>
		/// Gets all available <see cref="TTest"/> instances that are available.
		/// </summary>
		protected IEnumerable<TTest> GetAllTests()
		{
			return testInstances;
		}

		/// <summary>
		/// Finds all <see cref="TTest"/>s that can run for the given <see cref="target"/>.<br/>
		/// Tests where <see cref="ITest{TTarget,TContext,TFailResult}.CanRun"/> return false wont be included.
		/// </summary>
		/// <param name="target">Target to run the tests on.</param>
		/// <returns>All <see cref="TTest"/>s that can run on the given <see cref="target"/>.</returns>
		protected IEnumerable<TTest> FindTestsForTarget(TTarget target)
		{
			return testInstances.Where(test => test.CanRun(target, Context)).ToList();
		}

		/// <summary>
		/// Runs all <see cref="TTest"/> implementations for all provided targets where <see cref="ITest{TTarget,TContext,TFailResult}.CanRun"/> was true.
		/// </summary>
		/// <param name="targets">Targets to run the tests on.</param>
		/// <returns>All <see cref="TFailResult"/>s of the tests that were run for each <see cref="TTarget"/>.</returns>
		protected Dictionary<TTarget, IEnumerable<TFailResult>> RunAllTests(IEnumerable<TTarget> targets)
		{
			var result = new Dictionary<TTarget, IEnumerable<TFailResult>>();
			foreach (TTarget target in targets)
			{
				TFailResult[] failResults = RunAllTests(target).ToArray();
				if (failResults.Length > 0)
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
		/// <returns>All <see cref="TFailResult"/> for the failed tests. The <see cref="IEnumerable{T}"/> will be empty in case  no tests failed.</returns>
		protected IEnumerable<TFailResult> RunAllTests(TTarget target)
		{
			IEnumerable<TTest> tests = FindTestsForTarget(target);

			var results = new List<TFailResult>();
			foreach (TTest test in tests)
			{
				if (test.Run(target, Context, out TFailResult failResult))
				{
					results.Add(failResult);
				}
			}

			return results;
		}
	}
}
