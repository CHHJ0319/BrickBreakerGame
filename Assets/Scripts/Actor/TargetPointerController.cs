using UnityEngine;

namespace Actor
{
    public class TargetPointerController : MonoBehaviour
    {
        [SerializeField] private bool useSmoothing = false;
        [SerializeField] private float smoothSpeed = 15f;

        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
            {
                return;
            }

            SetVisible(false);
        }

        public void UpdateTargetPoint(Vector3 targetPosition)
        {
            if (useSmoothing)
            {
                transform.position = Vector3.Lerp(
                    transform.position,
                    targetPosition,
                    Time.deltaTime * smoothSpeed
                );
            }
            else
            {
                transform.position = targetPosition;
            }
        }

        public void SetVisible(bool isVisible)
        {
            spriteRenderer.enabled = isVisible;
        }
    }
}