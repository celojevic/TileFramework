using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathNode : IPriorityQueueNode
    {
        public TileCoordinate Coordinate { get; }

        public PathNode Parent { get; set; }

        public float G { get; set; }

        public float H { get; set; }

        public float F => G + H;


        public bool Closed { get; set; }


        public int QueueIndex { get; set; } = -1;

        public PathNode(TileCoordinate coordinate)
        {
            Coordinate = coordinate;

            G = float.PositiveInfinity;
            H = 0f;
        }


        /// <summary>
        /// Returns the node to its unvisited state so it can be reused
        /// by the next search.
        /// </summary>
        internal void Reset()
        {
            Parent = null;
            G = float.PositiveInfinity;
            H = 0f;
            Closed = false;
            QueueIndex = -1;
        }


        public override string ToString()
        {
            return Coordinate.ToString();
        }
    }
}