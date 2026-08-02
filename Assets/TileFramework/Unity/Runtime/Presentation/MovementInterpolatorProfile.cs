using UnityEngine;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Presentation
{
    public abstract class MovementInterpolatorProfile :
        ScriptableObject
    {
        public abstract IMovementInterpolator Create(
            IGridWorldMapper mapper);
    }
}