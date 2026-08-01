using TileFramework.Unity.Mapping;
using UnityEngine;

namespace TileFramework.Unity.Installation
{
    [CreateAssetMenu(
        fileName = "TileAgentSettings",
        menuName = "Tile Framework/Tile Agent Settings")]
    public sealed class TileAgentSettings :
        ScriptableObject
    {
        [Header("Movement")]
        [Min(0.01f)]
        public float TilesPerSecond = 4f;

    }
}