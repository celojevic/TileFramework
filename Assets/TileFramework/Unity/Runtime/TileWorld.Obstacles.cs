using TileFramework.Core.Math;

namespace TileFramework.Unity
{
    public sealed partial class TileWorld
    {
        public void RegisterObstacle(
            TileCoordinate coordinate)
        {
            Occupancy.TryOccupy(
                coordinate);
        }


        public void RemoveObstacle(
            TileCoordinate coordinate)
        {
            Occupancy.Vacate(
                coordinate);
        }
    }
}