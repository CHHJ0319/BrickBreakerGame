using UnityEngine;

namespace Actor
{
    public class AimLineController : MonoBehaviour
    {
        [SerializeField] private float maxLineLength = 15f;

        private LineRenderer lineRenderer;

        private void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();

            if (lineRenderer == null)
            {
                return;
            }

            SetVisible(false);
        }

        public void UpdateAimLine(Vector3 startPos, Vector3 endPos)
        {
            lineRenderer.SetPosition(0, startPos);
            lineRenderer.SetPosition(1, endPos);
        }

        public void SetVisible(bool isVisible)
        {
            lineRenderer.enabled = isVisible;
        }
    }
}