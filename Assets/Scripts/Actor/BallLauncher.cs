using System.Collections.Generic;
using UnityEngine;

namespace Actor
{
    public class BallLauncher : MonoBehaviour
    {
        [SerializeField] private float launchSpeed = 10.0f;

        [SerializeField] private List<BallController> balls = new List<BallController>();

        public void LaunchBall(Vector3 targetPoint, Vector3 launchPoint)
        {
            foreach (BallController ball in balls)
            {
                ball.Lauch(targetPoint, launchPoint, launchSpeed);
            }
        }

        public void ResetBall(Vector3 position)
        {
            foreach (BallController ball in balls)
            {
                ball.ResetBallState(position);
            }
        }
    }
}