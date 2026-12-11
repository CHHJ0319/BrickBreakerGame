using JGK.Actor;
using TMPro;
using UnityEngine;

namespace Actor
{
    public class BallController : MonoBehaviour
    {
        private Rigidbody rb;

        private Vector3 currentVelocity;
        [SerializeField] private bool isLaunched;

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

        public void Lauch(Vector3 targetPoint, Vector3 launchPoint, float speed)
        {
            transform.position = launchPoint;
            Vector3 direction = targetPoint - transform.position;

            if (direction == Vector3.zero)
            {
                direction = Vector3.forward;
            }

            currentVelocity = direction.normalized * speed;
            rb.linearVelocity = currentVelocity;

            isLaunched = true;
        }

        public void ResetBallState(Vector3 position)
        {
            isLaunched = false;
            rb.linearVelocity = Vector3.zero;
            transform.position = position;
        }

        private void MaintainSpeed()
        {
            if (rb.linearVelocity.sqrMagnitude > 0f)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * currentVelocity.magnitude;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.GetContact(0);

            Debug.Log($"충돌 대상: {collision.gameObject.name}");
            Debug.Log($"충돌 법선: {contact.normal}");
            Debug.Log($"충돌 직후 속도: {rb.linearVelocity}");
        }
    }
}