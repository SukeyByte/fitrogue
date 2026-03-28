using UnityEngine;

namespace FitRogue.Player
{
    public interface IInputProvider
    {
        Vector2 GetMovementDelta();
        bool IsAvailable();
    }
}
