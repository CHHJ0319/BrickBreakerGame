using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        DataManager.Instance.Initialize();
        TurnManager.Instance.Initialize();

        ActorManager.Instance.CreateBalls(Actor.BallType.Normal, 5);
        TurnManager.Instance.StartTurn();
    }
}