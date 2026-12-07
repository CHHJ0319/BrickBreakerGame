using JGK.Actor;
using UnityEngine;

namespace Actor.Player
{
    public class PlayerController : JGK.Actor.Player.PlayerController
    {
        public Actor.TargetPointController targetPointController;
        public Actor.AimLineController aimLineController;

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
                SetAimVisible(true);
                UpdateAiming();
                UpdateRotaion();
            }
            else
            {
                isAiming = false;
                SetAimVisible(false);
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

            actorController.Move(targetPosition, false);
        }

        protected override void UpdateRotaion()
        {
            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = actorController.GetPosition();
            targetPosition.x = worldPoint.x;
            if (isAiming)
            {
                targetPosition.z = worldPoint.z;
            }

            Vector3 direction = targetPosition - actorController.GetPosition();

            actorController.Rotate(direction);
        }

        private void UpdateAiming()
        {
            if (targetPointController == null || aimLineController == null)
            {
                return;
            }

            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            Vector3 targetPosition = worldPoint;
            targetPosition.y = 0.5f;

            targetPointController.UpdateTargetPoint(targetPosition);
            aimLineController.UpdateAimLine(actorController.GetPosition(), targetPosition);
        }

        private void SetAimVisible(bool isVisible)
        {
            targetPointController.SetVisible(isVisible);
            aimLineController.SetVisible(isVisible);
        }
    }
}