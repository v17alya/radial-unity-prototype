using System.Collections.Generic;
using UnityEngine;

namespace RadialPrototype.Game.Fracture
{
    /// <summary>
    /// Finds which pieces of an obstacle still hold together. Pieces that touch by a side or a corner are one
    /// island; an obstacle cut through falls into several.
    /// </summary>
    public sealed class PieceIslands
    {
        // Neighbours on the grid are at most one cell apart on each axis; the margin forgives rounding.
        private const float Reach = 1.5f;

        private readonly int[][] _neighbours;
        private readonly int[] _islands;
        private readonly Stack<int> _open = new Stack<int>();

        /// <param name="centers">Where each piece sits in the obstacle, on the grid it was cut by.</param>
        public PieceIslands(IReadOnlyList<Vector3> centers, float cellSize)
        {
            _islands = new int[centers.Count];
            _neighbours = new int[centers.Count][];
            var near = new List<int>(8);
            for (int i = 0; i < centers.Count; i++)
            {
                near.Clear();
                for (int j = 0; j < centers.Count; j++)
                {
                    Vector3 offset = centers[j] - centers[i];
                    if (i != j && Mathf.Abs(offset.x) < cellSize * Reach && Mathf.Abs(offset.y) < cellSize * Reach)
                    {
                        near.Add(j);
                    }
                }

                _neighbours[i] = near.ToArray();
            }
        }

        /// <summary>
        /// Groups the pieces that hold together.
        /// </summary>
        /// <param name="bodies">The body each piece is on, negative for a piece that is on none. Pieces on
        /// different bodies never hold together.</param>
        /// <param name="sizes">Filled with the number of pieces in each island.</param>
        /// <returns>The island of each piece, or -1; valid until the next call.</returns>
        public IReadOnlyList<int> Find(IReadOnlyList<int> bodies, List<int> sizes)
        {
            sizes.Clear();
            for (int i = 0; i < _islands.Length; i++)
            {
                _islands[i] = -1;
            }

            for (int i = 0; i < _islands.Length; i++)
            {
                if (bodies[i] >= 0 && _islands[i] < 0)
                {
                    sizes.Add(Fill(i, sizes.Count, bodies));
                }
            }

            return _islands;
        }

        private int Fill(int first, int island, IReadOnlyList<int> bodies)
        {
            int size = 0;
            _islands[first] = island;
            _open.Push(first);
            while (_open.Count > 0)
            {
                int piece = _open.Pop();
                size++;
                foreach (int next in _neighbours[piece])
                {
                    if (_islands[next] < 0 && bodies[next] == bodies[first])
                    {
                        _islands[next] = island;
                        _open.Push(next);
                    }
                }
            }

            return size;
        }
    }
}
