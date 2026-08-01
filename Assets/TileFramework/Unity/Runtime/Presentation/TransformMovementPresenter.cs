using TileFramework.Core.Movement;
using UnityEngine;

namespace TileFramework.Unity.Presentation
{
    public sealed class TransformMovementPresenter :
        IMovementPresenter
    {
        private readonly Transform _transform;

        private readonly IMovementInterpolator _interpolator;

        public TransformMovementPresenter(
            Transform transform,
            IMovementInterpolator interpolator)
        {
            _transform = transform;
            _interpolator = interpolator;
        }

        public void Present(
            MovementSnapshot snapshot)
        {
            _transform.position =
                _interpolator.Evaluate(snapshot);
        }
    }
}