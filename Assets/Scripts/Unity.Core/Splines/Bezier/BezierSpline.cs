using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Unity.Core.Bezier
{
	public class BezierSpline
	{
		private static readonly Dictionary<int, long[]> _binomialCoefficients = new();

		private static long GetBinomialCoefficient(int n, int k)
		{
			if (n < 0)
			{
				throw new ArgumentOutOfRangeException(nameof(n), "Must be greater or equal to 0.");
			}
			if (k < 0 || k > n)
			{
				return 0;
			}

			if (!_binomialCoefficients.TryGetValue(n, out long[] coefficients))
			{
				coefficients = new long[n + 1];
				_binomialCoefficients[n] = coefficients;
			}

			long coefficient = coefficients[k];
			if (coefficient == 0)
			{
				coefficient = ComputeBinomialCoefficient(n, k);
				coefficients[k] = coefficient;
			}

			return coefficient;
		}

		private static long ComputeBinomialCoefficient(long n, long k)
		{
			// This function gets the total number of unique combinations based upon N and K.
			// N is the total number of items.
			// K is the size of the group.
			// Total number of unique combinations = N! / ( K! (N - K)! ).
			// This function is less efficient, but is more likely to not overflow when N and K are large.
			// Taken from:  http://blog.plover.com/math/choose.html
			//
			long r = 1;
			long d;
			if (k > n)
			{
				return 0;
			}
			for (d = 1; d <= k; d++)
			{
				r *= n--;
				r /= d;
			}
			return r;
		}

		private readonly Vector3[] nodes;

		public BezierSpline(IEnumerable<Vector3> path)
		{
			nodes = path.ToArray();
		}

		public Vector3 GetAt(float t)
		{
			int n = nodes.Length - 1;

			double x = 0d;
			double y = 0d;
			double z = 0d;

			for (int i = 0; i <= n; i++)
			{
				double binomialCoefficient = GetBinomialCoefficient(n, i);

				double factor = Math.Pow(1d - t, n - i) * Math.Pow(t, i);

				x += binomialCoefficient * factor * nodes[i].x;
				y += binomialCoefficient * factor * nodes[i].y;
				z += binomialCoefficient * factor * nodes[i].z;
			}

			return new Vector3((float) x, (float) y, (float) z);
		}
	}
}
