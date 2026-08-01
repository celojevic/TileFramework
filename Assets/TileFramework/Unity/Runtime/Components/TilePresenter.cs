using UnityEngine;
using TileFramework.Core.Movement;

namespace TileFramework.Unity.Presentation
{
    public sealed class TilePresenter : MonoBehaviour
    {
        private TileAgent _agent;

        private IMovementPresenter _presenter;

        public void Initialize(
            TileAgent agent,
            IMovementPresenter presenter)
        {
            _agent = agent;
            _presenter = presenter;
        }

        private void LateUpdate()
        {
            _presenter.Present(
                _agent.GetSnapshot());
        }
    }
}