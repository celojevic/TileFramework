using TileFramework.Core.Math;
using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    public interface IGridWorldMapper
    {
        GridMapperSettings Settings { get; }

        Vector3 TileToWorld(
            TileCoordinate coordinate);

        TileCoordinate WorldToTile(
            Vector3 position);

        Vector3 GetTileCenter(
            TileCoordinate coordinate);

        Vector3 GetTileCorner(
            TileCoordinate coordinate);
    }
}