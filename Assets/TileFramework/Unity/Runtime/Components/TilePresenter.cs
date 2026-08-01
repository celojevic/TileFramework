using UnityEngine;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity
{
    [RequireComponent(typeof(TileAgent))]
    public sealed class TilePresenter :
        MonoBehaviour
    {
        private TileAgent _agent;

        private IMovementPresenter _presenter;


        public void Initialize(
            IMovementPresenter presenter)
        {
            _presenter = presenter;
        }


        private void Awake()
        {
            _agent =
                GetComponent<TileAgent>();
        }


        private void LateUpdate()
        {
            if (_presenter == null)
                return;

            _presenter.Present(
                _agent.GetSnapshot());
        }
    }
}