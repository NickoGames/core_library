using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Core.Extensions;

namespace Core.Hash
{
	/// <summary>
	/// A method computing the hash for an object of type <see cref="T"/>.
	/// </summary>
	internal delegate int HashMethod<in T>(T target);

	/// <summary>
	/// Provides <see cref="ComputeHash{T}"/> extension to compute a hash for any data class.
	/// </summary>
	public static class HashExtensions
	{
		private static readonly Dictionary<HashMethodId, object> _hashMethodByType = new();

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="ComputeHash{T}"/>.
		/// </summary>
		private static readonly MethodInfo _computeHashMethod = typeof(HashExtensions).GetMethod(nameof(ComputeHash));

		/// <summary>
		/// Cached <see cref="MethodInfo"/> of <see cref="ComputeEnumerableHash{T}"/>.
		/// </summary>
		private static readonly MethodInfo _computeEnumerableHashMethod =
			typeof(HashExtensions).GetMethod(
				nameof(ComputeEnumerableHash),
				BindingFlags.Static | BindingFlags.NonPublic);

		/// <summary>
		/// Computes a hash for a given data class by taking into account all public fields of the given object.<br/>
		/// Uses an object's <see cref="object.GetHashCode"/> function, iff an overload is declared by the object itself.<br/>
		/// Recursively supports hash calculation from complex field types.<br/>
		/// Also supports generic field types that implement <see cref="IEnumerable{T}"/>, iff they share the same generic argument (e.g. <see cref="List{T}"/>, <see cref="Stack{T}"/>, <see cref="HashSet{T}"/>, ..).
		/// </summary>
		public static int ComputeHash<T>(this T obj)
		{
			bool isValueType = typeof(T).IsValueType;

			// ReSharper disable once HeapView.PossibleBoxingAllocation - Reason: Check to avoid boxing is done inline.
			Type instanceType = isValueType || obj == null ? typeof(T) : obj.GetType();

			HashMethod<T> hashMethod = GetHashMethod<T>(instanceType);

			return hashMethod.Invoke(obj);
		}

		private static HashMethod<T> GetHashMethod<T>(Type instanceType)
		{
			var hashMethodId = new HashMethodId(typeof(T), instanceType);

			// HashMethods are created lazy
			HashMethod<T> typedHashMethod;
			if (_hashMethodByType.TryGetValue(hashMethodId, out object hashMethodObject))
			{
				typedHashMethod = (HashMethod<T>)hashMethodObject;
			}
			else
			{
				typedHashMethod = CreateHashMethod<T>(instanceType);
				Debug.Assert(typedHashMethod != default);

				_hashMethodByType[hashMethodId] = typedHashMethod;
			}

			return typedHashMethod;
		}

		private static HashMethod<T> CreateHashMethod<T>(Type instanceType)
		{
			var dynamicMethod = new DynamicMethod(
				$"{nameof(T)}.HashMethod",
				typeof(int), // HashMethod return value
				new[] { typeof(T) }); // HashMethod parameters

			ILGenerator il = dynamicMethod.GetILGenerator();

			CreateHashMethodBody(il, instanceType);

			return (HashMethod<T>)dynamicMethod.CreateDelegate(typeof(HashMethod<T>));
		}

		private static void CreateHashMethodBody(ILGenerator il, Type instanceType)
		{
			Label argumentNotNullLabel = il.DefineLabel();
			Label endOfMethodLabel = il.DefineLabel();

			MethodInfo getHashCodeMethodInfo = instanceType.GetMethod(
				nameof(GetHashCode),
				BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance,
				Type.DefaultBinder,
				new Type[0],
				new ParameterModifier[0]);

			// This restricts of IEnumerable<T> that are supported for hash computation to types that commit to a single data type.
			Type enumerableType = instanceType.IsGenericType
				                      ? typeof(IEnumerable<>).MakeGenericType(instanceType.GetGenericArguments()[0])
				                      : instanceType.IsArray
					                      ? typeof(IEnumerable<>).MakeGenericType(instanceType.GetElementType())
					                      : null;

			if (!instanceType.IsValueType)
			{
				// Check the target object for null first.

				// Loads the hash target object on the evaluation stack
				il.Emit(OpCodes.Ldarg_0);

				// Consumes the hash target.
				// Transfers control to argument-not-null instruction, iff hash target is not null ..
				il.Emit(OpCodes.Brtrue, argumentNotNullLabel);

				// .. otherwise push a 0 onto the evaluation stack ..
				il.Emit(OpCodes.Ldc_I4_0);

				// .. and transfers control to end-of-method instruction
				il.Emit(OpCodes.Br, endOfMethodLabel);
			}

			il.MarkLabel(argumentNotNullLabel);

			if (instanceType == typeof(string))
			{
				// String.GetHashCode() is not deterministic in .Net Core.

				MethodInfo stringHashMethod = typeof(StringExtensions).GetMethod(
					nameof(StringExtensions.GetHashCodeStable),
					BindingFlags.Public | BindingFlags.Static);

				// Loads the hash target object on the evaluation stack
				il.Emit(OpCodes.Ldarg_0);

				// Consumes the hash target.
				// Pushes the computed hash value on the evaluation stack.
				il.Emit(OpCodes.Call, stringHashMethod);
			}
			else if (getHashCodeMethodInfo != null)
			{
				// The target implements GetHashCode directly, so just call it.

				// Loads the hash target object on the evaluation stack
				il.Emit(OpCodes.Ldarga_S, 0);

				// Make sure that the call is performed for the right type.
				// This is necessary because GetHashCode can be virtual or not; an overridden or a new implementation. 
				il.Emit(OpCodes.Constrained, instanceType);

				// Consumes the hash target.
				// Pushes GetHashCode method's return value on the evaluation stack.
				il.Emit(OpCodes.Callvirt, getHashCodeMethodInfo);
			}
			else if (enumerableType != null)
			{
				// The target is an IEnumerable<T>. Use ComputeEnumerableHash to compute the hash.

				Type genericArgumentType = enumerableType.GetGenericArguments()[0];
				MethodInfo genericComputeEnumerableHashMethod =
					_computeEnumerableHashMethod.MakeGenericMethod(genericArgumentType);

				// Loads the hash target object on the evaluation stack
				il.Emit(OpCodes.Ldarg_0);

				// Consumes the hash target.
				// Pushes the computed hash value on the evaluation stack.
				il.Emit(OpCodes.Call, genericComputeEnumerableHashMethod);
			}
			else
			{
				// The target does not implement GetHashCode directly. Compute target hash value based on field hashes.

				// Pushes the int value 17 onto the evaluation stack. (The initial hash value.)
				il.Emit(OpCodes.Ldc_I4, 17);

				// The order of fields provided by Type.GetFields() is not deterministic.
				// Therefore the fields are ordered by their MetadataToken.
				foreach (FieldInfo fieldInfo in instanceType.GetFields(BindingFlags.Instance | BindingFlags.Public)
				                                            .OrderBy(field => field.MetadataToken))
				{
					// Pushes the int value 31 onto the evaluation stack. (The hash value multiplier.)
					il.Emit(OpCodes.Ldc_I4, 31);

					// Consumes the current hash value and the hash multiplier from the evaluation stack.
					// Multiplies the consumed integers and pushes the result on the evaluation stack. 
					il.Emit(OpCodes.Mul);

					// Load the target object on the evaluation stack
					il.Emit(OpCodes.Ldarg_0); // .. (currently 1 items on evaluation stack)

					// Replace the target object on the evaluation stack by its field value
					il.Emit(OpCodes.Ldfld, fieldInfo); // .. (still 1 items on evaluation stack)

					MethodInfo genericComputeHashMethod = _computeHashMethod.MakeGenericMethod(fieldInfo.FieldType);

					// Call HashExtensions.ComputeHash for the field value.
					// Replaces the field value by it's hash value.
					il.Emit(OpCodes.Call, genericComputeHashMethod);

					// Consumes the multiplied current hash and the field hash from the evaluation stack.
					// Adds the consumed values and pushes the result on the evaluation stack. (The new hash value.)
					il.Emit(OpCodes.Add);
				}
			}

			il.MarkLabel(endOfMethodLabel);

			// Return statement. Returns the computed hash value.
			il.Emit(OpCodes.Ret);
		}

		private static int ComputeEnumerableHash<T>(IEnumerable<T> target)
		{
			int hash = 17;

			foreach (T entry in target)
			{
				unchecked
				{
					hash = hash * 31 + ComputeHash(entry);
				}
			}

			return hash;
		}

		private readonly struct HashMethodId : IEquatable<HashMethodId>
		{
			private readonly Type callType;
			private readonly Type concreteType;

			public HashMethodId(Type callType, Type concreteType)
			{
				this.callType = callType;
				this.concreteType = concreteType;
			}

			/// <inheritdoc />
			public bool Equals(HashMethodId other)
			{
				return callType == other.callType
				       && concreteType == other.concreteType;
			}

			/// <inheritdoc />
			public override bool Equals(object obj)
			{
				return obj is HashMethodId other && Equals(other);
			}

			/// <inheritdoc />
			public override int GetHashCode()
			{
				return HashCode.Combine(callType, concreteType);
			}
		}
	}
}
