using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class SquareGrid : 
        IGrid<GridNode>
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
        
        private readonly List<GridNode> _neighbors =
            new(8);

        public GridBounds Bounds { get; }

        public int Width => Bounds.Width;

        public int Height => Bounds.Height;
        
        private readonly NeighborMode _neighborMode;

        public SquareGrid(GridBounds bounds,
            NeighborMode neighborMode = NeighborMode.Orthogonal)
        {
            Bounds = bounds;
            _neighborMode = neighborMode;

            _nodes = new GridNode[Width, Height];

            foreach (var coordinate in bounds.Enumerate())
            {
                int x = coordinate.X - Bounds.Min.X;
                int y = coordinate.Y - Bounds.Min.Y;

                _nodes[x, y] = new GridNode(coordinate);
            }
            
            _offsets =
                _neighborMode == NeighborMode.EightWay
                    ? EightWayOffsets
                    : OrthogonalOffsets;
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
        
        public IReadOnlyList<GridNode> GetNeighbors(
            IGridNode node)
        {
            _neighbors.Clear();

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
                    Bounds.Min.X;

                int y =
                    neighborCoordinate.Y -
                    Bounds.Min.Y;

                if (x < 0 ||
                    x >= Width ||
                    y < 0 ||
                    y >= Height)
                {
                    continue;
                }

                _neighbors.Add(
                    _nodes[x, y]);
            }

            return _neighbors;
        }

        private GridNode GetInternal(TileCoordinate coordinate)
        {
            int x = coordinate.X - Bounds.Min.X;
            int y = coordinate.Y - Bounds.Min.Y;

            return _nodes[x, y];
        }
    }
}