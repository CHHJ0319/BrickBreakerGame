using Actor.Ball;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager : MonoBehaviour
{
    public static ActorManager Instance { get; private set; }

    [SerializeField] private Actor.Player.PlayerController playerController;

    #region Ball Variables
    [SerializeField] private List<BallController> balls = new List<BallController>();
    [SerializeField] private float ballLaunchSpeed = 10.0f;
    private bool isBallLaunched;
    public bool IsBallLaunched => isBallLaunched;
    private Vector3 ballReservePosition = new Vector3(0f,0.3f,-10f);
    #endregion

    #region Brick Variables
    [SerializeField] private Transform brickRows;
    [SerializeField] private int maxBrickLife = 3;
    [SerializeField] private BoxCollider brickArea;

    private const float rowSpacing = 0.65f;
    private const float bottomPosition = -1.95f;
    private const float topPosition = 2.6f;
    #endregion

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetInputEnabled(bool isEnabled)
    {
        playerController.SetInputEnabled(isEnabled);
    }

    #region Ball Functions
    public void LaunchBall(Vector3 targetPoint, Vector3 launchPoint)
    {
        foreach (BallController ball in balls)
        {
            ball.Lauch(targetPoint, launchPoint, ballLaunchSpeed);
        }
        isBallLaunched = true;
    }

    public void MoveAllBalls(Vector3 position)
    {
        foreach (BallController ball in balls)
        {
            ball.Move(position);
        }
    }

    public bool AreAllBallsStopped()
    {
        foreach (BallController ball in balls)
        {
            if (ball.IsLaunched)
                return false;
        }

        isBallLaunched = false;
        return true;
    }

    public void ReserveAllBalls()
    {
        MoveAllBalls(ballReservePosition);
    }
    #endregion

    #region Brick Functions
    private void InitializeBrickRow(Transform row)
    {
        foreach (Transform brick in row)
        {
            int life = Random.Range(0, maxBrickLife + 1);
            brick.GetComponent<Actor.Brick.BrickController>().Initialize(life);
        }
    }

    public IEnumerator UpdateBrickRows()
    {
        foreach (Transform row in brickRows)
        {
            if (Mathf.Approximately(row.position.z, bottomPosition))
            {
                row.gameObject.SetActive(false);
                row.position = new Vector3(
                    row.position.x,
                    row.position.y,
                    topPosition
                );
            }
            else if (Mathf.Approximately(row.position.z, topPosition))
            {
                row.gameObject.SetActive(true);
                InitializeBrickRow(row);
                row.position += Vector3.back * rowSpacing;
            }
            else
            {
                row.position += Vector3.back * rowSpacing;
                //if (Mathf.Approximately(row.position.z, bottomPosition))
                //{
                //    row.gameObject.SetActive(false);
                //}
            }
        }

        yield return null;
    }

    public void SetBrickAreaEnabled(bool isVisible)
    {
        brickArea.enabled =isVisible;
    }

    public bool IsAimPositionInsideBrickArea(Vector3 aimPosition)
    {
        return brickArea.bounds.Contains(aimPosition);
    }
    #endregion
}
