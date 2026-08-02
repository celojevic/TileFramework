using DG.Tweening;
using DG.Tweening.Core.Easing;
using UnityEngine;

using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.DOTween
{
    public sealed class DOTweenMovementInterpolator :
        IMovementInterpolator
    {
        private readonly IGridWorldMapper _mapper;
        private readonly Ease _ease;


        public DOTweenMovementInterpolator(
            IGridWorldMapper mapper,
            Ease ease)
        {
            _mapper = mapper;
            _ease = ease;
        }


        public Vector3 Evaluate(
            MovementSnapshot snapshot)
        {
            Vector3 from =
                _mapper.TileToWorld(
                    snapshot.FromTile);


            Vector3 to =
                _mapper.TileToWorld(
                    snapshot.ToTile);

            float easedProgress =
                DOVirtual.EasedValue(
                    0f,
                    1f,
                    snapshot.Progress,
                    _ease);

            return Vector3.Lerp(
                from,
                to,
                easedProgress);
        }
    }
}