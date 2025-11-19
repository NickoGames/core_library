namespace Core
{
	/// <summary>
	/// Combines the hash code for multiple values into a single hash code.
	/// </summary>
	public struct HashCode
	{
		private int hash;

		/// <param name="startHash">The hash value to start with.</param>
		public HashCode(int startHash)
		{
			hash = 17;
			Add(startHash);
		}
		/// <param name="startValue">The value to start with.</param>
		public HashCode(object startValue)
		{
			hash = 17;
			Add(startValue);
		}

		/// <summary>
		/// Adds a single value to the hash code.
		/// </summary>
		/// <typeparam name="T">The type of the value to add to the hash code.</typeparam>
		/// <param name="value">The value to add to the hash code.</param>
		public void Add<T>(T value)
		{
			Add(value.GetHashCode());
		}

		/// <summary>
		/// Adds values to the hash code.
		/// </summary>
		/// <typeparam name="T">The type of the values to add to the hash code.</typeparam>
		/// <param name="values">The values to add to the hash code.</param>
		public void Add<T>(params T[] values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				Add(values[i].GetHashCode());
			}
		}

		/// <summary>
		/// Adds a single hash code to add to the final hash code.
		/// </summary>
		/// <param name="value">Hash code to add to the final hash code.</param>
		public void Add(int value)
		{
			unchecked
			{
				hash = hash * 31 + value;
			}
		}

		/// <summary>
		/// Adds a hash codes to add to the final hash code.
		/// </summary>
		/// <param name="values">Hash codes to add to the final hash code.</param>
		public void Add(params int[] values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				Add(values[i]);
			}
		}

		/// <summary>
		/// Returns the final hash code.
		/// </summary>
		/// <returns>The final hash code.</returns>
		public int ToHashCode()
		{
			return hash;
		}

		#region Static
		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2>(T1 value1, T2 value2)
		{
			var hashCode = new HashCode(value1.GetHashCode());
			hashCode.Add(value2);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <typeparam name="T4">The type of the forth value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <param name="value4">The forth value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);
			hashCode.Add(value4);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <typeparam name="T4">The type of the forth value to combine into the hash code.</typeparam>
		/// <typeparam name="T5">The type of the fifth value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <param name="value4">The forth value to combine into the hash code.</param>
		/// <param name="value5">The fifth value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);
			hashCode.Add(value4);
			hashCode.Add(value5);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <typeparam name="T4">The type of the forth value to combine into the hash code.</typeparam>
		/// <typeparam name="T5">The type of the fifth value to combine into the hash code.</typeparam>
		/// <typeparam name="T6">The type of the sixth value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <param name="value4">The forth value to combine into the hash code.</param>
		/// <param name="value5">The fifth value to combine into the hash code.</param>
		/// <param name="value6">The sixth value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3, T4, T5, T6>(
			T1 value1,
			T2 value2,
			T3 value3,
			T4 value4,
			T5 value5,
			T6 value6)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);
			hashCode.Add(value4);
			hashCode.Add(value5);
			hashCode.Add(value6);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <typeparam name="T4">The type of the forth value to combine into the hash code.</typeparam>
		/// <typeparam name="T5">The type of the fifth value to combine into the hash code.</typeparam>
		/// <typeparam name="T6">The type of the sixth value to combine into the hash code.</typeparam>
		/// <typeparam name="T7">The type of the seventh value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <param name="value4">The forth value to combine into the hash code.</param>
		/// <param name="value5">The fifth value to combine into the hash code.</param>
		/// <param name="value6">The sixth value to combine into the hash code.</param>
		/// <param name="value7">The seventh value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3, T4, T5, T6, T7>(
			T1 value1,
			T2 value2,
			T3 value3,
			T4 value4,
			T5 value5,
			T6 value6,
			T7 value7)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);
			hashCode.Add(value4);
			hashCode.Add(value5);
			hashCode.Add(value6);
			hashCode.Add(value7);

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T1">The type of the first value to combine into the hash code.</typeparam>
		/// <typeparam name="T2">The type of the second value to combine into the hash code.</typeparam>
		/// <typeparam name="T3">The type of the third value to combine into the hash code.</typeparam>
		/// <typeparam name="T4">The type of the forth value to combine into the hash code.</typeparam>
		/// <typeparam name="T5">The type of the fifth value to combine into the hash code.</typeparam>
		/// <typeparam name="T6">The type of the sixth value to combine into the hash code.</typeparam>
		/// <typeparam name="T7">The type of the seventh value to combine into the hash code.</typeparam>
		/// <typeparam name="T8">The type of the eight value to combine into the hash code.</typeparam>
		/// <param name="value1">The first value to combine into the hash code.</param>
		/// <param name="value2">The second value to combine into the hash code.</param>
		/// <param name="value3">The third value to combine into the hash code.</param>
		/// <param name="value4">The forth value to combine into the hash code.</param>
		/// <param name="value5">The fifth value to combine into the hash code.</param>
		/// <param name="value6">The sixth value to combine into the hash code.</param>
		/// <param name="value7">The seventh value to combine into the hash code.</param>
		/// <param name="value8">The eight value to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T1, T2, T3, T4, T5, T6, T7, T8>(
			T1 value1,
			T2 value2,
			T3 value3,
			T4 value4,
			T5 value5,
			T6 value6,
			T7 value7,
			T8 value8)
		{
			var hashCode = new HashCode(value1.GetHashCode());

			hashCode.Add(value2);
			hashCode.Add(value3);
			hashCode.Add(value4);
			hashCode.Add(value5);
			hashCode.Add(value6);
			hashCode.Add(value7);
			hashCode.Add(value8);

			return hashCode.ToHashCode();
		}


		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <typeparam name="T">The type of the values to combine into the hash code.</typeparam>
		/// <param name="values">The values to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine<T>(params T[] values)
		{
			if (values.Length == 0)
			{
				return 0;
			}

			var hashCode = new HashCode(values[0].GetHashCode());

			for (int i = 1; i < values.Length; i++)
			{
				hashCode.Add(values[i].GetHashCode());
			}

			return hashCode.ToHashCode();
		}

		/// <summary>
		/// Combines values into a hash code.
		/// </summary>
		/// <param name="values">The values to combine into the hash code.</param>
		/// <returns>The calculated hash code.</returns>
		public static int Combine(params object[] values)
		{
			if (values.Length == 0)
			{
				return 0;
			}

			var hashCode = new HashCode(values[0].GetHashCode());

			for (int i = 1; i < values.Length; i++)
			{
				hashCode.Add(values[i].GetHashCode());
			}

			return hashCode.ToHashCode();
		}
#endregion
	}
}
