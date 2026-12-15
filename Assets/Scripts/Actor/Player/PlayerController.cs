using UnityEngine;

namespace Actor.Player
{
    public class PlayerController : JGK.Actor.Player.PlayerController
    {
        public TargetPointer targetPointer;
        public AimLine aimLine;

        private bool isAiming = false;
        private Vector3 targetPoint;
        private Vector3 launchPoint;

        private readonly float[] lanePositions =
        {
            -2.12f,
            -1.27f,
            -0.42f,
             0.42f,
             1.27f,
             2.12f
        };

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
            inputHandler.DragStarted += PrepareBall;
            inputHandler.DragStarted += () => SetAimVisible(true);
            inputHandler.DragEnded += () => SetAimVisible(false);
            inputHandler.DragEnded += LaunchBall;
            inputHandler.InteractPerformed += ForceStopBall;
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            inputHandler.Clicked -= UpdateMovement;
            inputHandler.Clicked -= UpdateRotaion;
            inputHandler.DragStarted -= PrepareBall;
            inputHandler.DragStarted -= () => SetAimVisible(true);
            inputHandler.DragEnded -= () => SetAimVisible(false);
            inputHandler.DragEnded -= LaunchBall;
            inputHandler.InteractPerformed -= ForceStopBall;
        }

        protected override void Update()
        {
            base.Update();

            if (inputHandler.IsDragging)
            {
                isAiming = true;
                UpdateAiming();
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

            Vector3 targetPosition = actorController.GetPosition();
            targetPosition.x = GetNearestLane(worldPoint.x);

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

        public void SetInputEnabled(bool isEnabled)
        {
            inputHandler.SetInputEnabled(isEnabled);
        }

        private void UpdateAiming()
        {
            if (targetPointer == null || aimLine == null)
            {
                return;
            }

            Vector2 point = inputHandler.PointInput;

            Vector3 worldPoint = Camera.main.ScreenToWorldPoint(
                new Vector3(point.x, point.y, Camera.main.transform.position.y)
            );

            targetPoint = worldPoint;
            targetPoint.y = 0.5f;

            targetPointer.UpdateTargetPoint(targetPoint);
            aimLine.UpdateAimLine(actorController.GetPosition(), targetPoint);
        }

        private void SetAimVisible(bool isVisible)
        {
            targetPointer.SetVisible(isVisible);
            aimLine.SetVisible(isVisible);
        }

        private void LaunchBall()
        {
            targetPoint.y = 0.3f;

            ActorManager.Instance.SetBrickAreaEnabled(true);
            if (ActorManager.Instance.IsAimPositionInsideBrickArea(targetPoint))
            {
                ActorManager.Instance.SetBrickAreaEnabled(false);
                StartCoroutine(ActorManager.Instance.LaunchBall(targetPoint, launchPoint));
            }
            else
            {
                ActorManager.Instance.SetBrickAreaEnabled(false);
            }
        }

        private void PrepareBall()
        {
            launchPoint = actorController.GetPosition();
            launchPoint.y = 0.3f;

            ActorManager.Instance.MoveAllBalls(launchPoint);
        }

        private void ForceStopBall()
        {
            ActorManager.Instance.ForceMoveAllBalls(launchPoint);
           
        }

        private float GetNearestLane(float x)
        {
            float nearest = lanePositions[0];
            float minDistance = Mathf.Abs(x - nearest);

            foreach (float lane in lanePositions)
            {
                float distance = Mathf.Abs(x - lane);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = lane;
                }
            }

            return nearest;
        }
    }
}