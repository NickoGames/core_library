using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace Core.Dependency
{
	/// <summary>
	/// A method solving all dependencies of a given <see cref="Type"/>'s constructor, calling the constructor and returning the created instance.
	/// </summary>
	internal delegate object ConstructionMethod(IDependencyResolver resolver);

	/// <summary>
	/// A method solving all dependencies of a given <see cref="object"/>'s <see cref="ConstructAttribute"/> functions and calling them hierarchically.
	/// </summary>
	internal delegate void InjectionMethod(object target, IDependencyResolver resolver);

	/// <summary>
	/// Provides <see cref="ConstructionMethod"/>s and <see cref="InjectionMethod"/>s 
	/// </summary>
	internal static class DependencyInjection
	{
		private static readonly Dictionary<Type, ConstructionMethod> _constructionMethodByType = new();

		private static readonly Dictionary<Type, InjectionMethod> _injectionMethodByType = new();

		private static readonly Dictionary<Type, MethodInfo[]> _injectMethodInfosByType = new();

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="IDependencyResolver.Resolve{T}"/>.
		/// </summary>
		private static readonly MethodInfo _resolveMethod =
			typeof(IDependencyResolver).GetMethod(nameof(IDependencyResolver.Resolve));

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="IDependencyResolver.Inject"/>.
		/// </summary>
		private static readonly MethodInfo _injectMethod =
			typeof(IDependencyResolver).GetMethod(nameof(IDependencyResolver.Inject), new[] {typeof(object)});

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="IDependencyResolver.InjectAll{T}"/>.
		/// </summary>
		private static readonly MethodInfo _injectAllMethod =
			typeof(IDependencyResolver).GetMethod(nameof(IDependencyResolver.InjectAll));

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="DependencyContainer.BindInstance_Internal{T}"/>.
		/// </summary>
		private static readonly MethodInfo _bindMethod = typeof(DependencyContainer).GetMethod(
			nameof(DependencyContainer.BindInstance_Internal),
			BindingFlags.NonPublic | BindingFlags.Instance);

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="IDependencyResolver.CreateChildContainer"/>.
		/// </summary>
		private static readonly MethodInfo _createChildContainerMethod =
			typeof(IDependencyResolver).GetMethod(nameof(IDependencyResolver.CreateChildContainer));

		public static TInstance ConstructInstance<TInstance>(IDependencyResolver dependencyResolver)
		{
			ConstructionMethod constructionMethod = GetConstructionMethod(typeof(TInstance));

			return (TInstance) constructionMethod.Invoke(dependencyResolver);
		}

		public static object ConstructInstance(Type instanceType, IDependencyResolver dependencyResolver)
		{
			ConstructionMethod constructionMethod = GetConstructionMethod(instanceType);

			return constructionMethod.Invoke(dependencyResolver);
		}

		public static void InjectDependencies(object target, IDependencyResolver dependencyResolver)
		{
			InjectionMethod injectionMethod = GetInjectionMethod(target.GetType());

			injectionMethod.Invoke(target, dependencyResolver);
		}

		private static ConstructionMethod GetConstructionMethod(Type targetType)
		{
			// ConstructionMethods are created lazy
			if (!_constructionMethodByType.TryGetValue(targetType, out ConstructionMethod constructionMethod))
			{
				constructionMethod = CreateConstructionMethod(targetType);
				Debug.Assert(constructionMethod != default);

				_constructionMethodByType[targetType] = constructionMethod;
			}

			return constructionMethod;
		}

		private static InjectionMethod GetInjectionMethod(Type targetType)
		{
			// InjectionMethods are created lazy
			if (!_injectionMethodByType.TryGetValue(targetType, out InjectionMethod injectionMethod))
			{
				injectionMethod = CreateInjectionMethod(targetType);
				Debug.Assert(injectionMethod != default);

				_injectionMethodByType[targetType] = injectionMethod;
			}

			return injectionMethod;
		}

		private static ConstructionMethod CreateConstructionMethod(Type targetType)
		{
			var dynamicMethod = new DynamicMethod(
				$"{targetType.Name}.ConstructionMethod",
				targetType, // ConstructionMethod return value
				new[] {typeof(IDependencyResolver)}, // ConstructionMethod parameters
				true);

			ILGenerator il = dynamicMethod.GetILGenerator();

			CreateConstructionMethodBody(il, targetType);

			return (ConstructionMethod) dynamicMethod.CreateDelegate(typeof(ConstructionMethod));
		}

		private static InjectionMethod CreateInjectionMethod(Type targetType)
		{
			var dynamicMethod = new DynamicMethod(
				$"{targetType.Name}.InjectionMethod",
				null, // InjectionMethod return value
				new[] {typeof(object), typeof(IDependencyResolver)}, // InjectionMethod parameters
				true);

			ILGenerator il = dynamicMethod.GetILGenerator();

			CreateInjectionMethodBody(il, targetType);

			return (InjectionMethod) dynamicMethod.CreateDelegate(typeof(InjectionMethod));
		}

		private static void CreateConstructionMethodBody(ILGenerator il, Type targetType)
		{
			ConstructorInfo constructor = GetConstructorInfo(targetType);

			Type[] constructorParameterTypes = constructor.GetParameters()
			                                              .Select(parameterInfo => parameterInfo.ParameterType)
			                                              .ToArray();

			foreach (Type constructorParameterType in constructorParameterTypes)
			{
				// Loads the IDependencyResolver on the evaluation stack
				il.Emit(OpCodes.Ldarg_0);

				MethodInfo genericResolveMethod = _resolveMethod.MakeGenericMethod(constructorParameterType);

				// Replaces the IDependencyResolver on the evaluation stack by the resolved dependency instance
				il.Emit(OpCodes.Callvirt, genericResolveMethod);
			}

			// Inject all resolved dependency instances to the constructor.
			// Consumes all resolved dependency instances.
			// Pushes the new instance on the evaluation stack.
			il.Emit(OpCodes.Newobj, constructor);

			// Return statement. Returns the created instance.
			il.Emit(OpCodes.Ret);
		}

		private static void CreateInjectionMethodBody(ILGenerator il, Type targetType)
		{
			MethodInfo[] constructMethods = GetInjectMethodInfos(targetType);

			var returnVariables = new List<LocalVariableInfo>();

			// Declares a local variable for the child DependencyContainer.
			LocalBuilder dependencyContainerVariable = il.DeclareLocal(typeof(DependencyContainer));

			// Creates a child DependencyContainer, iff construct methods yield any out parameters.
			// Uses the injected DependencyContainer otherwise.
			bool hasOutParameters = constructMethods.SelectMany(constructMethod => constructMethod.GetParameters())
			                                        .Any(parameter => parameter.IsOut);

			// Loads the injected IDependencyResolver on the evaluation stack.
			il.Emit(OpCodes.Ldarg_1);

			if (hasOutParameters)
			{
				// Replaces the IDependencyResolver on the evaluation stack by a new child DependencyContainer.
				il.Emit(OpCodes.Callvirt, _createChildContainerMethod);
			}

			// Pops the IDependencyResolver/child DependencyContainer from the top of the evaluation stack and stores it in the local variable.
			il.Emit(OpCodes.Stloc, dependencyContainerVariable.LocalIndex);

			// Call each found construct method.
			foreach (MethodInfo constructMethod in constructMethods)
			{
				Debug.Assert(constructMethod.ReturnParameter != null);

				ParameterInfo[] constructMethodParameterInfos = constructMethod.GetParameters()
				                                                               .ToArray();

				// Loads the injection target object on the evaluation stack
				il.Emit(OpCodes.Ldarg_0);

				var outVariables = new Stack<LocalVariableInfo>();
				foreach (ParameterInfo constructMethodParameterInfo in constructMethodParameterInfos)
				{
					// Read out parameters.
					if (constructMethodParameterInfo.IsOut)
					{
						Type outParameterType = constructMethodParameterInfo.ParameterType;
						Debug.Assert(outParameterType != null);

						Type outParameterElementType = outParameterType.GetElementType();
						Debug.Assert(outParameterElementType != null);

						// Declare a local variable for the out parameter
						LocalBuilder outVariable = il.DeclareLocal(outParameterElementType);
						outVariables.Push(outVariable);

						// Loads the address of the local out variable onto the evaluation stack.
						il.Emit(OpCodes.Ldloca, outVariable);
					}
					else
					{
						// Loads the injected IDependencyResolver on the evaluation stack.
						il.Emit(OpCodes.Ldarg_1);

						Type constructMethodParameterType = constructMethodParameterInfo.ParameterType;
						MethodInfo genericResolveMethod =
							_resolveMethod.MakeGenericMethod(constructMethodParameterType);

						// Replaces the IDependencyResolver on the evaluation stack by the resolved dependency instance.
						il.Emit(OpCodes.Callvirt, genericResolveMethod);
					}
				}

				// Inject all resolved dependency instances to the injection target by calling the target's construct method.
				// Consumes the injection target and all resolved dependency instances.
				// Pushes construct method's return value on the evaluation stack (if return type is not void).
				il.Emit(OpCodes.Call, constructMethod);

				Debug.Assert(hasOutParameters == outVariables.Count > 0);

				// Add out parameters to the local DependencyContainer.
				while (outVariables.Count > 0)
				{
					LocalVariableInfo outVariable = outVariables.Pop();
					MethodInfo genericBindMethod = _bindMethod.MakeGenericMethod(outVariable.LocalType);

					// Loads the local DependencyContainer on the evaluation stack.
					il.Emit(OpCodes.Ldloc, dependencyContainerVariable.LocalIndex);

					// Loads the local out variable at a specific index onto the evaluation stack.
					il.Emit(OpCodes.Ldloc, outVariable.LocalIndex);

					// Binds the local out variable and removes the DependencyContainer and the out variable from the evaluation stack.
					il.Emit(OpCodes.Call, genericBindMethod);
				}

				// If the constructMethod returns a value, we will start a recursive injection later.
				Type constructMethodReturnType = constructMethod.ReturnParameter.ParameterType;
				if (constructMethodReturnType != typeof(void))
				{
					// Declares a local variable.
					LocalBuilder returnVariable = il.DeclareLocal(constructMethodReturnType);
					returnVariables.Add(returnVariable);

					// Pops the return value of the construct method from the top of the evaluation stack and stores it in the local variable.
					il.Emit(OpCodes.Stloc, returnVariable.LocalIndex);
				}
			}

			// Start recursive injection.
			foreach (LocalVariableInfo returnVariable in returnVariables)
			{
				Type returnType = returnVariable.LocalType;
				Debug.Assert(returnType != null);

				// Loads the local DependencyContainer on the evaluation stack
				il.Emit(OpCodes.Ldloc, dependencyContainerVariable.LocalIndex);

				// Loads the return variable onto the evaluation stack.
				il.Emit(OpCodes.Ldloc, returnVariable.LocalIndex);

				// If the constructMethod returns a value, we start recursive injection.
				if (returnType.IsGenericType
				    && typeof(IEnumerable).IsAssignableFrom(returnType))
				{
					Type genericArgumentType = returnType.GetGenericArguments()[0];
					MethodInfo genericInjectAllMethod = _injectAllMethod.MakeGenericMethod(genericArgumentType);

					// Call IDependencyResolver.InjectAll for the target's returned value.
					// Consumes the IDependencyResolver (pushed above) and the return value of the constructMethod.
					il.Emit(OpCodes.Callvirt, genericInjectAllMethod);
				}
				else
				{
					// Call IDependencyResolver.Inject for the target's returned value.
					// Consumes the DependencyContainer (pushed above) and the return value of the constructMethod.
					il.Emit(OpCodes.Callvirt, _injectMethod);
				}
			}

			// Return statement. Returns nothing.
			il.Emit(OpCodes.Ret);
		}

		private static ConstructorInfo GetConstructorInfo(Type type)
		{
			ConstructorInfo[] constructorInfos = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);

			return constructorInfos[0];
		}

		private static MethodInfo[] GetInjectMethodInfos(Type type)
		{
			return GetMethodInfos<ConstructAttribute>(type, _injectMethodInfosByType);
		}

		// returns in inheritance order (base classes first)
		// if there is more than one construct method in an implementation, their return order is not defined.
		private static MethodInfo[] GetMethodInfos<TAttribute>(Type type, IDictionary<Type, MethodInfo[]> cache)
			where TAttribute : Attribute
		{
			if (type == typeof(object))
			{
				return Array.Empty<MethodInfo>();
			}

			// already cached?
			if (cache.TryGetValue(type, out MethodInfo[] constructMethods))
			{
				return constructMethods;
			}

			constructMethods = type
			                   .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			                   .Where(m => m.GetCustomAttributes(typeof(TAttribute), false).Length > 0)
			                   .ToArray();

			MethodInfo[] baseClassConstructMethods = GetMethodInfos<TAttribute>(type.BaseType, cache);
			if (baseClassConstructMethods.Length == 0)
			{
				return constructMethods;
			}

			// Comparing MethodInfos directly does not work. Compare base definitions instead.
			MethodInfo[] baseClassConstructMethodBaseDefinitions =
				baseClassConstructMethods.Select(m => m.GetBaseDefinition())
				                         .ToArray();
			MethodInfo[] constructMethodsWithoutBaseMethods =
				constructMethods
					.Where(c => !baseClassConstructMethodBaseDefinitions.Contains(c.GetBaseDefinition()))
					.ToArray();

			// in order now.
			constructMethods = baseClassConstructMethods.Concat(constructMethodsWithoutBaseMethods)
			                                            .ToArray();

			// cache
			cache[type] = constructMethods;

			return constructMethods;
		}
	}
}
