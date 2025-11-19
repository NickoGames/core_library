using System;
using System.Collections.Generic;
using System.Diagnostics;
using Core.Collections;

namespace Core.Pathfinding
{
	/// <summary>
	/// A* implementation <see href="https://en.wikipedia.org/wiki/A*_search_algorithm"/>.
	/// </summary>
	public class AStar<TNode, TScore>
		where TNode : IEquatable<TNode>
		where TScore : IComparable<TScore>
	{
		/// <summary>
		/// Set of discovered nodes that may need to be (re-)expanded.<br/>
		/// Node contains the score for the current best guess as to how cheap a path could be from start to finish if it goes through a a given.
		/// </summary>
		private readonly Dictionary<TNode, Node> openSet = new();

		/// <summary>
		/// Min-heap of discovered nodes that may need to be (re-)expanded.
		/// </summary>
		private readonly FibonacciHeap<TNode, TScore> openHeap = new(default);

		/// <summary>
		/// For node n, cameFrom[n] is the node immediately preceding it on the cheapest path from start to n currently known.
		/// </summary>
		private readonly Dictionary<TNode, TNode> cameFrom = new();

		/// <summary>
		/// The cost of the currently known cheapest path from start to a node.
		/// </summary>
		private readonly Dictionary<TNode, TScore> gScores = new();

		private readonly Stack<Node> nodePool = new();

		private readonly Func<TNode, TNode, TScore> h;
		private readonly Func<TNode, IEnumerable<TNode>> getNeighbors;
		private readonly Func<TNode, TNode, TScore> getWeight;
		private readonly Func<TScore, TScore, TScore> sumScores;

		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="h">The heuristic function that estimates the cost to reach goal from a given node.</param>
		/// <param name="getNeighbors"></param>
		/// <param name="getWeight">The weight of one edge to another</param>
		/// <param name="sumScores">Adding up two scores.</param>
		public AStar(
			Func<TNode, TNode, TScore> h,
			Func<TNode, IEnumerable<TNode>> getNeighbors,
			Func<TNode, TNode, TScore> getWeight,
			Func<TScore, TScore, TScore> sumScores)
		{
			this.h = h;
			this.getNeighbors = getNeighbors;
			this.getWeight = getWeight;
			this.sumScores = sumScores;
		}

		/// <inheritdoc cref="FindPath(TNode,TNode,Func{TNode, TNode, bool},List{TNode})"/>
		public bool FindPath(
			TNode start,
			TNode goal,
			List<TNode> outPath)
		{
			return FindPath(start, goal, EqualNodes, outPath);
		}

		/// <summary>
		/// Searches for the cheapest path from <see cref="start"/> to <see cref="goal"/>.
		/// </summary>
		/// <remarks>
		/// This is <b>not thread safe!</b>
		/// </remarks>
		/// <param name="start">The start position of the path.</param>
		/// <param name="goal">The destination of the path.</param>
		/// <param name="proximity">Indicates if a given node is close enough to consider the given goal as reached.</param>
		/// <param name="outPath">Will be cleared and filled with the found path.</param>
		/// <returns>Indicates if a path could be found.</returns>
		public bool FindPath(
			TNode start,
			TNode goal,
			Func<TNode, TNode, bool> proximity,
			List<TNode> outPath)
		{
			outPath.Clear();

			try
			{
				TScore startScore = h(start, goal);

				Node startNode = NewNode(start, startScore);
				openSet.Add(start, startNode);
				openHeap.Insert(startNode);

				gScores[start] = default;

				while (!openHeap.IsEmpty())
				{
					var currentNode = (Node) openHeap.RemoveMin();
					TNode current = currentNode.Data;
					bool removed = openSet.Remove(current);
					Debug.Assert(removed);

					ReleaseNode(currentNode);

					if (proximity(current, goal))
					{
						ReconstructTask(current, outPath);
						return true;
					}

					foreach (TNode neighbor in getNeighbors(current))
					{
						// distance from start to the neighbor through current
						TScore tentativeGScore = sumScores(gScores[current], getWeight(current, neighbor));

						if (!gScores.TryGetValue(neighbor, out TScore gScore) || tentativeGScore.CompareTo(gScore) < 0)
						{
							// This path to neighbor is better than any previous one. Record it.
							cameFrom[neighbor] = current;
							gScores[neighbor] = tentativeGScore;

							TScore fScore = sumScores(tentativeGScore, h(neighbor, goal));

							if (openSet.TryGetValue(neighbor, out Node neighborNode))
							{
								openHeap.DecreaseKey(neighborNode, fScore);
							}
							else
							{
								neighborNode = NewNode(neighbor, fScore);
								openHeap.Insert(neighborNode);
								openSet.Add(neighbor, neighborNode);
							}
						}
					}
				}
				return false;
			}
			finally
			{
				// If this instance is not reset properly after each search, it will probably malfunction next time.
				Reset();
			}
		}

		private Node NewNode(TNode data, TScore key)
		{
			if (nodePool.TryPop(out Node node))
			{
				node.Reset(data, key);
			}
			else
			{
				node = new Node(data, key);
			}

			return node;
		}

		private void ReleaseNode(Node node)
		{
			node.Reset(default, default);

			nodePool.Push(node);
		}

		private void Reset()
		{
			foreach (Node node in openSet.Values)
			{
				nodePool.Push(node);
			}

			openSet.Clear();
			openHeap.Clear();
			cameFrom.Clear();
			gScores.Clear();
		}

		private void ReconstructTask(TNode current, List<TNode> outPath)
		{
			Debug.Assert(outPath.Count == 0);

			outPath.Add(current);

			while (cameFrom.TryGetValue(current, out current))
			{
				outPath.Add(current);
			}

			outPath.Reverse();
		}

		private class Node : FibonacciHeapNode<TNode, TScore>
		{
			/// <inheritdoc />
			public Node(TNode waypoint, TScore score) : base(waypoint, score) { }

			/// <summary>
			/// To support pooling.
			/// </summary>
			public void Reset(TNode waypoint, TScore score)
			{
				Right = this;
				Left = this;
				Data = waypoint;
				Key = score;

				Child = default;
				Parent = default;
				Mark = default;
				Degree = default;
			}
		}

		private bool EqualNodes(TNode current, TNode goal) => goal.Equals(current);
	}
}
