using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class SquareGrid : 
        IGrid<GridNode>,
        ICostBounds
    {
        private static readonly TileCoordinate[] OrthogonalOffsets =
        {
            TileCoordinate.Up,
            TileCoordinate.Down,
            TileCoordinate.Left,
            TileCoordinate.Right
        };
        
        private static readonly TileCoordinate[] EightWayOffsets =
        {
            TileCoordinate.Up,
            TileCoordinate.Down,
            TileCoordinate.Left,
            TileCoordinate.Right,

            TileCoordinate.Up + TileCoordinate.Left,
            TileCoordinate.Up + TileCoordinate.Right,
            TileCoordinate.Down + TileCoordinate.Left,
            TileCoordinate.Down + TileCoordinate.Right
        };

        private readonly GridNode[,] _nodes;
        private readonly TileCoordinate[] _offsets;
        
        /// <summary>
        /// Lowest cost ever assigned to a node of this grid. It only
        /// moves down, so it stays a valid lower bound when costs are
        /// raised again later.
        /// </summary>
        public float MinimumCost { get; private set; } = 1f;

        public GridBounds Bounds { get; }
        private readonly int _minX;
        private readonly int _minY;
        private readonly int _maxX;
        private readonly int _maxY;

        public int Width => Bounds.Width;

        public int Height => Bounds.Height;
        
        private readonly NeighborMode _neighborMode;

        public SquareGrid(
            GridBounds bounds,
            NeighborMode neighborMode = NeighborMode.Orthogonal)
        {
            Bounds = bounds;
            _neighborMode = neighborMode;

            _minX = bounds.Min.X;
            _minY = bounds.Min.Y;
            _maxX = bounds.Max.X;
            _maxY = bounds.Max.Y;

            _nodes =
                new GridNode[Width, Height];

            // The grid is two-dimensional. Enumerating the bounds would
            // visit every layer and leave each node with the last layer's
            // Z, which no request coordinate would ever match.
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _nodes[x, y] =
                        new GridNode(
                            new TileCoordinate(
                                _minX + x,
                                _minY + y,
                                bounds.Min.Z))
                        {
                            Owner = this
                        };
                }
            }

            _offsets =
                _neighborMode == NeighborMode.EightWay
                    ? EightWayOffsets
                    : OrthogonalOffsets;
        }

        internal void NotifyCostChanged(
            float cost)
        {
            if (cost < MinimumCost)
                MinimumCost = cost;
        }

        public bool Contains(
            TileCoordinate coordinate)
        {
            return coordinate.X >= _minX &&
                   coordinate.X < _maxX &&
                   coordinate.Y >= _minY &&
                   coordinate.Y < _maxY;
        }

        public bool TryGetNode(TileCoordinate coordinate, out GridNode node)
        {
            if (!Contains(coordinate))
            {
                node = null;
                return false;
            }

            node = GetInternal(coordinate);
            return true;
        }

        public GridNode GetNode(TileCoordinate coordinate)
        {
            if (!Contains(coordinate))
                throw new ArgumentOutOfRangeException(nameof(coordinate));

            return GetInternal(coordinate);
        }

        public IReadOnlyList<GridNode> GetNeighbors(TileCoordinate coordinate)
        {
            return GetNeighbors(GetNode(coordinate));
        }
        
        /// <remarks>
        /// Returns a new list on every call. The grid used to hand out
        /// one shared list, which a second call (a nested lookup, or a
        /// search on another thread) silently overwrote.
        /// </remarks>
        public IReadOnlyList<GridNode> GetNeighbors(
            IGridNode node)
        {
            List<GridNode> neighbors =
                new List<GridNode>(_offsets.Length);

            GetNeighbors(
                node,
                neighbors);

            return neighbors;
        }

        public void GetNeighbors(
            IGridNode node,
            List<GridNode> results)
        {
            results.Clear();

            TileCoordinate coordinate =
                node.Coordinate;

            for (int i = 0;
                 i < _offsets.Length;
                 i++)
            {
                TileCoordinate neighborCoordinate =
                    coordinate + _offsets[i];

                int x =
                    neighborCoordinate.X -
                    _minX;

                int y =
                    neighborCoordinate.Y -
                    _minY;

                if (x < 0 ||
                    x >= Width ||
                    y < 0 ||
                    y >= Height)
                {
                    continue;
                }

                results.Add(
                    _nodes[x, y]);
            }
        }

        private GridNode GetInternal(
            TileCoordinate coordinate)
        {
            int x =
                coordinate.X - _minX;

            int y =
                coordinate.Y - _minY;

            return _nodes[x, y];
        }
    }
}