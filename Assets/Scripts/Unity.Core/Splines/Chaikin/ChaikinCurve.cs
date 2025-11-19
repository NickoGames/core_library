using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace Unity.Core.Splines.Chaikin
{
	public class ChaikinCurve
	{
		private readonly List<Vector3> smoothedPoints;

		public ChaikinCurve(IEnumerable<Vector3> path, uint smoothing)
		{
			smoothedPoints = path.ToList();

			var tmpPoints = new List<Vector3>(2 * smoothedPoints.Count - 2);

			for (uint i = 0; i < smoothing; i++)
			{
				SmoothPath(smoothedPoints, tmpPoints);

				tmpPoints = Interlocked.Exchange(ref smoothedPoints, tmpPoints);
				tmpPoints.Clear();
			}
		}

		public Vector3 GetAt(float t)
		{
			int segmentCount = smoothedPoints.Count - 1;
			int segment = (int) (t * segmentCount);
			Debug.Assert(segment >= 0);
			Debug.Assert(segment < smoothedPoints.Count);

			float segmentT = t * segmentCount % 1;

			return GetAt(segment, segmentT);
		}

		public Vector3 GetAt(int segment, float segmentT)
		{
			return smoothedPoints[segment] + segmentT * (smoothedPoints[segment + 1] - smoothedPoints[segment]);
		}

		public static List<Vector3> SmoothPath(List<Vector3> path)
		{
			var output = new List<Vector3>(2 * path.Count - 2);

			SmoothPath(path, output);

			return output;
		}

		// Licensed under the MIT license.
		// Read more here: http://www.idav.ucdavis.edu/education/CAGDNotes/Chaikins-Algorithm/Chaikins-Algorithm.html
		public static void SmoothPath(List<Vector3> path, List<Vector3> output)
		{
			output.Clear();
			output.Capacity = Math.Max(output.Capacity, 2 * path.Count - 2);

			if (path.Count > 0)
			{
				output.Add(path[0]);
			}
			for (int i = 0; i < path.Count - 1; i++)
			{
				Vector3 p0 = path[i];
				Vector3 p1 = path[i + 1];
				float p0x = p0.x;
				float p0y = p0.z;
				float p1x = p1.x;
				float p1y = p1.z;

				float qx = 0.75f * p0x + 0.25f * p1x;
				float qy = 0.75f * p0y + 0.25f * p1y;
				var Q = new Vector3(qx, 0, qy);

				float rx = 0.25f * p0x + 0.75f * p1x;
				float ry = 0.25f * p0y + 0.75f * p1y;
				var R = new Vector3(rx, 0, ry);

				output.Add(Q);
				output.Add(R);
			}

			if (path.Count > 1)
			{
				output.Add(path[path.Count - 1]);
			}
		}
	}
}
