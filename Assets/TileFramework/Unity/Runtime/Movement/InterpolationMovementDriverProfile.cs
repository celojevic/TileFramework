using UnityEngine;

using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Movement
{
    [CreateAssetMenu(
        menuName = "TileFramework/Movement/Interpolation Driver")]
    public sealed class InterpolationMovementDriverProfile :
        MovementDriverProfile
    {
        public override IMovementDriver Create(
            TileAgent agent,
            TileWorld world,
            TileAgentSettings settings)
        {
            return new TileInterpolationDriver(
                settings.TilesPerSecond);
        }
    }
}