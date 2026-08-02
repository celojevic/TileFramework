using DG.Tweening;
using UnityEngine;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.DOTween
{
    [CreateAssetMenu(
        menuName = "TileFramework/Presentation/DOTween Interpolator")]
    public sealed class DOTweenMovementInterpolatorProfile :
        MovementInterpolatorProfile
    {
        [SerializeField]
        private Ease _ease = Ease.Linear;


        public override IMovementInterpolator Create(
            IGridWorldMapper mapper)
        {
            return new DOTweenMovementInterpolator(
                mapper,
                _ease);
        }
    }
}