using TileFramework.Core.Movement;

namespace TileFramework.Unity.Presentation
{
    public interface IMovementPresenter
    {
        void Present(
            MovementSnapshot snapshot);
    }
}