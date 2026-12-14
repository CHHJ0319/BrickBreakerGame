using UnityEngine;

namespace Actor
{
    public class Ball : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 0.5f)]
        private float minVerticalRatio = 0.2f;

        private Rigidbody rb;

        public bool IsLaunched { get; private set; }
        private bool canStopByBallStopper;

        private Vector3 currentVelocity;
        private float lastVerticalSign = 1f;

        public int Damage { get; private set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (IsLaunched)
            {
                MaintainSpeed();
                MaintainMinimumAngle();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            int layer = collision.gameObject.layer;

            if (layer == Utils.GameLayers.Wall)
            {
                canStopByBallStopper = true;
            }
            else if (layer == Utils.GameLayers.Brick)
            {
                canStopByBallStopper = true;
                DataManager.Instance.AddSkillGauge();
            }
            else if (layer == Utils.GameLayers.BallStopper && canStopByBallStopper)
            {
                Stop();
            }
        }

        public void Initialize(string name, int damage)
        {
            gameObject.name = name;
            Damage = damage;
        }

        public void Lauch(Vector3 targetPoint, Vector3 launchPoint, float speed)
        {
            transform.position = launchPoint;
            Vector3 direction = targetPoint - transform.position;

            currentVelocity = direction.normalized * speed;
            rb.linearVelocity = currentVelocity;

            IsLaunched = true;
        }

        public void Move(Vector3 position)
        {
            transform.position = position;
        }

        public void ForceMove(Vector3 targetPosition)
        {
            canStopByBallStopper = true;

            Vector3 direction = (targetPosition - transform.position).normalized;
            rb.linearVelocity = direction * 10.0f;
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
            IsLaunched = false;
            canStopByBallStopper = false;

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