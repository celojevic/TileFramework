using UnityEngine;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Presentation
{
    [CreateAssetMenu(
        menuName = "TileFramework/Presentation/Linear Interpolator")]
    public sealed class LinearMovementInterpolatorProfile :
        MovementInterpolatorProfile
    {
        public override IMovementInterpolator Create(
            IGridWorldMapper mapper)
        {
            return new LinearMovementInterpolator(
                mapper);
        }
    }
}