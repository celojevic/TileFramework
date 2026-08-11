using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class ElevationMap :
        IElevationMap
    {
        private readonly Dictionary<TileCoordinate, int> _heights =
            new Dictionary<TileCoordinate, int>();


        public int GetHeight(
            TileCoordinate coordinate)
        {
            if (_heights.TryGetValue(
                    coordinate,
                    out int height))
            {
                return height;
            }

            return 0;
        }


        public void SetHeight(
            TileCoordinate coordinate,
            int height)
        {
            _heights[coordinate] = height;
        }


        public void Clear()
        {
            _heights.Clear();
        }
    }
}