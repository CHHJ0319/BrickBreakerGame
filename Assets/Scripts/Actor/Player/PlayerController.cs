using UnityEngine;

namespace Actor.Player
{
    public class PlayerController : JGK.Actor.Player.PlayerController
    {
        public Actor.TargetPointController targetPoint;

        protected override void OnEnable()
        {
            base.OnEnable();

            inputHandler.Clicked += UpdateMovement;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            inputHandler.Clicked -= UpdateMovement;
        }

        protected override void Update()
        {
            base.Update();

            if (inputHandler.IsDragging)
            {
                MoveTargetPoint();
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
        private void MoveTargetPoint()
        {
            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = worldPoint;
            targetPosition.y = 0.5f;

            targetPoint.TrackMousePosition(targetPosition);
        }
    }
}