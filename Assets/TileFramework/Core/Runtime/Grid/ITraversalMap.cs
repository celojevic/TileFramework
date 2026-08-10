using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public interface ITraversalMap
    {
        bool CanTraverse(
            TileCoordinate from,
            TileCoordinate to);

        void Block(
            TileCoordinate from,
            TileCoordinate to);

        void Unblock(
            TileCoordinate from,
            TileCoordinate to);
    }
}