namespace TileFramework.Core.Movement
{
    public interface IMovementListenerProvider
    {
        void AddListener(
            IMovementListener listener);

        void RemoveListener(
            IMovementListener listener);
    }
}