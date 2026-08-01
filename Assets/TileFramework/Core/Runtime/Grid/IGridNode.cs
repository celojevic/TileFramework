using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    
    public interface IGridNode
    {
        TileCoordinate Coordinate { get; }

        bool Walkable { get; set; }

        float Cost { get; set; }
    }
    
    

}