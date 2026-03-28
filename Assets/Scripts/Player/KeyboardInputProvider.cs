using UnityEngine;

namespace FitRogue.Player
{
    public class KeyboardInputProvider : IInputProvider
    {
        private readonly string hAxis;
        private readonly string vAxis;

        public KeyboardInputProvider(int playerIndex)
        {
            hAxis = playerIndex == 1 ? "Horizontal" : "Horizontal2";
            vAxis = playerIndex == 1 ? "Vertical" : "Vertical2";
        }

        public Vector2 GetMovementDelta()
        {
            float h = Input.GetAxisRaw(hAxis);
            float v = Input.GetAxisRaw(vAxis);
            return new Vector2(h, v).normalized;
        }

        public bool IsAvailable()
        {
            return true;
        }
    }
}
