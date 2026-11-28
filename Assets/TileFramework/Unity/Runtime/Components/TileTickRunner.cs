using UnityEngine;

namespace TileFramework.Unity
{
    [RequireComponent(typeof(TileAgent))]
    public sealed class TileTickRunner :
        MonoBehaviour
    {
        private TileAgent _agent;


        private void Awake()
        {
            _agent =
                GetComponent<TileAgent>();
        }


        private void Update()
        {
            // The agent is initialized by an installer, which may run
            // later than this component or fail. Ticking before then
            // would throw every frame.
            if (_agent.MovementSimulation == null)
                return;

            _agent.Tick(
                Time.deltaTime);
        }
    }
}