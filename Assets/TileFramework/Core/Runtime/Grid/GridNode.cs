using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{

    public class GridNode : IGridNode
    {

        public TileCoordinate Coordinate { get; }
        public bool Walkable { get; set; } = true;
        public float Cost { get; set; } = 1;
        
        public GridNode(TileCoordinate coordinate)
        {
            Coordinate = coordinate;
        }
    }

}