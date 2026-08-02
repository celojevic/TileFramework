using UnityEngine;
using TileFramework.Core.Movement;

namespace TileFramework.Unity.Presentation
{
    public sealed class TransformMovementPresenter :
        IMovementPresenter
    {
        private readonly Transform _target;
        private readonly IMovementInterpolator _interpolator;


        public TransformMovementPresenter(
            Transform target,
            IMovementInterpolator interpolator)
        {
            _target = target;
            _interpolator = interpolator;
        }

        public void Present(
            MovementSnapshot snapshot)
        {
            Vector3 position =
                _interpolator.Evaluate(snapshot);

            _target.position = position;
        }
    }
}