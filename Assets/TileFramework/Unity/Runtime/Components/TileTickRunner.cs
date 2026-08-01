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
            _agent.Tick(
                Time.deltaTime);
        }
    }
}