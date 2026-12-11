using UnityEngine;

namespace Actor.Player
{
    public class PlayerController : JGK.Actor.Player.PlayerController
    {
        public TargetPointerController targetPointerController;
        public AimLineController aimLineController;
        public Actor.Ball.BallLauncher ballLauncher;

        private bool isAiming = false;
        private Vector3 targetPoint;
        private Vector3 launchPoint;

        protected override void Awake()
        {
            base.Awake();

            targetPoint = Vector3.zero;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            inputHandler.Clicked += UpdateMovement;
            inputHandler.Clicked += UpdateRotaion;
            inputHandler.DragStarted += ResetBall;
            inputHandler.DragStarted += () => SetAimVisible(true);
            inputHandler.DragEnded += () => SetAimVisible(false);
            inputHandler.DragEnded += LaunchBall;

            //inputHandler.InteractPerformed += ActorManager.Instance.MoveBrickRows;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            inputHandler.Clicked -= UpdateMovement;
            inputHandler.Clicked -= UpdateRotaion;
            inputHandler.DragStarted -= ResetBall;
            inputHandler.DragStarted -= () => SetAimVisible(true);
            inputHandler.DragEnded -= () => SetAimVisible(false);
            inputHandler.DragEnded -= LaunchBall;
        }

        protected override void Update()
        {
            base.Update();

            if (inputHandler.IsDragging)
            {
                isAiming = true;
                //SetAimVisible(true);
                UpdateAiming();
                UpdateRotaion();
            }
            else
            {
                isAiming = false;
                //SetAimVisible(false);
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
            if (targetPointerController == null || aimLineController == null)
            {
                return;
            }

            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            targetPoint = worldPoint;
            targetPoint.y = 0.5f;

            targetPointerController.UpdateTargetPoint(targetPoint);
            aimLineController.UpdateAimLine(actorController.GetPosition(), targetPoint);
        }

        private void SetAimVisible(bool isVisible)
        {
            targetPointerController.SetVisible(isVisible);
            aimLineController.SetVisible(isVisible);
        }

        private void LaunchBall()
        {
            if(ballLauncher == null)
            {
                return;
            }

            targetPoint.y = 0.3f;

            ActorManager.Instance.SetBrickAreaEnabled(true);
            if (ActorManager.Instance.IsAimPositionInsideBrickArea(targetPoint))
            {
                ActorManager.Instance.SetBrickAreaEnabled(false);
                ballLauncher.LaunchBall(targetPoint, launchPoint);
                TurnManager.Instance.OnBallLaunched();
            }
            else
            {
                ActorManager.Instance.SetBrickAreaEnabled(false);
            }
        }

        public void ResetBall()
        {
            launchPoint = actorController.GetPosition();
            launchPoint.y = 0.3f;

            ballLauncher.ResetBall(launchPoint);
        }
    }
}