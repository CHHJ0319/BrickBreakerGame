using UnityEngine;

namespace Actor.Player
{
    public class PlayerController : JGK.Actor.Player.PlayerController
    {
        public Actor.TargetPointController targetPoint;

        private bool isAiming = false;

        protected override void OnEnable()
        {
            base.OnEnable();

            inputHandler.Clicked += UpdateMovement;
            inputHandler.Clicked += UpdateRotaion;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            inputHandler.Clicked -= UpdateMovement;
            inputHandler.Clicked -= UpdateRotaion;
        }

        protected override void Update()
        {
            base.Update();

            if (inputHandler.IsDragging)
            {
                isAiming = true;
                MoveTargetPoint();
                UpdateRotaion();
            }
            else
            {
                isAiming = false;
            }
        }

        protected override void UpdateMovement()
        {
            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = worldPoint;
            targetPosition.y = 0f;
            targetPosition.z = 0f;

            actorController.Move(targetPosition, false);
        }

        protected override void UpdateRotaion()
        {
            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = worldPoint;
            targetPosition.y = 0f;
            if(!isAiming)
            {
                targetPosition.z = 0f;
            }

            Vector3 direction = targetPosition - actorController.GetPosition();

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