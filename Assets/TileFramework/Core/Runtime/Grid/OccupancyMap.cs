using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class OccupancyMap :
        IOccupancyMap
    {
        public int Count =>
            _occupied.Count;
        
        private readonly HashSet<TileCoordinate> _occupied =
            new HashSet<TileCoordinate>();


        public bool IsOccupied(
            TileCoordinate coordinate)
        {
            return _occupied.Contains(
                coordinate);
        }


        public bool TryOccupy(
            TileCoordinate coordinate)
        {
            return _occupied.Add(
                coordinate);
        }


        public void Vacate(
            TileCoordinate coordinate)
        {
            _occupied.Remove(
                coordinate);
        }


        public void Clear()
        {
            _occupied.Clear();
        }
    }
}