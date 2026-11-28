using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{

    public class GridNode : IGridNode
    {

        public TileCoordinate Coordinate { get; }
        public bool Walkable { get; set; } = true;

        private float _cost = 1f;

        public float Cost
        {
            get => _cost;
            set
            {
                _cost = value;
                Owner?.NotifyCostChanged(value);
            }
        }

        /// <summary>
        /// Grid that tracks the cheapest cost assigned to its nodes.
        /// </summary>
        internal SquareGrid Owner { get; set; }
        
        public GridNode(TileCoordinate coordinate)
        {
            Coordinate = coordinate;
        }
    }

}