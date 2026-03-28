using UnityEngine;

namespace FitRogue.Player
{
    public class PlayerDistanceLimiter : MonoBehaviour
    {
        public float maxDistance = 12f;
        public float warningThreshold = 0.8f;

        private Transform player1;
        private Transform player2;

        public void SetPlayers(Transform p1, Transform p2)
        {
            player1 = p1;
            player2 = p2;
        }

        private void Update()
        {
            if (player1 == null || player2 == null) return;

            float distance = Vector3.Distance(player1.position, player2.position);
            if (distance > maxDistance)
            {
                // Pull players back toward each other
                var direction = (player2.position - player1.position).normalized;
                float overshoot = distance - maxDistance;
                player1.position += direction * (overshoot * 0.5f);
                player2.position -= direction * (overshoot * 0.5f);
            }
        }

        public bool IsNearLimit()
        {
            if (player1 == null || player2 == null) return false;
            return Vector3.Distance(player1.position, player2.position) > maxDistance * warningThreshold;
        }
    }
}
