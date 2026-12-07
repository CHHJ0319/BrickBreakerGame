using UnityEngine;

namespace Actor
{
    public class TargetPointController : MonoBehaviour
    {
        [SerializeField] private bool useSmoothing = false;
        [SerializeField] private float smoothSpeed = 15f;

        public void TrackMousePosition(Vector3 targetPosition)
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
    }
}