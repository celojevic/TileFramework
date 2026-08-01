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
            this._target = target;
            this._interpolator = interpolator;
        }


        public void Present(
            MovementSnapshot snapshot)
        {
            _target.position =
                _interpolator.Evaluate(snapshot);
        }
    }
}