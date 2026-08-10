using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public static class GridFootprintExtensions
    {
        public static IEnumerable<TileCoordinate> EnumerateTiles(
            this GridFootprint footprint,
            TileCoordinate anchor)
        {
            for (int y = 0; y < footprint.Height; y++)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    yield return new TileCoordinate(
                        anchor.X + x,
                        anchor.Y + y);
                }
            }
        }
    }
}