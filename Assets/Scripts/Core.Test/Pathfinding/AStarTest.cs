using System.Collections.Generic;
using Core.Hex;
using Core.Pathfinding;
using NUnit.Framework;

namespace Core.Test.Pathfinding
{
	public class AStarTest
	{
		[Test]
		public void CanFindPathToGoal()
		{
			var aStar = new AStar<HexVector, uint>(
				HexDistance,
				Neighbors,
				(_, _) => 1u,
				(a, b) => a + b);

			List<HexVector> path = new List<HexVector>();

			bool success = aStar.FindPath(HexVector.Zero, new HexVector(2, 3), (a, b) => a == b, path);

			Assert.IsTrue(success);
			Assert.AreEqual(path.Count, 6);
		}

		[Test]
		public void CanBeReused()
		{
			var aStar = new AStar<HexVector, uint>(
				HexDistance,
				Neighbors,
				(_, _) => 1u,
				(a, b) => a + b);

			List<HexVector> path = new List<HexVector>();

			bool success = aStar.FindPath(HexVector.Zero, new HexVector(2, 3), (a, b) => a == b, path);

			success &= aStar.FindPath(HexVector.Zero, new HexVector(2, 3), (a, b) => a == b, path);

			Assert.IsTrue(success);
			Assert.AreEqual(path.Count, 6);
		}

		[Test]
		public void CanApproximateToGoal()
		{
			var aStar = new AStar<HexVector, uint>(
				HexDistance,
				Neighbors,
				(_, _) => 1u,
				(a, b) => a + b);

			List<HexVector> path = new List<HexVector>();

			bool success = aStar.FindPath(HexVector.Zero, new HexVector(2, 3), (a, b) => (a-b).Length() <= 1, path);

			Assert.IsTrue(success);
			Assert.AreEqual(path.Count, 5);
		}

		private uint HexDistance(HexVector from, HexVector to)
		{
			return (from - to).Length();
		}

		private static IEnumerable<HexVector> Neighbors(HexVector hexVector)
		{
			return new[]
			{
				hexVector + HexVector.NorthWest,
				hexVector + HexVector.NorthEast,
				hexVector + HexVector.East,
				hexVector + HexVector.SouthEast,
				hexVector + HexVector.SouthWest,
				hexVector + HexVector.West,
			};
		}
	}
}
