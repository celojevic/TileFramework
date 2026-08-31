using System;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathLink :
        IPathLink
    {
        public TileCoordinate From { get; }

        public TileCoordinate To { get; }

        public float Cost { get; }

        public bool IsBidirectional { get; }
        public bool CanTraverse { get; }
        
        public PathLink(
            TileCoordinate from,
            TileCoordinate to,
            float cost = 1f,
            bool isBidirectional = true,
            bool canTraverse = true)
        {
            if (from == to)
            {
                throw new ArgumentException(
                    "A path link must connect two different tiles.");
            }

            if (cost < 0f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(cost));
            }

            From = from;
            To = to;
            Cost = cost;
            IsBidirectional = isBidirectional;
            CanTraverse = canTraverse;
        }
        
    }
}