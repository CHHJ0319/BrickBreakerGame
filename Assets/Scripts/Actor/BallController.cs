using UnityEngine;

namespace Actor
{
    public class BallController : MonoBehaviour
    {
        private Rigidbody rb;

        private Vector3 currentVelocity;
        private bool isLaunched;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (isLaunched)
            {
                MaintainSpeed();
            }
        }

        public void Lauch(Vector3 direction, float speed)
        {
            currentVelocity = direction.normalized * speed;
            rb.linearVelocity = currentVelocity;

            isLaunched = true;
        }

        private void MaintainSpeed()
        {
            rb.linearVelocity = currentVelocity;
        }
    }
}