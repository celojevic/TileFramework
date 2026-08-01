using TileFramework.Core.Movement;
using UnityEngine;

namespace TileFramework.Unity.Presentation
{
    public interface IMovementInterpolator
    {
        Vector3 Evaluate(
            MovementSnapshot snapshot);
    }
}