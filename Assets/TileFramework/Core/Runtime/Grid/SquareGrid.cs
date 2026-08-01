using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class SquareGrid : 
        IGrid<GridNode>
    {
        private static readonly TileCoordinate[] NeighborOffsets =
        {
            TileCoordinate.Up,
            TileCoordinate.Down,
            TileCoordinate.Left,
            TileCoordinate.Right
        };

        private readonly GridNode[,] _nodes;

        public GridBounds Bounds { get; }

        public int Width => Bounds.Width;

        public int Height => Bounds.Height;

        public SquareGrid(GridBounds bounds)
        {
            Bounds = bounds;

            _nodes = new GridNode[Width, Height];

            foreach (var coordinate in bounds.Enumerate())
            {
                int x = coordinate.X - Bounds.Min.X;
                int y = coordinate.Y - Bounds.Min.Y;

                _nodes[x, y] = new GridNode(coordinate);
            }
        }

        public bool Contains(TileCoordinate coordinate)
        {
            return Bounds.Contains(coordinate);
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

        public IReadOnlyList<GridNode> GetNeighbors(IGridNode node)
        {
            List<GridNode> neighbors = new(4);

            foreach (var offset in NeighborOffsets)
            {
                TileCoordinate neighborCoordinate = node.Coordinate + offset;

                if (TryGetNode(neighborCoordinate, out var neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }

            return neighbors;
        }

        private GridNode GetInternal(TileCoordinate coordinate)
        {
            int x = coordinate.X - Bounds.Min.X;
            int y = coordinate.Y - Bounds.Min.Y;

            return _nodes[x, y];
        }
    }
}