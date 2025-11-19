namespace Core.Extensions
{
	public static class StringExtensions
	{
		/// <summary>
		/// Provides a stable HashCode that that wont change between executions.
		/// </summary>
		/// <remarks>
		/// <see cref="string.GetHashCode"/> is not deterministic and changes every time the application runs in .Net Core.
		/// </remarks>
		public static int GetHashCodeStable(this string value)
		{
			unchecked
			{
				int hash1 = 5381;
				int hash2 = hash1;

				for (int i = 0; i < value.Length && value[i] != '\0'; i += 2)
				{
					hash1 = ((hash1 << 5) + hash1) ^ value[i];
					if (i == value.Length - 1 || value[i + 1] == '\0')
					{
						break;
					}
					hash2 = ((hash2 << 5) + hash2) ^ value[i + 1];
				}

				return hash1 + hash2 * 1566083941;
			}
		}
	}
}
