using UnityEngine;

namespace Actor.Player
{
    public class TopDownViewPlayerController : JGK.Actor.Player.PlayerController
    {
        protected override void OnEnable()
        {
            base.OnEnable();

            inputHandler.DragStarted += UpdateMovement;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            inputHandler.DragStarted -= UpdateMovement;
        }

        protected override void Update()
        {
            base.Update();

            if (inputHandler.IsDragging)
            {
                Debug.Log(inputHandler.PointInput);
            }
        }

        protected override void UpdateMovement()
        {
            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = actorController.GetPosition();
            targetPosition.x = worldPoint.x;

            Vector3 direction = targetPosition - actorController.GetPosition();

            actorController.Move(targetPosition, false);
            actorController.Rotate(direction);
        }
    }
}