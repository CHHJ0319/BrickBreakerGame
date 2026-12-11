using JGK.Actor;
using TMPro;
using UnityEngine;

namespace Actor
{
    public class BallController : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 0.5f)]
        private float minVerticalRatio = 0.2f;
        private float lastVerticalSign = 1f;

        private Rigidbody rb;

        [SerializeField] private bool isLaunched;
        private Vector3 currentVelocity;
        private int ballStopperLayer;
        private bool hasPassedBallStopper;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
         
            ballStopperLayer = LayerMask.NameToLayer("BallStopper");
        }

        private void FixedUpdate()
        {
            if (isLaunched)
            {
                MaintainSpeed();
                MaintainMinimumAngle();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer == ballStopperLayer)
            {
                Debug.Log("BallStopper와 첫 충돌 발생!");
                if (!hasPassedBallStopper)
                {
                    hasPassedBallStopper = true;
                    return;
                }

                Stop();
            }
        }

        public void Lauch(Vector3 targetPoint, Vector3 launchPoint, float speed)
        {
            transform.position = launchPoint;
            Vector3 direction = targetPoint - transform.position;

            currentVelocity = direction.normalized * speed;
            rb.linearVelocity = currentVelocity;

            isLaunched = true;
        }

        public void Move(Vector3 position)
        {
            transform.position = position;
        }

        private void MaintainSpeed()
        {
            if (rb.linearVelocity.sqrMagnitude > 0f)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * currentVelocity.magnitude;
            }
        }

        private void Stop()
        {
            isLaunched = false;
            hasPassedBallStopper = false;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        private void MaintainMinimumAngle()
        {
            Vector3 velocity = rb.linearVelocity;

            if (velocity.sqrMagnitude < 0.0001f)
                return;

            if (Mathf.Abs(velocity.z) > 0.001f)
            {
                lastVerticalSign = Mathf.Sign(velocity.z);
            }

            Vector3 direction = velocity.normalized;

            if (Mathf.Abs(direction.z) < minVerticalRatio)
            {
                float x = Mathf.Sign(direction.x) *
                          Mathf.Sqrt(1f - minVerticalRatio * minVerticalRatio);

                float z = lastVerticalSign * minVerticalRatio;

                direction = new Vector3(x, 0f, z);

                rb.linearVelocity = direction * velocity.magnitude;
            }
        }
    }
}