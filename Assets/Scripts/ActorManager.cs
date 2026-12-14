using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActorManager : MonoBehaviour
{
    public static ActorManager Instance { get; private set; }

    [SerializeField] private Actor.Player.PlayerController playerController;
    [SerializeField] private GameObject ballPrefab;

    #region Ball Variables
    [SerializeField] private List<Actor.Ball> balls = new List<Actor.Ball>();
    [SerializeField] private float ballLaunchSpeed = 10.0f;
    [SerializeField] private float launchInterval = 0.1f;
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
    public void CreateBalls(Actor.BallType ballType, int count)
    {
        for (int i = 0; i < count; i++)
        {
            switch(ballType){
                case Actor.BallType.Normal:
                    CreateNormalBall();
                    break;
                case Actor.BallType.Double:
                    CreateDoubleBall();
                    break;
            }
            
        }

        ReserveAllBalls();
    }

    public void CreateNormalBall()
    {
        GameObject ballObject = Instantiate(ballPrefab);
        Actor.Ball ball = ballObject.GetComponent<Actor.Ball>();
        ball.Initialize("Normal Ball", 1);


        balls.Add(ball);
    }

    public void CreateDoubleBall()
    {
        GameObject ballObject = Instantiate(ballPrefab);
        Actor.Ball ball = ballObject.GetComponent<Actor.Ball>();
        ball.Initialize("Double Ball", 2);


        balls.Add(ball);
    }

    public IEnumerator LaunchBall(Vector3 targetPoint, Vector3 launchPoint)
    {
        foreach (Actor.Ball ball in balls)
        {
            ball.Lauch(targetPoint, launchPoint, ballLaunchSpeed);

            yield return new WaitForSeconds(launchInterval);
        }

        isBallLaunched = true;
    }

    public void MoveAllBalls(Vector3 position)
    {
        foreach (Actor.Ball ball in balls)
        {
            ball.Move(position);
        }
    }
    public void ForceMoveAllBalls(Vector3 position)
    {
        foreach (Actor.Ball ball in balls)
        {
            ball.ForceMove(position);
        }
    }

    public bool AreAllBallsStopped()
    {
        foreach (Actor.Ball ball in balls)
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
            brick.GetComponent<Actor.Brick>().Initialize(life);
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
