using System;
using System.Collections.Generic;
using Core.Hash;
using NUnit.Framework;

namespace Core.Test.Hash
{
	public class HashExtensionsTest
	{
		[Test]
		public void Can_Get_Hash_Values_Of_Primitive_Types()
		{
			Assert.AreEqual(true.GetHashCode(), true.ComputeHash());
			Assert.AreEqual(123.GetHashCode(), 123.ComputeHash());
			Assert.AreEqual(123U.GetHashCode(), 123U.ComputeHash());
			Assert.AreEqual(123L.GetHashCode(), 123L.ComputeHash());
			Assert.AreEqual(123UL.GetHashCode(), 123UL.ComputeHash());
			Assert.AreEqual("123".GetHashCode(), "123".ComputeHash());
		}

		[Test]
		public void Can_Get_Hash_Values_Of_Value_Type()
		{
			ValueType valueType = new();
			Assert.AreEqual(valueType.GetHashCode(), valueType.ComputeHash());
		}

		[Test]
		public void Can_Get_Hash_Values_Of_Reference_Type()
		{
			ReferenceType referenceType = new();
			Assert.AreEqual(referenceType.GetHashCode(), referenceType.ComputeHash());
		}

		[Test]
		public void Can_Get_Hash_Values_Of_System_Types()
		{
			Type type = typeof(int);
			Assert.AreEqual(type.GetHashCode(), type.ComputeHash());
		}
		
		[Test]
		public void Can_Compute_Hash_Value_For_Enumerable()
		{
			var listOfIntegers = new List<int> {1, 2, 3, 4};
			var listOfIntegers2 = new List<int> {1, 2, 3, 4};
			IEnumerable<int> enumerableOfIntegers = listOfIntegers;

			Assert.AreNotEqual(0, listOfIntegers.ComputeHash());

			Assert.AreEqual(listOfIntegers.ComputeHash(), listOfIntegers2.ComputeHash());
			Assert.AreEqual(listOfIntegers.ComputeHash(), enumerableOfIntegers.ComputeHash());
		}

		[Test]
		public void Can_Compute_Hash_Value_For_Arrays()
		{
			int[] arrayOfIntegers = { 1, 2, 3, 4 };
			int[] arrayOfIntegers2 = { 1, 2, 3, 4 };
			IEnumerable<int> enumerableOfIntegers = arrayOfIntegers;

			Assert.AreNotEqual(0, arrayOfIntegers.ComputeHash());

			Assert.AreEqual(arrayOfIntegers.ComputeHash(), arrayOfIntegers2.ComputeHash());
			Assert.AreEqual(arrayOfIntegers.ComputeHash(), enumerableOfIntegers.ComputeHash());
		}

		[Test]
		public void Can_Compute_Hash_Value_From_Public_Members()
		{
			ClassWithFields classInstance = new();

			int expectedHash = 17;
			expectedHash = expectedHash * 31 + classInstance.intField.ComputeHash();
			expectedHash = expectedHash * 31 + classInstance.stringField.ComputeHash();
			expectedHash = expectedHash * 31 + classInstance.listField.ComputeHash();

			Assert.AreEqual(expectedHash, classInstance.ComputeHash());
		}
		
		[Test]
		public void Can_Compute_Hash_Value_From_Null()
		{
			Assert.AreEqual(0, HashExtensions.ComputeHash<object>(null));

			ClassWithNullField classInstance = new();

			Assert.AreEqual(0, classInstance.nullField.ComputeHash());

			const int expectedHash = 17 * 31 + 0;
			Assert.AreEqual(expectedHash, classInstance.ComputeHash());
		}

		[Test]
		public void Can_Compute_Hash_Of_Inherited_Classes()
		{
			InheritedClass classInstance = new();
			BaseClass baseClassReference = classInstance;

			int expectedHash = 17;
			expectedHash = expectedHash * 31 + classInstance.baseInt.ComputeHash();
			expectedHash = expectedHash * 31 + classInstance.inheritedInt.ComputeHash();

			Assert.AreEqual(expectedHash, classInstance.ComputeHash());
			Assert.AreEqual(expectedHash, baseClassReference.ComputeHash());
		}

		private struct ValueType : IEquatable<ValueType>
		{
			/// <inheritdoc />
			public bool Equals(ValueType other)
			{
				return true;
			}

			/// <inheritdoc />
			public override bool Equals(object obj)
			{
				return obj is ValueType other && Equals(other);
			}

			/// <inheritdoc />
			public override int GetHashCode()
			{
				return 1;
			}
		}

		private class ReferenceType : IEquatable<ReferenceType>
		{
			/// <inheritdoc />
			public bool Equals(ReferenceType other)
			{
				return this == other;
			}

			/// <inheritdoc />
			public override bool Equals(object obj)
			{
				return this == obj;
			}

			/// <inheritdoc />
			public override int GetHashCode()
			{
				return 1;
			}
		}

		private class ClassWithFields
		{
			public int intField = 32;
			public string stringField = "abc";
			public List<ulong> listField = new() {2, 4, 6, 8, 10};
		}

		private class ClassWithNullField
		{
			public ClassWithFields nullField = null;
		}

		private abstract class BaseClass
		{
			public int baseInt = 123;
		}

		private class InheritedClass : BaseClass
		{
			public int inheritedInt = 456;
		}
	}
}
