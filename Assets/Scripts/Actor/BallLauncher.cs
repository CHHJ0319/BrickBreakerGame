using UnityEngine;

namespace Actor
{
    public class BallLauncher : MonoBehaviour
    {
        [SerializeField] private BallController ball;
        [SerializeField] private float launchSpeed = 10.0f;

        public void LaunchBall(Vector3 targetPoint)
        {
            ball.Lauch(targetPoint, launchSpeed);
        }

        public void ResetBall(Vector3 position)
        {
            ball.ResetBallState(position);
        }
    }
}